namespace YIUIFramework
{
	[Flags]
	public enum EWindowOpenOption
	{
		None = 0,
		FirstOpen = 1,
		BanAwaitOpenTween = 4,
		SkipOtherCloseTween = 8
	}
}
