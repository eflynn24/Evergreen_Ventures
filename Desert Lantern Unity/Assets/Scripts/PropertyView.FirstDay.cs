using UnityEngine;

namespace DesertLantern
{
    public sealed partial class PropertyView
    {
        private const byte OpeningDayAction = 36;
        private Rect tutorialGuidePanel;
        private bool tutorialDetailsExpanded;
        private GUIStyle tutorialTitleStyle, tutorialBodyStyle, tutorialMetaStyle, tutorialButtonStyle, tutorialSecondaryStyle;

        private void DrawFirstDayGuide(Rect screen, float margin, float scale)
        {
            tutorialGuidePanel = default;
            MotelService service = Service;
            if (!service.GuidedFirstDay || lan != null || isMap || Modal || AtBudgetHotel || AtEvergreen || AtUpscaleHotel)
                return;

            float width = Mathf.Min(276 * scale, screen.width * .31f, screen.width - margin * 2);
            width = Mathf.Max(Mathf.Min(220 * scale, screen.width - margin * 2), width);
            Rect body = new(0, 0, Mathf.Max(1, width - 20 * scale), 1);
            PrepareTutorialStyles(scale);

            int stage = FirstDayStage(service.FirstDayStep);
            int eventRate = TutorialEventRate(service);
            string instructions = FirstDayInstruction(service);
            float titleHeight = Mathf.Max(17 * scale,
                Mathf.Min(33 * scale, tutorialTitleStyle.CalcHeight(new GUIContent(FirstDayObjective(service.FirstDayStep)), body.width)));
            float detailsHeight = tutorialDetailsExpanded
                ? tutorialBodyStyle.CalcHeight(new GUIContent(instructions), body.width)
                : 0;
            float panelHeight = 7 * scale + 12 * scale + 3 * scale + titleHeight + 4 * scale + 3 * scale +
                (tutorialDetailsExpanded ? 5 * scale + detailsHeight : 0) + 6 * scale + 23 * scale + 7 * scale;
            tutorialGuidePanel = new Rect(screen.xMax - margin - width, margin + 39 * scale, width, panelHeight);
            body = new Rect(tutorialGuidePanel.x + 10 * scale, tutorialGuidePanel.y + 7 * scale,
                tutorialGuidePanel.width - 20 * scale, tutorialGuidePanel.height - 14 * scale);
            DrawPanelFill(tutorialGuidePanel, HudPanel);
            DrawPanelFill(new Rect(tutorialGuidePanel.x, tutorialGuidePanel.y, tutorialGuidePanel.width, 2 * scale), HudAccent);
            DrawPanelFill(new Rect(tutorialGuidePanel.x, tutorialGuidePanel.yMax - 1, tutorialGuidePanel.width, 1), HudEdge);

            float y = body.y;
            GUI.Label(new Rect(body.x, y, body.width * .46f, 12 * scale), "FIRST DAY", tutorialMetaStyle);
            bool autoPaused = tutorialAutoAdvancePaused && eventRate > 1;
            string timeStatus = tutorialTimeAccelerating ? $"AUTO ×{eventRate}" : autoPaused ? "AUTO PAUSED" : "";
            string progress = timeStatus.Length == 0 ? $"{stage:00} / 14" : $"{stage:00} / 14   ·   {timeStatus}";
            Rect progressRect = new Rect(body.x + body.width * .50f, y, body.width * .50f, 12 * scale);
            if (GUI.Button(progressRect, GUIContent.none, GUIStyle.none) && eventRate > 1)
                tutorialAutoAdvancePaused = !tutorialAutoAdvancePaused;
            DrawFittedText(progressRect, progress, tutorialMetaStyle);
            y += 15 * scale;
            DrawFittedText(new Rect(body.x, y, body.width, titleHeight), FirstDayObjective(service.FirstDayStep), tutorialTitleStyle);
            y += titleHeight + 4 * scale;
            DrawPanelFill(new Rect(body.x, y, body.width, 2.5f * scale), HudDivider);
            DrawPanelFill(new Rect(body.x, y, body.width * (stage / 14f), 2.5f * scale), HudAccent);
            y += 2.5f * scale;
            if (tutorialDetailsExpanded)
            {
                y += 5 * scale;
                DrawFittedText(new Rect(body.x, y, body.width, detailsHeight), instructions, tutorialBodyStyle);
                y += detailsHeight;
            }
            y += 6 * scale;

            float buttonY = y;
            float gap = 5 * scale;
            float firstWidth = Mathf.Min(78 * scale, body.width * .34f);
            RegionalCrimeCase tutorialCrime = Campaign.ActiveCrime;
            string navigationAction = service.FirstDayStep == FirstDay.PrepareRoom && !service.CartInUse &&
                AtHousekeepingCart(caretaker.Position) ? "Load cart" :
                service.FirstDayStep == FirstDay.SecurityIncident && tutorialCrime == null ? "Await incident" :
                service.FirstDayStep == FirstDay.ExploreExpansion ? "Explore county map" : "Navigate";
            if (TutorialButton(new Rect(body.x, buttonY, firstWidth, 23 * scale), navigationAction, scale))
            {
                if (service.FirstDayStep == FirstDay.SecurityIncident && tutorialCrime == null)
                    SkipToTutorialEvent();
                else
                    FollowFirstDay(service.FirstDayStep, service);
            }

            float rightActionsWidth = 78 * scale;
            float middleWidth = Mathf.Min(67 * scale, Mathf.Max(0, body.width - firstWidth - rightActionsWidth - gap * 3));
            Rect timeButton = new Rect(body.x + firstWidth + gap, buttonY, middleWidth, 23 * scale);
            if (middleWidth > 0 && TutorialWaitingForEvent(service) && TutorialButton(timeButton, "Skip", scale, true))
                SkipToTutorialEvent();

            float actionStart = body.xMax - rightActionsWidth;
            if (GUI.Button(new Rect(actionStart, buttonY, 43 * scale, 23 * scale),
                tutorialDetailsExpanded ? "Less" : "More", tutorialSecondaryStyle))
                tutorialDetailsExpanded = !tutorialDetailsExpanded;
            string finalAction = service.FirstDayStep == FirstDay.ExploreExpansion ? "Finish" : "Skip";
            if (GUI.Button(new Rect(body.xMax - 30 * scale, buttonY, 30 * scale, 23 * scale),
                finalAction, tutorialSecondaryStyle))
            {
                if (service.FirstDayStep == FirstDay.ExploreExpansion)
                {
                    service.CompleteFirstDayTutorial();
                    Service = service;
                    Campaign.Save();
                }
                else
                    SkipFirstDayTutorial();
            }

        }

