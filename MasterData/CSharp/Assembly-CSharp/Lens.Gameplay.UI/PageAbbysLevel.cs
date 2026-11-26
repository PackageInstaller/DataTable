using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysLevel")]
public class PageAbbysLevel : Page, IEscSystem, IUISystem, ITopBarRefreshable, IModuleEventSystem<EAbbys>
{
	protected const string TXT_LEVEL_MODE = "txt_levelMode";

	protected const string TXT_RESET_LAST_TIME = "txt_resetLastTime";

	protected const string TXT_RESET_LAST_TIMENAME = "txt_resetLastTimeName";

	protected const string GO_ROTATION_BOX = "go_rotationBox";

	protected const string IMG_BUFF_ICON = "img_buffIcon";

	protected const string TXT_BUFF_NAME = "txt_buffName";

	protected const string BTN_BUFF_DETAIL = "btn_buffDetail";

	protected const string BTN_EXCHANGE_SHOP = "btn_exchangeShop";

	protected const string BTN_REWARD = "btn_reward";

	protected const string LIST_LEVEL = "list_level";

	protected const string VEL_LEVEL_SCROLL_VIEW = "vel_levelScrollView";

	protected const string TXT_STAR_NUM = "txt_starNum";

	protected const string TABLE_VIEW_CHANGE = "tableView_Change";

	protected const string RECT_LINE = "rect_line";

	protected const string BG_MODE_1 = "bg_mode_1";

	protected const string BG_MODE_2 = "bg_mode_2";

	protected const string BG_MODE_3 = "bg_mode_3";

	protected const string GO_LASTTIME_BOX = "go_lastTimeBox";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevelMode;

	protected LTextMeshProUGUIBinderWrap<string> m_txtResetLastTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtResetLastTimeName;

	protected GameObjectBinderWrapBool m_goRotationBox;

	protected LImageBinderWrap<string> m_imgBuffIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuffName;

	protected LButtonBinderWrap<UnityAction> m_btnBuffDetail;

	protected LButtonBinderWrap<UnityAction> m_btnExchangeShop;

	protected LButtonBinderWrap<UnityAction> m_btnReward;

	protected LTableViewBinderWrapTable m_listLevel;

	protected LTableViewBinderWrapVector2 m_velLevelScrollView;

	protected LTextMeshProUGUIBinderWrap<string> m_txtStarNum;

	protected LTableViewBinderWrap<UnityAction<Vector2>> m_tableViewChange;

	protected RectTransformBinderWrapVector2 m_rectLine;

	protected GameObjectBinderWrapBool m_bgMode1;

	protected GameObjectBinderWrapBool m_bgMode2;

	protected GameObjectBinderWrapBool m_bgMode3;

	protected GameObjectBinderWrapBool m_golastTimeBox;

	private UnityAction<GameObject, int, bool, cellAbbysLevel> m_list_level_cellAbbysLevel_action;

	private TableComponent<cellAbbysLevel> m_list_levelcellAbbysLevelTable;

	protected const string RECT_STAR_REDDOT = "rect_starReddot";

	protected const string RECT_SHOP_REDDOT = "rect_shopReddot";

	protected const string IMG_SURROUNDING = "img_surrounding";

	protected const string TABLE_VIEW_CONTENT = "tableView_content";

	protected RectTransform m_rectStarReddot;

	protected RectTransform m_rectShopReddot;

	protected LImage m_imgSurrounding;

	protected LTableView m_tableViewContent;

	private TimerComponent m_timer;

	private AbbysStore m_abbysStore;

	private AbyssModeType m_mode;

	private List<TDAbbysLevel> m_levelCfgs;

	private string m_lastTimeModel;

	private int moveToIndex;

	private bool m_animInit;

	private const string TIMER_COUNTDOWN = "TIMER_COUNTDOWN";

	private readonly int IMGLINE_POSX = (AppConfigManager.IsPcPlatformForUI ? (-48) : 113);

	private readonly int IMGLINE_POSY = (AppConfigManager.IsPcPlatformForUI ? (-397) : (-319));

