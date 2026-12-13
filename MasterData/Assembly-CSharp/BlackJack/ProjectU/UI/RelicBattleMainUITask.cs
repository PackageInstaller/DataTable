using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RelicBattleMainUITask(string _1) : UITask(typeof(RelicBattleMainUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		ResetPanel,
		RefreshLevelData
	}

	private static string ParamKey_EntryId = "EntryId";

	private RelicBattleMainUIController m_mainCtrl;

	private RelicBattleOptionalCharacterPanelUIController m_optionalCharPanelCtrl;

	private RelicBattleYongBingPanelUIController m_yongbingPanelCtrl;

	private List<RankingListType> m_rankTypeList = new List<RankingListType>();

	private int m_entryId;

	private int m_activityId;

	private int m_difficulty;

	private List<int> m_levelIdList = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RelicBattleMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LingQiZhanPrefab_ABS/LingQiZhanMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RelicBattleMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RelicBattleMainUIController"),
			m_ctrlName = "RelicBattleMainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "RelicBattleMainUILayer",
			m_attachPath = "./LingQiHeroPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RelicBattleOptionalCharacterPanelUIController"),
			m_ctrlName = "RelicBattleOptionalCharacterPanelUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "RelicBattleMainUILayer",
			m_attachPath = "./YongBingPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RelicBattleYongBingPanelUIController"),
			m_ctrlName = "RelicBattleYongBingPanelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RelicBattleMainUITask StartUITask(UIIntent _1, int _1, Action<bool> _1 = null)
	{
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(_1);
		if (configDataRelicBattleEntryInfo == null)
		{
			return null;
		}
		if (!RelicBattleMainUtil.IsFuncOpen(_1: true))
		{
			return null;
		}
		RelicBattleMainUtil.InitHistoryInfo();
		EquipSeparatorWrapper.SendEnterEquipSeparator(configDataRelicBattleEntryInfo.ESType);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(RelicBattleMainUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		RelicBattleMainUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as RelicBattleMainUITask;
		if (obj == null)
		{
			Debug.LogError("start RelicBattleMainUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		if (!RelicBattleMainUtil.IsFuncOpen())
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				ReturnPrevUITask();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}, FadeStyle.Black, 0f);
			return false;
		}
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_difficultyChangeButton", null);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", null);
			m_mainCtrl.SetButtonClickListener("m_relicDetailButton", null);
			m_mainCtrl.SetButtonClickListener("m_missionButton", null);
			m_mainCtrl.SetButtonClickListener("m_historyButton", null);
			m_mainCtrl.SetButtonClickListener("m_availableCharButton", null);
			m_mainCtrl.SetButtonClickListener("m_helpCharButton", null);
			m_mainCtrl.EventOnLevelItemClick -= OnLevelItemClick;
			m_mainCtrl.EventOnStrongCharBtnClick -= OnPlayerStrongCharClickCb;
			m_mainCtrl.EventOnRankDetailButtonClick -= OnRankDetailButtonClick;
		}
		if (m_optionalCharPanelCtrl != null)
		{
			m_optionalCharPanelCtrl.SetButtonClickListener("m_backButton", null);
		}
		if (m_yongbingPanelCtrl != null)
		{
			m_yongbingPanelCtrl.SetButtonClickListener("m_backButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as RelicBattleMainUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_optionalCharPanelCtrl = m_uiCtrlArray[1] as RelicBattleOptionalCharacterPanelUIController;
		}
		if (m_uiCtrlArray.Length > 2)
		{
			m_yongbingPanelCtrl = m_uiCtrlArray[2] as RelicBattleYongBingPanelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_difficultyChangeButton", OnDifficultyChangeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnEquipSeparatorBtnClick);
			m_mainCtrl.SetButtonClickListener("m_relicDetailButton", OnRelicDetailButtonClick);
			m_mainCtrl.SetButtonClickListener("m_missionButton", OnMissionButtonClick);
			m_mainCtrl.SetButtonClickListener("m_historyButton", OnHistoryButtonClick);
			m_mainCtrl.SetButtonClickListener("m_availableCharButton", OnOptionalCharButtonClick);
			m_mainCtrl.SetButtonClickListener("m_helpCharButton", OnYongBingButtonClick);
			m_mainCtrl.EventOnLevelItemClick += OnLevelItemClick;
			m_mainCtrl.EventOnStrongCharBtnClick += OnPlayerStrongCharClickCb;
			m_mainCtrl.EventOnRankDetailButtonClick += OnRankDetailButtonClick;
		}
		if (m_optionalCharPanelCtrl != null)
		{
			m_optionalCharPanelCtrl.SetButtonClickListener("m_backButton", OnOptionalCharCloseButtonClick);
		}
		if (m_yongbingPanelCtrl != null)
		{
			m_yongbingPanelCtrl.SetButtonClickListener("m_backButton", OnYongBingCloseButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshLevelData))
		{
			return;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_rankTypeList.Clear();
			m_rankTypeList.Add(RankingListType.RankingListType_RelicBattleTotalDamage);
			m_rankTypeList.Add(RankingListType.RankingListType_RelicBattleCharDamage);
			m_rankTypeList.Add(RankingListType.RankingListType_RelicBattleSkillDamage);
		}
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(m_entryId);
		m_activityId = configDataRelicBattleEntryInfo.ActivityID;
		m_difficulty = RelicBattleMainUtil.GetDifficulty();
		m_levelIdList.Clear();
		foreach (ConfigDataRelicBattleLevelInfo item in configDataRelicBattleEntryInfo.GetLevelIdsOfDiff(m_difficulty))
		{
			m_levelIdList.Add(item.ID);
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ResetPanel);
		m_mainCtrl.UpdatePanel(m_entryId, m_activityId, m_difficulty, m_levelIdList, flag);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_optionalCharPanelCtrl.ShowOrHidePanel(false, true);
			m_yongbingPanelCtrl.ShowOrHidePanel(false, true);
			m_mainCtrl.InitRankList(m_entryId, m_rankTypeList);
			UpdateRankInfo();
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		RelicBattleMainUtil.UpdateRedMark();
		RelicBattleMainUtil.SetLevelRead();
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleMainUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask(Pause);
		});
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleMainUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_RelicBattle);
	}

	private void OnDifficultyChangeButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleMainUITask.OnDifficultyChangeButtonClick");
		RelicBattleDifficultyChangeUITask.StartUITask(m_entryId, () =>
		{
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshLevelData);
			StartUpdatePipeLine();
		});
	}

	private void OnRelicDetailButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleMainUITask.OnRelicDetailButtonClick");
		RelicBattleRelicDetailUITask.StartUITask(RelicBattleMainUtil.GetRelicIdByDifficulty(m_entryId, m_difficulty));
	}

	private void OnMissionButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleMainUITask.OnMissionButtonClick");
		CommonActivityAchievementUITask.StartUITask(m_currIntent, MissionType.MissionType_RelicBattle, () =>
		{
			RelicBattleMainUtil.UpdateRedMark();
		});
	}

	private void OnHistoryButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleMainUITask.OnHistoryButtonClick");
		RelicBattleHistoryUITask.StartUITask(m_entryId);
	}

	private void OnOptionalCharButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleMainUITask.OnOptionalCharButtonClick");
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(m_entryId);
		m_optionalCharPanelCtrl.UpdatePanel(configDataRelicBattleEntryInfo.RelicCharIds);
		m_optionalCharPanelCtrl.ShowOrHidePanel(true, false);
	}

	private void OnYongBingButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleMainUITask.OnYongBingButtonClick");
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(m_entryId);
		m_yongbingPanelCtrl.UpdatePanel(configDataRelicBattleEntryInfo.AllYongCharIds, configDataRelicBattleEntryInfo.YongCharIds);
		m_yongbingPanelCtrl.ShowOrHidePanel(true, false);
	}

	private void OnOptionalCharCloseButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleMainUITask.OnOptionalCharCloseButtonClick");
		m_optionalCharPanelCtrl.ShowOrHidePanel(false, false);
	}

	private void OnYongBingCloseButtonClick(UIControllerBase _1)
	{
		Debug.Log("RelicBattleMainUITask.OnYongBingCloseButtonClick");
		m_yongbingPanelCtrl.ShowOrHidePanel(false, false);
	}

	private void OnEquipSeparatorBtnClick(UIControllerBase _1)
	{
		Debug.Log("GDTribulationMainUITask.RelicBattleMainUITask");
		if (!RelicBattleMainUtil.IsFuncOpen(_1: true))
		{
			return;
		}
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(m_entryId);
		if (configDataRelicBattleEntryInfo == null)
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(configDataRelicBattleEntryInfo.ESType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnLevelItemClick(int _1)
	{
		Debug.Log("GDTribulationMainUITask.OnLevelItemClick");
		if (!RelicBattleMainUtil.IsLevelUnlock(m_entryId, _1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_LevelLockTip);
			return;
		}
		RelicBattleMainUtil.UpdateRedMark();
		RelicBattleBattleDetailUITask.StartTask(m_entryId, _1);
	}

	private void OnRankDetailButtonClick(RankingListType _1, int _1)
	{
		Debug.Log("GDTribulationMainUITask.OnRankDetailButtonClick");
		if (!RelicBattleMainUtil.IsFuncOpen(_1: true))
		{
			return;
		}
		RelicBattleRankUITask.StartTask(m_currIntent, _1, null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnPlayerStrongCharClickCb(UserSummary _1)
	{
		if (!(_1.UserId == GameStaticVar.gamePlayer._0024PeD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(_1, Vector3.zero, PostionType.Left, m_currIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask _1)
	{
		if (_1 != null)
		{
			_1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			_1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, _1.UserId);
	}

	private void UpdateRankInfo()
	{
		foreach (RankingListType rankType in m_rankTypeList)
		{
			SendGetUerInfoMsg(rankType);
		}
	}

	private void SendGetUerInfoMsg(RankingListType _1)
	{
		if (!m_rankTypeList.Contains(_1))
		{
			return;
		}
		CommonActivityRankUITask.SendRankingListReq(_1, m_entryId, (bool flag) =>
		{
			if (flag)
			{
				string text = RankingListHelper._0024vkb(_1, m_entryId);
				RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024BUd(text);
				if (rankingListInfo != null && rankingListInfo.PlayerList != null && rankingListInfo.PlayerList.Count != 0)
				{
					List<string> list = new List<string>();
					string userId = rankingListInfo.PlayerList.get_Item(0).UserSummary.UserId;
					foreach (RankingListType rankType in m_rankTypeList)
					{
						list.Add((rankType == _1) ? userId : "");
					}
					new RelicBattleRecordGetNetTask(list, m_entryId, 1, 0, _1: false).Start();
				}
			}
		});
	}

	private void OnRecordGetAck(int _1, int _1, int _1, List<RelicBattleCompletedInfo> _1, List<RelicBattleCompletedInfo> _1, List<RelicBattleCompletedInfo> _1)
	{
		Debug.Log("RelicBattleMainUITask.OnRecordGetAck");
		if (_1 != 1 || State != TaskState.Running || _1 != 0 || !(m_mainCtrl != null))
		{
			return;
		}
		foreach (RankingListType rankType in m_rankTypeList)
		{
			RelicBattleCompletedInfo relicBattleCompletedInfo = null;
			switch (rankType)
			{
			case RankingListType.RankingListType_RelicBattleTotalDamage:
				relicBattleCompletedInfo = _1.GetValueSafely(0);
				break;
			case RankingListType.RankingListType_RelicBattleCharDamage:
				relicBattleCompletedInfo = _1.GetValueSafely(0);
				break;
			case RankingListType.RankingListType_RelicBattleSkillDamage:
				relicBattleCompletedInfo = _1.GetValueSafely(0);
				break;
			}
			if (relicBattleCompletedInfo != null)
			{
				m_mainCtrl.UpdateRankItem(rankType, m_entryId, relicBattleCompletedInfo);
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnRelicBattleResetBattleAck += OnRelicBattleResetBattleAck;
		m_playerContext.EventOnRelicBattleRecordGetAck += OnRecordGetAck;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnRelicBattleResetBattleAck -= OnRelicBattleResetBattleAck;
		m_playerContext.EventOnRelicBattleRecordGetAck -= OnRecordGetAck;
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}

	private void OnRelicBattleResetBattleAck(int _1)
	{
		Debug.Log("RelicBattleMainUITask.OnRelicBattleResetBattleAck");
		if (_1 == 0 && State == TaskState.Running && m_mainCtrl != null)
		{
			m_mainCtrl.UpdateLevelList(m_levelIdList, _1: false);
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Suspend_5");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