        private void PrepareTutorialStyles(float scale)
        {
            tutorialTitleStyle ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            tutorialBodyStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft, wordWrap = true };
            tutorialMetaStyle ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            tutorialButtonStyle ??= new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            tutorialSecondaryStyle ??= new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            tutorialTitleStyle.fontSize = Mathf.Max(10, Mathf.RoundToInt(15 * scale));
            tutorialTitleStyle.wordWrap = true;
            tutorialTitleStyle.normal.textColor = new Color32(245, 244, 237, 255);
            tutorialBodyStyle.fontSize = Mathf.Max(9, Mathf.RoundToInt(11 * scale));
            tutorialBodyStyle.normal.textColor = new Color32(194, 204, 194, 255);
            tutorialMetaStyle.fontSize = Mathf.Max(8, Mathf.RoundToInt(9 * scale));
            tutorialMetaStyle.normal.textColor = HudMuted;
            tutorialButtonStyle.fontSize = Mathf.Max(8, Mathf.RoundToInt(9 * scale));
            tutorialButtonStyle.normal.background = null;
            tutorialButtonStyle.hover.background = null;
            tutorialButtonStyle.active.background = null;
            tutorialButtonStyle.focused.background = null;
            tutorialButtonStyle.normal.textColor = new Color32(239, 237, 225, 255);
            tutorialButtonStyle.hover.textColor = Color.white;
            tutorialSecondaryStyle.fontSize = Mathf.Max(8, Mathf.RoundToInt(9 * scale));
            tutorialSecondaryStyle.normal.background = null;
            tutorialSecondaryStyle.hover.background = null;
            tutorialSecondaryStyle.active.background = null;
            tutorialSecondaryStyle.focused.background = null;
            tutorialSecondaryStyle.normal.textColor = HudMuted;
            tutorialSecondaryStyle.hover.textColor = HudAccent;
            tutorialSecondaryStyle.active.textColor = HudText;
        }

