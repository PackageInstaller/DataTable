using UnityEngine;

public class Skill40136 : PassiveSkillCtrl
{
	private int _statusId = 83;

	private int _eachPercent = 5;

	private int _maxPercent = 15;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_eachPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_maxPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		if (skill.Lv == 2)
		{
			_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		}
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		if (_skill.Lv == 2)
		{
			_skillEventListener.RawAddListener(performData, 85);
		}
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && _unit.BuffContainer.CheckHadBuff(_statusId) && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			int num = _unit.model.OriginPos.ManhattanDistanceTo(_unit.model.pos);
			int num2 = Mathf.Min(num * _eachPercent, _maxPercent);
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.IgnoreDefensePercent += num2;
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack)
		{
			int num = _unit.model.OriginPos.ManhattanDistanceTo(_unit.model.pos);
			if (num > 3)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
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
		if (_skill.Lv == 2)
		{
			_skillEventListener.RawRemoveListener(performData, 85);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
