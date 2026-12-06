using System.Collections.Generic;

public class Skill15048 : AssaultSkillCtrl
{
	private int _statusId;

	private int _forcePercent;

	private int _splashForcePercent;

	private int _damageChangePercent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_splashForcePercent = int.Parse(skill.skBase.SkillParameter[1]);
		_statusId = int.Parse(skill.skBase.SkillParameter[2]);
		_damageChangePercent = int.Parse(skill.skBase.SkillParameter[3]);
		BattleEventSystem.Inst.AddEventListener(43, OnBeforeDamage, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(_unit.model.pos, _moveToPos);
		_unit.model.UpdatePosition(_moveToPos);
		data.AppendPerform(battleData);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		if (targets.get_Item(0).BuffContainer.CheckHadBuff(_statusId))
		{
			previewUnit.DamageChangePercent += _damageChangePercent;
		}
		previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(0), 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		if (targets.Count > 1)
		{
			bool needTimelineEvent = true;
			for (int i = 1; i < targets.Count; i++)
			{
				previewUnit.RefreshAttribute(_unit);
				previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
				previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
				RawSplashAttackCommand.CreateAndExcute(data, _unit, targets.get_Item(i), needTimelineEvent, string.Empty);
				needTimelineEvent = false;
			}
		}
		foreach (BaseUnitCtrl target2 in targets)
		{
			if (target2.model.IsDead)
			{
				EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
				enterExtraActionParam.Attacker = _unit;
				data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
				break;
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && beforeDamageParam.SkillId == SkillInfo.ID && beforeDamageParam.Type == DamageType.Splash && beforeDamageParam.Target.BuffContainer.CheckHadBuff(_statusId))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += _damageChangePercent;
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(43, OnBeforeDamage, this);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
