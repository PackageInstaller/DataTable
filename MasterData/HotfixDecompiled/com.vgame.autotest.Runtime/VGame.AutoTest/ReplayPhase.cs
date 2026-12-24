namespace VGame.AutoTest
{
	[Flags]
	public enum ReplayPhase
	{
		None = 0,
		BeforeInject = 1,
		OnMiss = 2,
		OnVerifyTimeout = 4
	}
}
