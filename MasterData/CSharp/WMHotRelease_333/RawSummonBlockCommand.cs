using System.Collections.Generic;

public class RawSummonBlockCommand : RawPerformCommand
{
	private int _cardId;

	private GridVector _pos = GridVector.zero;

	private Dictionary<string, string> _dxEffectParam;

	public static void CreateAndExcute(PerformData performData, int cardId, GridVector pos, Dictionary<string, string> dxEffectParam)
	{
		RawSummonBlockCommand battleData = BattleDataPool.Inst.GetBattleData<RawSummonBlockCommand>();
		battleData.Init(cardId, pos, dxEffectParam);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(int cardId, GridVector pos, Dictionary<string, string> dxEffectParam)
	{
		_pos.x = pos.x;
		_pos.y = pos.y;
		_cardId = cardId;
		_dxEffectParam = dxEffectParam;
	}

	public override void Clear()
	{
		base.Clear();
		_pos.x = 0;
		_pos.y = 0;
		_cardId = -1;
		_dxEffectParam = null;
	}

	public override void PreExcute(PerformData performData)
	{
		BattleSummonBlockData battleData = BattleDataPool.Inst.GetBattleData<BattleSummonBlockData>();
		battleData.DataType = PerformDataType.Perform;
		battleData.Init(_cardId, _pos, _dxEffectParam);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		BlockUnitCtrl summonUnit = battleData.GetSummonUnit();
		summonUnit.InitForBirthInFighting(performData);
	}
}
