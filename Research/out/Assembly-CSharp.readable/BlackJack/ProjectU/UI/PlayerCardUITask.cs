using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class PlayerCardUITask(string p1) : UITask(typeof(PlayerCardUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		CharReplace
	}

	private PlayerCardUIController m_mainCtrl;

	private PlayerCardFromation3DController m_formation3DController;

	private BusinessCard m_cardInfo;

	private PlayerCardBadgeChangeUIController m_badgeChangeController;

	private PlayerCardBadgeChangeItemUIController m_currSelectedBadgeItem;

	private PlayerCardBadgeUIController m_currSelectedEquipBadgeItem;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "PlayerCardUILayer",
			m_layerResPath = ConstDefine.m_playerCardUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "PlayerCardFormation3D",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/PlayerInfoPrefab_ABS/NameFormation3DPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PlayerCardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCardUIController"),
			m_ctrlName = "PlayerCardUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PlayerCardFormation3D",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCardFromation3DController"),
			m_ctrlName = "PlayerCardFromation3DController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PlayerCardUILayer",
			m_attachPath = "./BadgePanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCardBadgeChangeUIController"),
			m_ctrlName = "PlayerCardBadgeChangeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void GetBussinessCardAndStartUITask(UIIntent p1, string p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		if (string.IsNullOrEmpty(p2))
		{
			p2 = projectUPlayerContext.GamePlayer._0024qkD();
		}
		BusinessCardGetNetTask businessCardGetNetTask = new BusinessCardGetNetTask(p2);
		businessCardGetNetTask.EventOnStop += (Task task) =>
		{
			BusinessCardGetNetTask businessCardGetNetTask2 = task as BusinessCardGetNetTask;
			if (businessCardGetNetTask2.Result == 0)
			{
				StartUITask(p1, businessCardGetNetTask2.BusinessCard);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(businessCardGetNetTask2.Result);
			}
		};
		businessCardGetNetTask.Start();
	}

	public static PlayerCardUITask StartUITask(UIIntent p1, BusinessCard p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(PlayerCardUITask).Name);
		uIIntentReturnable.SetParam("BusinessCard", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is PlayerCardUITask result))
		{
			Debug.LogError("start PlayerCardUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.PlayerCard);
		}
		InitDataFromIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.PlayerCard);
		}
		base.OnStop();
	}

	public void Refresh()
	{
		StartUpdatePipeLine();
	}

	protected override void OnPause()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.PlayerCard);
		}
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.PlayerCard);
		}
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			BusinessCard classParam = uIIntentCustom.GetClassParam<BusinessCard>("BusinessCard");
			if (classParam != null && classParam.Summary.UserId == GameStaticVar.gamePlayer._0024qkD())
			{
				uIIntentCustom.RemoveParam("BusinessCard");
				classParam = GameStaticVar.gamePlayer._0024HzD();
				uIIntentCustom.SetParam("BusinessCard", classParam);
			}
		}
		InitDataFromIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		CollectNameImage();
		return m_assets;
	}

	private void CollectNameImage()
	{
		foreach (CharSimplestInfo character in m_cardInfo.CardInfo.Characters)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(character.CharId);
			if (configDataCharacterInfo != null && !string.IsNullOrEmpty(configDataCharacterInfo.GetCharacterNameImgPath()))
			{
				m_assets.Add(configDataCharacterInfo.GetCharacterNameImgPath());
			}
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		SceneLayerBase[] layerArray = m_layerArray;
		foreach (SceneLayerBase sceneLayerBase in layerArray)
		{
			if (sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(sceneLayerBase);
			}
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PlayerCardUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnReturn += PlayerInfoCardUIController_OnReturn;
			m_mainCtrl.EventOnChangeSign += BusinessCardUIController_OnUpdateSign;
			m_mainCtrl.EventInCharInfo += PlayerInfoCardUIController_OnCharInfo;
			m_mainCtrl.EventOnShowSelect += PlayerInfoCardUIController_OnReplace;
			m_mainCtrl.EventOnBadgeClicked += PlayerCardBadgeChangeUIController_OnPlaneOpen;
			m_mainCtrl.EventOnBadgeDetailClicked += PlayerCardBadgeChangeUIController_OnDetailClicked;
			m_mainCtrl.EventOnChangeInfoClicked += PlayerCardBadgeChangeUIController_OnChangeInfoClicked;
			m_mainCtrl.SetButtonClickListener("m_battleButton", PlayerInfoCardUIController_ShowReport);
			m_mainCtrl.SetButtonClickListener("m_changeMapBtn", PlayerInfoCardUIController_ChangeMap);
			m_mainCtrl.SetButtonClickListener("m_liCheng", PlayerInfoCardUIController_GoHistory);
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_formation3DController = m_uiCtrlArray[1] as PlayerCardFromation3DController;
		}
		UIUtility.SetLayerProperty(MainLayer, 99);
		UIUtility.SetLayerProperty(m_layerArray[1], 99);
		Singleton<EventManager>.Instance._0024Wob<BusinessCard>(EventID.BusinessCard_InfoChg, OnInfoChg);
		m_badgeChangeController = m_uiCtrlArray[2] as PlayerCardBadgeChangeUIController;
		if (m_badgeChangeController != null)
		{
			m_badgeChangeController.SetButtonClickListener("m_badgeCloseButton", PlayerCardBadgeChangeUIController_OnPlaneClose);
			PlayerCardBadgeChangeUIController badgeChangeController = m_badgeChangeController;
			badgeChangeController.EventOnItemClicked = (Action<PlayerCardBadgeChangeItemUIController>)Delegate.Combine(badgeChangeController.EventOnItemClicked, new Action<PlayerCardBadgeChangeItemUIController>(PlayerCardBadgeChangeUIController_OnItemClicked));
			PlayerCardBadgeChangeUIController badgeChangeController2 = m_badgeChangeController;
			badgeChangeController2.EventOnEquipButtonClicked = (Action)Delegate.Combine(badgeChangeController2.EventOnEquipButtonClicked, new Action(PlayerCardBadgeChangeUIController_OnEquipClicked));
		}
		Singleton<EventManager>.Instance._0024wob(EventID.Common_Change_Camp, OnMapChg);
	}

	private void OnMapChg()
	{
		if (State == TaskState.Running)
		{
			m_formation3DController.UpdateSceneOverLay();
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			bool flag = false;
			if (m_cardInfo.Summary.UserId == GameStaticVar.gamePlayer._0024qkD())
			{
				int p = 0;
				flag = GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_BussinessCardSecondPage, out p);
			}
			else
			{
				foreach (ConditionInfo item in ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo().FirstOrDefault((KeyValuePair<int, ConfigDataGameFunctionOpenInfo> keyValuePair) => keyValuePair.Value.GameFunctionType == GameFunctionType.GameFunctionType_BussinessCardSecondPage).Value.OpenCondition)
				{
					if (item.CondType == ConditionType.ConditionType_PlayerLevel)
					{
						flag = m_cardInfo.Summary.Level >= item.P1;
					}
					else
					{
						Debug.LogWarning($"PlayerCardUITask GameFunctionType.GameFunctionType_BussinessCardSecondPadge has Condition does not operate : {Enum.GetName(typeof(ConditionType), item.CondType)}");
					}
				}
			}
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(IsShowPeakArea(m_cardInfo), flag));
			if (flag)
			{
				TianDiJourneyTrophyUITask.HaveRedMark();
			}
		}
		m_mainCtrl.UpdateView(m_cardInfo);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.CharReplace))
		{
			m_formation3DController.CloseOpponent3DInfoPanel();
		}
		m_formation3DController.UpdateChracters(m_cardInfo.CardInfo);
	}

	private bool IsShowPeakArea(BusinessCard p1)
	{
		PlayerBusinessCardInfo cardInfo = p1.CardInfo;
		int selectedPeakArenaIndex = cardInfo.SelectedPeakArenaIndex;
		bool num = cardInfo.PeakArenaInfos.Count != 0 && selectedPeakArenaIndex >= 0 && cardInfo.PeakArenaInfos.get_Item(selectedPeakArenaIndex) != null;
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_PeakArena, p2: false);
		if (num & flag)
		{
			return true;
		}
		return false;
	}

	protected override void PostUpdateView()
	{
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnReturn -= PlayerInfoCardUIController_OnReturn;
			m_mainCtrl.EventOnChangeSign -= BusinessCardUIController_OnUpdateSign;
			m_mainCtrl.EventInCharInfo -= PlayerInfoCardUIController_OnCharInfo;
			m_mainCtrl.EventOnShowSelect -= PlayerInfoCardUIController_OnReplace;
			m_mainCtrl.EventOnBadgeClicked -= PlayerCardBadgeChangeUIController_OnPlaneOpen;
			m_mainCtrl.EventOnBadgeDetailClicked -= PlayerCardBadgeChangeUIController_OnDetailClicked;
		}
		Singleton<EventManager>.Instance._0024zob<BusinessCard>(EventID.BusinessCard_InfoChg, OnInfoChg);
		Singleton<EventManager>.Instance._0024Yob(EventID.Common_Change_Camp, OnMapChg);
	}

	private void PlayerInfoCardUIController_OnReturn()
	{
		Stop();
		ReturnPrevUITask();
	}

	private void BusinessCardUIController_OnUpdateSign(string p1)
	{
		BusinessCardDescUpdateNetTask businessCardDescUpdateNetTask = new BusinessCardDescUpdateNetTask(p1);
		businessCardDescUpdateNetTask.EventOnStop += (Task task) =>
		{
			BusinessCardDescUpdateNetTask businessCardDescUpdateNetTask2 = task as BusinessCardDescUpdateNetTask;
			if (businessCardDescUpdateNetTask2.Result == 0)
			{
				m_mainCtrl.PlayerSignUpdateSuccess(p1);
			}
			else
			{
				m_mainCtrl.PlayerSignUpdateEnd();
				CommonUtility.ShowErrorCodeStringInfo(businessCardDescUpdateNetTask2.Result);
			}
		};
		businessCardDescUpdateNetTask.Start();
	}

	private void PlayerInfoCardUIController_OnCharInfo(CharSimplestInfo p1, bool p2)
	{
		if (m_cardInfo.Summary.UserId == m_playerContext.GamePlayer._0024qkD() && m_playerContext.GamePlayer._0024snD(p1.CharId) != null)
		{
			CharacterSinlgeDetailUITask.StartUITask(m_playerContext.GamePlayer._0024snD(p1.CharId)._0024pMD(), null, p2, PlayerInfoCardUIController_OnReplace);
		}
		else
		{
			CharacterSinlgeDetailUITask.ShowCharacterSingleDetailInfo(m_cardInfo.Summary.UserId, p1.CharId);
		}
	}

	private void PlayerInfoCardUIController_OnReplace()
	{
		List<int> list = new List<int> { 0, 0, 0, 0, 0 };
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> item in m_cardInfo.CardInfo.DisplayCharacterDic)
		{
			list.set_Item((int)item.Key, item.Value.CharId);
		}
		HeroSelectUITask.StartUITask(m_currIntent, list, PlayerInfoCardUIController_ReplaceSureCb);
	}

	private void PlayerInfoCardUIController_ReplaceSureCb(List<int> p1)
	{
		Dictionary<BusinessCardDisPlayCharacterSite, int> dictionary = new Dictionary<BusinessCardDisPlayCharacterSite, int>();
		for (int i = 0; i < p1.Count; i++)
		{
			dictionary.Add((BusinessCardDisPlayCharacterSite)i, p1.get_Item(i));
		}
		int p2 = 0;
		if (!m_playerContext.GamePlayer._0024lvD(dictionary, out p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		BusinessCardChangeDisplayNetTask businessCardChangeDisplayNetTask = new BusinessCardChangeDisplayNetTask(dictionary);
		businessCardChangeDisplayNetTask.EventOnStop += (Task task) =>
		{
			BusinessCardChangeDisplayNetTask businessCardChangeDisplayNetTask2 = task as BusinessCardChangeDisplayNetTask;
			if (businessCardChangeDisplayNetTask2.Result == 0)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.CharReplace);
				m_cardInfo = businessCardChangeDisplayNetTask2.BusinessCard;
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(businessCardChangeDisplayNetTask2.Result);
			}
		};
		businessCardChangeDisplayNetTask.Start();
	}

	private void PlayerInfoCardUIController_ShowReport(UIControllerBase p1)
	{
		bool flag = m_cardInfo.Summary.UserId.Equals(GameStaticVar.gamePlayer._0024qkD());
		if (flag)
		{
			PlayerCardReportUITask.StartUITask(m_currIntent, m_cardInfo);
		}
		else if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_PeakArena))
		{
			if (m_cardInfo.CardInfo.PeakArenaInfos.Count == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PlayCardTip1);
			}
			else if (!flag && m_cardInfo.Summary._0024ZIb(PeakArenaFlag.HistoryRecord))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PlayCardTip2);
			}
			else
			{
				PlayerCardReportUITask.StartUITask(m_currIntent, m_cardInfo);
			}
		}
	}

	private void OnInfoChg(BusinessCard p1)
	{
		m_cardInfo = p1;
		StartUpdatePipeLine();
	}

	private void PlayerInfoCardUIController_ChangeMap(UIControllerBase p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DiyMap))
		{
			ChangeCampUITask.StartTask(m_currIntent);
		}
	}

	private void PlayerInfoCardUIController_GoHistory(UIControllerBase p1)
	{
		TianDiJourneyUITask.StartTask(m_currIntent, () =>
		{
			Pause();
			UIManager.Instance.FindUITaskWithName(typeof(TianDiJourneyUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		});
	}

	private void PlayerCardBadgeChangeUIController_OnChangeInfoClicked(bool p1)
	{
		if (!p1 && m_badgeChangeController.IsPlaneOpen())
		{
			PlayerCardBadgeChangeUIController_OnPlaneClose(null);
		}
	}

	private void PlayerCardBadgeChangeUIController_OnPlaneOpen(PlayerCardBadgeUIController p1)
	{
		if (m_currSelectedEquipBadgeItem != null && m_currSelectedEquipBadgeItem == p1 && m_badgeChangeController.IsPlaneOpen())
		{
			PlayerCardBadgeChangeUIController_OnPlaneClose(null);
			return;
		}
		if (m_mainCtrl.IsPeakPanelOpen())
		{
			m_mainCtrl.ShowOrClosePeakPanel(p1: false, p2: false);
		}
		if (m_currSelectedEquipBadgeItem != null)
		{
			m_currSelectedEquipBadgeItem.SetSelected(p1: false);
		}
		m_currSelectedEquipBadgeItem = p1;
		m_currSelectedEquipBadgeItem.SetSelected(p1: true);
		if (!m_badgeChangeController.IsPlaneOpen())
		{
			if (m_currSelectedEquipBadgeItem != null)
			{
				PlayerCardBadgeChangeItemUIController p2 = m_badgeChangeController.UpdateView(m_cardInfo, p1.Index);
				PlayerCardBadgeChangeUIController_OnItemClicked(p2);
				PlayUIProcess(m_badgeChangeController.GetShowOrCloseUIProcess(p1: true));
			}
			else
			{
				Debug.LogError("PlayerCardUITask PlayerCardBadgeChangeUIController_OnPlaneOpen Wrong, m_currSelectedEquipBadgeItem is Null");
			}
		}
		else
		{
			m_badgeChangeController.UpdateBadgeInfo(m_currSelectedBadgeItem, m_currSelectedEquipBadgeItem.Index);
		}
	}

	private void PlayerCardBadgeChangeUIController_OnDetailClicked(PlayerCardBadgeUIController p1)
	{
		if (p1 != null)
		{
			KeyValuePair<int, DateTime> keyValuePair = m_cardInfo.CardInfo.EquipBadges.get_Item(p1.Index);
			if (keyValuePair.Key != 0)
			{
				BadgeDescUITask.StartUITask(m_currIntent, keyValuePair.Key, null, keyValuePair.Value);
			}
		}
	}

	private void PlayerCardBadgeChangeUIController_OnPlaneClose(UIControllerBase p1)
	{
		if (m_currSelectedEquipBadgeItem != null)
		{
			m_currSelectedEquipBadgeItem.SetSelected(p1: false);
			m_currSelectedEquipBadgeItem = null;
		}
		if (m_currSelectedBadgeItem != null)
		{
			m_currSelectedBadgeItem.SetSelected(p1: false);
			m_currSelectedBadgeItem = null;
		}
		PlayUIProcess(m_badgeChangeController.GetShowOrCloseUIProcess(p1: false));
		if (IsShowPeakArea(m_cardInfo) && !m_mainCtrl.IsPeakPanelOpen())
		{
			m_mainCtrl.ShowOrClosePeakPanel(p1: true, p2: false);
		}
	}

	private void PlayerCardBadgeChangeUIController_OnItemClicked(PlayerCardBadgeChangeItemUIController p1)
	{
		if (m_currSelectedBadgeItem != null)
		{
			m_currSelectedBadgeItem.SetSelected(p1: false);
		}
		m_currSelectedBadgeItem = p1;
		if (m_currSelectedBadgeItem != null)
		{
			m_currSelectedBadgeItem.SetSelected(p1: true);
		}
		m_badgeChangeController.UpdateBadgeInfo(m_currSelectedBadgeItem, m_currSelectedEquipBadgeItem.Index);
	}

	private void PlayerCardBadgeChangeUIController_OnEquipClicked()
	{
		if (m_cardInfo.CardInfo.EquipBadges.Count <= m_currSelectedEquipBadgeItem.Index)
		{
			return;
		}
		if (m_currSelectedBadgeItem == null)
		{
			Debug.LogError("PlayerCardUITask PlayerCardBadgeChangeUIController_OnEquipClicked Wrong, m_currSelectedBadgeItem is Null");
			return;
		}
		if (m_currSelectedEquipBadgeItem == null)
		{
			Debug.LogError("PlayerCardUITask PlayerCardBadgeChangeUIController_OnEquipClicked Wrong, m_currSelectedEquipBadgeItem is Null");
			return;
		}
		int index = m_currSelectedEquipBadgeItem.Index;
		int badgeId = m_currSelectedBadgeItem.BadgeInfo.ID;
		m_cardInfo.CardInfo.EquipBadges.FindIndex((KeyValuePair<int, DateTime> keyValuePair) => keyValuePair.Key == badgeId);
		int key = m_cardInfo.CardInfo.EquipBadges.get_Item(index).Key;
		Action<Task> p = (Task task) =>
		{
			BusinessCardChangeBadgeNetTask businessCardChangeBadgeNetTask = task as BusinessCardChangeBadgeNetTask;
			if (businessCardChangeBadgeNetTask.Result == 0)
			{
				m_cardInfo = GameStaticVar.gamePlayer._0024HzD();
				m_badgeChangeController.UpdateEquipItemState(m_cardInfo.CardInfo.EquipBadges);
				m_badgeChangeController.UpdateBadgeInfo(m_currSelectedBadgeItem, m_currSelectedEquipBadgeItem.Index);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(businessCardChangeBadgeNetTask.Result);
			}
		};
		if (key == badgeId)
		{
			SendChangeNetTask(0, index, p);
		}
		else
		{
			SendChangeNetTask(badgeId, index, p);
		}
	}

	private void SendChangeNetTask(int p1, int p2, Action<Task> p3)
	{
		int p4 = 0;
		if (GameStaticVar.gamePlayer._0024kID(p1, p2, out p4))
		{
			BusinessCardChangeBadgeNetTask businessCardChangeBadgeNetTask = new BusinessCardChangeBadgeNetTask(p2, p1);
			businessCardChangeBadgeNetTask.EventOnStop += (Task obj) =>
			{
				if (p3 != null)
				{
					p3(obj);
				}
			};
			businessCardChangeBadgeNetTask.Start();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p4);
		}
	}

	private void InitDataFromIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_cardInfo = p1.GetClassParam<BusinessCard>("BusinessCard");
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}
}
