using System.Collections.Generic;
using UnityEngine;

public class Skill40203 : PassiveSkillCtrl
{
	public int _addPercent;

	public int _addBuffLayer;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addBuffLayer = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (RoundManager.inst.CurRound % 2 == 0)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			if (allAliveUnitByType.get_Item(i).model.ArmyTypes.Contains(ArmyType.Land) && allAliveUnitByType.get_Item(i).model.ArmySpecify == ArmySpecify.Medium)
			{
				int value = Mathf.FloorToInt((float)allAliveUnitByType.get_Item(i).model.GetOrigin(AttributeType.MaxHp) * 0.01f * (float)_addPercent);
				RawPassiveRepairCommand.CreateAndExcute(battleRoundEvtParam.PerformData, null, allAliveUnitByType.get_Item(i), value, onlyArmor: false);
			}
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		if (_addBuffLayer != 0 && GameCtrl.inst.MapInfo.climate == Climate.Tropic)
		{
			BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
			if (!UnitForcesManager.Inst.IsEnemy(UnitForcesManager.Inst.playerUnitForces, battleUnitActEndAddBuff.ProcessAttacker.model.unitForce) && battleUnitActEndAddBuff.ProcessAttacker.model.ArmyTypes.Contains(ArmyType.Land) && (battleUnitActEndAddBuff.ProcessAttacker.model.ArmySpecify == ArmySpecify.Heavy || battleUnitActEndAddBuff.ProcessAttacker.model.ArmySpecify == ArmySpecify.Light))
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, null, battleUnitActEndAddBuff.ProcessAttacker, _skill.skBase.BuffData.get_Item(0));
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
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
