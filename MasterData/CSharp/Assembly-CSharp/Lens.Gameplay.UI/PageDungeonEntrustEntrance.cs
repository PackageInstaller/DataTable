using System;
using System.Collections.Generic;
using System.Threading;
using AK.Wwise;
using Assets.Scripts.Gameplay.UI;
using Azur.Gameplay;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Timeline;
using Azur.Gameplay.UI;
using Azur.Perf;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageDungeonEntrustEntrance")]
public class PageDungeonEntrustEntrance : Page, ICheckable, IEscSystem, IUISystem, ITopBarRefreshable
{
	protected const string ON_SELECT_TAB = "on_select_tab";

	protected const string DYNAMIC_ENTRANCE_CONTENT = "dynamic_entrance_content";

	protected const string SELECTED_TAB = "selected_tab";

	protected const string ACTIVE_TAB = "active_tab";

	protected const string INTERACTABLE_PAGE = "interactable_page";

	protected const string SELECTED_ID = "selected_id";

	protected const string ACTIVE_TAB_BG = "active_tab_bg";

	protected LTabGroupBinderWrap<UnityAction<int>> m_onSelectTab;

	protected LTabGroupBinderWrapInt m_selectedTab;

	protected GameObjectBinderWrapBool m_activeTab;

	protected CanvasGroupBinderWrapBool m_interactablePage;

	protected LTabGroupBinderWrapInt m_selectedId;

	protected GameObjectBinderWrapBool m_activeTabBg;

	protected const string TRAN_TIMELINE = "tran_timeline";

	protected const string LIST_TAB = "list_tab";

	protected const string TIMELINE_SIGNAL_RECEIVER = "timelineSignalReceiver";

	protected RectTransform m_tranTimeline;

	protected LList m_listTab;

	protected TimelineSignalListener m_timelineSignalReceiver;

	private const string AREA_ENTRUST_MODUEL_KEY = "ModuleDungeonEntrustAreaEntrust";

	private const string AREA_ENTRUST_MODULE_ASSET_NAME = "UI/Pages/DungeonEntrust/moduleDungeonEntrustEntranceAreaEntrust";

	private const string CHALLENGE_MODULE_KEY = "ModuleDungeonEntrustChallenge";

	private const string CHALLENGE_MODULE_ASSET_NAME = "UI/Pages/DungeonEntrust/moduleDungeonEntrustEntranceChallenge";

	private const string MULTIPLAYER_MODULE_KEY = "ModuleDungeonEntrustMultiplayer";

	private const string MULTIPLAYER_MODULE_ASSET_NAME = "UI/Pages/DungeonEntrust/moduleDungeonEntrustEntranceMultiplayer";

	private const string TAB_CHANGE_AUDIO_KEY = "Play_SFX_System_UI_General_Tab_Click_L1";

	private const string TIMELINE_SIGNAL_SHOW = "Show";

	private const string TIMELINE_SIGNAL_HIDE = "Hide";

	private const float NONE_STATE_TIME = 1.5f;

	private PageDungeonEntrustEntranceParam m_param;

	private int m_curTabId = -1;

	private int m_preTabId = -1;

	private List<int> m_tabIdList;

	private TableComponent<CellDungeonEntrustEntranceTab> m_entranceTabCom;

	private LDynamicModule m_entranceDynamicModule;

	private ModuleDungeonEntrustEntranceBase m_curEntrance;

	private TDDungeonEntrustArea m_areaConfig;

	private Dictionary<int, string> m_entranceImgDic;

	private CancellationTokenSource m_openAnimCts;

	private CancellationTokenSource m_enterOtherPageCts;

	private DungeonEntrustTimeline m_timelineContextService;

	private CinemachineBrain m_cameraCutBrain;

	private bool m_isFirstInit;

	private bool m_isTimelineLoading;

	private bool m_timelienLoaded;

	private bool m_replayTimelineOnShow;

	private int m_coverCleanLv = 1;

	private EDungeonEntrustPageState m_pageState;

	private bool m_isFromOtherPage;

	private bool m_shouldSampleToLastFrame;

