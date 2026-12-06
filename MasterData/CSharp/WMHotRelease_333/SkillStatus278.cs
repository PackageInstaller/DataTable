public class SkillStatus278 : SkillStatus109
{
	private int _moveRealChangeVal;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_moveRealChangeVal = Target.model.MoveValue;
		InitEventListenerInfo(105, OnCheckDamageChange, this);
		InitEventListenerInfo(21, OnRoundEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 105);
		AddEventListener(performData, 21);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, -_moveRealChangeVal);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 105);
		RemoveEventListener(performData, 21);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, -_moveRealChangeVal);
	}

	private void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(damageChangeParam.AttackerId);
			if (previewUnit != null)
			{
				previewUnit.IsImmune = true;
			}
		}
	}

	private void OnRoundEnd(int id, IParam param)
	{
		RoundEndParam roundEndParam = param as RoundEndParam;
		RawRemoveBuffCommand.CreateAndExcute(roundEndParam.PerformData, Target, null, StatusId);
	}
}
