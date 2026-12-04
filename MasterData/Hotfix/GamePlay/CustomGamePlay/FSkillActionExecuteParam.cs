namespace CustomGamePlay;

public struct FSkillActionExecuteParam
{
	public ESkillActionExecuteWay SkillActionExecuteWay;

	public BDSource BDSource;

	public PassiveSkillBase? PassiveSkillBase;

	public PassiveCommandArgs? PassiveCommandArgs;

	public EPassiveSkillActionTriggerTiming PassiveTriggerTiming;

	public AbilityBase? AbilityBase;

	public IAbilityPhase? AbilityPhase;

	public uint ExecuteFrame;

	public RankFactor RankFactor;

	public SkillActionContextBase? ActionContextBase;
}