        private bool TutorialButton(Rect rect, string caption, float scale, bool active = false)
        {
            DrawPanelFill(rect, active ? HudRaised : new Color32(31, 46, 38, 255));
            DrawPanelFill(new Rect(rect.x, rect.y, rect.width, 1.1f * scale), HudEdge);
            return GUI.Button(rect, caption, tutorialButtonStyle);
        }

        private static int FirstDayStage(FirstDay step) => step switch
        {
            FirstDay.FindReception => 1,
            FirstDay.PrepareRoom => 2,
            FirstDay.HireBellhop => 3,
            FirstDay.OpenBusiness => 4,
            FirstDay.CheckIn => 5,
            FirstDay.ObserveBellhop => 6,
            FirstDay.ServeGuest => 7,
            FirstDay.ReviewInventory => 8,
            FirstDay.SecurityIncident => 9,
            FirstDay.CheckOut => 10,
            FirstDay.ReviewPerformance => 11,
            FirstDay.HireHousekeeper => 12,
            FirstDay.TurnOver => 13,
            FirstDay.ExploreExpansion or FirstDay.Complete => 14,
            _ => 1
        };

        private void SkipFirstDayTutorial()
        {
            MotelService service = Service;
            service.SkipTutorial();
            Service = service;
            Campaign.Save();
            tutorialAutoAdvancePaused = false;
        }

        private void DrawTutorialGuideIfActive(Rect screen, float margin, float scale)
        {
            DrawFirstDayGuide(screen, margin, scale);
        }

        private static string FirstDayObjective(FirstDay step) => step switch
        {
            FirstDay.FindReception => "Arrive at the motel",
            FirstDay.OpenComputer => "Open the reception computer",
            FirstDay.OrderSupplies => "Order your first supplies",
            FirstDay.ReceiveDelivery => "Receive your first delivery",
            FirstDay.PrepareRoom => "Prepare the first guest rooms",
            FirstDay.HireBellhop => "Hire the bellhop before guests arrive",
            FirstDay.OpenBusiness => "Open for morning guests",
            FirstDay.CheckIn => "Welcome the morning guests",
            FirstDay.ObserveBellhop => "Watch the bellhop deliver guest luggage",
            FirstDay.ServeGuest => "Respond to a guest request",
            FirstDay.ReviewInventory => "Review inventory and restock supplies",
            FirstDay.SecurityIncident => "Address a security incident",
            FirstDay.CheckOut => "Process evening checkout",
            FirstDay.HireHousekeeper => "Hire your first housekeeper",
            FirstDay.TurnOver => "Observe automated housekeeping",
            FirstDay.ReviewPerformance => "Review today’s business performance",
            FirstDay.ExploreExpansion => "Explore business expansion",
            FirstDay.Upgrade => "Upgrade your motel",
            _ => ""
        };

        private void UpdateFirstDay()
        {
            if (caretaker == null || Service.FirstDayStep != FirstDay.FindReception || !InsideOffice(caretaker.Position))
                return;
            if (lan == null || lan.IsHost)
                HandleOpeningDay(0, caretaker.Position);
        }

        private void RequestOpeningDay(int action)
        {
            if (lan != null && !lan.IsHost)
                lan.State?.ActionRpc(OpeningDayAction, new Vector3(action, 0, 0));
            else
                HandleOpeningDay(action, caretaker.Position);
        }

        private void HandleOpeningDay(float action, Vector3 position)
        {
            MotelService service = Service;
            if (action == 0 && InsideOffice(position))
                service.ReachReception();
            else if (AtComputer(position))
            {
                if (action == 1)
                    service.UseReceptionComputer();
                else if (action == 2 || action == 3)
                    service.SetBusinessOpen(action == 2);
                else if (action == 4)
                    service.PurchaseFirstUpgrade();
            }
            if (!service.Equals(Service))
                Service = service;
        }

