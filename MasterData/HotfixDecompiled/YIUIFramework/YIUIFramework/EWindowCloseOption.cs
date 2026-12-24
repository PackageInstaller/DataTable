namespace YIUIFramework
{
	[Flags]
	public enum EWindowCloseOption
	{
		None = 0,
		LastClose = 1,
		BanAwaitCloseTween = 4,
		SkipOtherOpenTween = 8,
		DestroyImmediately = 0x10
	}
}
