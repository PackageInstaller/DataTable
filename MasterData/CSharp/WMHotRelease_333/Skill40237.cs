using UnityEngine;

public class Skill40237 : PassiveSkillCtrl
{
	private int _addPercent;

	private int _range;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_range = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
	}

	public void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type) && beforeDamageParam.AttackerId == _dynamicId)
		{
			int num = Mathf.FloorToInt((float)((int)_unit.model.WeaponForce * _addPercent) * 0.01f);
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.AttributeDic.get_Item(AttributeType.WeaponForce) += num;
			if (_unit.model.pos.ManhattanDistanceTo(beforeDamageParam.Target.model.pos) <= _range)
			{
				previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(0));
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
