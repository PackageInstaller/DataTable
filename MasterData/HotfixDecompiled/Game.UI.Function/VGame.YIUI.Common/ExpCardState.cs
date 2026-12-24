namespace VGame.YIUI.Common
{
	[Flags]
	public enum ExpCardState
	{
		None = 0,
		Empty = 1,
		Lock = 2,
		Dark = 4,
		Normal = 8,
		Highlight = 0x10,
		HighlightSelect = 0x20,
		Upgrade = 0x40,
		Add = 0x80,
		Replace = 0x100,
		AfterUpgrade = 0x200,
		Drag = 0x400,
		Delete = 0x800
	}
}
