public class SkillStatus455 : SkillStatus109
{
	private SkillFlag _disable;

	private AnimCtrollerType _revertAnimCtrl = AnimCtrollerType.None;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_disable = SkillComponentManager.Inst.GetComponent<SkillFlag>();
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
		_disable.RawSetFlag(performData, value: true);
		RemoveEventListener(performData, 43);
		int dynamic = Target.model.GetDynamic(AttributeType.Hp);
		int dynamic2 = Target.model.GetDynamic(AttributeType.Armor);
		RawSetAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Hp, Target.model.MaxHp);
		RawSetAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Armor, Target.model.MaxArmor);
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = new UnitHpAndArmorChangeEvtParam();
		unitHpAndArmorChangeEvtParam.DynamicId = Target.model.dynamicId;
		unitHpAndArmorChangeEvtParam.OldHp = dynamic;
		unitHpAndArmorChangeEvtParam.NewHp = Target.model.MaxHp;
		unitHpAndArmorChangeEvtParam.OldArmor = dynamic2;
		unitHpAndArmorChangeEvtParam.NewArmor = Target.model.MaxArmor;
		unitHpAndArmorChangeEvtParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(1, unitHpAndArmorChangeEvtParam);
		RefreshHpBarData.RawRefreshHpBar(performData, Target);
		RawShowEffectCommand.CreateAndExcute(performData, Target, Target, "VFX_stun_up", isRepair: false);
		Target.view.SwitchAnimCtrl(_revertAnimCtrl);
		float animDuration = Target.view.animCtrl.GetAnimDuration(AnimState.reset);
		WaitPerformData.Create(performData, animDuration);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += 100;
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