	private void AddlistLevelAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellAbbysLevel")
		{
			cellAbbysLevel arg = m_list_levelcellAbbysLevelTable.Spawn(go, index);
			m_list_level_cellAbbysLevel_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectStarReddot = bind.GetComponent<RectTransform>("rect_starReddot");
		m_rectShopReddot = bind.GetComponent<RectTransform>("rect_shopReddot");
		m_imgSurrounding = bind.GetComponent<LImage>("img_surrounding");
		m_tableViewContent = bind.GetComponent<LTableView>("tableView_content");
		m_txtLevelMode = new LTextMeshProUGUIBinderWrap<string>("txt_levelMode", bind);
		m_txtResetLastTime = new LTextMeshProUGUIBinderWrap<string>("txt_resetLastTime", bind);
		m_txtResetLastTimeName = new LTextMeshProUGUIBinderWrap<string>("txt_resetLastTimeName", bind);
		m_goRotationBox = new GameObjectBinderWrapBool("go_rotationBox", bind);
		m_imgBuffIcon = new LImageBinderWrap<string>("img_buffIcon", bind);
		m_txtBuffName = new LTextMeshProUGUIBinderWrap<string>("txt_buffName", bind);
		m_btnBuffDetail = new LButtonBinderWrap<UnityAction>("btn_buffDetail", bind);
		m_btnExchangeShop = new LButtonBinderWrap<UnityAction>("btn_exchangeShop", bind);
		m_btnReward = new LButtonBinderWrap<UnityAction>("btn_reward", bind);
		m_listLevel = new LTableViewBinderWrapTable("list_level", bind);
		m_velLevelScrollView = new LTableViewBinderWrapVector2("vel_levelScrollView", bind);
		m_txtStarNum = new LTextMeshProUGUIBinderWrap<string>("txt_starNum", bind);
		m_tableViewChange = new LTableViewBinderWrap<UnityAction<Vector2>>("tableView_Change", bind);
		m_rectLine = new RectTransformBinderWrapVector2("rect_line", bind);
		m_bgMode1 = new GameObjectBinderWrapBool("bg_mode_1", bind);
		m_bgMode2 = new GameObjectBinderWrapBool("bg_mode_2", bind);
		m_bgMode3 = new GameObjectBinderWrapBool("bg_mode_3", bind);
		m_golastTimeBox = new GameObjectBinderWrapBool("go_lastTimeBox", bind);
		m_list_levelcellAbbysLevelTable = AddComponent<TableComponent<cellAbbysLevel>>();
		m_listLevel.SetOnAddAction(AddlistLevelAction);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterEvents();
		InitUIOptionsData();
		RefreshUI();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshReddot();
		ShowCellUnlockUI();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		InitCellAnim();
	}

	public override void OnHide()
	{
		base.OnHide();
		m_animInit = true;
	}

	public override void OnClose()
	{
		base.OnClose();
		UnRegisterEvents();
		RemoveAllTimers();
	}

	public override void Created()
	{
		InitFields();
		InitUIEvents();
	}

	private void InitUIEvents()
	{
		m_listLevel.Value.cellOnUseDelegate = AddlistLevelAction;
		m_btnBuffDetail.Add = OpenBuffDetail;
		m_btnExchangeShop.Add = OpenExchangeShop;
		m_btnReward.Add = OpenLevelReward;
	}

	private void RegisterEvents()
	{
		AzurWorld.abbysManager.RegisterEvent(EAbbysEvents.LevelInfoUpdate, OnLevelInfoUpdate);
	}

	private void UnRegisterEvents()
	{
		AzurWorld.abbysManager.UnregisterEvent(EAbbysEvents.LevelInfoUpdate, OnLevelInfoUpdate);
	}

	private void RefreshReddot()
	{
		AzurWorld.RedDotMgr.RefreshRedDot($"Abbys_Mode{(int)m_mode}_Star");
	}

	private void OnLevelInfoUpdate(EAbbysEvents id, VarList args)
	{
		Dictionary<int, UIModule> tableComponent = m_listLevel.Value.tableComponent;
		if (tableComponent == null)
		{
			return;
		}
		foreach (KeyValuePair<int, UIModule> item in tableComponent)
		{
			int key = item.Key;
			cellAbbysLevel cellAbbysLevel2 = item.Value as cellAbbysLevel;
			if (m_levelCfgs != null && !(m_levelCfgs.get_Item(key) == null) && cellAbbysLevel2 != null)
			{
				TDAbbysLevel data = m_levelCfgs.get_Item(key);
				AbbysLevelItemData singleLevelInfo = m_abbysStore.AbbysLevelData.GetSingleLevelInfo(m_mode, (uint)data.id);
				cellAbbysLevel2.InitData(data, singleLevelInfo, key, m_abbysStore.AbbysLevelData.levelPlayUnlockAnimDic.get_Item(key), ShowRewardReviewWnd);
			}
		}
	}

