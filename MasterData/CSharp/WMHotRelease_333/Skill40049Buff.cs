using System.Collections.Generic;
using UnityEngine;

public class Skill40049Buff : PassiveSkillCtrl, IDefenseAreaSkill
{
	private int _probability;

	private int _distance;

	private int _splashForcePercent;

	private DefenceArea _area;

	private int _addSplashDamagePercent;

	private int _maxAddSplashDamagePercent;

	private List<BaseUnitCtrl> _enemyList = new List<BaseUnitCtrl>();

	private List<BaseUnitCtrl> _charaterList = new List<BaseUnitCtrl>();

	private SkillEventListener _skillEventListener;

	private SkillFlag _ignoreAreaLimit;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_probability = int.Parse(_skill.skBase.SkillParameter[0]);
		_distance = int.Parse(_skill.skBase.SkillParameter[1]);
		_splashForcePercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_area = (DefenceArea)int.Parse(_skill.skBase.SkillParameter[3]);
		_addSplashDamagePercent = int.Parse(_skill.skBase.SkillParameter[4]);
		_maxAddSplashDamagePercent = int.Parse(_skill.skBase.SkillParameter[5]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 59);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.attacker == null || onAfterDamageEventParam.attacker.model.dynamicId != _unit.model.dynamicId || !DamageHelper.CheckIsActiveDamage(onAfterDamageEventParam.damageType))
		{
			return;
		}
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(onAfterDamageEventParam.PerformData);
		if (!probabilityTriggerData.GetIsTriggerByProbability(_probability))
		{
			return;
		}
		_enemyList.Clear();
		_enemyList = FindTargetHelper.GetSplashTargets(_unit, onAfterDamageEventParam.target, onAfterDamageEventParam.hitPos, _distance, ArmyType.Land);
		_charaterList.Clear();
		int num = 0;
		List<BaseUnitCtrl> allUnitByType = UnitManager.Inst.GetAllUnitByType(_unit.model.unitForce);
		for (int i = 0; i < allUnitByType.Count; i++)
		{
			if (allUnitByType.get_Item(i).model.dynamicId != _dynamicId && (allUnitByType.get_Item(i).model.DefenceArea == _area || _ignoreAreaLimit.GetFlag()))
			{
				_charaterList.Add(allUnitByType.get_Item(i));
			}
		}
		num = Mathf.Min(_addSplashDamagePercent * _charaterList.Count, _maxAddSplashDamagePercent);
		for (int j = 0; j < _enemyList.Count; j++)
		{
			PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(onAfterDamageEventParam.attacker.model.dynamicId);
			previewUnit.RefreshAttribute(onAfterDamageEventParam.attacker);
			previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)_splashForcePercent);
			previewUnit.DamageChangePercent += num;
			RawSplashAttackCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, onAfterDamageEventParam.attacker, _enemyList.get_Item(j), needTimelineEvent: false, string.Empty);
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
		_skillEventListener.RawRemoveListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_enemyList.Clear();
		_charaterList.Clear();
		_skillEventListener.Clear();
		_ignoreAreaLimit.Clear();
	}

	public void UnlockLimit()
	{
		_ignoreAreaLimit.SetFlag(flag: true);
	}

	public void UnlockLimitInBattle(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: true);
	}

	public void RevertLimit(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: false);
	}
}
