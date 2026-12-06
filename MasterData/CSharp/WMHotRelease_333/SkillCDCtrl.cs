using System.Collections.Generic;
using UnityEngine;

public class SkillCDCtrl : BaseSkillCDCtrl, ITrigger
{
	private readonly List<int> _record = new List<int>();

	public int CooldownRound { get; private set; }

	public int MaxCD { get; private set; }

	public override void Init(int dynamicId, SkillInfo skill)
	{
		base.Init(dynamicId, skill);
		MaxCD = skill.skBase.MaxCD;
		BattleEventSystem.Inst.AddEventListener(15, OnUnitActEnd, this);
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _dynamicId && battleUnitActEndEvtParam.skillId != _skill.ID && CooldownRound > 0)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_dynamicId);
			TriggerFrom triggerFrom = TriggerFrom.ActiveSkillCD;
			if (_skill.skBase.SkillMode == SkillMode.Passive || _skill.skBase.SkillMode == SkillMode.Tactics)
			{
				triggerFrom = TriggerFrom.PassiveSkillCD;
			}
			RawTriggerCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, unitCtrl, triggerFrom, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	public void SubCD(int value)
	{
		if (!_isPause && CooldownRound != 0)
		{
			CooldownRound -= value;
			if (CooldownRound < 0)
			{
				CooldownRound = 0;
			}
		}
	}

	public void AddCD(int value)
	{
		if (!_isPause)
		{
			CooldownRound += value;
			if (CooldownRound < 0)
			{
				CooldownRound = 0;
			}
			if (CooldownRound > MaxCD)
			{
				CooldownRound = MaxCD;
			}
		}
	}

	public void ChangeMaxCD(int value)
	{
		MaxCD += value;
		if (MaxCD < 0)
		{
			Debug.LogError("主动技能的最大CD变为了负数，需要检查");
			MaxCD = 0;
		}
	}

	public override void SetCD(int value)
	{
		if (!_isPause)
		{
			CooldownRound = value;
		}
	}

	public override int GetCD()
	{
		return CooldownRound;
	}

	public override void OnBattleStart()
	{
		CooldownRound = _skill.skBase.CDOnBattleStart;
	}

	public override void AfterSkillTrigger(int newCD = -1)
	{
		if (newCD != -1)
		{
			CooldownRound = newCD;
		}
		else
		{
			CooldownRound = MaxCD;
		}
	}

	public override void SetSkillReady()
	{
		CooldownRound = 0;
	}

	public override void SetSkillReadyDebug()
	{
		SetSkillReady();
	}

	public void SetMaxCD(int cd)
	{
		MaxCD = cd;
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		SubCD(1);
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		AddCD(1);
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public override void Clear()
	{
		BattleEventSystem.Inst.RemoveEventListener(15, OnUnitActEnd, this);
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _record.Undo();
		if (num != -1)
		{
			CooldownRound = num;
		}
	}

	public override void Record()
	{
		base.Record();
		_record.Record(CooldownRound);
	}
}
