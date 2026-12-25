using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public class HallUITask(string p1) : UITask(typeof(HallUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		Refresh_Actor
	}

	private CampTimeLinePlayer m_timeLinePlayer = new CampTimeLinePlayer();

	private HallUIController m_mainCtrl;

	private HallSceneController m_sceneCtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private SouShenGuildHallInfo m_souShenGuildHallInfo;

	private bool m_autoCheckCard;

	private LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HallUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodMainUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "HallUIScene",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/SandCastle01Series/Maps/Camp_HuiGuan_ABS/Camp_HuiGuan.unity"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HallUI",
			m_attachPath = "./",
			m_ctrlName = "HallUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HallUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartMapTask(UIIntent p1, Action p2 = null)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			StartUITask(p1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(HallUITask));
				if (p2 != null)
				{
					p2();
				}
			});
		});
	}

	public static HallUITask StartUITask(UIIntent p1, Action p2 = null, bool p3 = true)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(HallUITask).Name);
		uIIntentReturnable.SetParam("AutoCheckCard", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p2) is HallUITask result))
		{
			Debug.LogError("start HallUITask error! ");
			return null;
		}
		return result;
	}

	public HallCharSlotSetting GetHallSlot(E_HallCharPosType p1, int p2)
	{
		if (m_sceneCtrl != null)
		{
			return m_sceneCtrl.GetHallSlot(p1, p2);
		}
		return null;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.ActivityEntryBase);
		}
		PlayBGM();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		PlayBGM();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		PlayBGM();
		return base.OnNewIntent(p1, p2);
	}

	protected void PlayBGM()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_SouShenHome");
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.ActivityEntryBase);
		}
		base.OnStop();
	}

	public void ShowScene(bool p1)
	{
		if (m_unitySceneLayer != null)
		{
			foreach (GameObject unitySceneRootObj in m_unitySceneLayer.UnitySceneRootObjs)
			{
				unitySceneRootObj.SetActiveSafely(p1);
			}
		}
		if (p1)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_unitySceneLayer.Scene);
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.Tick();
		}
		m_timeLinePlayer.Update(null);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_souShenGuildHallInfo = m_playerContext.GamePlayer._0024DFe();
	}

	protected override void StartLoadStaticRes()
	{
		base.StartLoadStaticRes();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HallUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", OnCoveredButtonClick);
				m_mainCtrl.SetButtonClickListener("m_editCardButton", OnEditorCb);
				m_mainCtrl.SetButtonClickListener("m_catStoreButton", OnStoreCb);
				m_mainCtrl.SetButtonClickListener("m_achievementButton", OnAchCb);
				m_mainCtrl.SetButtonClickListener("m_reviewButton", OnReviewCb);
				m_mainCtrl.SetButtonClickListener("m_chuXingButton", OnChuCb);
				m_mainCtrl.SetButtonClickListener("m_bookButton", OnBookCb);
				m_mainCtrl.SetButtonClickListener("m_pvpButton", OnPvpCb);
			}
			m_mainCtrl.SetBelongTask(this);
			if (m_layerArray.Length > 1)
			{
				m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
				m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<HallSceneController>(m_unitySceneLayer.gameObject);
				m_sceneCtrl.Init(m_unitySceneLayer, m_souShenGuildHallInfo);
				ShowScene(p1: true);
			}
			Singleton<EventManager>.Instance._0024Wob<HallCharSlotSetting>(EventID.Hall_MonsterCharClick, OnActorClick);
			Singleton<EventManager>.Instance._0024wob(EventID.Hall_Rest, OnCharRefresh);
			Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChg);
			m_playerContext.EventShenGuildHallMonsterRefinerFres += OnShenGuildHallMonsterRefinerFres;
			m_playerContext.EventOnSouShenExploreNormalEventFinishAck += PlayerContextOnEventOnSouShenExploreNormalEventFinishAck;
			m_mainCtrl.UpdateTitle();
			UpdateTitlePos(0f);
		}
	}

	private void PlayerContextOnEventOnSouShenExploreNormalEventFinishAck(int p1, int p2, List<BagItem> p3)
	{
		Singleton<TimerManager>.Instance.Start(0.2f, () =>
		{
			if (State == TaskState.Running && m_mainCtrl != null)
			{
				m_mainCtrl.UpdateBtn();
			}
		});
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_playerContext != null)
		{
			m_playerContext.EventShenGuildHallMonsterRefinerFres -= OnShenGuildHallMonsterRefinerFres;
			m_playerContext.EventOnSouShenExploreNormalEventFinishAck -= PlayerContextOnEventOnSouShenExploreNormalEventFinishAck;
		}
		Singleton<EventManager>.Instance._0024zob<HallCharSlotSetting>(EventID.Hall_MonsterCharClick, OnActorClick);
		Singleton<EventManager>.Instance._0024Yob(EventID.Hall_Rest, OnCharRefresh);
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChg);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			WorldMapUtil.HideScene();
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			if (m_autoCheckCard)
			{
				SouShenResolveCardUITask.StartUITask(m_currIntent);
			}
		}
		m_mainCtrl.UpdatePanel(m_souShenGuildHallInfo);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.Refresh_Actor))
		{
			m_sceneCtrl.UpdateGuildInfo(m_souShenGuildHallInfo);
			m_sceneCtrl.UpdateCharacter();
		}
		else
		{
			m_sceneCtrl.RefreshActor();
		}
		m_mainCtrl.UpdateTitle();
		UpdateTitlePos(0f);
		LocalUserConfig.Instance.Data.m_hallTime = m_playerContext.GetCurrServerTime().ToString();
		LocalUserConfig.Instance.Save();
		SouShenUIUtility.UpdateRedPoint();
	}

	protected override void OnLoadStaticResCompleted()
	{
		base.OnLoadStaticResCompleted();
	}

	protected override void PostUpdateView()
	{
		Singleton<SouShenLocalDataManager>.Instance.InHall = false;
	}

	protected void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_autoCheckCard = p1.GetStructParam<bool>("AutoCheckCard");
		}
	}

	public void UpdateTitlePos(float p1)
	{
		if (!(m_sceneCtrl == null) && !(m_sceneCtrl.CampCamera == null))
		{
			m_mainCtrl.UpdateTitle(p1, m_sceneCtrl.CampCamera);
		}
	}

	private void OnActorClick(HallCharSlotSetting p1)
	{
		switch (p1.SlotType)
		{
		case E_HallCharPosType.Rest:
			HallRestUITask.StartUITask(m_currIntent);
			break;
		case E_HallCharPosType.BossChallenge:
			HallBossUITask.StartUITask(m_currIntent);
			break;
		case E_HallCharPosType.FengYaoLu:
			OnFenYangActorClick(p1);
			break;
		case E_HallCharPosType.NPC:
			OnNpcClick(p1);
			break;
		case E_HallCharPosType.DrawCard:
			OnDrawCard();
			break;
		}
	}

	private void OnCharRefresh()
	{
		if (State == TaskState.Running)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.Refresh_Actor);
			StartUpdatePipeLine();
		}
	}

	private void OnShenGuildHallMonsterRefinerFres(List<int> p1)
	{
		if (State == TaskState.Running)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.Refresh_Actor);
			StartUpdatePipeLine();
		}
	}

	private void OnItemChg()
	{
		Debug.LogError("------------------- OnItemChg");
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnDrawCard()
	{
		if (HallUtils.IsDrawCardOpen(p1: true))
		{
			AudioPlayUtility.PlaySoundIndependently("UI_General_EmptyClick_0");
			SouShenDrawCardUITask.StartTask();
		}
	}

	private void OnFenYangActorClick(HallCharSlotSetting p1)
	{
		HallCharActor hallCharActor = p1.HallChrActor as HallCharActor;
		if (!(hallCharActor == null))
		{
			MentorBattlePrepareUITask.StartUITask(hallCharActor.m_refinerInfo.ID, m_currIntent);
		}
	}

	private void OnNpcClick(HallCharSlotSetting p1)
	{
		HallNpcCharActor hallNpcCharActor = p1.HallChrActor as HallNpcCharActor;
		if (!(hallNpcCharActor == null))
		{
			StartMissionNpc(hallNpcCharActor.m_npcInfo.ID);
		}
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		OnReturn();
	}

	private void OnReturn()
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SouShenMapUITask.StopUITask();
			Stop();
			WorldMapUtil.ShowScene();
			ReturnPrevUITask((bool p1) =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	private void OnEditorCb(UIControllerBase p1)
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

	protected void OnStoreCb(UIControllerBase p1)
	{
		if (!HallUtils.IsStoreOpen())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetBtnEnable(m_mainCtrl.m_catStoreButton, p2: false);
			}
		}
		else
		{
			int storeId = HallUtils.GetConstConf().StoreId;
			ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(storeId);
			ActivityStoreExchangeUITask.StartTask(storeId, m_currIntent);
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_SouShenGuildHall, 0);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_SouShenGuildHall, 0, configDataStoreInfo.ActivityID);
		}
	}

	protected void OnAchCb(UIControllerBase p1)
	{
		SouShenAchievementUITask.StartUITask(m_currIntent);
	}

	protected void OnReviewCb(UIControllerBase p1)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SouShen, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShen);
		}
		else
		{
			SouShenReviewUITask.StartUITask(m_currIntent);
		}
	}

	protected void OnChuCb(UIControllerBase p1)
	{
		if (SouShenUIUtility.IsSouShenOpen(p1: true))
		{
			UIIntent p2 = CurrentIntent;
			if (CurrentIntent is UIIntentReturnable)
			{
				p2 = (CurrentIntent as UIIntentReturnable).PrevTaskIntent;
			}
			SouShenUIUtility.EnterLastSouMap(p2, Stop);
		}
	}

	protected void OnPvpCb(UIControllerBase p1)
	{
		SouShenPvPUITask.StartUITask(CurrentIntent);
	}

	protected void OnBookCb(UIControllerBase p1)
	{
		if (SouShenUIUtility.IsSouShenOpen(p1: true))
		{
			if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SouShenMentorVolume, out var _))
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShenMentorVolume);
			}
			else
			{
				MentorVolumeUITask.StartUITask(CurrentIntent);
			}
		}
	}

	public void StartMissionNpc(int p1)
	{
		SouShenMissionNPCCompleteNetTask souShenMissionNPCCompleteNetTask = new SouShenMissionNPCCompleteNetTask(p1);
		souShenMissionNPCCompleteNetTask.EventOnStop += (Task task) =>
		{
			if ((task as SouShenMissionNPCCompleteNetTask).Result == 0)
			{
				ConfigDataSouShenMissionRefinerInfo configDataSouShenMissionRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMissionRefinerInfo(p1);
				if (configDataSouShenMissionRefinerInfo != null && configDataSouShenMissionRefinerInfo.DialogueId != 0)
				{
					DialogUITask.StartDialogUITask(configDataSouShenMissionRefinerInfo.DialogueId, DialogCallType.Normal, (int num) =>
					{
						EnablePipelineStateMask(PipeLineStateMaskType.Refresh_Actor);
						StartUpdatePipeLine();
					});
				}
				else
				{
					EnablePipelineStateMask(PipeLineStateMaskType.Refresh_Actor);
					StartUpdatePipeLine();
				}
			}
		};
		souShenMissionNPCCompleteNetTask.Start();
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}

	public HallSceneController SceneController()
	{
		return m_sceneCtrl;
	}
}
