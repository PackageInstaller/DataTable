using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_RotateActivtyReward : UIController<RotateActivtyRewardModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RequestData()
	{
		FlushData_SwitchMode();
		FlushData_RefreshRotateDungeon();
		FlushData_UpdateSelectDungeon(isMove: true);
		FlushData_RefreshRewardList();
		FlushData_RefreshLockState();
	}

	private void FlushData_RefreshRotateDungeon()
	{
		Model.ActivityDatas.Clear();
		GameData_Rotation currGameDataRotate = Model.GetCurrGameDataRotate();
		if (currGameDataRotate != null)
		{
			DateTime realDayZero = Misc.GetRealDayZero(Misc.TimeStringDataTime(currGameDataRotate.StartDate));
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			List<GameData_RotationDungeon> rotationDungeons = DataMisc.GetRotationDungeons(currGameDataRotate.ID);
			for (int i = 0; i < rotationDungeons.Count; i++)
			{
				GameData_RotationDungeon gameData_RotationDungeon = rotationDungeons.get_Item(i);
				int day = gameData_RotationDungeon.Day;
				DateTime dateTime = realDayZero.AddDays(day - 1);
				bool isLock = dateTime > serverTime_dt;
				ProtoData_RotationActivity_ScoreInfo scoreInfo = Singleton<RotateActivityManager>.Get().GetScoreInfo(gameData_RotationDungeon.ID);
				bool isPassed = Singleton<RotateActivityManager>.Get().CheckRotationDungeonPassed(gameData_RotationDungeon.ID);
				int dungeonLockState = GetDungeonLockState(isLock, isPassed);
				Model.ActivityDatas.Add(new CommonRotateActivityData
				{
					csvData = gameData_RotationDungeon,
					startTime = dateTime,
					state = dungeonLockState,
					scoreInfo = scoreInfo
				});
			}
		}
		if (Model.ActivityDatas.Count > 0)
		{
			int index = 0;
			for (int j = 0; j < Model.ActivityDatas.Count; j++)
			{
				if (Model.ActivityDatas.get_Item(j).state == 1)
				{
					index = j;
					break;
				}
				if (Model.ActivityDatas.get_Item(j).state == 2)
				{
					index = j;
				}
			}
			Model.SwitchDungeon(Model.ActivityDatas.get_Item(index));
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivtyReward_RefreshDungeonList>()?.Invoke(Model.Mode, Model.ActivityDatas);
	}

	private void FlushData_UpdateSelectDungeon(bool isMove = false)
	{
		int num = 0;
		for (int i = 0; i < Model.ActivityDatas.Count; i++)
		{
			if (Model.RotateActivityData.csvData.ID == Model.ActivityDatas.get_Item(i).csvData.ID)
			{
				num = i;
				break;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivtyReward_UpdateSelectDungeon>()?.Invoke(num, isMove);
	}

	private void FlushData_SwitchMode()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivtyReward_SwitchMode>()?.Invoke(Model.Mode);
	}

	private void FlushData_RefreshRewardList()
	{
		Model.UpdateRewardData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivtyReward_RefreshRewardList>()?.Invoke(Model.RotateReawrdDatas);
	}

	private void FlushData_RefreshLockState()
	{
		GameData_Rotation normalGameDataRotate = Model.GetNormalGameDataRotate();
		if (normalGameDataRotate != null)
		{
			GameData_Rotation hardGameDataRotate = Model.GetHardGameDataRotate();
			if (hardGameDataRotate != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivtyReward_RefreskLockState>()?.Invoke(normalGameDataRotate, hardGameDataRotate);
			}
		}
	}

	public void RP_SwitchMode(int mode)
	{
		GameData_Rotation otherGameDataRotate = Model.GetOtherGameDataRotate();
		if (otherGameDataRotate != null)
		{
			DateTime dateTime = Misc.TimeStringDataTime(otherGameDataRotate.StartDate);
			if (Misc.GetServerTime_dt() >= dateTime)
			{
				Model.SwitchMode(mode);
				FlushData_SwitchMode();
				FlushData_RefreshRotateDungeon();
				FlushData_UpdateSelectDungeon(isMove: true);
				FlushData_RefreshRewardList();
			}
			else
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_RotateActivityText5"));
			}
		}
	}

	public void RP_ClickDungeon(CommonRotateActivityData data)
	{
		if (data.csvData != null)
		{
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			if (data.startTime > serverTime_dt)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_RotateActivityText6", ((data.startTime - serverTime_dt).Days + 1).ToString()));
				return;
			}
			if (data.state == 3)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_RotateActivityText7"));
				return;
			}
			Model.SwitchDungeon(data);
			FlushData_RefreshRewardList();
			FlushData_UpdateSelectDungeon();
		}
	}

	public void RP_GetReward(int id)
	{
		if (Model.GetCurrGameDataRotate() != null)
		{
			Singleton<RotateActivityManager>.Get().proto_RotationActivity_GetReward(Model.GetCurrGameDataRotate().ActivityId, new List<int> { id }, () =>
			{
				FlushData_RefreshRotateDungeon();
				FlushData_UpdateSelectDungeon();
				FlushData_RefreshRewardList();
			});
		}
	}

	public void RP_OneKeyReward()
	{
		if (Model.GetCurrGameDataRotate() == null)
		{
			return;
		}
		List<int> list = new List<int>();
		if (Model.RotateReawrdDatas != null)
		{
			for (int i = 0; i < Model.RotateReawrdDatas.Count; i++)
			{
				if (Model.RotateReawrdDatas.get_Item(i).state == RewardState.CanGet && Model.RotateReawrdDatas.get_Item(i).rotationReward != null)
				{
					list.Add(Model.RotateReawrdDatas.get_Item(i).rotationReward.ID);
				}
			}
		}
		if (list.Count <= 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_RotateActivtyRewardText4"));
			return;
		}
		Singleton<RotateActivityManager>.Get().proto_RotationActivity_GetReward(Model.GetCurrGameDataRotate().ActivityId, list, () =>
		{
			FlushData_RefreshRotateDungeon();
			FlushData_UpdateSelectDungeon();
			FlushData_RefreshRewardList();
		});
	}

	private int GetDungeonLockState(bool isLock, bool isPassed)
	{
		if (!isLock)
		{
			if (isPassed)
			{
				return 2;
			}
			return 1;
		}
		return 0;
	}
}
