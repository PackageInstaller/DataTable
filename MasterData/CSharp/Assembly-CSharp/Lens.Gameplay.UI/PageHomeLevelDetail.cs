using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeLevelDetail")]
public class PageHomeLevelDetail : Page, IModuleEventSystem<PageHomeLevelDetail.E_Event, int>, IUISystem
{
	public enum E_Event
	{
		SelectLevel
	}

	protected const string HOME_NAME = "HomeName";

	protected const string SCROLL_LIST_UNLOCK_INFO = "scrollList_unlockInfo";

	protected const string LST_REWARD_ITEM = "lstRewardItem";

	protected const string BTN_DDIT_NAME = "btnDditName";

	protected const string CLOSE = "close";

	protected const string TXT_EXP = "txtExp";

	protected const string BTN_LEFT_JUMP_CUR = "btn_leftJumpCur";

	protected const string BTN_RIGHT_JUMP_CUR = "btn_rightJumpCur";

	protected const string BTN_CLOSE = "btn_close";

	protected const string MODULE_EXP_BAR = "moduleExpBar";

	protected LTextMeshProUGUIBinderWrap<string> m_homeName;

	protected LTableViewBinderWrapTable m_scrollListUnlockInfo;

	protected LListBinderModuleWrap<CellBasicItem> m_lstRewardItem;

	protected LButtonBinderWrap<UnityAction> m_btnDditName;

	protected LButtonBinderWrap<UnityAction> m_close;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExp;

	protected LButtonBinderWrap<UnityAction> m_btnLeftJumpCur;

	protected LButtonBinderWrap<UnityAction> m_btnRightJumpCur;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected UIBindingBinderWrap<ModuleLevelExpBar> m_moduleExpBar;

	private UnityAction<GameObject, int, bool, CellHomeLevelUnlockInfo> m_scrollList_unlockInfo_CellHomeLevelUnlockInfo_action;

	private TableComponent<CellHomeLevelUnlockInfo> m_scrollList_unlockInfoCellHomeLevelUnlockInfoTable;

	protected const string ST_CTRL_EXP = "st_ctrlExp";

	protected const string ST_JUMP_CUR_LV_TYPE = "st_jump_cur_lv_type";

	protected const string SCROLL_LIST_LEVEL_INFO = "scrollList_LevelInfo";

	protected LUIStateController m_stCtrlExp;

	protected LUIStateController m_stJumpCurLvType;

	protected LScaleAwareTableView m_scrollListLevelInfo;

	private List<HomeLevelComparedData> m_attrList = new List<HomeLevelComparedData>();

	private TimerComponent m_timer;

	private TableComponent<CellHomeLevel> m_scrollList_LevelInfoCellHomeLevelTable;

	private int selectedCellIndex;

	private bool _inScrollToMove;

	private const int CommonTextBoxTypeRename = 1;

	private const string WORDS_KEY_HOME_LEVEL_EXP = "home_level_exp";

	private const string ANI_REFRESH_PAGE = "anim_homelevel_detail_fresh";

	private const string ANI_ON_CELL_SELECTED = "anim_homelevel_detail_level_slected";

	private bool _unlockAnimation;

	private CellHomeLevel lastClick;

	private static string st_exp_show_type_bar = "st_exp_show_type_bar";

	private static string st_exp_show_type_label = "st_exp_show_type_label";

	private static string st_exp_show_type_hide = "st_exp_show_type_hide";

	private static string st_jump_cur_lv_type_left = "st_jump_cur_lv_type_left";

	private static string st_jump_cur_lv_type_right = "st_jump_cur_lv_type_right";

	private static string st_jump_cur_lv_type_hide = "st_jump_cur_lv_type_hide";

	private int selectedDataIndex => selectedCellIndex;

	private int selectedLevel => selectedDataIndex + 1;

	private int curHomeLevel => (int)StoreManager.GetStore<HomeStore>().LevelModule.GetCurHomeLevel();

	private int curHomeLevelExp => (int)StoreManager.GetStore<HomeStore>().LevelModule.GetCurHomeLevelExp();

	private void AddscrollListUnlockInfoAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellHomeLevelInfo")
		{
			CellHomeLevelUnlockInfo arg = m_scrollList_unlockInfoCellHomeLevelUnlockInfoTable.Spawn(go, index);
			m_scrollList_unlockInfo_CellHomeLevelUnlockInfo_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_stCtrlExp = bind.GetComponent<LUIStateController>("st_ctrlExp");
		m_stJumpCurLvType = bind.GetComponent<LUIStateController>("st_jump_cur_lv_type");
		m_scrollListLevelInfo = bind.GetComponent<LScaleAwareTableView>("scrollList_LevelInfo");
		m_homeName = new LTextMeshProUGUIBinderWrap<string>("HomeName", bind);
		m_scrollListUnlockInfo = new LTableViewBinderWrapTable("scrollList_unlockInfo", bind);
		m_lstRewardItem = new LListBinderModuleWrap<CellBasicItem>("lstRewardItem", bind, this);
		m_btnDditName = new LButtonBinderWrap<UnityAction>("btnDditName", bind);
		m_close = new LButtonBinderWrap<UnityAction>("close", bind);
		m_txtExp = new LTextMeshProUGUIBinderWrap<string>("txtExp", bind);
		m_btnLeftJumpCur = new LButtonBinderWrap<UnityAction>("btn_leftJumpCur", bind);
		m_btnRightJumpCur = new LButtonBinderWrap<UnityAction>("btn_rightJumpCur", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_moduleExpBar = new UIBindingBinderWrap<ModuleLevelExpBar>("moduleExpBar", bind, this);
		m_scrollList_unlockInfoCellHomeLevelUnlockInfoTable = AddComponent<TableComponent<CellHomeLevelUnlockInfo>>();
		m_scrollListUnlockInfo.SetOnAddAction(AddscrollListUnlockInfoAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_lstRewardItem.Dispose();
		m_moduleExpBar.Dispose();
	}

	public override void Created()
	{
		int num = ((curHomeLevel != 0) ? (curHomeLevel - 1) : 0);
		selectedCellIndex = num;
		m_scrollList_LevelInfoCellHomeLevelTable = AddComponent<TableComponent<CellHomeLevel>>();
		m_scrollListLevelInfo.cellOnUseDelegate = OnAdd_ScrollHomeLevel;
		m_scrollList_unlockInfo_CellHomeLevelUnlockInfo_action = (UnityAction<GameObject, int, bool, CellHomeLevelUnlockInfo>)Delegate.Combine(m_scrollList_unlockInfo_CellHomeLevelUnlockInfo_action, new UnityAction<GameObject, int, bool, CellHomeLevelUnlockInfo>(OnAdd_ScrollHomeLevelUnlockInfo));
		m_lstRewardItem.SetOnAddAction(OnAdd_ListRewardItem);
		m_btnDditName.Add = OnEditHomeNameBtnClick;
		m_close.Add = OnCloseSelf;
		m_btnClose.Add = OnCloseSelf;
		m_btnLeftJumpCur.Add = OnShowCurrentLevelBtnClick;
		m_btnRightJumpCur.Add = OnShowCurrentLevelBtnClick;
		m_scrollListLevelInfo.snapAction = OnSnap;
		m_scrollListLevelInfo.scrollSensitivity = 0f;
		int count = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().count;
		m_scrollListLevelInfo.totalCount = count;
		m_scrollListLevelInfo.ReloadData();
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		UpdateHomeName();
		m_scrollListLevelInfo.ScrollToCellImmediate(selectedCellIndex, LScrollRect.SnapAlign.Center);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeNameChanged, OnEvent_RefreshHomeName);
		_unlockAnimation = true;
		LScaleAwareTableView scrollListLevelInfo = m_scrollListLevelInfo;
		scrollListLevelInfo.rectOnBeginDrag = (Action)Delegate.Combine(scrollListLevelInfo.rectOnBeginDrag, new Action(OnScrollListLevelDragBegin));
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L1, OnGamepadPrevLevel);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R1, OnGamepadNextLevel);
	}

	public override void OnShow()
	{
		base.OnShow();
		m_scrollListLevelInfo.ScrollToCellImmediate(selectedCellIndex, LScrollRect.SnapAlign.Center);
	}

	public override void OnClose()
	{
		base.OnClose();
		UIManager.RecoverMainCityPage();
		LScaleAwareTableView scrollListLevelInfo = m_scrollListLevelInfo;
		scrollListLevelInfo.rectOnBeginDrag = (Action)Delegate.Remove(scrollListLevelInfo.rectOnBeginDrag, new Action(OnScrollListLevelDragBegin));
		m_scrollListUnlockInfo.Dispose();
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeNameChanged, OnEvent_RefreshHomeName);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L1, OnGamepadPrevLevel);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R1, OnGamepadNextLevel);
		m_scrollList_LevelInfoCellHomeLevelTable.Clear();
		m_scrollList_unlockInfo_CellHomeLevelUnlockInfo_action = null;
		m_timer.ClearTimer();
	}

	private void OnAdd_ScrollHomeLevel(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject gameObject = cell.gameObject;
		Transform transform = gameObject.transform.Find("Root");
		int count = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().count;
		if (id >= count)
		{
			transform.SetActive(_active: false);
			return;
		}
		transform.SetActive(_active: true);
		CellHomeLevel cellHomeLevel = m_scrollList_LevelInfoCellHomeLevelTable.Spawn(gameObject, id);
		cellHomeLevel.Select();
		cellHomeLevel.SetDataByIndex(id, allowGray: true);
		if (id == selectedCellIndex && !_inScrollToMove)
		{
			UpdateByIndex(selectedDataIndex);
		}
	}

	private void OnSnap(int startIndex)
	{
		startIndex = Math.Clamp(startIndex, 0, TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().count - 1);
		m_scrollList_LevelInfoCellHomeLevelTable.GetCellByIndex(startIndex).PlaySelectAnimation("anim_homelevel_detail_level_slected");
		if (!_inScrollToMove)
		{
			if (selectedCellIndex != startIndex)
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_QiboHouse_House_Click");
			}
			selectedCellIndex = startIndex;
			UpdateDefault();
		}
	}

	private void OnAdd_ScrollHomeLevelUnlockInfo(GameObject go, int index, bool isAn, CellHomeLevelUnlockInfo cell)
	{
		if (m_attrList.Count <= index)
		{
			cell.SetData(null, _unlockAnimation);
		}
		else
		{
			cell.SetData(m_attrList.get_Item(index), _unlockAnimation);
		}
	}

	private void OnAdd_ListRewardItem(GameObject go, int index, bool isAn, CellBasicItem type)
	{
		List<RewardData> rewardDataByLevel = HomeLevelUtil.GetRewardDataByLevel(selectedLevel);
		if (rewardDataByLevel.Count <= index)
		{
			go.SetActive(value: false);
			return;
		}
		go.SetActive(value: true);
		RewardData rewardData = rewardDataByLevel.get_Item(index);
		CellBasicItemParams data = new CellBasicItemParams
		{
			itemType = rewardData.itemType,
			itemId = rewardData.itemId,
			itemNum = rewardData.itemNum,
			noReddot = true,
			noTip = false,
			hasGet = (selectedLevel <= curHomeLevel)
		};
		type.SetDataContent(data, index);
	}

	private static void OnCloseSelf()
	{
		UIManager.Close("PageHomeLevelDetail");
	}

	public void OnModuleEvent(UIEntity sender, E_Event eve, int index)
	{
		if (eve == E_Event.SelectLevel)
		{
			if (selectedCellIndex != index)
			{
				selectedCellIndex = index;
				_inScrollToMove = true;
				m_scrollListLevelInfo.ScrollToCell(index, 1000f, LScrollRect.SnapAlign.Center, OnScrollFinish);
			}
		}
	}

	private void OnScrollFinish(int index)
	{
		_inScrollToMove = false;
		selectedCellIndex = index;
		UpdateDefault();
		if (m_scrollList_LevelInfoCellHomeLevelTable.TryGetCell(selectedCellIndex, out var cell))
		{
			cell.PlaySelectAnimation("anim_homelevel_detail_level_slected");
		}
	}

	private void OnGamepadPrevLevel(bool isPressed)
	{
		if (isShowed)
		{
			SwitchLevelByOffset(-1);
		}
	}

	private void OnGamepadNextLevel(bool isPressed)
	{
		if (isShowed)
		{
			SwitchLevelByOffset(1);
		}
	}

	private void SwitchLevelByOffset(int offset)
	{
		int max = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetInstance().count - 1;
		int num = Math.Clamp(selectedCellIndex + offset, 0, max);
		if (num != selectedCellIndex)
		{
			OnModuleEvent(this, E_Event.SelectLevel, num);
			GameAudioManager.PlaySound("Play_SFX_System_UI_General_Click");
		}
	}

	private void OnShowCurrentLevelBtnClick()
	{
		int index = ((curHomeLevel != 0) ? (curHomeLevel - 1) : 0);
		float speed = CalcScrollSpeed(index);
		selectedCellIndex = index;
		_inScrollToMove = true;
		m_scrollListLevelInfo.ScrollToCell(index, speed, LScrollRect.SnapAlign.Center, OnScrollFinish);
	}

	private void OnEditHomeNameBtnClick()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1100))
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("txtTitle", TDWordsTable.GetValue("notice_homeProduction_28"));
			luaOptions.Set("placeHolder", TDWordsTable.GetValue("ui_modulePetBoxName_03"));
			luaOptions.Set("txtContent", StoreManager.GetStore<HomeStore>().LevelModule.GetHomeName());
			luaOptions.Set("limit", 7);
			luaOptions.Set("textBoxType", 1);
			luaOptions.Set<string, Action<string>>("confirmCallback", OnEditHomeNameConfirm);
			GameUtil.ShowNormalTextBox(luaOptions);
		}
	}

	private void OnEditHomeNameConfirm(string text)
	{
		if (text.Trim().Length == 0)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_homeProduction_29"));
		}
		else if (text.Replace(" ", "") != text)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_homeProduction_30"));
		}
		else if (text.Contains("\n"))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_photo_illegal_message"));
		}
		else
		{
			StoreManager.GetStore<HomeStore>().LevelModule.RequestEditHomeName(text);
		}
	}

	private void OnEvent_RefreshHomeName(EHomeStoreEvent id, VarList args)
	{
		UpdateHomeName();
	}

	private void UpdateHomeName()
	{
		m_homeName.Value = StoreManager.GetStore<HomeStore>().LevelModule.GetHomeName();
	}

	private void UpdateDetail()
	{
		ControlShowType();
		GetDataBySelectedIndex();
		m_attrList.Clear();
		m_attrList.AddRange(HomeLevelUtil.CalculateScrollRendererCount(selectedLevel - 1, selectedLevel));
		m_scrollListUnlockInfo.Count = Mathf.Max(m_attrList.Count, 1);
		m_timer.ClearTimer();
		m_timer.AddTimerOnce((float dt) =>
		{
			_unlockAnimation = false;
		}, 0.5f);
	}

	private void UpdateReward()
	{
		List<RewardData> rewardDataByLevel = HomeLevelUtil.GetRewardDataByLevel(selectedLevel);
		m_lstRewardItem.Count = rewardDataByLevel?.Count ?? 0;
		(m_lstRewardItem.bindData.obj as LList).transform.GetChild(0).gameObject.SetActive(m_lstRewardItem.Count > 0);
	}

	private void UpdateDefault(bool playAnim = true)
	{
		if (playAnim)
		{
			PlayAnimation("anim_homelevel_detail_fresh");
		}
		UpdateByIndex(selectedDataIndex);
	}

	public void UpdateByIndex(int dataIndex)
	{
		string text = TDWordsTable.Get("home_level_exp");
		if (!string.IsNullOrEmpty(text))
		{
			TDHomeLevel dataByIndex = GetDataByIndex(dataIndex);
			m_txtExp.Value = string.Format(text, dataByIndex.exp);
		}
		UpdateDetail();
		UpdateReward();
	}

	private void ControlShowType()
	{
		if (curHomeLevel == selectedLevel)
		{
			m_stCtrlExp.SetToUIState(st_exp_show_type_bar);
			m_stJumpCurLvType.SetToUIState(st_jump_cur_lv_type_hide);
			UpdateExpBar();
		}
		else if (curHomeLevel < selectedLevel)
		{
			m_stCtrlExp.SetToUIState(st_exp_show_type_label);
			m_stJumpCurLvType.SetToUIState(st_jump_cur_lv_type_left);
		}
		else
		{
			m_stCtrlExp.SetToUIState(st_exp_show_type_hide);
			m_stJumpCurLvType.SetToUIState(st_jump_cur_lv_type_right);
		}
	}

	private void UpdateExpBar()
	{
		TDHomeLevel dataBySelectedIndex = GetDataBySelectedIndex();
		if (curHomeLevel == TDHomeLevelTable.MaxLevel)
		{
			m_moduleExpBar.Value.SetMax();
		}
		else
		{
			m_moduleExpBar.Value.SetBasicData(dataBySelectedIndex.exp, curHomeLevelExp);
		}
	}

	private TDHomeLevel GetDataBySelectedIndex()
	{
		return TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(selectedLevel);
	}

	private TDHomeLevel GetDataByIndex(int index)
	{
		return TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(index + 1);
	}

	private float CalcScrollSpeed(int index)
	{
		if (index == selectedCellIndex)
		{
			return 0f;
		}
		float num = 137.5f;
		return Math.Abs((float)(index - selectedCellIndex) * num) / 0.3f;
	}

	private void OnScrollListLevelDragBegin()
	{
		_inScrollToMove = false;
	}
}
