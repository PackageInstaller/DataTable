namespace VGame.ModelView
{
	[Flags]
	public enum SkipPanelStyle
	{
		None = 0,
		SkipBtn = 1,
		ScreenBtn = 2,
		AutoBtn = 4,
		HideUIBtn = 8,
		LogBtn = 0x10,
		UnlegalTips = 0x20,
		ClickSkipBtn = 0x40
	}
}
