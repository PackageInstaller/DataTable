using System;
using System.Collections.Generic;

public class Skill40058Buff : PassiveSkillCtrl
{
	private int _distance;

	private int _percent;

	private List<BaseUnitCtrl> _result = new List<BaseUnitCtrl>();

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 59);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == _unit.model.dynamicId && beforeDamageParam.Type == DamageType.SkillDamage)
		{
			bool flag = false;
			IReadOnlyDictionary<string, string> skillConfigBySkillIdLv = LogicCache.GetSkillConfigBySkillIdLv(beforeDamageParam.SkillId.ToString(), 1);
			if (skillConfigBySkillIdLv.ContainsKey("special_tag"))
			{
				string[] array = skillConfigBySkillIdLv.get_Item("special_tag").Split(';');
				flag = Array.IndexOf(array, 2.ToString()) != -1;
			}
			if (flag)
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.IsImmune = true;
			}
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.target.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		bool flag = false;
		if (onAfterDamageEventParam.damageType == DamageType.SkillDamage)
		{
			IReadOnlyDictionary<string, string> skillConfigBySkillIdLv = LogicCache.GetSkillConfigBySkillIdLv(onAfterDamageEventParam.SkillId.ToString(), 1);
			if (skillConfigBySkillIdLv.ContainsKey("special_tag"))
			{
				string[] array = skillConfigBySkillIdLv.get_Item("special_tag").Split(';');
				flag = Array.IndexOf(array, 2.ToString()) != -1;
			}
		}
		if (flag)
		{
			return;
		}
		_result.Clear();
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce);
		for (int i = 0; i < allAliveEnemy.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveEnemy.get_Item(i);
			if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && _unit.model.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) <= _distance)
			{
				_result.Add(baseUnitCtrl);
			}
		}
		for (int j = 0; j < _result.Count; j++)
		{
			DamageCheck.DamageDataWithoutTimeline(onAfterDamageEventParam.PerformData, _unit, _result.get_Item(j), DamageType.BeatBackDamage, _percent, string.Empty);
		}
		onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId).RefreshAttribute(_unit);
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
		_skillEventListener.RawRemoveListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_result.Clear();
		_skillEventListener.Clear();
	}
}