	private void OnChangeTableViewValue(Vector2 arg0)
	{
		Vector2 anchoredPosition = m_tableViewContent.content.anchoredPosition;
		m_rectLine.Value = new Vector2(anchoredPosition.x + (float)IMGLINE_POSX, IMGLINE_POSY);
	}

	private void RefreshUI()
	{
		JudgeOpenBuffDetail();
		RefreshLevelBaseInfo();
		RefreshLevelList();
		RefreshStarShow();
	}

	private void InitCellAnim()
	{
		float interval = 0.02f;
		float cellAnimInterval = 0.45f;
		m_timer.AddTimerOnce("LoadCell", (float _) =>
		{
			m_tableViewContent.disableScroll = true;
			IReadOnlyList<LTableViewCell> usingCells = m_listLevel.Value.usingCells;
			int num = 0;
			for (int i = 0; i < usingCells.Count; i++)
			{
				cellAbbysLevel cell = m_list_levelcellAbbysLevelTable.GetCellByObject(usingCells.get_Item(i).gameObject);
				if (cell == null || !cell.GetLevelUnlocked() || cell.GetLocalLevelUnlockAnim())
				{
					if (cell.GetLocalLevelUnlockAnim())
					{
						cell.InitUnlockUI();
					}
					if (usingCells.get_Item(i).id == moveToIndex)
					{
						m_tableViewContent.disableScroll = false;
					}
				}
				else
				{
					TDAbbysLevel tDAbbysLevel = m_levelCfgs.get_Item(cell.Index);
					if (StoreManager.GetStore<AbbysStore>().HasLevelUnlocked(tDAbbysLevel.id))
					{
						m_abbysStore.AbbysLevelData.levelPlayUnlockAnimDic.set_Item(cell.Index, true);
						int num2 = num;
						bool isLastCell = usingCells.get_Item(i).id == moveToIndex;
						m_timer.AddTimerOnce($"PlayLockAnim{num2}", (float __) =>
						{
							cell.OnPlayUnLockAnim();
							if (isLastCell)
							{
								m_tableViewContent.disableScroll = false;
							}
						}, (float)num2 * cellAnimInterval);
						cell.SetLocalLevelUnlockAnim();
						num++;
					}
				}
			}
			for (int num3 = 0; num3 <= moveToIndex; num3++)
			{
				m_abbysStore.AbbysLevelData.levelPlayUnlockAnimDic.set_Item(num3, true);
			}
		}, interval);
	}

	private void ShowCellUnlockUI()
	{
		if (m_animInit)
		{
			IReadOnlyList<LTableViewCell> usingCells = m_listLevel.Value.usingCells;
			for (int i = 0; i < usingCells.Count; i++)
			{
				m_list_levelcellAbbysLevelTable.GetCellByObject(usingCells.get_Item(i).gameObject)?.InitUnlockUI();
			}
		}
	}

	private void InitFields()
	{
		m_timer = AddComponent<TimerComponent>();
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_lastTimeModel = TDWordsTable.GetValue("notice_ui_abyys_2");
	}

	private void InitUIOptionsData()
	{
		if (options != null)
		{
			PageAbbysLevelOptions pageAbbysLevelOptions = options as PageAbbysLevelOptions;
			m_mode = pageAbbysLevelOptions.levelMode;
			m_levelCfgs = m_abbysStore.GetModeLevelList(m_mode);
			AzurWorld.RedDotMgr.BindRedDotRenderer($"Abbys_Mode{(int)m_mode}_Star", m_rectStarReddot.gameObject);
			AzurWorld.RedDotMgr.BindRedDotRenderer("Abbys_AbbysMainShop_ShopEnter", m_rectShopReddot.gameObject);
		}
	}

	private void AddlistLevelAction(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (m_levelCfgs != null && !(m_levelCfgs.get_Item(id) == null))
		{
			cellAbbysLevel cellAbbysLevel2 = m_list_levelcellAbbysLevelTable.Spawn(cell.gameObject, id);
			TDAbbysLevel data = m_levelCfgs.get_Item(id);
			AbbysLevelItemData singleLevelInfo = m_abbysStore.AbbysLevelData.GetSingleLevelInfo(m_mode, (uint)data.id);
			cellAbbysLevel2.InitData(data, singleLevelInfo, id, m_abbysStore.AbbysLevelData.levelPlayUnlockAnimDic.get_Item(id), ShowRewardReviewWnd);
			m_listLevel.Value.SetTableComponent(bAdd: true, id, cellAbbysLevel2);
		}
	}

