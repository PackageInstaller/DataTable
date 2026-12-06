public class EnemyEscapeModeCtrl : BaseBattleModeCtrl
{
	public EnemyEscapeModeCtrl()
	{
		Init();
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
	}

	private void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam data = param as BattleEndCheckParam;
		if (!BattleEndCheckByBattleEdit(data))
		{
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		BattleEventSystem.Inst.RemoveEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
	}
}
