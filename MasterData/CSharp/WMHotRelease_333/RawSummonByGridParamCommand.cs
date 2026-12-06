public class RawSummonByGridParamCommand : RawPerformCommand
{
	private GridVector _pos = GridVector.zero;

	private string _unitParams = string.Empty;

	public static void CreateAndExcute(PerformData performData, string unitParams, GridVector gridPos)
	{
		RawSummonByGridParamCommand battleData = BattleDataPool.Inst.GetBattleData<RawSummonByGridParamCommand>();
		battleData.Init(unitParams, gridPos);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(string unitParams, GridVector gridPos)
	{
		_pos.x = gridPos.x;
		_pos.y = gridPos.y;
		_unitParams = unitParams;
	}

	public override void Clear()
	{
		base.Clear();
		_pos.x = 0;
		_pos.y = 0;
		_unitParams = string.Empty;
	}

	public override void PreExcute(PerformData performData)
	{
		BattleSummonByGridParamData battleData = BattleDataPool.Inst.GetBattleData<BattleSummonByGridParamData>();
		battleData.DataType = PerformDataType.Perform;
		battleData.Init(_unitParams, _pos);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		BaseUnitCtrl summonUnit = battleData.GetSummonUnit();
		if (GameCtrl.inst.isInFighting)
		{
			summonUnit.InitForBirthInFighting(performData);
		}
		else
		{
			summonUnit.InitOnMapLoadFinished();
		}
		BattleEventParam.BattleRoleEnterParam.CasterDynamicId = -1;
		BattleEventParam.BattleRoleEnterParam.DynamicId = summonUnit.model.dynamicId;
		BattleEventParam.BattleRoleEnterParam.Force = summonUnit.model.unitForce;
		BattleEventParam.BattleRoleEnterParam.CardId = summonUnit.model.cardId;
		BattleEventParam.BattleRoleEnterParam.IsFromCardGroup = true;
		BattleEventParam.BattleRoleEnterParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(8, BattleEventParam.BattleRoleEnterParam);
	}
}
