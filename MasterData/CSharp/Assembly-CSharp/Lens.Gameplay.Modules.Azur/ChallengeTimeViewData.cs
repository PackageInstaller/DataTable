namespace Lens.Gameplay.Modules.Azur;

public readonly struct ChallengeTimeViewData
{
	public readonly ChallengeOperateHandle Handle;

	public readonly TimeLimitInitData InitData;

	public readonly float TimeLast;

	public readonly bool IsShow;

	public readonly bool Running;

	public readonly uint TimerVersion;

	public readonly bool NeedsStartPresentation;

	internal ChallengeTimeViewData(ChallengeOperateHandle handle, ChallengeTimeHandler timer)
	{
		Handle = handle;
		InitData = timer?.InitData ?? default(TimeLimitInitData);
		TimeLast = timer?.TimeLast ?? 0f;
		IsShow = timer?.IsShow ?? false;
		Running = timer?.Running ?? false;
		TimerVersion = timer?.Version ?? 0;
		NeedsStartPresentation = timer?.NeedsStartPresentation ?? false;
	}
}
