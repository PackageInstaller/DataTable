namespace Lens.Gameplay.Modules.BigWorld.Args;

public class DeadStateArgs : IFsmArgs
{
	public enum EEffectStageType
	{
		None,
		DeadEffect,
		DyingDissolve,
		Fade,
		Over
	}

	public EEffectStageType deadEffectStageType;

	public string deadStateName;

	public int fadeDuration;

	public string deadEffectMediaPack;

	public void SetData(DeadStateArgs args)
	{
		deadEffectStageType = args.deadEffectStageType;
		deadStateName = args.deadStateName;
		fadeDuration = args.fadeDuration;
		deadEffectMediaPack = args.deadEffectMediaPack;
	}

	public void ResetData()
	{
		deadEffectStageType = EEffectStageType.None;
		deadStateName = string.Empty;
		deadEffectMediaPack = string.Empty;
		fadeDuration = 0;
	}

	public override void OnReset()
	{
		base.OnReset();
		ResetData();
	}
}
