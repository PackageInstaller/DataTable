public class RawSummonBySubstituteCommand : RawPerformCommand
{
	private GridVector _pos = GridVector.zero;

	private CardBaseModel _cardBaseModel;

	private FaceTo _faceTo;

	public static void CreateAndExcute(PerformData performData, CardBaseModel cardBaseMOdel, GridVector gridPos, FaceTo faceTo)
	{
		RawSummonBySubstituteCommand battleData = BattleDataPool.Inst.GetBattleData<RawSummonBySubstituteCommand>();
		battleData.Init(cardBaseMOdel, gridPos, faceTo);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(CardBaseModel cardBaseMOdel, GridVector gridPos, FaceTo faceTo)
	{
		_pos.x = gridPos.x;
		_pos.y = gridPos.y;
		_cardBaseModel = cardBaseMOdel;
		_faceTo = faceTo;
	}

	public override void Clear()
	{
		base.Clear();
		_pos.x = 0;
		_pos.y = 0;
	}

	public override void PreExcute(PerformData performData)
	{
		BattleSummonBySubstituteData battleData = BattleDataPool.Inst.GetBattleData<BattleSummonBySubstituteData>();
		battleData.DataType = PerformDataType.Perform;
		battleData.Init(_cardBaseModel, _pos, _faceTo);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		BaseUnitCtrl summonUnit = battleData.GetSummonUnit();
		summonUnit.InitForBirthInFighting(performData);
		BattleEventParam.BattleRoleEnterParam.DynamicId = summonUnit.model.dynamicId;
		BattleEventParam.BattleRoleEnterParam.Force = summonUnit.model.unitForce;
		BattleEventParam.BattleRoleEnterParam.CardId = summonUnit.model.cardId;
		BattleEventParam.BattleRoleEnterParam.IsFromCardGroup = true;
		BattleEventParam.BattleRoleEnterParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(8, BattleEventParam.BattleRoleEnterParam);
	}
}
