using System.Collections.Generic;

public class Skill45296 : PassiveSkillCtrl
{
	private int _range = 3;

	private int _subDmgPercent = 75;

	private int _targetStatusId = 93;

	private List<int> _targetCardIdList = new List<int>();

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
		_subDmgPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_targetStatusId = int.Parse(_skill.skBase.SkillParameter[2]);
		string[] array = _skill.skBase.SkillParameter[3].Split(',');
		string[] array2 = array;
		foreach (string s in array2)
		{
			_targetCardIdList.Add(int.Parse(s));
		}
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId != _dynamicId)
		{
			return;
		}
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(_unit, _range);
		bool flag = false;
		foreach (BaseUnitCtrl item in surroundingUnits)
		{
			if (_targetCardIdList.Contains(item.model.cardId))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		if (beforeDamageParam.AttackerId != -1)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
			if (unitCtrl.BuffContainer.CheckHadBuff(_targetStatusId))
			{
				return;
			}
		}
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		previewUnit.DamageChangePercent -= _subDmgPercent;
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
