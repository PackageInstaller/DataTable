namespace YIUIFramework
{
	[Flags]
	public enum EPanelOption
	{
		None = 0,
		ForeverCache = 2,
		TimeCache = 4,
		DisClose = 8,
		IgnoreBack = 0x10,
		PanelNotFull = 0x20,
		OpenAfterOnOpen = 0x40
	}
}