	private void RefreshLevelBaseInfo()
	{
		AzurWorld.IntegrateMgr.TopBarModule?.SetResourceVisible(isShow: true);
		m_bgMode1.Value = m_mode == AbyssModeType.AbyssModeNewer;
		m_bgMode2.Value = m_mode == AbyssModeType.AbyssModePersistant;
		m_bgMode3.Value = m_mode == AbyssModeType.AbyssModeRotation;
		Color color = m_imgSurrounding.color;
		color.a = ((m_mode == AbyssModeType.AbyssModeRotation) ? 0.66f : 0.4f);
		m_imgSurrounding.color = color;
		TDAbbysMode abbysMode = m_abbysStore.GetAbbysMode(m_mode);
		m_txtLevelMode.Value = abbysMode.name.value;
		bool flag = m_mode == AbyssModeType.AbyssModeRotation;
		m_goRotationBox.Value = flag;
		m_golastTimeBox.Value = flag;
		if (!flag)
		{
			return;
		}
		RefreshRotation();
		TDAbbysTime rotateModeTimeCfg = m_abbysStore.GetRotateModeTimeCfg();
		if (rotateModeTimeCfg != null && rotateModeTimeCfg.id > 0 && rotateModeTimeCfg.buff > 0)
		{
			TDAbbysBuff data = TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetData(rotateModeTimeCfg.buff);
			string value = data.icon[0];
			if (!string.IsNullOrEmpty(value))
			{
				m_imgBuffIcon.Value = value;
			}
			m_txtBuffName.Value = data.name.value;
		}
	}

	private void JudgeOpenBuffDetail()
	{
		if (m_mode != AbyssModeType.AbyssModeRotation)
		{
			return;
		}
		TDAbbysTime rotateModeTimeCfg = m_abbysStore.GetRotateModeTimeCfg();
		if (rotateModeTimeCfg == null || rotateModeTimeCfg.id == 0)
		{
			return;
		}
		if (m_abbysStore.HasRotateViewFlag)
		{
			m_abbysStore.ReqDeregisterRotateFlag();
			List<AbbysLevelItemData> list = m_abbysStore.AbbysLevelData.OnGetModeInfoByModeType(AbyssModeType.AbyssModeRotation);
			if (list.Count != 0)
			{
				TDAbbysLevel data = TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetData((int)list.get_Item(list.Count - 1).levelId);
				string contentTips = string.Format(TDWordsTable.GetData("ui_notice_abbys_tip4").words.value, data.name.value);
				m_timer.AddTimerOnce("OpenUIDelay", (float deltaTime) =>
				{
					UIManager.Open<pageAbbysTips>(new pageAbbysTipsOptions
					{
						title = TDWordsTable.GetData("ui_abbys_burden_reduction_title").words.value,
						content = contentTips
					});
				}, 0.5f);
			}
		}
		else if (!GameUtil.GetLocalBoolValue("HAS_SHOWED_BUFF" + rotateModeTimeCfg.id) && !m_abbysStore.IsBrowsedRoattionMode)
		{
			m_timer.AddTimerOnce("OpenUIDelay", (float deltaTime) =>
			{
				OpenBuffDetail();
			}, 0.5f);
		}
	}

	private void RefreshLevelList()
	{
		if (m_levelCfgs == null || m_levelCfgs.Count == 0)
		{
			return;
		}
		m_listLevel.Count = m_levelCfgs.Count;
		for (int i = 0; i < m_levelCfgs.Count; i++)
		{
			m_abbysStore.AbbysLevelData.levelPlayUnlockAnimDic.set_Item(i, false);
		}
		moveToIndex = 0;
		for (int j = 0; j < m_levelCfgs.Count; j++)
		{
			int id = m_levelCfgs.get_Item(j).id;
			if (!m_abbysStore.HasLevelUnlocked(id))
			{
				break;
			}
			moveToIndex = j;
		}
		m_listLevel.Value.FocusItemIndexLast(moveToIndex);
	}

	private void RefreshStarShow()
	{
		m_txtStarNum.Value = $"{m_abbysStore.OnGetCurrentModeLevelAllStarNum(m_mode)}/{m_abbysStore.OnGetModeAvailableStarNum(m_mode)}";
	}

