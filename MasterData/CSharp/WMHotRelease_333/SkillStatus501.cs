public class SkillStatus501 : SkillStatus109
{
	private SkillFlag _disable;

	private AnimCtrollerType _revertAnimCtrl = AnimCtrollerType.None;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_disable = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		InitEventListenerInfo(105, OnCheckDamageChange, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 105);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		_disable.RawSetFlag(performData, value: true);
		RemoveEventListener(performData, 105);
		int dynamic = Target.model.GetDynamic(AttributeType.Hp);
		int dynamic2 = Target.model.GetDynamic(AttributeType.Armor);
		RawSetAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Armor, Target.model.MaxArmor);
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = new UnitHpAndArmorChangeEvtParam();
		unitHpAndArmorChangeEvtParam.DynamicId = Target.model.dynamicId;
		unitHpAndArmorChangeEvtParam.OldHp = dynamic;
		unitHpAndArmorChangeEvtParam.NewHp = dynamic;
		unitHpAndArmorChangeEvtParam.OldArmor = dynamic2;
		unitHpAndArmorChangeEvtParam.NewArmor = Target.model.MaxArmor;
		unitHpAndArmorChangeEvtParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(1, unitHpAndArmorChangeEvtParam);
		RefreshHpBarData.RawRefreshHpBar(performData, Target);
		SwitchAnimCtrlData.RawSwitchAnimCtrl(performData, Target, _revertAnimCtrl);
		if ((int)Target.model.Hp > 0 && !Target.model.IsDead)
		{
			RawShowEffectCommand.CreateAndExcute(performData, Target, Target, "VFX_stun_up", isRepair: false);
			float animDuration = Target.view.animCtrl.GetAnimDuration(AnimState.reset);
			WaitPerformData.Create(performData, animDuration);
		}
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

	public override void ShowUnitAddBuffEffect()
	{
		base.ShowUnitAddBuffEffect();
		if (!_disable.GetFlag())
		{
			_revertAnimCtrl = Target.view.curAnimCtrlType;
			Target.view.SwitchAnimCtrl(AnimCtrollerType.Common_Stun);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
