using UnityEngine;

public class Skill40040Buff : PassiveSkillCtrl
{
	private int _addPercent;

	private int _targetId;

	private int _distance;

	private int _addDamage;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_targetId = int.Parse(_skill.skBase.SkillParameter[1]);
		_distance = int.Parse(_skill.skBase.SkillParameter[2]);
		_addDamage = int.Parse(_skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _dynamicId)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			if (beforeDamageParam.Target.model.ArmySpecify == ArmySpecify.Heavy)
			{
				int num = Mathf.FloorToInt((float)((int)_unit.model.Destroy * _addPercent) * 0.01f);
				previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num;
			}
			BaseUnitCtrl unitCtrlByCardId = UnitManager.Inst.GetUnitCtrlByCardId(_targetId);
			if (!(unitCtrlByCardId == null) && _unit.model.pos.ManhattanDistanceTo(unitCtrlByCardId.model.pos) <= _distance)
			{
				previewUnit.DamageChangePercent += _addDamage;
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
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
