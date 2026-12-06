using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_RotateActivity : UIController<RotateActivityModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_RotationActivity_RewardCanGetRed>(FlushData_RefreshRotateReward);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_RotationActivity_RewardCanGetRed>(FlushData_RefreshRotateReward);
	}

	public void RequestData()
	{
		Model.InitData();
		FlushData_RefreshEndTime();
		FlushData_RefreshSwitchBtn();
		FlushData_RefreshTitle();
		FlushData_RefreshRotateDungeon();
		FlushData_RefreshRotateReward();
	}

	private void FlushData_RefreshEndTime()
	{
		CommonActivityData rotateActivityData = Singleton<RotateActivityManager>.Get().RotateActivityData;
		if (rotateActivityData != null)
		{
			DateTime endDate = Misc.Timestamp2DateTime(rotateActivityData.EndTimestamp);
			Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivity_RefreshEndTime>()?.Invoke(endDate);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivity_RefreshEndTime>()?.Invoke(new DateTime(0L));
		}
	}

	private void FlushData_RefreshSwitchBtn()
	{
		GameData_Rotation otherGameDataRotate = Model.GetOtherGameDataRotate();
		Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivity_RefreshSwitchBtn>()?.Invoke(Model.Mode, otherGameDataRotate);
	}

	private void FlushData_RefreshTitle()
	{
		GameData_Rotation currGameDataRotate = Model.GetCurrGameDataRotate();
		Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivity_RefreshTitle>()?.Invoke(currGameDataRotate);
	}

	private void FlushData_RefreshRotateDungeon()
	{
		List<CommonRotateActivityData> list = new List<CommonRotateActivityData>();
		GameData_Rotation currGameDataRotate = Model.GetCurrGameDataRotate();
		if (currGameDataRotate != null)
		{
			DateTime realDayZero = Misc.GetRealDayZero(Misc.TimeStringDataTime(currGameDataRotate.StartDate));
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			List<GameData_RotationDungeon> rotationDungeons = DataMisc.GetRotationDungeons(currGameDataRotate.ID);
			bool isNew = true;
			for (int i = 0; i < rotationDungeons.Count; i++)
			{
				GameData_RotationDungeon gameData_RotationDungeon = rotationDungeons.get_Item(i);
				int day = gameData_RotationDungeon.Day;
				DateTime dateTime = realDayZero.AddDays(day - 1);
				bool isLock = dateTime > serverTime_dt;
				ProtoData_RotationActivity_ScoreInfo scoreInfo = Singleton<RotateActivityManager>.Get().GetScoreInfo(gameData_RotationDungeon.ID);
				bool isPassed = scoreInfo != null;
				int dungeonLockState = GetDungeonLockState(isLock, isPassed, ref isNew);
				int score = scoreInfo?.totalScore ?? 0;
				int rotationDungeonGrade = Singleton<RotateActivityManager>.Get().GetRotationDungeonGrade(gameData_RotationDungeon.ID, score);
				list.Add(new CommonRotateActivityData
				{
					csvData = gameData_RotationDungeon,
					startTime = dateTime,
					state = dungeonLockState,
					scoreInfo = scoreInfo,
					grade = rotationDungeonGrade
				});
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivity_RefreshRotateDungeon>()?.Invoke(Model.Mode, list);
	}

	private void FlushData_RefreshRotateReward()
	{
		bool hasReward = Singleton<RedManager>.Get().CheckRotationActivityRed(Model.Mode);
		Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivity_RefreshRotateReward>()?.Invoke(hasReward);
	}

	public void RP_OpenRewardPanel()
	{
		RotateActivtyRewardModel model = Singleton<DataModelManager>.Get().GetModel<RotateActivtyRewardModel>();
		model.InitData(Model.RotateDataMode0, Model.RotateDataMode1);
		model.SwitchMode(Model.Mode);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RotateActivtyReward });
	}

	public void RP_SwitchMode()
	{
		GameData_Rotation otherGameDataRotate = Model.GetOtherGameDataRotate();
		if (otherGameDataRotate != null)
		{
			DateTime dateTime = Misc.TimeStringDataTime(otherGameDataRotate.StartDate);
			if (Misc.GetServerTime_dt() >= dateTime)
			{
				int mode = Model.Mode;
				Model.SwitchMode((mode != 1) ? 1 : 0);
				FlushData_RefreshSwitchBtn();
				FlushData_RefreshTitle();
				FlushData_RefreshRotateDungeon();
				FlushData_RefreshRotateReward();
			}
			else
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_RotateActivityText5"));
			}
		}
	}

	public void RP_ClickDungeon(CommonRotateActivityData activityData)
	{
		if (activityData.csvData != null)
		{
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			if (activityData.startTime > serverTime_dt)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_RotateActivityText6", ((activityData.startTime - serverTime_dt).Days + 1).ToString()));
				return;
			}
			if (activityData.state == 3)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_RotateActivityText7"));
				return;
			}
			Singleton<DataModelManager>.Get().GetModel<RotateChallengeDetailModel>().InitData(activityData.csvData);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RotateChallengeDetail });
		}
	}

	private int GetDungeonLockState(bool isLock, bool isPassed, ref bool isNew)
	{
		if (!isLock)
		{
			if (isPassed)
			{
				return 2;
			}
			if (isNew)
			{
				isNew = false;
				return 1;
			}
			return 3;
		}
		return 0;
	}
}