	private Dictionary<string, string> m_audioNameDic;

	private bool m_openOtherPage;

	private bool m_isRedirectingToMultipleTeam;

	private Action<Action<bool>> m_enterAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranTimeline = bind.GetComponent<RectTransform>("tran_timeline");
		m_listTab = bind.GetComponent<LList>("list_tab");
		m_timelineSignalReceiver = bind.GetComponent<TimelineSignalListener>("timelineSignalReceiver");
		m_onSelectTab = new LTabGroupBinderWrap<UnityAction<int>>("on_select_tab", bind);
		m_selectedTab = new LTabGroupBinderWrapInt("selected_tab", bind);
		m_activeTab = new GameObjectBinderWrapBool("active_tab", bind);
		m_interactablePage = new CanvasGroupBinderWrapBool("interactable_page", bind);
		m_selectedId = new LTabGroupBinderWrapInt("selected_id", bind);
		m_activeTabBg = new GameObjectBinderWrapBool("active_tab_bg", bind);
	}

	public static bool DungeonEntrustCheck(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		int condId = AzurWorld.ConditionMgr.CreateCond(new List<int> { 70001 }, null);
		if (!AzurWorld.ConditionMgr.CheckCond(condId))
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
			if (cond != null)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", cond.ShowMsg(), isChangeSceneClear: true);
			}
			AzurWorld.ConditionMgr.Free(condId);
			return false;
		}
		AzurWorld.ConditionMgr.Free(condId);
		if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Dungeon, isRefuseReq: true))
		{
			return false;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(173))
		{
			return false;
		}
		return true;
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (BattleManager.IsInBossBattle())
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_cannot_goscene3"));
			return false;
		}
		if (options is PageDungeonEntrustEntranceParam { chekcGuid: not false })
		{
			if (UIManager.GetTopPage(EUIGroup.Stack).name != "pageMainCity")
			{
				return false;
			}
			if (LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
			{
				return false;
			}
		}
		if (UIManager.IsPageOpeningOrOpened("pagePhoto"))
		{
			return false;
		}
		bool flag = DungeonEntrustCheck(options);
		if (flag)
		{
			TDDungeonEntrustArea dataByWorldCityId = TDDungeonEntrustAreaTable.GetDataByWorldCityId(AzurWorld.proxyCenter.curWorldId);
			if (dataByWorldCityId != null && dataByWorldCityId.cutInType > 0)
			{
				UIManager.OpenCutin(dataByWorldCityId.cutInType);
				return flag;
			}
			UIManager.OpenCutin(5);
		}
		return flag;
	}

	public override void OnPreOpen()
	{
		m_coverCleanLv = MemoryCachePolicy.sceneCoverCleanLv;
		if (m_coverCleanLv < 1)
		{
			m_coverCleanLv = 1;
		}
		_InitDynamicModule();
		_InitTabList();
		if (m_openOtherPage)
		{
			UIManager.CloseCutin();
		}
		else
		{
			_InitScene();
		}
		UISceneManager.SetUISceneEntryType(EUISceneType.DungeonEntrustEntrance);
	}

	public override void Created()
	{
		m_entranceTabCom = AddComponent<TableComponent<CellDungeonEntrustEntranceTab>>();
		m_onSelectTab.Add = _OnSelectedTabGroup;
		LList listTab = m_listTab;
		listTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listTab.onAddHandler, new Action<GameObject, int, bool>(_OnListAddTab));
		m_timelineSignalReceiver.SetHandler(_OnTimelineSignal);
		m_entranceDynamicModule = bind.Get<LDynamicModule>("dynamic_entrance_content");
		m_isFirstInit = true;
		m_pageState = EDungeonEntrustPageState.InTop;
		_InitArea();
		m_param = options as PageDungeonEntrustEntranceParam;
		m_isRedirectingToMultipleTeam = m_param?.jumpOptions is PageMultipleTeamParams;
		m_openOtherPage = false;
		if (m_param != null)
		{
			m_openOtherPage = true;
			switch (m_param.EntrustType)
			{
			case EDungeonEntrustEntranceType.IntroductoryTraining:
			{
				PageEntrustTaskNewParam pageEntrustTaskNewParam = ClassManager.Get<PageEntrustTaskNewParam>();
				pageEntrustTaskNewParam.OnReset();
				pageEntrustTaskNewParam.SelectType = m_param.SelectType;
				pageEntrustTaskNewParam.TaskId = m_param.TaskId;
				_OpenTargetPage("PageEntrustTaskNew", pageEntrustTaskNewParam);
				break;
			}
			case EDungeonEntrustEntranceType.MainEntrust:
				if (m_param.jumpOptions is PageMainEntrustParam targetOptions)
				{
					_OpenTargetPage<PageMainEntrust>(targetOptions);
				}
				break;
			case EDungeonEntrustEntranceType.WeeklyBoss:
			{
				if (m_param.jumpOptions is PageWeeklyBossEntrustParam targetOptions2)
				{
					_OpenTargetPage<PageDungeonEntrustWeeklyBoss>(targetOptions2);
					break;
				}
				UIOptions jumpOptions = m_param.jumpOptions;
				PageMultipleTeamParams weeklyMultipleTeamParam = jumpOptions as PageMultipleTeamParams;
				if (weeklyMultipleTeamParam == null)
				{
					break;
				}
				AzurWorld.MultiTeamMgr.PreloadMultipleTeamScene();
				PageWeeklyBossEntrustParam weeklyParam = ClassManager.Get<PageWeeklyBossEntrustParam>();
				weeklyParam.OnReset();
				weeklyParam.isOnlyOne = false;
				weeklyParam.isOpenMultiMode = true;
				weeklyParam.blockEscDuringMultipleTeamTransition = true;
				TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(weeklyMultipleTeamParam.configId);
				if (data != null)
				{
					weeklyParam.dungeonGroupId = data.dungeongroup;
				}
				UIManager.Open<PageDungeonEntrustWeeklyBoss>(weeklyParam, (bool success) =>
				{
					if (success)
					{
						_OpenTargetPage<PageMultipleTeam>(weeklyMultipleTeamParam, (bool teamOpenSuccess) =>
						{
							weeklyParam.blockEscDuringMultipleTeamTransition = false;
							_OnMultipleTeamOpenCompleted(teamOpenSuccess);
						});
					}
					else
					{
						weeklyParam.blockEscDuringMultipleTeamTransition = false;
						m_isRedirectingToMultipleTeam = false;
						_OnTargetPageOpenComplete(success: false);
					}
				});
				break;
			}
			case EDungeonEntrustEntranceType.DailyEntrust:
			{
				if (m_param.jumpOptions is PageDungeonMaterialParam targetOptions3)
				{
					_OpenTargetPage<PageDungeonMaterial>(targetOptions3);
					break;
				}
				UIOptions jumpOptions = m_param.jumpOptions;
				PageMultipleTeamParams dailyMultipleTeamParam = jumpOptions as PageMultipleTeamParams;
				if (dailyMultipleTeamParam == null)
				{
					break;
				}
				AzurWorld.MultiTeamMgr.PreloadMultipleTeamScene();
				PageDungeonMaterialParam dailyParam = ClassManager.Get<PageDungeonMaterialParam>();
				dailyParam.OnReset();
				dailyParam.dungeonMaterialId = dailyMultipleTeamParam.configId;
				dailyParam.blockEscDuringMultipleTeamTransition = true;
				UIManager.Open<PageDungeonMaterial>(dailyParam, (bool success) =>
				{
					if (success)
					{
						_OpenTargetPage<PageMultipleTeam>(dailyMultipleTeamParam, (bool teamOpenSuccess) =>
						{
							dailyParam.blockEscDuringMultipleTeamTransition = false;
							_OnMultipleTeamOpenCompleted(teamOpenSuccess);
						});
					}
					else
					{
						dailyParam.blockEscDuringMultipleTeamTransition = false;
						m_isRedirectingToMultipleTeam = false;
						_OnTargetPageOpenComplete(success: false);
					}
				});
				break;
			}
			case EDungeonEntrustEntranceType.CrisisCrusade:
			{
				m_openOtherPage = false;
				m_pageState = EDungeonEntrustPageState.Coexist;
				if (m_param.jumpOptions is PageCrisesConfrontationDetailUIOptions pageCrisesConfrontationDetailUIOptions)
				{
					LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
					luaOptions.table.Set("entrustType", 6);
					if (pageCrisesConfrontationDetailUIOptions.ConfigId != 0)
					{
						luaOptions.table.Set("selectConfigId", pageCrisesConfrontationDetailUIOptions.ConfigId);
					}
					_OpenTargetPage("pageEntrustChallenge", luaOptions);
					break;
				}
				UIOptions jumpOptions = m_param.jumpOptions;
				PageMultipleTeamParams crisisMultipleTeamParam = jumpOptions as PageMultipleTeamParams;
				if (crisisMultipleTeamParam == null)
				{
					break;
				}
				AzurWorld.MultiTeamMgr.PreloadMultipleTeamScene();
				LuaUIOptions op = UIManager.luaMiddleware.GetLuaOptions();
				op.table.Set("entrustType", 6);
				if (crisisMultipleTeamParam.configId != 0)
				{
					op.table.Set("selectConfigId", crisisMultipleTeamParam.configId);
				}
				op.table.Set("blockEscDuringMultipleTeamTransition", value: true);
				bool challengePageOpened = false;
				bool crisisTaskListReady = false;
				bool multipleTeamOpenRequested = false;
				op.table.Set<string, Action>("multiCoopTaskListReadyCallback", () =>
				{
					crisisTaskListReady = true;
					TryOpenMultipleTeam();
				});
				UIManager.Open("pageEntrustChallenge", op, (bool success) =>
				{
					if (success)
					{
						challengePageOpened = true;
						TryOpenMultipleTeam();
					}
					else
					{
						m_isRedirectingToMultipleTeam = false;
						op.table.Set("blockEscDuringMultipleTeamTransition", value: false);
						_OnTargetPageOpenComplete(success: false);
					}
				});
				break;
			}
			default:
				m_openOtherPage = false;
				break;
			}
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			int num = 0;
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable == null)
			{
				return;
			}
			if (luaTable.ContainsKey(1))
			{
				num = luaTable.Get<int>(1);
			}
			if (num == 10)
			{
				m_pageState = EDungeonEntrustPageState.Coexist;
				LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions2.table.Set("entrustType", 6);
				if (luaTable.ContainsKey(2))
				{
					luaOptions2.table.Set("selectDiff", luaTable.Get<int>(2));
				}
				if (luaTable.ContainsKey(3))
				{
					luaOptions2.table.Set("selectConfigId", luaTable.Get<int>(3));
				}
				_OpenTargetPage("pageEntrustChallenge", luaOptions2);
			}
		}
		EventAdapter<EMultiTeamEvents>.instance.RegisterEvent(EMultiTeamEvents.MultiFormationOpen, _OnEventFormationOpen);
	}

	private void OpenBlackMask()
	{
		LuaShitManager.L_FormationStore.DoAction("OpenBlackMask");
	}

	public override void OnClose()
	{
		_RemoveCameraCut();
		if (AzurWorld.playerMgr != null && AzurWorld.playerMgr.myPlayerUnitAdapter != null)
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.pause = false;
		}
		m_onSelectTab.Remove = _OnSelectedTabGroup;
		LList listTab = m_listTab;
		listTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listTab.onAddHandler, new Action<GameObject, int, bool>(_OnListAddTab));
		_DestroyScene();
		m_openAnimCts?.Cancel();
		m_openAnimCts?.Dispose();
		m_openAnimCts = null;
		m_enterOtherPageCts?.Cancel();
		m_enterOtherPageCts?.Dispose();
		m_enterOtherPageCts = null;
		m_enterAction = null;
		EventAdapter<EMultiTeamEvents>.instance.UnregisterEvent(EMultiTeamEvents.MultiFormationOpen, _OnEventFormationOpen);
		base.OnClose();
	}

	public override void OnHide()
	{
		_RemoveCameraCut();
		_HideTimeline();
		base.OnHide();
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage.name == name)
		{
			if (m_isFromOtherPage)
			{
				m_openOtherPage = false;
			}
			m_pageState = EDungeonEntrustPageState.InTop;
			_RefreshInteractable(interactable: true);
			if (m_timelienLoaded && m_isFromOtherPage)
			{
				_ApplyCameraCut();
				_PlayTimeline("Main");
				_PlayOpenAnimDelay().Forget();
			}
			if (isShowed && !m_timelienLoaded)
			{
				_InitScene();
			}
			m_isFromOtherPage = false;
		}
		else if (UIManager.GetPageConfig(topPage.name).mode == EUIMode.Coexist)
		{
			m_pageState = EDungeonEntrustPageState.Coexist;
			if (topPage.name == "pageEntrustChallenge")
			{
				m_isFromOtherPage = true;
				_EnterOtherPage();
			}
		}
		else
		{
			m_isFromOtherPage = true;
			_EnterOtherPage();
			m_pageState = EDungeonEntrustPageState.Hide;
			needCutback = true;
			if (topPage.name == "PageShopUI" || topPage.name == "pagePlayerCard")
			{
				_HideTimeline();
			}
			else if (topLv >= m_coverCleanLv)
			{
				_DestroyScene();
			}
			else
			{
				_HideTimeline();
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		AzurWorld.DungeonEntrustManager.RefreshAllMainStoryUnlockRedDot();
		if (!m_openOtherPage)
		{
			_ApplyCameraCut();
			if (!m_timelienLoaded && m_pageState != EDungeonEntrustPageState.Hide)
			{
				_InitScene();
			}
			else if (m_timelienLoaded && m_timelineContextService != null)
			{
				UIManager.CloseCutin();
			}
			bool replayTimelineOnShow = m_replayTimelineOnShow;
			m_replayTimelineOnShow = false;
			m_timelineContextService?.SetVisible(visible: true, replayTimelineOnShow);
			UISceneManager.SetSceneVisible();
			UISceneManager.SetUISceneEntryType(EUISceneType.DungeonEntrustEntrance);
			if (!m_openOtherPage)
			{
				_OpenAccessoryBagAfterRestore();
			}
		}
	}

	private void _ApplyCameraCut()
	{
		if (m_cameraCutBrain == null)
		{
			m_cameraCutBrain = CameraManager.GetMainCameraBrain();
			m_cameraCutBrain.m_CameraActivatedEvent.AddListener(_OnCameraActivated);
		}
		_CutActiveCameraBlend();
	}

	private void _OnCameraActivated(ICinemachineCamera activeCamera, ICinemachineCamera previousCamera)
	{
		_CutActiveCameraBlend();
	}

	private void _CutActiveCameraBlend()
	{
		CinemachineBlend activeBlend = m_cameraCutBrain.ActiveBlend;
		if (activeBlend != null)
		{
			activeBlend.Duration = 0f;
			m_cameraCutBrain.ActiveBlend = null;
		}
	}

	private void _RemoveCameraCut()
	{
		if (!(m_cameraCutBrain == null))
		{
			m_cameraCutBrain.m_CameraActivatedEvent.RemoveListener(_OnCameraActivated);
			m_cameraCutBrain = null;
		}
	}

	private void _OnTargetPageOpenComplete(bool success)
	{
		if (!success)
		{
			m_openOtherPage = false;
			if (isShowed && m_pageState == EDungeonEntrustPageState.InTop && UIManager.GetTopPage(EUIGroup.Stack)?.name == name)
			{
				_InitScene();
			}
		}
		else
		{
			_OpenAccessoryBagAfterRestore();
		}
	}

	private void _OpenTargetPage<TPage>(UIOptions targetOptions, Action<bool> onOpenComplete = null) where TPage : Page
	{
		bool shouldOpenAccessoryBag = m_param != null && m_param.openAccessoryBagAfterRestore;
		m_openOtherPage = true;
		UIManager.Open<TPage>(targetOptions, (bool success) =>
		{
			if (!success | shouldOpenAccessoryBag)
			{
				_OnTargetPageOpenComplete(success);
			}
			onOpenComplete?.Invoke(success);
		});
	}

	private void _OnMultipleTeamOpenCompleted(bool success)
	{
		m_isRedirectingToMultipleTeam = false;
	}

	private void _OpenTargetPage(string pageName, UIOptions targetOptions)
	{
		UIManager.Open(pageName, targetOptions, _OnTargetPageOpenComplete);
	}

	private void _OpenAccessoryBagAfterRestore()
	{
		if (m_param != null && m_param.openAccessoryBagAfterRestore)
		{
			m_param.openAccessoryBagAfterRestore = false;
			PageBagOptions pageBagOptions = ClassManager.Get<PageBagOptions>();
			pageBagOptions.jumpType = 2;
			UIManager.Open("pageBag", pageBagOptions);
		}
	}

	public void OnEsc()
	{
		if (m_isRedirectingToMultipleTeam || !m_interactablePage.Value)
		{
			return;
		}
		if (AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
		{
			if (AzurWorld.playerMgr != null && AzurWorld.playerMgr.myPlayerUnitAdapter != null)
			{
				AzurWorld.playerMgr.myPlayerUnitAdapter.pause = false;
			}
			AzurWorld.playerMgr.myPlayerUnitAdapter?.ResumePlayerUnit(null, isForce: true, isSyncLoad: true);
			UIManager.Close(name);
		}
		else
		{
			OpenBlackMask();
		}
	}

	private void _InitTabList()
	{
		m_tabIdList = new List<int>();
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, TDDungeonEntrustToggle> item in TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>.GetInstance())
		{
			if (m_param != null && item.Key == m_param.selectTab)
			{
				num = num2;
			}
			m_tabIdList.Add(item.Key);
			num2++;
		}
		_RefreshTabList();
		m_selectedTab.Value = num;
		_OnSelectedTabGroup(num);
	}

	private void _InitDynamicModule()
	{
		m_entranceDynamicModule.AddToggleModuleDef("ModuleDungeonEntrustAreaEntrust", "UI/Pages/DungeonEntrust/moduleDungeonEntrustEntranceAreaEntrust");
		m_entranceDynamicModule.AddToggleModuleDef("ModuleDungeonEntrustChallenge", "UI/Pages/DungeonEntrust/moduleDungeonEntrustEntranceChallenge");
		m_entranceDynamicModule.AddToggleModuleDef("ModuleDungeonEntrustMultiplayer", "UI/Pages/DungeonEntrust/moduleDungeonEntrustEntranceMultiplayer");
	}

	private void _RefreshTabList()
	{
		m_listTab.totalCount = m_tabIdList.Count;
		m_listTab.ReloadData();
	}

	private void _RefreshEntranceContent()
	{
		int tabId = m_tabIdList.get_Item(m_curTabId);
		bool isLeft = m_curTabId < m_preTabId;
		switch (tabId)
		{
		case 1:
			m_entranceDynamicModule.SetCurrentModuleByKey(this, "ModuleDungeonEntrustAreaEntrust", ELPrefabLoadType.ForceSync, (ModuleDungeonEntrustEntranceAreaEntrust module) =>
			{
				_OnModuleReady(module, tabId, isLeft);
			});
			break;
		case 2:
			m_entranceDynamicModule.SetCurrentModuleByKey(this, "ModuleDungeonEntrustChallenge", ELPrefabLoadType.ForceSync, (ModuleDungeonEntrustEntranceChallenge module) =>
			{
				_OnModuleReady(module, tabId, isLeft);
			});
			break;
		case 3:
			m_entranceDynamicModule.SetCurrentModuleByKey(this, "ModuleDungeonEntrustMultiplayer", ELPrefabLoadType.ForceSync, (ModuleDungeonEntrustEntranceMultiplayer module) =>
			{
				_OnModuleReady(module, tabId, isLeft);
			});
			break;
		}
	}

	private void _EnterOtherPage()
	{
		m_curEntrance?.EnterOtherPage();
		m_activeTab.Value = false;
		m_activeTabBg.Value = false;
	}

	private void _ReturnToEntrancePage()
	{
		m_curEntrance?.ReturnToEntrancePage();
		m_activeTab.Value = true;
		m_activeTabBg.Value = true;
		m_selectedId.Value = m_curTabId;
	}

	private void _PlayCurModuleLifeCycle()
	{
		m_curEntrance?.PlayLifeCycle(EUIStatus.Opened);
	}

	private void _OnListAddTab(GameObject go, int index, bool isAnim)
	{
		CellDungeonEntrustEntranceTab cellDungeonEntrustEntranceTab = m_entranceTabCom.Spawn(go, index);
		m_listTab.SetTableComponent(bAdd: true, index, cellDungeonEntrustEntranceTab);
		cellDungeonEntrustEntranceTab.SetConfigId(m_tabIdList.get_Item(index));
	}

	private void _OnSelectedTabGroup(int tabId)
	{
		if (tabId != m_curTabId)
		{
			m_preTabId = m_curTabId;
			m_curTabId = tabId;
			if (!m_openOtherPage)
			{
				AudioManager.Play("Play_SFX_System_UI_General_Tab_Click_L1");
			}
			_RefreshEntranceContent();
		}
	}

	private void _OnClickEntrance(Action<Action<bool>> enter)
	{
		if (m_enterOtherPageCts == null)
		{
			_RefreshInteractable(interactable: false);
			_PlayTimeline("None");
			_WaitEnterAnim(enter).Forget();
		}
	}

	private string _GetEntranceImgByType(int typeId)
	{
		return m_areaConfig.GetEntranceImg(typeId);
	}

	private void _OnModuleReady(ModuleDungeonEntrustEntranceBase module, int tabId, bool isLeft)
	{
		bool flag = m_curEntrance != null;
		m_curEntrance = module;
		module.SetParam(tabId, _OnClickEntrance, _GetEntranceImgByType);
		if (flag)
		{
			module.PlayTabChange(isLeft);
		}
		if (m_pageState == EDungeonEntrustPageState.Hide)
		{
			m_curEntrance?.EnterOtherPage();
		}
	}

	private void _OnTimelineSignal(string signal)
	{
		if (signal == "Show")
		{
			_PlayCurModuleLifeCycle();
		}
	}

	private async UniTask _WaitEnterAnim(Action<Action<bool>> enter)
	{
		m_enterAction = enter;
		if (m_enterOtherPageCts == null)
		{
			m_enterOtherPageCts = new CancellationTokenSource();
		}
		await UniTask.Delay(m_areaConfig.uiQuitTime, ignoreTimeScale: true, PlayerLoopTiming.FixedUpdate, m_enterOtherPageCts.Token);
		if (bind != null)
		{
			m_enterAction?.Invoke(_OnEnterOpened);
			m_enterOtherPageCts?.Dispose();
			m_enterOtherPageCts = null;
		}
	}

	private void _OnEnterOpened(bool success)
	{
		if (!((bind == null) | success) && m_pageState == EDungeonEntrustPageState.InTop)
		{
			_RefreshInteractable(interactable: true);
			_PlayTimeline("Main");
			_PlayOpenAnimDelay().Forget();
		}
	}

	private void _InitArea()
	{
		m_areaConfig = TDDungeonEntrustAreaTable.GetDataByWorldCityId(AzurWorld.proxyCenter.curWorldId);
		if (m_audioNameDic == null)
		{
			m_audioNameDic = new Dictionary<string, string>();
		}
		m_audioNameDic.Clear();
		string[] array = m_areaConfig.voice.Split("|");
		m_audioNameDic.Add("Main", array[0].Split("#")[1]);
		m_audioNameDic.Add("None", array[1].Split("#")[1]);
	}

	private void _InitScene()
	{
		if (!m_openOtherPage && !m_isTimelineLoading && !m_timelienLoaded)
		{
			_ApplyCameraCut();
			m_replayTimelineOnShow = false;
			if (m_timelineContextService == null)
			{
				m_timelineContextService = AddModule<DungeonEntrustTimeline>(this);
			}
			string scenePath = m_areaConfig.uibackground[0].Replace("UIScene", AppConfigManager.IsMobilePlatform ? "UIScene/Mobile" : "UIScene/Standlone");
			string timelinePath = m_areaConfig.uiperform[0];
			Vector3 position = new Vector3(m_areaConfig.heroposition.get_Item(0), m_areaConfig.heroposition.get_Item(1), m_areaConfig.heroposition.get_Item(2));
			Vector3 rotate = new Vector3(m_areaConfig.herorotation.get_Item(0), m_areaConfig.herorotation.get_Item(1), m_areaConfig.herorotation.get_Item(2));
			float sceneTimeOfDay = GameTime.GetSceneTimeOfDay();
			int num = ((sceneTimeOfDay > 600f && sceneTimeOfDay < 1800f) ? 1200 : 0);
			string text = ((m_pageState == EDungeonEntrustPageState.InTop) ? "Main" : "End");
			m_shouldSampleToLastFrame = m_pageState != EDungeonEntrustPageState.InTop && text == "End";
			m_isTimelineLoading = true;
			m_timelineContextService.InitTimelineLoad(scenePath, timelinePath, text, null, m_areaConfig.heroid, m_isFirstInit, _OnTimelineAllLoaded, position, rotate, num, forceLoop: false);
			UISceneManager.SetSceneVisible();
		}
	}

	private void _OnTimelineAllLoaded(bool success)
	{
		m_isFirstInit = false;
		m_isTimelineLoading = false;
		UIManager.CloseCutin();
		if (m_pageState == EDungeonEntrustPageState.Hide)
		{
			if (success && topLv < m_coverCleanLv)
			{
				m_timelienLoaded = true;
			}
			else
			{
				_DestroyScene();
			}
			return;
		}
		m_timelienLoaded = success;
		if (!success)
		{
			_ReturnToEntrancePage();
			_PlayCurModuleLifeCycle();
		}
		else if (m_shouldSampleToLastFrame)
		{
			m_timelineContextService.SampleToLastFrameAndStop();
			m_shouldSampleToLastFrame = false;
		}
		else if (m_pageState == EDungeonEntrustPageState.InTop)
		{
			_PlayOpenAnimDelay().Forget();
		}
	}

	private async UniTask _PlayOpenAnimDelay()
	{
		_ReturnToEntrancePage();
		int uiShowTime = m_areaConfig.uiShowTime;
		if (uiShowTime > 0)
		{
			m_curEntrance?.InitAnim();
			if (m_openAnimCts == null)
			{
				m_openAnimCts = new CancellationTokenSource();
			}
			await UniTask.Delay(uiShowTime, ignoreTimeScale: false, PlayerLoopTiming.Update, m_openAnimCts.Token);
			if (bind == null)
			{
				return;
			}
			m_openAnimCts?.Dispose();
			m_openAnimCts = null;
		}
		_PlayCurModuleLifeCycle();
	}

	private void _PlayTimeline(string state)
	{
		m_timelineContextService.Play(state);
	}

	private void _HideTimeline()
	{
		m_replayTimelineOnShow = true;
		m_timelineContextService?.SetVisible(visible: false);
	}

	private void _DestroyScene()
	{
		m_timelienLoaded = false;
		m_isTimelineLoading = false;
		m_replayTimelineOnShow = false;
		if (m_timelineContextService != null)
		{
			RemoveModule<DungeonEntrustTimeline>();
			m_timelineContextService = null;
			UISceneManager.SetSceneVisible();
		}
	}

	private void _RefreshInteractable(bool interactable)
	{
		if (bOpen)
		{
			m_interactablePage.Value = interactable;
		}
	}

	private void _OnEventFormationOpen(EMultiTeamEvents events, VarList _)
	{
		_DestroyScene();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnTopBarClose);
	}

	private void OnTopBarClose()
	{
		OnEsc();
	}
}
