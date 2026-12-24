namespace Animancer
{
	[Flags]
	public enum OptionalWarning
	{
		None = 0,
		ProOnly = 1,
		CreateGraphDuringGuiEvent = 2,
		AnimatorDisabled = 4,
		NativeControllerHumanoid = 8,
		NativeControllerHybrid = 0x10,
		EndEventInterrupt = 0x20,
		EventPlayMismatch = 0x40,
		UselessEvent = 0x80,
		UnsupportedEvents = 0x100,
		UnsupportedIK = 0x200,
		MixerMinChildren = 0x400,
		MixerSynchronizeZeroLength = 0x800,
		ExpectFade = 0x1000,
		FadeEasingBounds = 0x2000,
		AnimatorSpeed = 0x4000,
		UnusedNode = 0x8000,
		PlayableAssetAnimatorBinding = 0x10000,
		CloneComplexState = 0x20000,
		DynamicAnimation = 0x40000,
		StringReference = 0x80000,
		All = -1
	}
}
