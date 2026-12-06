using System.Collections.Generic;
using UnityEngine;

public class SkillDX27_TeleportBuff : BaseSkillStatus, ITrigger
{
	private MapGridItemCtrl _teleportTargetGrid;

	private List<ArmySoldier> _armySoldiers = new List<ArmySoldier>();

	private List<int> _corps = new List<int>();

	private BattleReachGridEvtParam _eventParam;

	public SkillDX27_TeleportBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10027;
		GridTarget = gridTarget;
		string[] array = param.Split(';');
		GridVector pos = GridVector.FromString(array[0]);
		_teleportTargetGrid = MapGridLayout.inst.GetByPos(pos);
		string text = array[1];
		if (text != "-1")
		{
			string[] array2 = text.Split(',');
			for (int i = 0; i < array2.Length; i++)
			{
				_armySoldiers.Add((ArmySoldier)int.Parse(array2[i]));
			}
		}
		string text2 = array[2];
		if (text2 != "-1")
		{
			string[] array3 = text2.Split(',');
			for (int j = 0; j < array3.Length; j++)
			{
				_corps.Add(int.Parse(array3[j]));
			}
		}
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
		if (_teleportTargetGrid.hasUnit)
		{
			Debug.LogError("目的地被占领了");
		}
		else
		{
			unitCtrl.TeleportToTarget(_teleportTargetGrid.gridPos);
		}
	}

	public void OnUnitReachGrid(int id, IParam param)
	{
		_eventParam = param as BattleReachGridEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_eventParam.dynamicId);
		if (_eventParam.isChangePos && !(_eventParam.toPos != GridTarget.gridPos) && (_armySoldiers.Count <= 0 || _armySoldiers.Contains(unitCtrl.model.ArmySoldier)) && (_corps.Count <= 0 || _corps.Contains(unitCtrl.model.unitForcesData.corpsIndex)))
		{
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = _eventParam.dynamicId;
			RawTriggerCommand.CreateAndExcuteForGrid(_eventParam.PerformData, GridTarget, TriggerFrom.Buff, StatusId, 0, battleData, finishOnTrigger: false);
			WaitPerformData battleData2 = BattleDataPool.Inst.GetBattleData<WaitPerformData>();
			battleData2.wait = 2f;
			_eventParam.PerformData.AppendPerform(battleData2);
		}
	}
}