        private void DrawBusinessControls(Rect area, float scale)
        {
            MotelService service = Service;
            if (!service.GuidedFirstDay || service.FirstDayStep == FirstDay.OpenBusiness)
            {
                string caption = service.OpenForBusiness ? "Close for Business" : "Open for Business";
                if (BookingButton(area, caption, service.OpenForBusiness ? DeskSurface : DeskPriority))
                    RequestOpeningDay(service.OpenForBusiness ? 3 : 2);
            }
            else if (service.FirstDayStep == FirstDay.Upgrade)
            {
                int price = MotelService.FurnitureCatalog[0].Price;
                GUI.enabled = service.Cash >= price;
                if (BookingButton(area, $"Upgrade Room 101 bedding · ${price}", DeskPriority))
                    RequestOpeningDay(4);
                GUI.enabled = true;
            }
            else
                DrawFittedText(area, service.OpenForBusiness ? "Open for Business" : "Closed · Complete room preparation", label);
        }

        private string FirstDayInstruction(MotelService service)
        {
            return service.FirstDayStep switch
            {
                FirstDay.FindReception => "WASD or click to move. Head to reception.",
                FirstDay.OpenComputer => "Go behind the counter and press E to view your funds.",
                FirstDay.OrderSupplies => "Use the recommended starter order in Supplies.",
                FirstDay.ReceiveDelivery => service.TutorialUsesRevisedFlow ?
                    "Your tutorial order is being delivered and will be stocked automatically." :
                    service.CarriedSupplyOrder(LocalWorker) != 0 ?
                    "Carry the crate to the shelves and press E." : "Collect the delivery crate at the bay with E.",
                FirstDay.PrepareRoom => !service.CartInUse ?
                    "Take the stocked cart from Housekeeping and prepare Rooms 101 and 102." :
                    $"In Room {service.FirstDayRoomToPrepare + 101}, finish the room checklist using the cart.",
                FirstDay.HireBellhop => "Open Staff at reception and hire the bellhop for $55. They will meet the guests and carry their bags to the room.",
                FirstDay.OpenBusiness => "Use Open for Business on the reception computer.",
                FirstDay.CheckIn => deskCheckInApproved ?
                    "Pick up the key behind the desk and hand it to the guest." :
                    "Confirm check-in in Bookings once the guest reaches reception.",
                FirstDay.ObserveBellhop => service.Bag == LuggageStatus.InCar
                    ? "The bellhop is collecting the guests’ luggage from the vehicle." :
                    "Follow the bellhop into Room 101 and watch the luggage handoff.",
                FirstDay.ServeGuest => service.RequestDue(0) ? "Speak with your guest and resolve the towel request." :
                    "The guest will need an extra towel at noon. You can review operations while you wait.",
                FirstDay.ReviewInventory => "Review the shelves, then place the single required towel and toiletries restock order.",
                FirstDay.SecurityIncident => Campaign.ActiveCrime == null ?
                    "A practice shoplifting incident is scheduled for 3:00 PM. No tutorial crime can reduce your funds or reputation." :
                    Campaign.ActiveCrime.status == (int)RegionalCrimeStatus.PoliceEnRoute ?
                    "County officers are driving to the motel. Stay at normal time while the response is active." :
                    Campaign.ActiveCrime.status == (int)RegionalCrimeStatus.ResponseInProgress ?
                    "The officer is approaching the suspect. The objective completes after the report is resolved." :
                    "Approach the shoplifting suspect and ask them to return the practice item, report it, or dismiss the incident.",
                FirstDay.CheckOut => service.CheckoutWaiting() >= 0 ?
                    "Open Bookings and settle the guest’s bill at reception." : "Your guest checks out this evening.",
                FirstDay.HireHousekeeper => "At 7:00 PM, open Staff and hire the housekeeper. Hiring costs $55; wages begin after the tutorial day.",
                FirstDay.TurnOver => "Watch your housekeeper prepare Room 101. Auto-time can be paused if you want to observe each task.",
                FirstDay.ReviewPerformance => "Open Accounting on the reception computer to review revenue, expenses, and profit. Loan options are available if needed.",
                FirstDay.ExploreExpansion => "Open the county map to explore nearby business opportunities. Choose Begin Managing when ready.",
                FirstDay.Upgrade => "Reports has selectable loan offers if you need working capital.",
                _ => ""
            };
        }

