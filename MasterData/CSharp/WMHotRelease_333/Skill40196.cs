using UnityEngine;

public class Skill40196 : PassiveSkillCtrl
{
	private int _repairPercent;

	private SkillFlag _skillFlag;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_repairPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(39, OnBeforeDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 39);
	}

	private void OnBeforeDead(int eventId, IParam param)
	{
		if (!_skillFlag.GetFlag())
		{
			BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
			if (beforeUnitDeadEvtParam.dynamicId == _dynamicId)
			{
				RawAddBuffCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
				int setValue = Mathf.RoundToInt((float)((int)_unit.model.MaxHp * _repairPercent) * 0.01f);
				RawSetAttributeCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _dynamicId, _unit, AttributeType.Hp, setValue);
				RefreshHpBarData.RawRefreshHpBar(beforeUnitDeadEvtParam.PerformData, _unit);
				_skillFlag.RawSetFlag(beforeUnitDeadEvtParam.PerformData, value: true);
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
		_skillEventListener.RawRemoveListener(performData, 39);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_skillFlag.Clear();
	}
}
