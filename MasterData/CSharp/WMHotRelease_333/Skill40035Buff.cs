using UnityEngine;

public class Skill40035Buff : PassiveSkillCtrl
{
	private int _eachAddDamage = 1;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_eachAddDamage = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId != _dynamicId || beforeDamageParam.Type != DamageType.SkillDamage)
		{
			return;
		}
		bool flag = false;
		foreach (SkillInfo item in _unit.model.ActiveSkill)
		{
			if (beforeDamageParam.SkillId == item.ID)
			{
				flag = true;
				break;
			}
		}
		if (flag && (int)_unit.model.Armor > 0)
		{
			float num = float.Parse(((double)(int)_unit.model.Armor / ((double)(int)_unit.model.MaxArmor * 1.0) * 100.0).ToString("0.00"));
			int num2 = Mathf.FloorToInt(num / 5f);
			float num3 = num % 5f;
			if (num3 > 0f)
			{
				num2++;
			}
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += num2 * _eachAddDamage;
			RawSetAttributeCommand.CreateAndExcute(beforeDamageParam.PerformData, _dynamicId, _unit, AttributeType.Armor, 0);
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
