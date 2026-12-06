using UnityEngine;

public class Skill40229 : PassiveSkillCtrl
{
	private int _range = 2;

	private int _subDamagePercent = 10;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
		_subDamagePercent = int.Parse(_skill.skBase.SkillParameter[1]);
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
		if ((beforeDamageParam.Type != DamageType.AttackDamage && beforeDamageParam.Type != DamageType.SkillDamage) || beforeDamageParam.AttackerId == -1)
		{
			return;
		}
		BaseUnitCtrl unit = _unit;
		unit = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!unit.model.ArmyTypes.Contains(ArmyType.Air))
		{
			return;
		}
		if (beforeDamageParam.Target.model.dynamicId != _dynamicId)
		{
			if (_unit.model.IsEnemyForce(beforeDamageParam.Target.model))
			{
				return;
			}
			GridVector gridVector = _unit.model.pos - beforeDamageParam.Target.model.pos;
			if (Mathf.Abs(gridVector.x) > _range || Mathf.Abs(gridVector.y) > _range)
			{
				return;
			}
		}
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		previewUnit.DamageChangePercent -= _subDamagePercent;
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
