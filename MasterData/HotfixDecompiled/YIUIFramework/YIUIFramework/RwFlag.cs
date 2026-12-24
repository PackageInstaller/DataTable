namespace YIUIFramework
{
	[Flags]
	public enum RwFlag
	{
		None = 0,
		Write = 1,
		Read = 2,
		Full = Write | Read
	}
}