	private void OpenBuffDetail()
	{
		if (m_mode == AbyssModeType.AbyssModeRotation)
		{
			TDAbbysTime rotateModeTimeCfg = m_abbysStore.GetRotateModeTimeCfg();
			if (!(rotateModeTimeCfg == null) && rotateModeTimeCfg.id != 0)
			{
				int buff = rotateModeTimeCfg.buff;
				UIManager.Open<pageAbbysBuffInfoRotation>(new pageAbbysBuffInfoOption
				{
					buffId = buff
				});
				m_abbysStore.IsBrowsedRoattionMode = true;
				m_abbysStore.RegistRotationReddot();
			}
		}
	}

	private void OpenExchangeShop()
	{
		ShopUIOptions shopUIOptions = ClassManager.Get<ShopUIOptions>();
		shopUIOptions.mainTabId = 5;
		shopUIOptions.sumTabId = 504;
		UIManager.Open<PageShopUI>(shopUIOptions);
	}

	private void OpenLevelReward()
	{
		UIManager.Open("pageAbbysRewardsTip", new PageAbbysRewardsTipOptions
		{
			name = TDWordsTable.GetData("ui_common_rewardlist_title_entrust").words.value,
			abbysMode = m_mode
		});
	}

	public void OnEsc()
	{
		ClosePage();
	}

	public void OnModuleEvent(UIEntity sender, EAbbys eve, BaseModuleEventArgs args = null)
	{
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(ClosePage);
	}

	private void ClosePage()
	{
		UIManager.OpenCutin(1);
		UIManager.Close(name);
	}

	private void RefreshRotation()
	{
		RefreshCountDownTime(0f);
		if (m_timer.FindTimer("TIMER_COUNTDOWN"))
		{
			m_timer.RemoveTimer("TIMER_COUNTDOWN");
		}
		m_timer.AddTimer("TIMER_COUNTDOWN", RefreshCountDownTime, 1f);
	}

	private void RefreshCountDownTime(float deltaTime)
	{
		if (!m_abbysStore.CheckRotationModeIsOpen())
		{
			ClosePage();
			return;
		}
		string rotateModeTimeStr = m_abbysStore.GetRotateModeTimeStr();
		if (!string.IsNullOrEmpty(rotateModeTimeStr))
		{
			m_txtResetLastTime.Value = rotateModeTimeStr;
			m_txtResetLastTimeName.Value = string.Format(m_lastTimeModel, "");
		}
	}

	private void ShowRewardReviewWnd(List<RewardData> rewards, Transform clickTransform, DataConst.RewardState rewardState)
	{
		if (rewards != null && rewards.Count != 0)
		{
			m_velLevelScrollView.Value = Vector2.zero;
			UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
			uITipBubbleParams.prefabPath = "UI/CommonModules/CommonTip/moduleCommonRewardPanel.prefab";
			uITipBubbleParams.moduleType = typeof(ModuleCommonRewardPanel);
			uITipBubbleParams.trans = clickTransform;
			uITipBubbleParams.pointTo = 1;
			uITipBubbleParams.bCanTouch = true;
			uITipBubbleParams.alpha = 1f;
			uITipBubbleParams.borderDistance = new Vector2(12f, 8f);
			uITipBubbleParams.transSize = new Vector2(0f, -10f);
			uITipBubbleParams.posOffset = new Vector3(0f, 20f, 0f);
			uITipBubbleParams.bHideArrow = true;
			ModuleCommonRewardPanelParams moduleCommonRewardPanelParams = ClassManager.Get<ModuleCommonRewardPanelParams>();
			moduleCommonRewardPanelParams.rewardList = rewards;
			moduleCommonRewardPanelParams.closeCallback = CloseRewardShow;
			moduleCommonRewardPanelParams.useCloseBgBtn = true;
			moduleCommonRewardPanelParams.title = TDWordsTable.GetData("ui_common_rewardlist_title_entrust").words.value;
			moduleCommonRewardPanelParams.title_eng_key = "art_rewards";
			moduleCommonRewardPanelParams.rewardState = rewardState;
			uITipBubbleParams.moduleOptions = moduleCommonRewardPanelParams;
			UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
		}
	}

	private void CloseRewardShow()
	{
		UIManager.Close<PageTipBubbleNew>();
	}

	private void RemoveAllTimers()
	{
		m_timer.ClearTimer();
	}
}
