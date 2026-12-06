using System.Collections.Generic;

public class RoguelikeModeCtrl : BaseBattleModeCtrl
{
	private BaseUnitCtrl _terrainVehicle;

	private bool _oilFinish;

	public RoguelikeModeCtrl()
	{
		Init();
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(96, OnOilUseUp, this);
	}

	protected override void InitBattleState()
	{
		StateList.Add(BattleStateType.StoryState);
		StateList.Add(BattleStateType.InitUnitEnterState);
	}

	private void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam data = param as BattleEndCheckParam;
		if (!BattleEndCheckByBattleEdit(data) && _oilFinish)
		{
			BattleFinish(isCharacterWin: false);
		}
	}

	private void OnOilUseUp(int id, IParam param)
	{
		OnlyUnitIdEvtParam onlyUnitIdEvtParam = param as OnlyUnitIdEvtParam;
		if (onlyUnitIdEvtParam.dynamicId == _terrainVehicle.model.dynamicId)
		{
			RawTriggerCommand.CreateAndExcute(onlyUnitIdEvtParam.PerformData, null, TriggerFrom.BattleModel, 0, 0, null, finishOnTrigger: false);
		}
	}

	protected override void OnMapDisplayFinish(int id, IParam param)
	{
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls();
		for (int i = 0; i < allAliveUnitCtrls.Count; i++)
		{
			if (allAliveUnitCtrls.get_Item(i).model.isTerrainVehicle)
			{
				_terrainVehicle = allAliveUnitCtrls.get_Item(i);
				break;
			}
		}
		BaseBattleScene.inst.BattleStory.TriggerEvents(() =>
		{
			BattleGoalUICtrl.Show(MapCtrl.inst.mapData.desc, () =>
			{
				if (MapCtrl.inst.mapData.isLockUnits)
				{
					BattleUI.inst.OnClickStartBattle();
				}
			});
		});
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		BattleEventSystem.Inst.RemoveEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(96, OnOilUseUp, this);
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_oilFinish = true;
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_oilFinish = false;
	}
}
