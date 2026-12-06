using UnityEngine;

public class ClimateBuff_0 : BaseSkillStatus, ITrigger
{
	private int _maxLayer;

	private float _percentPerLayer;

	private float _dotRate;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_maxLayer = _statusData.MaxLayer;
		_percentPerLayer = (float)int.Parse(_statusInfo.ParamArr[0]) / 100f;
		_dotRate = (float)int.Parse(_statusInfo.ParamArr[1]) / 100f;
		InitEventListenerInfo(91, OnActedEndTriggerBuff, this);
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 91);
		AddEventListener(performData, 59);
		DispatchColdLayerChangeEvent();
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		DispatchColdLayerChangeEvent();
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 91);
		RemoveEventListener(performData, 59);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		RevertLayer(0);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (!(onAfterDamageEventParam.target != Target) && DamageHelper.CheckIsActiveDamage(onAfterDamageEventParam.damageType) && _layer == _maxLayer)
		{
			PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			if (!previewUnit.IsDodge && !previewUnit.BeDodge && !previewUnit.IsImmune && onAfterDamageEventParam.PerformData.Targets.Contains(Target))
			{
				RawTriggerCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
				AddDamage(onAfterDamageEventParam.PerformData, _dotRate);
				DamageCheck.CheckTargetDefeat(onAfterDamageEventParam.PerformData, Target);
			}
		}
	}

	private void OnActedEndTriggerBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		BaseUnitCtrl processAttacker = battleUnitActEndAddBuff.ProcessAttacker;
		if (!(processAttacker == null) && processAttacker.model.dynamicId == Target.model.dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack)
		{
			ShowUnitTriggerBuffEffect();
			AddDamage(battleUnitActEndAddBuff.PerformData, 1f);
		}
	}

	private void AddDamage(PerformData performData, float ratio)
	{
		int dynamicId = Target.model.dynamicId;
		if (performData.PreviewUnits.ContainsKey(dynamicId))
		{
			if (performData.PreviewUnits.get_Item(dynamicId).ArmorAndHp <= 0)
			{
				return;
			}
		}
		else
		{
			performData.TryAddPreviewUnit(Target);
		}
		DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
		battleData.DataType = PerformDataType.Damage;
		battleData.damageType = DamageType.SkillDamage;
		performData.AppendPerform(battleData);
		AddDamageInfo(performData, battleData, ratio);
	}

	private void AddDamageInfo(PerformData performData, DamagePerformData damagePerform, float ratio)
	{
		performData.TryAddPreviewUnit(Target);
		int num = Mathf.Min(_layer + 1, _maxLayer);
		int damage = Mathf.RoundToInt(_percentPerLayer * ratio * (float)num * (float)((int)Target.model.MaxHp + (int)Target.model.MaxArmor));
		damagePerform.Target = Target;
		damagePerform.SetDamage(performData, damage, onlyHp: false, onlyArmor: false);
		damagePerform.damageShowType = DamageValueAnimType.DotNum;
		damagePerform.PreExcute();
	}

	private void DispatchColdLayerChangeEvent()
	{
		TwoIntNumberEvtParam twoIntNumberEvtParam = new TwoIntNumberEvtParam();
		twoIntNumberEvtParam.param1 = Target.model.dynamicId;
		twoIntNumberEvtParam.param2 = _layer;
		BattleEventSystem.Inst.DispatchEvent(99, twoIntNumberEvtParam);
	}
}
