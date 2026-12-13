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

public class QuickEnterUITask(string _1) : UITask(typeof(QuickEnterUITask).Name)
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
		UIIntentCustom uIIntentCustom = new UIIntentCustom("QuickEnterUITask");
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is QuickEnterUITask result))
		{
			Debug.LogError("start QuickEnterUITask error! ");
			return null;
		}
		return result;
	}

	public static void SetBelongUITask(UITaskBase _1, bool _1 = true, Action _1 = null)
	{
		QuickEnterUITask quickEnterUITask = UIUtility.FindUITaskWithType<QuickEnterUITask>();
		if (quickEnterUITask != null)
		{
			quickEnterUITask.m_belongTask = _1;
			quickEnterUITask.m_goToAction = _1;
			if (_1)
			{
				quickEnterUITask.ShowPanelState(true);
			}
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_isInTaskPool = false;
		m_belongTask = null;
		m_goToAction = null;
		return base.OnStart(_1, _1);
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

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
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
			m_playerContext.GamePlayer._0024nkd(OnRemoveOperationalActivity);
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
			m_playerContext.GamePlayer._0024Nkd(OnRemoveOperationalActivity);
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
		SetBtnEnable(m_mainCtrl.m_fettersButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_riftButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_unchartButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_arenaButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_peakArenaButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_heroButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_heroButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_bagButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_summonButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_storeButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_wangDingButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_unionButton, _1: true);
		SetBtnEnable(m_mainCtrl.m_RButton, _1: true);
		if (m_belongTask != null)
		{
			if (m_belongTask is DestinyUITask || m_belongTask is DestinyUIAchievementTask || m_belongTask is DestinyUISkillTask)
			{
				m_mainCtrl.m_fetterStateCtrl.SetToUIStateExtra("Gray");
				m_mainCtrl.m_fettersButton.enabled = false;
			}
			else if (m_belongTask is RiftUITask)
			{
				SetBtnEnable(m_mainCtrl.m_riftButton, _1: false);
			}
			else if (m_belongTask is UnchartedUITask || m_belongTask is UnchartedDailyUITask || m_belongTask is CaveRaidSelectUITask || m_belongTask is JiuRuTowerUITask || m_belongTask is SoulAbyssUITask)
			{
				SetBtnEnable(m_mainCtrl.m_unchartButton, _1: false);
			}
			else if (m_belongTask is ArenaUITask)
			{
				SetBtnEnable(m_mainCtrl.m_arenaButton, _1: false);
			}
			else if (m_belongTask is PeakArenaUITask)
			{
				SetBtnEnable(m_mainCtrl.m_peakArenaButton, _1: false);
			}
			else if (m_belongTask is CharacterListUITask)
			{
				SetBtnEnable(m_mainCtrl.m_heroButton, _1: false);
			}
			else if (m_belongTask is BagUITask)
			{
				SetBtnEnable(m_mainCtrl.m_bagButton, _1: false);
			}
			else if (m_belongTask is SelectCardUITask)
			{
				SetBtnEnable(m_mainCtrl.m_summonButton, _1: false);
			}
			else if (m_belongTask is StoreUITask)
			{
				SetBtnEnable(m_mainCtrl.m_storeButton, _1: false);
			}
			else if (m_belongTask is ComposeUITask)
			{
				SetBtnEnable(m_mainCtrl.m_wangDingButton, _1: false);
			}
			else if (m_belongTask is GuildUITask)
			{
				SetBtnEnable(m_mainCtrl.m_unionButton, _1: false);
			}
			else if (m_belongTask is DelegateUITask)
			{
				SetBtnEnable(m_mainCtrl.m_RButton, _1: false);
			}
			else if (m_belongTask is SouShenEntryUITask)
			{
				SetBtnEnable(m_mainCtrl.m_souShenButton, _1: false);
			}
		}
	}

	private void SetBtnEnable(Button _1, bool _1)
	{
		if (!(_1 == null))
		{
			CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra(_1 ? "Normal" : "Gray");
			}
			_1.enabled = _1;
		}
	}

	protected override void PostUpdateView()
	{
	}

	public void ShowPanelState(bool _1, Action _1 = null)
	{
		UpdateInfo();
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1), _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void ShowMainBtnAni(bool _1, Action _1 = null, bool _1 = true)
	{
		PlayUIProcess(m_mainCtrl.CreateMainBtnUIProcess(_1), _1: false, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void HideRootVisible()
	{
		m_mainCtrl.m_clickArea.SetActiveSafely(_1: false);
		m_mainCtrl.m_mainButton.SetActiveSafely(_1: false);
		m_mainCtrl.m_detail.SetActiveSafely(_1: false);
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

	public void StartShowFadeOutLoadingFadeIn(Action _1, FadeStyle _1 = FadeStyle.Black)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(_1, _1);
	}

	private void UITask_OnLoadAllResCompleted(Type _1, string _1)
	{
		UIUtility.UITaskLoadAllResCompleted(_1);
		UIManager.Instance.FindUITaskWithName(_1)?.Pause();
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

	private bool CheckFunctionOpen(GameFunctionType _1, bool _1 = true)
	{
		if (m_belongTask == null)
		{
			Debug.LogError("BelongTask is null !");
			return false;
		}
		return UIUtility.CheckFunctionOpen(_1, _1);
	}

	private bool CheckGuideComplete(int _1, GameFunctionType _1, bool _1 = true)
	{
		if (!Singleton<GuideManager>.Instance.CheckStepGroupComplete(_1, _1: false))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FriendshipGiving);
			}
			return false;
		}
		return true;
	}

	private void OnClickAreaCb(UIControllerBase _1)
	{
		ShowPanelState(false);
	}

	private void OnMainCb(UIControllerBase _1)
	{
		ShowPanelState(true);
	}

	private void OnUnionCb(UIControllerBase _1)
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

	private void OnWangDingCb(UIControllerBase _1)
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

	private void OnStoreCb(UIControllerBase _1)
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
			StoreId storeId = StoreId.StoreId_OldWorldClassic;
			FixedStore fixedStore = m_playerContext.GamePlayer._0024nOD(28);
			if (fixedStore != null)
			{
				foreach (FixedStoreItem item in fixedStore._0024Hib())
				{
					if (StoreGoldPanel.IsShouldShow(item) && !item._0024THb())
					{
						storeId = StoreId.StoreId_SpGift;
						break;
					}
				}
			}
			HideRootVisible();
			OnGotoAction();
			string belongTaskName = m_belongTask.Name;
			StoreUITask.StartUITask(storeId, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(StoreUITask), belongTaskName);
			}, GetRootIntent());
		});
	}

	private void OnCampCb(UIControllerBase _1)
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

	private void OnRCb(UIControllerBase _1)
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

	private void OnFetterCb(UIControllerBase _1)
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

	private void OnSummonCb(UIControllerBase _1)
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

	private void OnBagCb(UIControllerBase _1)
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

	private void OnHeroCb(UIControllerBase _1)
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

	private void OnRiftCb(UIControllerBase _1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_Rift) || !CheckGuideComplete(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_UserGuideIDShizhixi), GameFunctionType.GameFunctionType_Rift))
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

	private void OnUnchartedCb(UIControllerBase _1)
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

	private void OnOldRegionCb(UIControllerBase _1)
	{
		if (!JianghuPracticeUtil.IsFuncOpen(_1: true))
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

	private void OnArenaCb(UIControllerBase _1)
	{
		if (!ArenaHelper._0024GDb() || !CheckGuideComplete(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_UserGuideIDHuanjing), GameFunctionType.GameFunctionType_Arena))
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

	private void OnPeakArenaCb(UIControllerBase _1)
	{
		if (!PeakArenaUtils.IsFuncOpen() || !CheckGuideComplete(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_UserGuideIDHuanjing), GameFunctionType.GameFunctionType_Arena))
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

	private void OnSouShenCb(UIControllerBase _1)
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

	private void OnAppointCb(UIControllerBase _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Appoint))
		{
			AppointUtils.EnterAppointUI(GetRootIntent());
			HideRootVisible();
			PauseBelongTask();
		}
	}

	private void OnOldWorldClassicClick(UIControllerBase _1)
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

	private void OnGamePlotEntryBtnClick(UIControllerBase _1)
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

	private void OnAddNewOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024ECe() != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"QuickEnterUITask.OnAddNewOperationalActivity, id: {_1._0024dCe()}, type: MultiDrop");
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateAllMultiDropMarks();
			}
		}
	}

	private void OnUpdateOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024ECe() != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"QuickEnterUITask.OnUpdateOperationalActivity, id: {_1._0024dCe()}, type: MultiDrop");
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateAllMultiDropMarks();
			}
		}
	}

	private void OnRemoveOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"QuickEnterUITask.OnRemoveOperationalActivity, id: {_1._0024dCe()}, type: MultiDrop");
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateAllMultiDropMarks();
			}
		}
	}
}
