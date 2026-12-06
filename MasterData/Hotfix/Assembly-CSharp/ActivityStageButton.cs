using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

public class ActivityStageButton : MonoBehaviour
{
	public UILabel uiLabel_stageLock;

	public UILabel uiLabel_stageActive;

	public UILabel uiLabel_stageInactive;

	public GameObject uiObj_stageLock;

	public GameObject uiObj_stageUnlock;

	public GameObject uiObj_stageActive;

	public GameObject uiObj_stageInactive;

	[Header("红点")]
	public Transform trans_red;

	private GameData_TaskActivity _data;

	private DateTime _openDate;

	private int _stage;

	private float _startTime;

	private void Update()
	{
		if (_startTime - Time.realtimeSinceStartup > 1f)
		{
			_startTime = Time.realtimeSinceStartup;
			RefreshUnlock();
		}
	}

	public void Init(GameData_TaskActivity data)
	{
		if (data != null)
		{
			GameData_TaskActivityEx data2 = Singleton<DataHub>.Get().GetData<GameData_TaskActivityEx>(data.ID);
			if (data2 == null)
			{
				return;
			}
			_openDate = Misc.TimeStringDataTime(data2.startDate);
			_stage = data2.stage;
			uiLabel_stageLock.text = string.Format(Localization.Get("UI_EquipPeriod"), _stage);
			uiLabel_stageActive.text = uiLabel_stageLock.text;
			uiLabel_stageInactive.text = uiLabel_stageLock.text;
		}
		RefreshUnlock();
	}

	public void CB_Switch()
	{
		double totalSeconds = _openDate.Subtract(Misc.GetServerTime_dt()).TotalSeconds;
		if (totalSeconds > 0.0)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(totalSeconds);
			CommonUI.ShowFloatText(string.Format(Localization.Get("UI_DaiBi_DungeonOpenD"), Mathf.CeilToInt((float)timeSpan.TotalDays)));
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_ActivityCharacterSup_Task_SelectAchievementStage>()?.Invoke(_stage);
		}
	}

	public void RefreshState(int stage)
	{
		GLMisc.SetActive(uiObj_stageActive, _stage == stage);
		GLMisc.SetActive(uiObj_stageInactive, _stage != stage);
	}

	public void RefreshRed()
	{
		bool active = Singleton<RedManager>.Get().CheckActivityCharacterAchievementStageRed(_stage);
		GLMisc.SetRedPoint(trans_red, active);
	}

	private void RefreshUnlock()
	{
		if (_openDate.Subtract(Misc.GetServerTime_dt()).TotalSeconds > 0.0)
		{
			GLMisc.SetActive(uiObj_stageLock, in_enable: true);
			GLMisc.SetActive(uiObj_stageUnlock, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_stageLock, in_enable: false);
			GLMisc.SetActive(uiObj_stageUnlock, in_enable: true);
		}
	}
}
