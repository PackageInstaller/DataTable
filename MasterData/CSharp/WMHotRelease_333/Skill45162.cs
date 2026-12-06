using System.Collections.Generic;

public class Skill45162 : PassiveSkillCtrl
{
	protected List<MapGridItemCtrl> _tempGrid = new List<MapGridItemCtrl>();

	private SkillEventListener _skillEventListener;

	private List<int> _checkCardIdList;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_checkCardIdList = new List<int>();
		string[] skillParameter = _skill.skBase.SkillParameter;
		foreach (string s in skillParameter)
		{
			_checkCardIdList.Add(int.Parse(s));
		}
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn != _unit.model.unitForce)
		{
			return;
		}
		List<int> list = new List<int>();
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		foreach (BaseUnitCtrl item in skillTargets)
		{
			if (_checkCardIdList.Contains(item.model.cardId) && !list.Contains(_checkCardIdList.IndexOf(item.model.cardId)))
			{
				list.Add(_checkCardIdList.IndexOf(item.model.cardId));
			}
		}
		foreach (int item2 in list)
		{
			RawAddBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(item2));
		}
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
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
		_skillEventListener.RawRemoveListener(performData, 10);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
