public class SkillStatus431 : BaseSkillStatus
{
	private int _damageChangePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_damageChangePercent = int.Parse(_statusInfo.ParamArr[1]);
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
		if (beforeDamageParam.AttackerId != Target.model.dynamicId)
		{
			return;
		}
		bool flag = false;
		if ((int)beforeDamageParam.Target.model.MoveValue <= 0)
		{
			flag = true;
		}
		else if (beforeDamageParam.Target.BuffContainer.CheckHadBuffTag(BuffTag.DisableMoveTag))
		{
			flag = true;
		}
		else if (beforeDamageParam.Target.UnitAI is ISPGMode)
		{
			ISPGMode iSPGMode = Target.UnitAI as ISPGMode;
			if (iSPGMode.GetSPGMode() == SelfPropelledArtilleryMode.SetUp)
			{
				flag = true;
			}
		}
		if (flag)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += _damageChangePercent;
		}
	}
}
