public class SkillDX39_OnBuildDestroyBuff : BaseSkillStatus
{
	private string[] _paramArr;

	private int _decorationId = -1;

	public SkillDX39_OnBuildDestroyBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10039;
		GridTarget = gridTarget;
		_paramArr = param.Split(';');
		InitEventListenerInfo(4, OnUnitDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 4);
		_decorationId = GridTarget.curUnit.dynamicId;
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 4);
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		int victimDynamicId = battleUnitDeadEvtParam.victimDynamicId;
		if (_decorationId == victimDynamicId)
		{
			GridTarget.ClearAndUpdateGridEffect(_paramArr);
			RawRemoveBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, GridTarget, StatusId);
		}
	}
}
