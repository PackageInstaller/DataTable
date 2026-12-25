using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class QuickEnterUITask(string p1) : UITask(typeof(QuickEnterUITask).Name)
{
	public enum QuickEnumUIType
	{
		Out,
		In
	}

	private QuickEnterUIController m_mainCtrl;

	public UITaskBase m_belongTask;

	public Action m_goToAction;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "QuickEnterUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/QuickDevelopmentUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "QuickEnterUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.QuickEnterUIController"),
			m_ctrlName = "QuickEnterUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static QuickEnterUITask StartTask()
	{
		UIIntentCustom p = new UIIntentCustom("QuickEnterUITask");
		if (!(UIManager.Instance.StartUITask(p, p2: true) is QuickEnterUITask result))
		{
			Debug.LogError("start QuickEnterUITask error! ");
			return null;
		}
		return result;
	}

	public static void SetBelongUITask(UITaskBase p1, bool p2 = true, Action p3 = null)
	{
		QuickEnterUITask quickEnterUITask = UIUtility.FindUITaskWithType<QuickEnterUITask>();
		if (quickEnterUITask != null)
		{
			quickEnterUITask.m_belongTask = p1;
			quickEnterUITask.m_goToAction = p3;
			if (p2)
			{
				quickEnterUITask.ShowPanelState(p1: true);
			}
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_isInTaskPool = false;
		m_belongTask = null;
		m_goToAction = null;
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		m_belongTask = null;
		m_goToAction = null;
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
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
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as QuickEnterUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_clickArea", OnClickAreaCb);
			m_mainCtrl.SetButtonClickListener("m_mainButton", OnMainCb);
			m_mainCtrl.SetButtonClickListener("m_unionButton", OnUnionCb);
			m_mainCtrl.SetButtonClickListener("m_wangDingButton", OnWangDingCb);
			m_mainCtrl.SetButtonClickListener("m_storeButton", OnStoreCb);
			m_mainCtrl.SetButtonClickListener("m_bagButton", OnBagCb);
			m_mainCtrl.SetButtonClickListener("m_campButton", OnCampCb);
			m_mainCtrl.SetButtonClickListener("m_RButton", OnRCb);
			m_mainCtrl.SetButtonClickListener("m_fettersButton", OnFetterCb);
			m_mainCtrl.SetButtonClickListener("m_summonButton", OnSummonCb);
			m_mainCtrl.SetButtonClickListener("m_heroButton", OnHeroCb);
			m_mainCtrl.SetButtonClickListener("m_riftButton", OnRiftCb);
			m_mainCtrl.SetButtonClickListener("m_unchartButton", OnUnchartedCb);
			m_mainCtrl.SetButtonClickListener("m_arenaButton", OnArenaCb);
			m_mainCtrl.SetButtonClickListener("m_peakArenaButton", OnPeakArenaCb);
			m_mainCtrl.SetButtonClickListener("m_souShenButton", OnSouShenCb);
			m_mainCtrl.SetButtonClickListener("m_oldWorldButton", OnOldWorldClassicClick);
			m_mainCtrl.SetButtonClickListener("m_shiLunXingJiButton", OnGamePlotEntryBtnClick);
			UIUtility.SetLayerProperty(MainLayer, 99);
		}
		RegisterListeners();
	}

	private void RegisterListeners()
	{
		if (m_playerContext != null)
		{
			m_playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
			m_playerContext.EventOnAddNewOperationalActivityNtf += OnAddNewOperationalActivity;
			m_playerContext.EventOnOperationalActivityUpdateNtf += OnUpdateOperationalActivity;
			m_playerContext.GamePlayer._0024sPd(OnRemoveOperationalActivity);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnRegisterListeners();
	}

	private void UnRegisterListeners()
	{
		if (m_playerContext != null)
		{
			m_playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
			m_playerContext.EventOnAddNewOperationalActivityNtf -= OnAddNewOperationalActivity;
			m_playerContext.EventOnOperationalActivityUpdateNtf -= OnUpdateOperationalActivity;
			m_playerContext.GamePlayer._0024SPd(OnRemoveOperationalActivity);
		}
	}

	protected override void UpdateView()
	{
		if ((m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine) && m_isOpeningUI)
		{
			HideRootVisible();
		}
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		m_mainCtrl.ShowView();
		SetBtnEnable(m_mainCtrl.m_fettersButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_riftButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_unchartButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_arenaButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_peakArenaButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_heroButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_heroButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_bagButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_summonButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_storeButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_wangDingButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_unionButton, p2: true);
		SetBtnEnable(m_mainCtrl.m_RButton, p2: true);
		if (m_belongTask != null)
		{
			if (m_belongTask is DestinyUITask || m_belongTask is DestinyUIAchievementTask || m_belongTask is DestinyUISkillTask)
			{
				m_mainCtrl.m_fetterStateCtrl.SetToUIStateExtra("Gray");
				m_mainCtrl.m_fettersButton.enabled = false;
			}
			else if (m_belongTask is RiftUITask)
			{
				SetBtnEnable(m_mainCtrl.m_riftButton, p2: false);
			}
			else if (m_belongTask is UnchartedUITask || m_belongTask is UnchartedDailyUITask || m_belongTask is CaveRaidSelectUITask || m_belongTask is JiuRuTowerUITask || m_belongTask is SoulAbyssUITask)
			{
				SetBtnEnable(m_mainCtrl.m_unchartButton, p2: false);
			}
			else if (m_belongTask is ArenaUITask)
			{
				SetBtnEnable(m_mainCtrl.m_arenaButton, p2: false);
			}
			else if (m_belongTask is PeakArenaUITask)
			{
				SetBtnEnable(m_mainCtrl.m_peakArenaButton, p2: false);
			}
			else if (m_belongTask is CharacterListUITask)
			{
				SetBtnEnable(m_mainCtrl.m_heroButton, p2: false);
			}
			else if (m_belongTask is BagUITask)
			{
				SetBtnEnable(m_mainCtrl.m_bagButton, p2: false);
			}
			else if (m_belongTask is SelectCardUITask)
			{
				SetBtnEnable(m_mainCtrl.m_summonButton, p2: false);
			}
			else if (m_belongTask is StoreUITask)
			{
				SetBtnEnable(m_mainCtrl.m_storeButton, p2: false);
			}
			else if (m_belongTask is ComposeUITask)
			{
				SetBtnEnable(m_mainCtrl.m_wangDingButton, p2: false);
			}
			else if (m_belongTask is GuildUITask)
			{
				SetBtnEnable(m_mainCtrl.m_unionButton, p2: false);
			}
			else if (m_belongTask is DelegateUITask)
			{
				SetBtnEnable(m_mainCtrl.m_RButton, p2: false);
			}
			else if (m_belongTask is SouShenEntryUITask)
			{
				SetBtnEnable(m_mainCtrl.m_souShenButton, p2: false);
			}
		}
	}

	private void SetBtnEnable(Button p1, bool p2)
	{
		if (!(p1 == null))
		{
			CommonUIStateController component = p1.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra(p2 ? "Normal" : "Gray");
			}
			p1.enabled = p2;
		}
	}

	protected override void PostUpdateView()
	{
	}

	public void ShowPanelState(bool p1, Action p2 = null)
	{
		UpdateInfo();
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public void ShowMainBtnAni(bool p1, Action p2 = null, bool p3 = true)
	{
		PlayUIProcess(m_mainCtrl.CreateMainBtnUIProcess(p1), p2: false, (UIProcess uIProcess, bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
		});
	}

	public void HideRootVisible()
	{
		m_mainCtrl.m_clickArea.SetActiveSafely(p2: false);
		m_mainCtrl.m_mainButton.SetActiveSafely(p2: false);
		m_mainCtrl.m_detail.SetActiveSafely(p2: false);
	}

	private void PauseBelongTask()
	{
		if (m_belongTask == null)
		{
			Debug.LogError("In PauseBelongTask");
		}
		else
		{
			m_belongTask.Pause();
		}
	}

	public void StartShowFadeOutLoadingFadeIn(Action p1, FadeStyle p2 = FadeStyle.Black)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(p1, p2);
	}

	private void UITask_OnLoadAllResCompleted(Type p1, string p2)
	{
		UIUtility.UITaskLoadAllResCompleted(p1);
		UIManager.Instance.FindUITaskWithName(p2)?.Pause();
	}

	private void OnGotoAction()
	{
		if (m_goToAction != null)
		{
			m_goToAction();
		}
		m_goToAction = null;
	}

	private UIIntent GetRootIntent()
	{
		if (ActivityCampMapTask.IsActive)
		{
			return ActivityCampMapTask.Instance.m_mapUITask.CurrentIntent;
		}
		if (WorldMapUITask.Instance != null)
		{
			return WorldMapUITask.Instance.CurrentIntent;
		}
		return m_belongTask.CurrentIntent;
	}

	private bool CheckFunctionOpen(GameFunctionType p1, bool p2 = true)
	{
		if (m_belongTask == null)
		{
			Debug.LogError("BelongTask is null !");
			return false;
		}
		return UIUtility.CheckFunctionOpen(p1, p2);
	}

	private bool CheckGuideComplete(int p1, GameFunctionType p2, bool p3 = true)
	{
		if (!Singleton<GuideManager>.Instance.CheckStepGroupComplete(p1, p2: false))
		{
			if (p3)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FriendshipGiving);
			}
			return false;
		}
		return true;
	}

	private void OnClickAreaCb(UIControllerBase p1)
	{
		ShowPanelState(p1: false);
	}

	private void OnMainCb(UIControllerBase p1)
	{
		ShowPanelState(p1: true);
	}

	private void OnUnionCb(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_None) || !GuildUITask.CanOpenGuildPage())
		{
			return;
		}
		HideRootVisible();
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			string belongTaskName = m_belongTask.Name;
			GuildUITask.StartTask(GuildPipelineMask.UpdateLayer, GetRootIntent(), () =>
			{
				UITask_OnLoadAllResCompleted(typeof(GuildUITask), belongTaskName);
			});
		});
	}

	private void OnWangDingCb(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecompose))
		{
			return;
		}
		AudioPlayUtility.PlaySoundIndependently("UI_Menu_WangDingWindow_Show");
		HideRootVisible();
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			string belongTaskName = m_belongTask.Name;
			ComposeUITask.StartTask(GetRootIntent(), () =>
			{
				UITask_OnLoadAllResCompleted(typeof(ComposeUITask), belongTaskName);
			});
		});
	}

	private void OnStoreCb(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_FixedStore))
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Menu_JiaoYiWindow_Show");
			ShowStoreUI();
		}
	}

	public void ShowStoreUI()
	{
		StartShowFadeOutLoadingFadeIn(() =>
		{
			StoreId p = StoreId.StoreId_OldWorldClassic;
			FixedStore fixedStore = m_playerContext.GamePlayer._0024fvD(28);
			if (fixedStore != null)
			{
				foreach (FixedStoreItem item in fixedStore._0024qIb())
				{
					if (StoreGoldPanel.IsShouldShow(item) && !item._0024cIb())
					{
						p = StoreId.StoreId_SpGift;
						break;
					}
				}
			}
			HideRootVisible();
			OnGotoAction();
			string belongTaskName = m_belongTask.Name;
			StoreUITask.StartUITask(p, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(StoreUITask), belongTaskName);
			}, GetRootIntent());
		});
	}

	private void OnCampCb(UIControllerBase p1)
	{
		HideRootVisible();
		m_goToAction = null;
		if (m_belongTask is HomeMainUITask)
		{
			m_belongTask.Stop();
		}
		else
		{
			PauseBelongTask();
		}
		CommonUITask.Instance.EnterCamp();
	}

	private void OnRCb(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_DelegateMission))
		{
			return;
		}
		HideRootVisible();
		string belongTaskName = m_belongTask.Name;
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			DelegateUITask.StartTask(GetRootIntent(), () =>
			{
				UITask_OnLoadAllResCompleted(typeof(DelegateUITask), belongTaskName);
			});
		});
	}

	private void OnFetterCb(UIControllerBase p1)
	{
		if (m_belongTask == null || m_belongTask is DestinyUITask || !CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterStargazingUI))
		{
			return;
		}
		AudioPlayUtility.PlaySoundIndependently("UI_Menu_LieXingWindow_Show");
		HideRootVisible();
		string belongTaskName = m_belongTask.Name;
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			DestinyUITask.StartUITask(GetRootIntent(), () =>
			{
				UITask_OnLoadAllResCompleted(typeof(DestinyUITask), belongTaskName);
			});
		});
	}

	private void OnSummonCb(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterSelect))
		{
			return;
		}
		HideRootVisible();
		string belongTaskName = m_belongTask.Name;
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			SelectCardUITask.StartTask(GetRootIntent(), () =>
			{
				UITask_OnLoadAllResCompleted(typeof(SelectCardUITask), belongTaskName);
			});
		});
	}

	private void OnBagCb(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_None))
		{
			return;
		}
		HideRootVisible();
		string belongTaskName = m_belongTask.Name;
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			BagUITask.StartTask(GetRootIntent(), BagType.BagType_Item, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(BagUITask), belongTaskName);
			});
		});
	}

	private void OnHeroCb(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_None))
		{
			return;
		}
		HideRootVisible();
		string belongTaskName = m_belongTask.Name;
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			CharacterListUITask.StartTask(GetRootIntent(), () =>
			{
				UITask_OnLoadAllResCompleted(typeof(CharacterListUITask), belongTaskName);
			});
		});
	}

	private void OnRiftCb(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_Rift) || !CheckGuideComplete(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_UserGuideIDShizhixi), GameFunctionType.GameFunctionType_Rift))
		{
			return;
		}
		HideRootVisible();
		string belongTaskName = m_belongTask.Name;
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			RiftUITask.StartTask(GetRootIntent(), () =>
			{
				UITask_OnLoadAllResCompleted(typeof(RiftUITask), belongTaskName);
			});
		});
	}

	private void OnUnchartedCb(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_Uncharted))
		{
			return;
		}
		HideRootVisible();
		string belongTaskName = m_belongTask.Name;
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			UnchartedUITask.StartTask(GetRootIntent(), SecretsTopType.SecretsTopType_Unknow, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(UnchartedUITask), belongTaskName);
			});
		});
	}

	private void OnOldRegionCb(UIControllerBase p1)
	{
		if (!JianghuPracticeUtil.IsFuncOpen(p1: true))
		{
			return;
		}
		HideRootVisible();
		string belongTaskName = m_belongTask.Name;
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			JianghuPracticeMainUITask.StartUITask(GetRootIntent(), () =>
			{
				UITask_OnLoadAllResCompleted(typeof(JianghuPracticeMainUITask), belongTaskName);
			});
		});
	}

	private void OnArenaCb(UIControllerBase p1)
	{
		if (!ArenaHelper._0024Neb() || !CheckGuideComplete(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_UserGuideIDHuanjing), GameFunctionType.GameFunctionType_Arena))
		{
			return;
		}
		HideRootVisible();
		string belongTaskName = m_belongTask.Name;
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			ArenaUITask.StartUITask(ArenaPanelType.ArenaMain, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(ArenaUITask), belongTaskName);
			}, GetRootIntent());
		});
	}

	private void OnPeakArenaCb(UIControllerBase p1)
	{
		if (!PeakArenaUtils.IsFuncOpen() || !CheckGuideComplete(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_UserGuideIDHuanjing), GameFunctionType.GameFunctionType_Arena))
		{
			return;
		}
		HideRootVisible();
		string belongTaskName = m_belongTask.Name;
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OnGotoAction();
			PeakArenaUITask.StartUITask(GetRootIntent(), () =>
			{
				UITask_OnLoadAllResCompleted(typeof(PeakArenaUITask), belongTaskName);
			});
		});
	}

	private void OnSouShenCb(UIControllerBase p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SouShenEntry))
		{
			HideRootVisible();
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				PauseBelongTask();
				OnGotoAction();
				SouShenEntryUITask.StartUITask(GetRootIntent());
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		}
	}

	private void OnAppointCb(UIControllerBase p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Appoint))
		{
			AppointUtils.EnterAppointUI(GetRootIntent());
			HideRootVisible();
			PauseBelongTask();
		}
	}

	private void OnOldWorldClassicClick(UIControllerBase p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OldWorldClassicTruly))
		{
			return;
		}
		HideRootVisible();
		string belongTaskName = m_belongTask.Name;
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OldWorldClassicMainUITask.StartTask(GetRootIntent(), () =>
			{
				UITask_OnLoadAllResCompleted(typeof(OldWorldClassicMainUITask), belongTaskName);
			});
		});
	}

	private void OnGamePlotEntryBtnClick(UIControllerBase p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_StorySummaryEntrance))
		{
			return;
		}
		new GamePloEntryNetTask(0).Send((GamePloEntryNetTask gamePloEntryNetTask) =>
		{
			if (gamePloEntryNetTask.Result == 0)
			{
				HideRootVisible();
				GamePlotEntranceUITask.StartUITask(GetRootIntent(), (bool flag) =>
				{
					if (flag)
					{
						PauseBelongTask();
					}
				});
			}
		});
	}

	private void OnDailyRefreshNtf()
	{
		Debug.Log("QuickEnterUITask.OnDailyRefreshNtf");
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateAllMultiDropMarks();
		}
	}

	private void OnAddNewOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024Fke() != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"QuickEnterUITask.OnAddNewOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateAllMultiDropMarks();
			}
		}
	}

	private void OnUpdateOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024Fke() != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"QuickEnterUITask.OnUpdateOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateAllMultiDropMarks();
			}
		}
	}

	private void OnRemoveOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"QuickEnterUITask.OnRemoveOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateAllMultiDropMarks();
			}
		}
	}
}
