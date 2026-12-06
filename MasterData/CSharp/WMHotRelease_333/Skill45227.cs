using UnityEngine;

public class Skill45227 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_skillEventListener.AddEventInfo(107, OnCheckReplaceTimeline, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 85);
		_skillEventListener.RawAddListener(performData, 107);
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == _dynamicId)
		{
			float num = (float)(int)_unit.model.Armor * 1f / (float)(int)_unit.model.MaxArmor;
			if (!(num < 2f))
			{
				int num2 = Mathf.FloorToInt(num / 2f);
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent -= num2;
			}
		}
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack || battleUnitActEndAddBuff.Attacker.model.dynamicId != _dynamicId || (int)_unit.model.MaxArmor <= 0)
		{
			return;
		}
		int num = Mathf.FloorToInt((1f - (float)(int)_unit.model.Armor * 1f / (float)(int)_unit.model.MaxArmor) / 0.05f);
		if (num > 0)
		{
			RawShowEffectCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, "VFX_11240203_duanlu", isRepair: false);
			int damage = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * num) * 0.01f);
			DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
			battleData.DataType = PerformDataType.Damage;
			battleData.TimelineEvent = string.Empty;
			battleData.IsCombo = false;
			battleUnitActEndAddBuff.PerformData.AppendPerform(battleData);
			battleData.AttackerId = _unit.model.dynamicId;
			battleData.Target = _unit;
			battleData.SetDamage(battleUnitActEndAddBuff.PerformData, damage, onlyHp: true, onlyArmor: false);
			battleData.damageShowType = DamageValueAnimType.DotNum;
			battleData.PreExcute();
			if ((int)_unit.model.Hp <= 0)
			{
				RawUnitDeadCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, -1, DamageType.None, forceDead: false);
			}
		}
	}

	private void OnCheckReplaceTimeline(int id, IParam param)
	{
		CheckReplaceTimelineParam checkReplaceTimelineParam = param as CheckReplaceTimelineParam;
		if (!(checkReplaceTimelineParam.Attacker == null) && checkReplaceTimelineParam.Attacker.model.dynamicId == _dynamicId && (checkReplaceTimelineParam.DamageType == DamageType.AttackDamage || checkReplaceTimelineParam.DamageType == DamageType.AttackBackDamage))
		{
			BigCrabAnimGroup bigCrabAnimGroup = BaseBattleScene.inst.unitAnimGroup as BigCrabAnimGroup;
			if (!bigCrabAnimGroup.CheckHadLeg())
			{
				checkReplaceTimelineParam.NewTimelineName = "Attack_1b";
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 85);
		_skillEventListener.RawRemoveListener(performData, 107);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
