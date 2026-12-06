public class RawSkinChangeCommand : RawPerformCommand
{
	private BaseUnitCtrl _unit;

	private string _skinName;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl target, string skinName)
	{
		RawSkinChangeCommand battleData = BattleDataPool.Inst.GetBattleData<RawSkinChangeCommand>();
		battleData.Init(target, skinName);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl target, string skinName)
	{
		_unit = target;
		_skinName = skinName;
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_skinName = null;
	}

	public override void PreExcute(PerformData performData)
	{
		SkinChangeData battleData = BattleDataPool.Inst.GetBattleData<SkinChangeData>();
		battleData.Init(_unit.view, _skinName);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
