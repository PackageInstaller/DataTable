using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenPvPUITask(string p1) : UITask(typeof(SouShenPvPUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		SwitchMode,
		RefreshData,
		RefreshPanel,
		ShowCardGroupDetail,
		ContainCardGroupDetailPanelState,
		ResetCardGroupListPos
	}

	private SouShenPvPUIController m_mainCtrl;

	private SouShenPvpSelectCardGroupUIController m_cardGroupListCtrl;

	private SouShenPvpSelectCardGroupDetailPanelUIController m_cardGroupDetailPanelCtrl;

	private SouShenPVPAlterEffectInfo m_alterEffectInfo;

	private int m_selectedGroupId;

	private int m_matchGroupId;

	private int m_expectWaitingTime;

	private bool m_canMatch;

	private float m_tickCounter;

	private DateTime m_startWaitingTime;

	private List<int> m_groupIdList = new List<int>();

	private static string m_normalMode = "NormalMode";

	private static string m_matchingMode = "MatchingMode";

	private static string ParamKey_AlterEffectInfo = "AlterEffectInfo";

	private const int m_constId = 1;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenPvPUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPVPPrefab_ABS/SearchGodPVPFindOpponent.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenPvPUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenPvPUIController"),
			m_ctrlName = "SouShenPvPUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenPvPUILayer",
			m_attachPath = "./Root/LeftGroup",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenPvpSelectCardGroupUIController"),
			m_ctrlName = "SouShenPvpSelectCardGroupUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenPvPUILayer",
			m_attachPath = "./Root/InformationGroup",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenPvpSelectCardGroupDetailPanelUIController"),
			m_ctrlName = "SouShenPvpSelectCardGroupDetailPanelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null, Action<bool> p3 = null)
	{
		if (IsPvPFuncOpen(p1: true))
		{
			UIIntentReturnable p4 = new UIIntentReturnable(p1, typeof(SouShenPvPUITask).Name);
			UIManager.Instance.StartUITaskWithPrepare(p4, p2, p3: true, p3);
		}
	}

	public static bool IsPvPFuncOpen(bool p1 = false)
	{
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SouShenPVPFast, out p2))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShenPVPFast);
			}
			return false;
		}
		if (GameStaticVar.gamePlayer._0024DFe() == null || GameStaticVar.gamePlayer._0024DFe().PVPInfo == null)
		{
			Debug.LogError("GameStaticVar.gamePlayer.SouShenGuildHallGet() == null || GameStaticVar.gamePlayer.SouShenGuildHallGet().PVPInfo == null");
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SouShenPvpFast, p2: false))
		{
			return false;
		}
		return true;
	}

	public static bool CanCampShow()
	{
		ConfigDataSouShenPVPConstInfo configDataSouShenPVPConstInfo = ConfigDataLoader.Instance.GetConfigDataSouShenPVPConstInfo(1);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (currServerTime < configDataSouShenPVPConstInfo.PVPStart || currServerTime > configDataSouShenPVPConstInfo.PVPEnd)
		{
			return false;
		}
		return true;
	}

	public static bool CanPvPMatch()
	{
		ConfigDataSouShenPVPConstInfo configDataSouShenPVPConstInfo = ConfigDataLoader.Instance.GetConfigDataSouShenPVPConstInfo(1);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		return configDataSouShenPVPConstInfo.IsMatchmakingOpen(currServerTime);
	}

	public static bool UpdateRedPoint()
	{
		if (!IsPvPFuncOpen())
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SOUSHENPVP_WeekReward, 0);
			return false;
		}
		int p = 0;
		bool flag = GameStaticVar.gamePlayer._0024tFe(out p);
		int dayOfYear = GameStaticVar.playerContext.GetCurrServerTime().StartOfWeek(DayOfWeek.Monday).DayOfYear;
		int p2 = -1;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_SouShenPVPFast, 0, out p2);
		bool flag2 = flag || dayOfYear != p2;
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SOUSHENPVP_WeekReward, flag2 ? 1 : 0);
		return flag2;
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom p3 && p2 != null)
		{
			SendGetAlterEffectReq(p3, p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshData);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_matchButton", null);
			m_mainCtrl.SetButtonClickListener("m_cardEditButton", null);
			m_mainCtrl.SetButtonClickListener("m_battleReportButton", null);
			m_mainCtrl.SetButtonClickListener("m_rewardButton", null);
		}
		if (m_cardGroupListCtrl != null)
		{
			m_cardGroupListCtrl.SetButtonClickListener("m_showButton", null);
			m_cardGroupListCtrl.SetButtonClickListener("m_closeButton", null);
			SouShenPvpSelectCardGroupUIController cardGroupListCtrl = m_cardGroupListCtrl;
			cardGroupListCtrl.EventOnCardGroupItemClick = (Action<int>)Delegate.Remove(cardGroupListCtrl.EventOnCardGroupItemClick, new Action<int>(OnCardGroupItemClick));
			SouShenPvpSelectCardGroupUIController cardGroupListCtrl2 = m_cardGroupListCtrl;
			cardGroupListCtrl2.EventOnCardGroupItemFill = (Action)Delegate.Remove(cardGroupListCtrl2.EventOnCardGroupItemFill, new Action(OnCardGroupItemFill));
		}
		if (m_cardGroupDetailPanelCtrl != null)
		{
			m_cardGroupDetailPanelCtrl.SetButtonClickListener("m_descButton", null);
			m_cardGroupDetailPanelCtrl.SetButtonClickListener("m_editButton", null);
			m_cardGroupDetailPanelCtrl.SetButtonClickListener("m_overviewButton", null);
			m_cardGroupDetailPanelCtrl.SetButtonClickListener("m_closeButton", null);
			SouShenPvpSelectCardGroupDetailPanelUIController cardGroupDetailPanelCtrl = m_cardGroupDetailPanelCtrl;
			cardGroupDetailPanelCtrl.EventOnDetailButtonClick = (Action<int>)Delegate.Remove(cardGroupDetailPanelCtrl.EventOnDetailButtonClick, new Action<int>(OnCardGroupPanelCardDetailButtonClick));
			SouShenPvpSelectCardGroupDetailPanelUIController cardGroupDetailPanelCtrl2 = m_cardGroupDetailPanelCtrl;
			cardGroupDetailPanelCtrl2.EventOnCardItemClick = (Action<int>)Delegate.Remove(cardGroupDetailPanelCtrl2.EventOnCardItemClick, new Action<int>(OnCardGroupPanelCardItemClick));
			m_cardGroupDetailPanelCtrl.m_skillDescText.OnLinkClick.RemoveListener(OnSkillDetailLinkClick);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SouShenPvPUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_matchButton", OnMatchButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cardEditButton", OnCardGroupEditButtonClick);
			m_mainCtrl.SetButtonClickListener("m_battleReportButton", OnBattleReportButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rewardButton", OnWeekFirstRewardButtonClick);
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_cardGroupListCtrl = m_uiCtrlArray[1] as SouShenPvpSelectCardGroupUIController;
		}
		if (m_cardGroupListCtrl != null)
		{
			m_cardGroupListCtrl.SetButtonClickListener("m_showButton", OnCardGroupListShowButtonClick);
			m_cardGroupListCtrl.SetButtonClickListener("m_closeButton", OnCardGroupListCloseButtonClick);
			SouShenPvpSelectCardGroupUIController cardGroupListCtrl = m_cardGroupListCtrl;
			cardGroupListCtrl.EventOnCardGroupItemClick = (Action<int>)Delegate.Combine(cardGroupListCtrl.EventOnCardGroupItemClick, new Action<int>(OnCardGroupItemClick));
			SouShenPvpSelectCardGroupUIController cardGroupListCtrl2 = m_cardGroupListCtrl;
			cardGroupListCtrl2.EventOnCardGroupItemFill = (Action)Delegate.Combine(cardGroupListCtrl2.EventOnCardGroupItemFill, new Action(OnCardGroupItemFill));
		}
		if (m_uiCtrlArray.Length > 2)
		{
			m_cardGroupDetailPanelCtrl = m_uiCtrlArray[2] as SouShenPvpSelectCardGroupDetailPanelUIController;
		}
		if (m_cardGroupDetailPanelCtrl != null)
		{
			m_cardGroupDetailPanelCtrl.SetButtonClickListener("m_descButton", OnCardGroupPanelDescButtonClick);
			m_cardGroupDetailPanelCtrl.SetButtonClickListener("m_editButton", OnCardGroupPanelEditButtonClick);
			m_cardGroupDetailPanelCtrl.SetButtonClickListener("m_overviewButton", OnCardGroupPanelOverviewButtonClick);
			m_cardGroupDetailPanelCtrl.SetButtonClickListener("m_closeButton", OnCardDetailPanelCloseButtonClick);
			SouShenPvpSelectCardGroupDetailPanelUIController cardGroupDetailPanelCtrl = m_cardGroupDetailPanelCtrl;
			cardGroupDetailPanelCtrl.EventOnDetailButtonClick = (Action<int>)Delegate.Combine(cardGroupDetailPanelCtrl.EventOnDetailButtonClick, new Action<int>(OnCardGroupPanelCardDetailButtonClick));
			SouShenPvpSelectCardGroupDetailPanelUIController cardGroupDetailPanelCtrl2 = m_cardGroupDetailPanelCtrl;
			cardGroupDetailPanelCtrl2.EventOnCardItemClick = (Action<int>)Delegate.Combine(cardGroupDetailPanelCtrl2.EventOnCardItemClick, new Action<int>(OnCardGroupPanelCardItemClick));
			m_cardGroupDetailPanelCtrl.m_skillDescText.OnLinkClick.AddListener(OnSkillDetailLinkClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_canMatch = CanPvPMatch();
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshData))
		{
			m_tickCounter = 1f;
			m_groupIdList.Clear();
			if (m_alterEffectInfo.CardGroupSelectType == SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup)
			{
				List<SouShenCardGroupInfo> list = GameStaticVar.gamePlayer._0024jFe().ToList();
				list.Sort((SouShenCardGroupInfo p1, SouShenCardGroupInfo p2) => p1.SortId - p2.SortId);
				foreach (SouShenCardGroupInfo item in list)
				{
					m_groupIdList.Add(item.GroupId);
				}
			}
			else
			{
				m_groupIdList.Clear();
				m_groupIdList.AddRange(m_alterEffectInfo.EffectConf.PreCardGroupIds);
			}
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || !m_groupIdList.Contains(m_selectedGroupId))
		{
			int pvpSelectedMatchGroupId = Singleton<SouShenLocalDataManager>.Instance.GetPvpSelectedMatchGroupId(m_alterEffectInfo.CardGroupSelectType);
			if (m_groupIdList.Contains(pvpSelectedMatchGroupId))
			{
				m_selectedGroupId = pvpSelectedMatchGroupId;
			}
			else
			{
				m_selectedGroupId = ((m_groupIdList.Count > 0) ? m_groupIdList.get_Item(0) : 0);
			}
			EnablePipelineStateMask(PipeLineStateMaskType.ResetCardGroupListPos);
		}
	}

	protected override void UpdateView()
	{
		m_cardGroupListCtrl.UpdateCardGroupList(m_alterEffectInfo.CardGroupSelectType, m_groupIdList, (m_currMode == m_normalMode) ? m_selectedGroupId : m_matchGroupId, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ResetCardGroupListPos), m_currMode == m_matchingMode);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshData) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshPanel))
		{
			if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ContainCardGroupDetailPanelState) || m_selectedGroupId == 0)
			{
				ShowOrHideCardDetailPanel(p1: false, p2: true);
			}
			else if (m_cardGroupDetailPanelCtrl.gameObject.activeSelf)
			{
				m_cardGroupDetailPanelCtrl.UpdatePanel(m_alterEffectInfo.CardGroupSelectType, m_selectedGroupId, m_currMode == m_matchingMode);
			}
			m_mainCtrl.UpdatePanel(1, m_alterEffectInfo);
			m_cardGroupListCtrl.RefreshPanelState();
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchMode))
		{
			if (m_currMode == m_matchingMode)
			{
				m_mainCtrl.UpdateMatchingTime(m_expectWaitingTime, m_startWaitingTime);
			}
			if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ContainCardGroupDetailPanelState) || m_selectedGroupId == 0)
			{
				ShowOrHideCardDetailPanel(p1: false, p2: false);
			}
			else if (m_cardGroupDetailPanelCtrl.gameObject.activeSelf)
			{
				m_cardGroupDetailPanelCtrl.UpdatePanel(m_alterEffectInfo.CardGroupSelectType, m_selectedGroupId, m_currMode == m_matchingMode);
			}
			m_cardGroupListCtrl.ShowOrHidePanel(m_currMode == m_normalMode, p2: false);
			m_mainCtrl.SetPanelState(m_canMatch, m_currMode != m_normalMode);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowCardGroupDetail))
		{
			m_cardGroupDetailPanelCtrl.UpdatePanel(m_alterEffectInfo.CardGroupSelectType, m_selectedGroupId, m_currMode == m_matchingMode);
			ShowOrHideCardDetailPanel(p1: true, p2: false);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		int dayOfYear = GameStaticVar.playerContext.GetCurrServerTime().StartOfWeek(DayOfWeek.Monday).DayOfYear;
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_SouShenPVPFast, 0);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_SouShenPVPFast, 0, dayOfYear);
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_tickCounter -= Time.deltaTime;
		if (m_mainCtrl == null || !(m_tickCounter < 0f))
		{
			return;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		m_tickCounter = 1f;
		if (m_currMode == m_normalMode)
		{
			m_mainCtrl.UpdateAlterEffectTime();
		}
		else if (m_currMode == m_matchingMode)
		{
			DateTime dateTime = m_startWaitingTime.AddSeconds(m_expectWaitingTime);
			ConfigDataSouShenPVPConstInfo configDataSouShenPVPConstInfo = ConfigDataLoader.Instance.GetConfigDataSouShenPVPConstInfo(1);
			if (dateTime <= currServerTime && m_expectWaitingTime < configDataSouShenPVPConstInfo.matchWaitMax)
			{
				m_expectWaitingTime += configDataSouShenPVPConstInfo.matchStepSecond;
				m_expectWaitingTime = Mathf.Min(m_expectWaitingTime, configDataSouShenPVPConstInfo.matchWaitMax);
			}
			m_mainCtrl.UpdateMatchingTime(m_expectWaitingTime, m_startWaitingTime);
			if ((currServerTime - m_startWaitingTime).TotalSeconds >= (double)(configDataSouShenPVPConstInfo.matchWaitMax + 3))
			{
				Debug.Log("SouShenPvPUITask match out of max time");
				OnCancelMatchButtonClick(null, p2: true);
				return;
			}
		}
		if (CanPvPMatch() != m_canMatch)
		{
			Debug.Log("SouShenPvPUITask.ontick refresh match state");
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshData);
			m_currMode = m_normalMode;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
			StartUpdatePipeLine();
		}
		else if (m_alterEffectInfo != null && m_alterEffectInfo.EndDate < GameStaticVar.playerContext.GetCurrServerTime())
		{
			Debug.Log("SouShenPvPUITask.ontick refresh alterEffect");
			UIIntentCustom intentCustom = m_currIntent as UIIntentCustom;
			SendGetAlterEffectReq(intentCustom, (bool p1) =>
			{
				if (p1)
				{
					SouShenPVPAlterEffectInfo classParam = intentCustom.GetClassParam<SouShenPVPAlterEffectInfo>(ParamKey_AlterEffectInfo);
					if (m_alterEffectInfo.EffectId != classParam.EffectId)
					{
						EnablePipelineStateMask(PipeLineStateMaskType.RefreshData);
						m_currMode = m_normalMode;
						EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
						StartUpdatePipeLine();
					}
				}
			});
		}
		else if (SouShenUIUtility.IsCrossWeek(currServerTime.AddSeconds(-1f * m_tickCounter), currServerTime))
		{
			Debug.Log("SouShenPvPUITask.ontick refresh cross week");
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
			EnablePipelineStateMask(PipeLineStateMaskType.ContainCardGroupDetailPanelState);
			StartUpdatePipeLine();
		}
	}

	private void OnCharacterCardSkillChange()
	{
		Debug.Log("SouShenPvPUITask.OnCharacterCardSkillChange");
		if (State == TaskState.Running && !(m_cardGroupDetailPanelCtrl == null) && m_cardGroupDetailPanelCtrl.gameObject.activeSelf)
		{
			m_cardGroupDetailPanelCtrl.UpdatePanel(m_alterEffectInfo.CardGroupSelectType, m_selectedGroupId, m_currMode == m_matchingMode);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnBackButtonClick");
		if (!(m_currMode == m_matchingMode))
		{
			ReturnPrevUITask();
			Pause();
		}
	}

	private void OnWeekFirstRewardButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnWeekFirstRewardButtonClick");
		int p2 = 0;
		if (GameStaticVar.gamePlayer._0024tFe(out p2))
		{
			SouShenPvpGetWeekRewardNetTask souShenPvpGetWeekRewardNetTask = new SouShenPvpGetWeekRewardNetTask();
			souShenPvpGetWeekRewardNetTask.EventOnStop += (Task task) =>
			{
				SouShenPvpGetWeekRewardNetTask souShenPvpGetWeekRewardNetTask2 = task as SouShenPvpGetWeekRewardNetTask;
				if (souShenPvpGetWeekRewardNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(souShenPvpGetWeekRewardNetTask2.Result, TipWindowUITask.TipType.Normal);
					Debug.LogError("CommonActivityRankUITask.SendRankingListReq fail");
				}
				else
				{
					List<int> cardsPool = new List<int>(8);
					bool flag = false;
					foreach (BagItem reward in souShenPvpGetWeekRewardNetTask2.Rewards)
					{
						if (reward.m_type == ItemType.ItemType_SouShenOriginalCard && reward.ItemConfig.FunParams.Count > 0)
						{
							cardsPool.Add(reward.ItemConfig.FunParams.get_Item(0));
						}
						else
						{
							flag = true;
						}
					}
					if (flag)
					{
						ShowRewardUITask.StartUITask(souShenPvpGetWeekRewardNetTask2.Rewards, p2: false, () =>
						{
							if (cardsPool.Count > 0)
							{
								SouShenLotteryUITask.StartTask(cardsPool, cardsPool, p3: false);
							}
						});
					}
					else if (cardsPool.Count > 0)
					{
						SouShenLotteryUITask.StartTask(cardsPool, cardsPool, p3: false);
					}
					UpdateRedPoint();
					EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
					StartUpdatePipeLine();
				}
			};
			souShenPvpGetWeekRewardNetTask.Start();
			return;
		}
		ConfigDataSouShenPVPConstInfo configDataSouShenPVPConstInfo = ConfigDataLoader.Instance.GetConfigDataSouShenPVPConstInfo(1);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(configDataSouShenPVPConstInfo.weekFirstWinReward, list);
		List<BagItem> list2 = new List<BagItem>();
		foreach (ItemInfo item in list)
		{
			list2.Add(new BagItem(item.ItemType, item.ItemId, item.Count));
		}
		PreviewRewardUITask.StartUITask(m_currIntent, list2);
	}

	private void OnBattleReportButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnBattleReportButtonClick");
		if (m_currIntent is UIIntentReturnable uIIntentReturnable)
		{
			Singleton<SouShenLocalDataManager>.Instance.PvpReturnToCamp = uIIntentReturnable.PrevTaskIntent.TargetTaskName != typeof(HallUITask).Name;
		}
		SouShenPVPBattleReportUITask.StartUITask(m_currIntent);
	}

	private void OnMatchButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnMatchButtonClick");
		if (m_currMode == m_normalMode)
		{
			OnStartMatchButtonClick(p1);
		}
		else if (m_currMode == m_matchingMode)
		{
			OnCancelMatchButtonClick(p1);
		}
	}

	private void OnStartMatchButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnStartMatchButtonClick");
		if (m_currMode != m_normalMode)
		{
			return;
		}
		if (!m_canMatch)
		{
			Debug.Log("SouShenPvPUITask.OnStartMatchButtonClick not int match time");
			TipWindowUITask.ShowTipWindow(13901, TipWindowUITask.TipType.Normal);
			return;
		}
		if (m_currIntent is UIIntentReturnable uIIntentReturnable)
		{
			Singleton<SouShenLocalDataManager>.Instance.PvpReturnToCamp = uIIntentReturnable.PrevTaskIntent.TargetTaskName != typeof(HallUITask).Name;
		}
		int p2 = ((m_alterEffectInfo.CardGroupSelectType == SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup) ? m_selectedGroupId : 0);
		int p3 = ((m_alterEffectInfo.CardGroupSelectType == SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPreCardGroup) ? m_selectedGroupId : 0);
		SouShenPvpStartMatchNetTask souShenPvpStartMatchNetTask = new SouShenPvpStartMatchNetTask(p2, p3, m_alterEffectInfo.EffectId);
		Singleton<SouShenLocalDataManager>.Instance.SavePvpSelectedMatchGroupId(m_alterEffectInfo.CardGroupSelectType, m_selectedGroupId);
		souShenPvpStartMatchNetTask.EventOnStop += (Task task) =>
		{
			SouShenPvpStartMatchNetTask souShenPvpStartMatchNetTask2 = task as SouShenPvpStartMatchNetTask;
			if (souShenPvpStartMatchNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(souShenPvpStartMatchNetTask2.Result, TipWindowUITask.TipType.Normal);
				Debug.LogError("CommonActivityRankUITask.SendRankingListReq fail");
				if (souShenPvpStartMatchNetTask2.Result == 13902)
				{
					OnCancelMatchButtonClick(null, p2: true);
				}
			}
			else
			{
				ConfigDataSouShenPVPConstInfo configDataSouShenPVPConstInfo = ConfigDataLoader.Instance.GetConfigDataSouShenPVPConstInfo(1);
				m_expectWaitingTime = Mathf.Min(souShenPvpStartMatchNetTask2.ExpectWaitingTime / 1000, configDataSouShenPVPConstInfo.matchWaitMax);
				m_startWaitingTime = GameStaticVar.playerContext.GetCurrServerTime();
				m_currMode = m_matchingMode;
				m_matchGroupId = m_selectedGroupId;
				EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshData);
				EnablePipelineStateMask(PipeLineStateMaskType.ResetCardGroupListPos);
				StartUpdatePipeLine();
			}
		};
		souShenPvpStartMatchNetTask.Start();
	}

	private void OnCancelMatchButtonClick(UIControllerBase p1, bool p2 = false)
	{
		Debug.Log("SouShenPvPUITask.OnEndMatchButtonClick");
		if (m_currMode != m_matchingMode && !p2)
		{
			return;
		}
		SouShenPvpStartCancelMatchNetTask souShenPvpStartCancelMatchNetTask = new SouShenPvpStartCancelMatchNetTask();
		souShenPvpStartCancelMatchNetTask.EventOnStop += (Task task) =>
		{
			SouShenPvpStartCancelMatchNetTask souShenPvpStartCancelMatchNetTask2 = task as SouShenPvpStartCancelMatchNetTask;
			if (souShenPvpStartCancelMatchNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(souShenPvpStartCancelMatchNetTask2.Result, TipWindowUITask.TipType.Normal);
				Debug.LogError("SouShenPvpStartCancelMatchNetTask fail");
			}
			else
			{
				m_currMode = m_normalMode;
				EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
				StartUpdatePipeLine();
			}
		};
		souShenPvpStartCancelMatchNetTask.Start();
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SouShenPVPFast);
	}

	private void OnCardGroupEditButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnCardGroupEditButtonClick");
		if (CheckNotMatchingMode())
		{
			if (!GameStaticVar.gamePlayer._0024CFe(out var p2))
			{
				CommonUtility.ShowErrorCodeStringInfo(p2);
			}
			else
			{
				SouShenCardGroupSelectUITask.StartUITask(m_currIntent, ENSouShenCardGroupSelectSourceType.Edit);
			}
		}
	}

	private void OnCardGroupItemClick(int p1)
	{
		Debug.Log("SouShenPvPUITask.OnCardGroupItemClick");
		if (m_selectedGroupId != p1 || !m_cardGroupDetailPanelCtrl.gameObject.activeSelf)
		{
			m_selectedGroupId = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.ShowCardGroupDetail);
			StartUpdatePipeLine();
		}
	}

	private void OnCardGroupPanelCardItemClick(int p1)
	{
		Debug.Log("SouShenPvPUITask.OnCardGroupPanelCardItemClick");
	}

	private void OnCardGroupPanelCardDetailButtonClick(int p1)
	{
		Debug.Log("SouShenPvPUITask.OnCardGroupPanelCardDetailButtonClick");
		int p2 = 0;
		if (m_alterEffectInfo.CardGroupSelectType == SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup)
		{
			p2 = m_selectedGroupId;
		}
		else
		{
			ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(m_selectedGroupId);
			foreach (int item in ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupInfo(configDataSouShenMonsterRefinerNPCInfo.NPCCardGroupId).CharCardsInfo)
			{
				if (ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupCharInfo(item).CardId == p1)
				{
					p2 = item;
				}
			}
		}
		bool flag = m_alterEffectInfo.CardGroupSelectType != SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup;
		SouShenCardDetailUITask.StartUITask(m_currIntent, p2, p1, p4: false, p5: false, flag && CheckNotMatchingMode());
		EnablePipelineStateMask(PipeLineStateMaskType.ContainCardGroupDetailPanelState);
	}

	private void OnCardGroupPanelDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnCardGroupPanelDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SouShenCardGroup);
	}

	private void OnCardGroupPanelEditButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnCardGroupPanelEditButtonClick");
		if (CheckNotMatchingMode())
		{
			SouShenCardGroupEditUITask.StartUITask(m_currIntent, m_selectedGroupId, p3: false);
			EnablePipelineStateMask(PipeLineStateMaskType.ContainCardGroupDetailPanelState);
		}
	}

	private void OnCardGroupPanelOverviewButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnCardGroupPanelOverviewButtonClick");
		m_cardGroupDetailPanelCtrl.ShowOrHidePreviewPanel(p1: true, p2: false);
	}

	private void OnCardGroupListShowButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnCardGroupListShowButtonClick");
		m_cardGroupListCtrl.ShowOrHidePanel(p1: true, p2: false);
	}

	private void OnCardGroupListCloseButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnCardGroupListCloseButtonClick");
		if (!(m_currMode == m_normalMode))
		{
			m_cardGroupListCtrl.ShowOrHidePanel(p1: false, p2: false);
		}
	}

	private void OnSkillDetailLinkClick(string p1, string p2)
	{
		Debug.Log("SouShenPvPUITask.OnSkillDetailLinkClick");
		if (p1.Equals("skill"))
		{
			int p3 = int.Parse(p2);
			SkillTypeEnum p4 = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(p3) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			m_mainCtrl.ShowSkillDesc(p3, p4);
		}
		else if (p1.Equals("buff"))
		{
			int p5 = int.Parse(p2);
			m_mainCtrl.ShowBufDesc(p5);
		}
	}

	private void OnCardDetailPanelCloseButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenPvPUITask.OnCardDeatilPanelCloseButtonClick");
		ShowOrHideCardDetailPanel(p1: false, p2: false);
	}

	private void ShowOrHideCardDetailPanel(bool p1, bool p2)
	{
		m_cardGroupDetailPanelCtrl.ShowOrHidePanel(p1, p2);
		m_cardGroupListCtrl.SetSelectItemPopState(p1, m_selectedGroupId);
	}

	private bool CheckNotMatchingMode()
	{
		if (m_currMode == m_matchingMode)
		{
			return false;
		}
		return true;
	}

	public void SendGetAlterEffectReq(UIIntentCustom p1, Action<bool> p2 = null)
	{
		bool result = true;
		SouShenPvpGetAlterEffectNetTask souShenPvpGetAlterEffectNetTask = new SouShenPvpGetAlterEffectNetTask();
		souShenPvpGetAlterEffectNetTask.EventOnStop += (Task task) =>
		{
			SouShenPvpGetAlterEffectNetTask souShenPvpGetAlterEffectNetTask2 = task as SouShenPvpGetAlterEffectNetTask;
			if (souShenPvpGetAlterEffectNetTask2.Result != 0)
			{
				result = false;
				TipWindowUITask.ShowTipWindow(souShenPvpGetAlterEffectNetTask2.Result, TipWindowUITask.TipType.Normal);
				Debug.LogError("SouShenPvpGetAlterEffectNetTask fail");
			}
			if (souShenPvpGetAlterEffectNetTask2.EffectInfo == null)
			{
				result = false;
				Debug.LogError("SouShenPvpGetAlterEffectNetTask Result == Ok EffectInfo == null");
			}
			p1.SetParam(ParamKey_AlterEffectInfo, souShenPvpGetAlterEffectNetTask2.EffectInfo);
			if (p2 != null)
			{
				p2(result);
			}
		};
		souShenPvpGetAlterEffectNetTask.Start();
	}

	private void OnSouShenPvPMatchingResultNtf(int p1, int p2, ulong p3)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
			m_currMode = m_normalMode;
			StartUpdatePipeLine();
		}
	}

	private void OnCardGroupItemFill()
	{
		m_cardGroupListCtrl.SetSelectItemPopState(m_cardGroupDetailPanelCtrl.gameObject.activeSelf, m_selectedGroupId);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_alterEffectInfo = uIIntentCustom.GetClassParam<SouShenPVPAlterEffectInfo>(ParamKey_AlterEffectInfo);
		}
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshData);
		EnablePipelineStateMask(PipeLineStateMaskType.SwitchMode);
		m_currMode = m_normalMode;
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnSouShenPvPMatchingResultNtf += OnSouShenPvPMatchingResultNtf;
		Singleton<EventManager>.Instance._0024wob(EventID.Hall_CharacterCardSkillChange, OnCharacterCardSkillChange);
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnSouShenPvPMatchingResultNtf -= OnSouShenPvPMatchingResultNtf;
		Singleton<EventManager>.Instance._0024Yob(EventID.Hall_CharacterCardSkillChange, OnCharacterCardSkillChange);
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
	}
}
