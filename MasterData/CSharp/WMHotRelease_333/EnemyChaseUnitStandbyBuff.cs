public class EnemyChaseUnitStandbyBuff : BaseSkillStatus
{
	private int _activeRound;

	public EnemyChaseUnitStandbyBuff(int param, BaseUnitCtrl target)
	{
		Target = target;
		Tags.Add(BuffTag.WaitForActiveAI);
		_activeRound = param;
		InitEventListenerInfo(0, OnBattleRound, this);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 0);
		AddEventListener(performData, 43);
		Target.UnitAI.SetAIEnable(isEnable: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 0);
		RemoveEventListener(performData, 43);
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (RoundManager.inst.CurRound == _activeRound)
		{
			Target.UnitAI.SetAIEnable(isEnable: true);
			RawRemoveBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, Target, null, StatusId);
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (CasterId == beforeDamageParam.Target.model.dynamicId)
		{
			Target.UnitAI.SetAIEnable(isEnable: true);
			RawRemoveBuffCommand.CreateAndExcute(beforeDamageParam.PerformData, Target, null, StatusId);
		}
	}
}
