using UnityEngine;

public class Skill40121Buff : PassiveSkillCtrl
{
	private int _statusID;

	private int _percent;

	private int _subPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusID = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_subPercent = 100 - _percent;
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(84, OnAfterCalculateDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 84);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (!_unit.BuffContainer.CheckHadBuff(_statusID) || beforeDamageParam.Target.model.dynamicId != _dynamicId)
		{
			return;
		}
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		float num = previewUnit.AttributeDic.get_Item(AttributeType.Destroy);
		if ((float)(int)_unit.model.Defense > num)
		{
			if (_skill.Lv >= 1)
			{
				previewUnit.IsImmune = true;
			}
		}
		else
		{
			previewUnit.DamageChangePercent -= _subPercent;
		}
	}

	private void OnAfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (!_unit.BuffContainer.CheckHadBuff(_statusID) || afterCalculateDamageParam.Target.model.dynamicId != _dynamicId || afterCalculateDamageParam.DamageType != DamageType.TransferDamage)
		{
			return;
		}
		PreviewUnit previewUnit = afterCalculateDamageParam.PerformData.PreviewUnits.get_Item(afterCalculateDamageParam.Attacker.model.dynamicId);
		float num = previewUnit.AttributeDic.get_Item(AttributeType.Destroy);
		if ((float)(int)_unit.model.Defense > num)
		{
			if (_skill.Lv >= 1)
			{
				previewUnit.IsImmune = true;
			}
		}
		else
		{
			afterCalculateDamageParam.DamageValue = Mathf.RoundToInt((float)_percent * 0.01f * (float)afterCalculateDamageParam.DamageValue);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 84);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
