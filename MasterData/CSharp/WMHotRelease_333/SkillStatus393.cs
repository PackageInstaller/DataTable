using System.Collections.Generic;

public class SkillStatus393 : BaseSkillStatus
{
	private List<int> _targetSkillIds;

	private SkillFlag _skillFlag;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetSkillIds = new List<int>();
		string[] array = _statusInfo.ParamArr[0].Split(',');
		string[] array2 = array;
		foreach (string s in array2)
		{
			_targetSkillIds.Add(int.Parse(s));
		}
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
		InitEventListenerInfo(0, OnBattleRound, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 50);
		AddEventListener(performData, 0);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 50);
		RemoveEventListener(performData, 0);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		if (_skillFlag.GetFlag())
		{
			return;
		}
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != Target.model.dynamicId || performCheckParam.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
		if (_targetSkillIds.Contains(skillCheckParam.SkillInfo.ID))
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = Target;
			if (performCheckParam.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam))
			{
				_skillFlag.RawSetFlag(performCheckParam.PerformData, value: true);
			}
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		_skillFlag.RawSetFlag(battleRoundEvtParam.PerformData, value: false);
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