        private void FollowFirstDay(FirstDay step, MotelService service)
        {
            switch (step)
            {
                case FirstDay.FindReception:
                    SetDestination(MotelWorld.GuestSpawn);
                    break;
                case FirstDay.OpenComputer:
                case FirstDay.OpenBusiness:
                case FirstDay.Upgrade:
                    GoToComputer(OverviewTab);
                    break;
                case FirstDay.OrderSupplies:
                    GoToComputer(SuppliesTab);
                    break;
                case FirstDay.ReceiveDelivery:
                    if (!RequestSupplyDelivery())
                        SetDestination(service.CarriedSupplyOrder(LocalWorker) != 0 ? MotelWorld.SupplyStorage : MotelWorld.DeliveryBay);
                    break;
                case FirstDay.PrepareRoom:
                    int roomToPrepare = service.FirstDayRoomToPrepare;
                    if (roomToPrepare < 0) break;
                    if (!service.CartInUse)
                    {
                        if (AtHousekeepingCart(caretaker.Position))
                            RequestPropertyCare(7);
                        else
                            SetDestination(HousekeepingCartTarget(service));
                    }
                    else if (MotelWorld.InteriorRoom(caretaker.Position) != NoRoom)
                    {
                        if ((service.OpenDoors & (1 << roomToPrepare)) != 0)
                            SetDestination(MotelWorld.CleaningPoint(roomToPrepare, CleaningTask.MakeBeds));
                        else
                            SelectDoor(roomToPrepare);
                    }
                    else if (NearRoom() == roomToPrepare)
                    {
                        if ((service.OpenDoors & (1 << roomToPrepare)) != 0)
                            SetDestination(MotelWorld.CleaningPoint(roomToPrepare, CleaningTask.MakeBeds));
                        else
                            RequestDoor(roomToPrepare);
                    }
                    else
                        SetDestination(MotelWorld.RoomApproach(roomToPrepare));
                    break;
                case FirstDay.HireBellhop:
                    GoToComputer(StaffTab);
                    break;
                case FirstDay.CheckIn:
                    if (deskCheckInApproved && GuestWaiting)
                    {
                        if (selectedKeys.ContainsKey(LocalWorker))
                        {
                            if (MotelWalker.Distance(caretaker.Position, guest.Position) < 1.4f)
                                RequestReception();
                            else
                                SetDestination(guest.Position + Vector3.left * .7f);
                        }
                        else if (AtKeyCounter(caretaker.Position))
                            SetReceptionPanel(ReceptionPanel.Keys);
                        else
                            SetDestination(KeyPickupPoint);
                    }
                    else
                        GoToComputer(ReservationsTab, ReservationView.Arrivals);
                    break;
                case FirstDay.ObserveBellhop:
                    SetDestination(MotelWorld.CarApproach(0) + Vector3.right * 1.4f);
                    break;
                case FirstDay.ServeGuest:
                    if (CanReachGuestTask(0, caretaker.Position))
                        OpenGuestMenu(0);
                    else if (service.OwnsGuestTask(0, LocalWorker) && !service.RequestItemCollected(0))
                        TaskDestination(MotelWorld.SupplyStorage);
                    else
                        TaskDestination(GuestTaskDestination(0));
                    break;
                case FirstDay.CheckOut:
                    GoToComputer(ReservationsTab, ReservationView.Departures);
                    break;
                case FirstDay.HireHousekeeper:
                    GoToComputer(StaffTab);
                    break;
                case FirstDay.TurnOver:
                    SetDestination(MotelWorld.RoomApproach(0));
                    break;
                case FirstDay.ReviewInventory:
                    GoToComputer(SuppliesTab);
                    break;
                case FirstDay.ReviewPerformance:
                    GoToComputer(ReportsTab);
                    break;
                case FirstDay.SecurityIncident:
                    if (Campaign.ActiveCrime is RegionalCrimeCase crime)
                        SetDestination(crime.position + Vector3.back * 1.8f);
                    break;
                case FirstDay.ExploreExpansion:
                    PropertyTravelManager.ReturnToCounty();
                    break;
            }
        }
    }
}
