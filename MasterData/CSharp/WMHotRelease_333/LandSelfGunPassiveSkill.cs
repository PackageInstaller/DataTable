using UnityEngine;

public class LandSelfGunPassiveSkill : PassiveSkillCtrl
{
	private int _addPercent;

	private int _distance;

	private int _splashForcePercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = Mathf.RoundToInt(float.Parse(_skill.skBase.SkillParameter[0]) * 100f);
		_distance = int.Parse(_skill.skBase.SkillParameter[1]);
		_splashForcePercent = Mathf.RoundToInt(float.Parse(_skill.skBase.SkillParameter[2]) * 100f);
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
