using UnityEngine;

namespace DesertLantern
{
    public sealed partial class PropertyView
    {
        private enum HudIcon { None, Map, Menu, Calendar, Cash, Room, Warning, Play }

        private Color HudInk => highContrast ? new Color(0, 0, 0, .96f) : HudPanel;
        private static readonly Color HudPanel = new Color32(20, 31, 27, 246);
        private static readonly Color HudRaised = new Color32(42, 62, 50, 255);
        private static readonly Color HudEdge = new Color32(82, 108, 90, 235);
        private static readonly Color HudDivider = new Color32(67, 86, 72, 225);
        private static readonly Color HudAccent = new Color32(210, 179, 118, 255);
        private static readonly Color HudText = new Color32(240, 242, 233, 255);
        private static readonly Color HudMuted = new Color32(178, 191, 179, 255);
        private static readonly Color HudIconColor = HudAccent;
        private static readonly byte[,] HudGlyphs =
        {
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 0x21, 0x73, 0xBF, 0xAD, 0xAD, 0xAD, 0xED, 0xC0 },
            { 0, 0xFF, 0, 0xFF, 0, 0xFF, 0, 0 },
            { 0x24, 0xFF, 0x81, 0xFF, 0x81, 0x95, 0x81, 0xFF },
            { 0x3C, 0x7E, 0xDB, 0xC7, 0xE3, 0xDB, 0x7E, 0x3C },
            { 0, 0x80, 0xB0, 0xB6, 0xFF, 0xFF, 0x81, 0 },
            { 0x18, 0x18, 0x3C, 0x24, 0x66, 0x7E, 0xDB, 0xFF },
            { 0x40, 0x60, 0x70, 0x78, 0x78, 0x70, 0x60, 0x40 }
        };

        private GUIStyle hudLabel;
        private Rect hudActionPrompt;

        private void DrawHudIcon(Rect bounds, HudIcon icon, float scale)
        {
            if (icon == HudIcon.None || Event.current.type != EventType.Repaint)
                return;
            float unit = Mathf.Max(1, Mathf.Round(1.65f * scale));
            float x = Mathf.Round(bounds.x);
            float y = Mathf.Round(bounds.center.y - 4 * unit);
            for (int row = 0; row < 8; row++)
                for (int column = 0; column < 8; column++)
                    if ((HudGlyphs[(int)icon, row] & (128 >> column)) != 0)
                        Fill(new Rect(x + column * unit, y + row * unit, unit, unit), HudIconColor);
        }

        private void DrawHudText(Rect rect, string caption, float scale, HudIcon icon = HudIcon.None)
        {
            hudLabel ??= new GUIStyle(GUIStyle.none)
            {
                alignment = TextAnchor.MiddleLeft,
                fontStyle = FontStyle.Bold,
                clipping = TextClipping.Clip
            };
            hudLabel.normal.textColor = highContrast ? Color.white : HudText;
            hudLabel.fontSize = Mathf.RoundToInt((largeText ? 16 : 13) * scale);
            float padding = (icon == HudIcon.None ? 10 : 31) * scale;
            DrawHudIcon(new Rect(rect.x + 9 * scale, rect.y, 17 * scale, rect.height), icon, scale);
            DrawFittedText(new Rect(rect.x + padding, rect.y, rect.width - padding - 7 * scale, rect.height), caption, hudLabel);
        }

        private bool MotelHudButton(Rect rect, string caption, float scale, HudIcon icon = HudIcon.None)
        {
            bool hover = GUI.enabled && rect.Contains(Event.current.mousePosition);
            Color surface = hover ? HudRaised : HudInk;
            DeskFrame(rect, surface, HudEdge, 7 * scale, Mathf.Max(1, scale));
            DrawHudText(rect, caption, scale, icon);
            return GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }

        private bool DrawMotelLedger(Rect rect, MotelService service, float scale)
        {
            DeskFrame(rect, HudInk, HudEdge, 7 * scale, Mathf.Max(1, scale));
            float dayWidth = rect.width * .31f;
            float cashWidth = rect.width * .21f;
            float occupancyWidth = rect.width * .30f;
            float speedWidth = rect.width - dayWidth - cashWidth - occupancyWidth;
            float x = rect.x;
            DrawHudText(new Rect(x, rect.y, dayWidth, rect.height),
                $"Day {service.ClockMinute / MotelService.MinutesPerDay + 1}  ·  {service.ClockMinute / 60 % 24:00}:{service.ClockMinute % 60:00}",
                scale, HudIcon.Calendar);
            x += dayWidth;
            DrawLedgerDivider(x, rect, scale);
            DrawHudText(new Rect(x, rect.y, cashWidth, rect.height), $"${service.Cash:N0}", scale, HudIcon.Cash);
            x += cashWidth;
            DrawLedgerDivider(x, rect, scale);
            DrawHudText(new Rect(x, rect.y, occupancyWidth, rect.height),
                $"{service.ActiveRoomCount} / {service.RoomCapacity} occupied", scale, HudIcon.Room);
            x += occupancyWidth;
            DrawLedgerDivider(x, rect, scale);

            Rect speed = new Rect(x, rect.y, speedWidth, rect.height);
            bool hover = GUI.enabled && speed.Contains(Event.current.mousePosition);
            if (hover)
                DrawPanelFill(new Rect(speed.x + scale, speed.y + scale, speed.width - 2 * scale,
                    speed.height - 2 * scale), HudRaised);
            DrawHudText(speed, $"×{Mathf.Max(1, (int)service.ClockSpeed)}", scale, HudIcon.Play);
            return GUI.Button(speed, GUIContent.none, GUIStyle.none);
        }

        private static void DrawLedgerDivider(float x, Rect ledger, float scale) =>
            DrawPanelFill(new Rect(x, ledger.y + 8 * scale, Mathf.Max(1, scale), ledger.height - 16 * scale), HudDivider);
    }
}
