public class PerformProcessEndParam : BattleStateEventParam
{
	public BaseUnitCtrl Unit;

	public PerformProcessType ProcessType;

	public int SkillId = -1;

	public PerformData PerformData;

	public bool hasExtraAction;

	public bool setNotActed;
}
