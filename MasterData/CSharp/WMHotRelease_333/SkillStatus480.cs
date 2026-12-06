public class SkillStatus480 : BaseSkillStatus
{
	private int _checkStatusId = 479;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
	}

	public void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId != Target.model.dynamicId)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null))
		{
			if (unitCtrl.BuffContainer.CheckHadBuff(_checkStatusId))
			{
				RawRemoveBuffCommand.CreateAndExcute(beforeDamageParam.PerformData, Target, null, StatusId);
				return;
			}
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.IsDodge = true;
			ShowUnitTriggerBuffEffect();
			TwoIntNumberEvtParam twoIntNumberEvtParam = new TwoIntNumberEvtParam();
			twoIntNumberEvtParam.param1 = Target.model.dynamicId;
			twoIntNumberEvtParam.param2 = -1;
			twoIntNumberEvtParam.PerformData = beforeDamageParam.PerformData;
			TwoIntNumberEvtParam param2 = twoIntNumberEvtParam;
			BattleEventSystem.Inst.DispatchEvent(40, param2);
		}
	}
}
