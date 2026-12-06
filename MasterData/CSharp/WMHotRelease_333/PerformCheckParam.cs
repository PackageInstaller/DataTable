public class PerformCheckParam : IParam
{
	public PerformProcessType Type;

	public BaseUnitCtrl ProcessAttacker;

	public IParam CheckParm;

	public PerformData PerformData;

	public BattleStateType NewState;

	public BattleStateEventParam NewStateParam;

	public RawPerformCommand ReplacePerform;
}
