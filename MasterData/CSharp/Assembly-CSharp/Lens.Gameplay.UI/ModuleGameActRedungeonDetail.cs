using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleGameActRedungeonDetail : UIModule
{
	private const string TXT_NAME = "txt_name";

	private const string ACTIVE_MACHINE_TITLE = "active_machine_title";

	private const string ACTIVE_MACHINE = "active_machine";

	private const string TXT_MACHINE = "txt_machine";

	private const string TEXT_COST_TITLE = "text_cost_title";

	private const string TEXT_COST_NUM = "text_cost_num";

	private const string IMG_COST_ICON = "img_cost_icon";

	private const string ACTIVE_COST_ICON = "active_cost_icon";

	private const string ACTIVE_STAMINA_FREE = "active_cost_num";

	private const string ON_CLICK_RANK = "on_click_rank";

	private const string ACTIVE_BTN_RANK = "active_btn_rank";

	private const string ON_SELECT_MODEL = "on_select_model";

	private const string SELECTED_MODEL = "selected_model_tab";

	private const string ACTIVE_NORMAL_MORE = "active_normal_more";

	private const string ACTIVE_NORMAL_BG = "active_norma_bg";

	private const string ACTIVE_HARD_LOCK = "active_hard_lock";

	private const string ACTIVE_HARD_MORE = "active_hard_more";

	private const string ACTIVE_HARD_BG = "active_hard_bg";

	private const string ACTIVE_TOGGLE = "active_toggle";

	private const string INTERACTABLE_HARD = "interactable_hard";

	private const string TRANSFORM_POS_LIST = "transform_pos_list";

	private const string ACTIVE_BTN_LOCK_HARD = "active_btn_lock_hard";

	private const string ON_CLICK_LOCK_HARD = "on_click_lock_hard";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private GameObjectBinderWrapBool m_activeMachineTitle;

	private GameObjectBinderWrapBool m_activeMachine;

	private LTextMeshProUGUIBinderWrap<string> m_txtMachine;

	private LTextMeshProUGUIBinderWrap<string> m_textCostTitle;

	private LTextMeshProUGUIBinderWrap<string> m_textCostNum;

	private LImageBinderWrap<string> m_imgCostIcon;

	private GameObjectBinderWrapBool m_activeCostIcon;

	private GameObjectBinderWrapBool m_activeCostNum;

	private LButtonBinderWrap<UnityAction> m_onClickRank;

	private GameObjectBinderWrapBool m_activeBtnRank;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectModel;

	private LTabGroupBinderWrapInt m_selectedModel;

	private GameObjectBinderWrapBool m_activeNormalMore;

	private GameObjectBinderWrapBool m_activeNormalBg;

	private GameObjectBinderWrapBool m_activeHardLock;

	private GameObjectBinderWrapBool m_activeHardMore;

	private GameObjectBinderWrapBool m_activeHardBg;

	private GameObjectBinderWrapBool m_activeToggle;

	private LTabItemBinderWrapBool m_interactableHard;

	private RectTransformBinderWrapVector2 m_transformPosList;

	private GameObjectBinderWrapBool m_activeBtnLockHard;

	private LButtonBinderWrap<UnityAction> m_onClickLockHard;

	private const string LIST_FINISH_CONDITION = "list_finishCondition";

	private const string LIST_FIRST_REWARD = "list_firstReward";

	private const string LIST_COMMON_REWARD = "list_commonReward";

	private const string RECT_REWARD_HORIZONTAL = "reward_horizontal";

	private LList m_listFinishCondition;

	private LList m_listFirstReward;

	private LList m_listCommonReward;

	private RectTransform m_rectRewardHorizontal;

	private readonly Vector2 hasTogglePos = new Vector2(-281f, 285f);

	private readonly Vector2 noTogglePos = new Vector2(-281f, 350f);

	private Color32 conditionFinishColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private Color32 conditionUnFinishColor = new Color32(250, 247, 246, byte.MaxValue);

	private TableComponent<CellEntrustDungeonCondition> m_DungeonConditionTable;

	private TableComponent<CellGameActReDungeonReward> m_ChestRewardTable;

	private TableComponent<CellGameActReDungeonReward> m_EntrustRewardTable;

	private Action m_callBackRefreshModel;

	private int m_levelId;

	private RepeatEventLevelMode m_levelModel;

	private int m_dungeonId;

	private int m_staminaChestId;

	private bool isFirstPassRewardFetched;

	private List<RangeRewardData> firstRewardList;

	private List<RangeRewardData> normalRewardList;

	private List<RangeRewardData> extraRewardList;

	private uint m_starNum;

	private int m_lastExtraDropNum;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listFinishCondition = bind.GetComponent<LList>("list_finishCondition");
		m_listFirstReward = bind.GetComponent<LList>("list_firstReward");
		m_listCommonReward = bind.GetComponent<LList>("list_commonReward");
		m_rectRewardHorizontal = bind.GetComponent<RectTransform>("reward_horizontal");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_activeMachineTitle = new GameObjectBinderWrapBool("active_machine_title", bind);
		m_activeMachine = new GameObjectBinderWrapBool("active_machine", bind);
		m_txtMachine = new LTextMeshProUGUIBinderWrap<string>("txt_machine", bind);
		m_textCostTitle = new LTextMeshProUGUIBinderWrap<string>("text_cost_title", bind);
		m_textCostNum = new LTextMeshProUGUIBinderWrap<string>("text_cost_num", bind);
		m_imgCostIcon = new LImageBinderWrap<string>("img_cost_icon", bind);
		m_activeCostIcon = new GameObjectBinderWrapBool("active_cost_icon", bind);
		m_activeCostNum = new GameObjectBinderWrapBool("active_cost_num", bind);
		m_onClickRank = new LButtonBinderWrap<UnityAction>("on_click_rank", bind);
		m_activeBtnRank = new GameObjectBinderWrapBool("active_btn_rank", bind);
		m_onSelectModel = new LTabGroupBinderWrap<UnityAction<int>>("on_select_model", bind);
		m_selectedModel = new LTabGroupBinderWrapInt("selected_model_tab", bind);
		m_activeNormalMore = new GameObjectBinderWrapBool("active_normal_more", bind);
		m_activeNormalBg = new GameObjectBinderWrapBool("active_norma_bg", bind);
		m_activeHardLock = new GameObjectBinderWrapBool("active_hard_lock", bind);
		m_activeHardMore = new GameObjectBinderWrapBool("active_hard_more", bind);
		m_activeHardBg = new GameObjectBinderWrapBool("active_hard_bg", bind);
		m_activeToggle = new GameObjectBinderWrapBool("active_toggle", bind);
		m_interactableHard = new LTabItemBinderWrapBool("interactable_hard", bind);
		m_transformPosList = new RectTransformBinderWrapVector2("transform_pos_list", bind);
		m_activeBtnLockHard = new GameObjectBinderWrapBool("active_btn_lock_hard", bind);
		m_onClickLockHard = new LButtonBinderWrap<UnityAction>("on_click_lock_hard", bind);
	}

	public override void Created()
	{
		m_DungeonConditionTable = AddComponent<TableComponent<CellEntrustDungeonCondition>>();
		m_ChestRewardTable = AddComponent<TableComponent<CellGameActReDungeonReward>>();
		m_EntrustRewardTable = AddComponent<TableComponent<CellGameActReDungeonReward>>();
		m_listFinishCondition.onAddHandler = OnConditionListAddCell;
		m_listFirstReward.onAddHandler = OnFirstRewardListAddCell;
		m_listCommonReward.onAddHandler = OnCommonRewardListAddCell;
		m_onSelectModel.Add = OnSelectedModelGroup;
		m_onClickRank.Add = OnClickRank;
		m_onClickLockHard.Add = OnClickLockHard;
	}

	public override void OnClose()
	{
		m_onSelectModel.Remove = OnSelectedModelGroup;
		m_onClickRank.Remove = OnClickRank;
		m_onClickLockHard.Remove = OnClickLockHard;
		ClearAllModules();
		if (firstRewardList != null)
		{
			firstRewardList.Clear();
			firstRewardList = null;
		}
		if (normalRewardList != null)
		{
			normalRewardList.Clear();
			normalRewardList = null;
		}
		if (extraRewardList != null)
		{
			extraRewardList.Clear();
			extraRewardList = null;
		}
		m_callBackRefreshModel = null;
		base.OnClose();
	}

	public void OnInitData(Action callBackRefreshModel)
	{
		m_callBackRefreshModel = callBackRefreshModel;
	}

	public void OnRefreshData(int levelId)
	{
		m_levelId = levelId;
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_levelId);
		m_levelModel = store.GetLevelModel(m_levelId);
		if (data.isRankOpen == 1)
		{
			m_activeBtnRank.Value = true;
		}
		else
		{
			m_activeBtnRank.Value = false;
		}
		bool flag = false;
		if (data.isHardOpen == 1)
		{
			flag = store.IsLevelPass(m_levelId);
		}
		m_activeToggle.Value = data.isHardOpen == 1;
		m_activeHardLock.Value = !flag;
		m_interactableHard.Value = flag;
		m_activeBtnLockHard.Value = !flag;
		int lastExtraDropNum = store.GetLastExtraDropNum();
		m_activeHardMore.Value = flag && lastExtraDropNum > 0;
		int lastExtraDropNum2 = store.GetLastExtraDropNum();
		m_activeNormalMore.Value = lastExtraDropNum2 > 0;
		firstRewardList = DataUtil.ParseRangeRewardConfig(data.firstDropShow);
		isFirstPassRewardFetched = store.IsLevelFirstPassRewardFetched(m_levelId);
		OnRefreshModel();
		m_selectedModel.Value = (int)m_levelModel;
	}

	public void OnRefreshModel()
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_levelId);
		m_levelModel = store.GetLevelModel(m_levelId);
		string text;
		if (m_levelModel == RepeatEventLevelMode.Normal)
		{
			m_dungeonId = data.normalDungeonId;
			text = data.normalExtraDropShow;
			m_activeNormalBg.Value = true;
			m_activeHardBg.Value = false;
		}
		else
		{
			m_dungeonId = data.hardDungeonId;
			text = data.hardExtraDropShow;
			m_activeNormalBg.Value = false;
			m_activeHardBg.Value = true;
		}
		m_starNum = (uint)store.GetLevelStarNumByMode(m_levelId, m_levelModel);
		m_lastExtraDropNum = store.GetLastExtraDropNum();
		if (m_lastExtraDropNum > 0 && !string.IsNullOrEmpty(text))
		{
			extraRewardList = DataUtil.ParseRangeRewardConfig(text);
		}
		else
		{
			extraRewardList = new List<RangeRewardData>(0);
		}
		if (m_levelModel == RepeatEventLevelMode.Normal)
		{
			m_txtName.Value = data.normalName.value;
			if (!string.IsNullOrEmpty(data.normalDesc.value))
			{
				m_activeMachineTitle.Value = true;
				m_activeMachine.Value = true;
				m_txtMachine.Value = data.normalDesc.value;
			}
			else
			{
				m_activeMachineTitle.Value = false;
				m_activeMachine.Value = false;
			}
		}
		else
		{
			m_txtName.Value = data.hardName.value;
			if (!string.IsNullOrEmpty(data.hardDesc.value))
			{
				m_activeMachineTitle.Value = true;
				m_activeMachine.Value = true;
				m_txtMachine.Value = data.hardDesc.value;
			}
			else
			{
				m_activeMachineTitle.Value = false;
				m_activeMachine.Value = false;
			}
		}
		m_staminaChestId = TDStaminaChestDropTable.GetIdToType(1, m_dungeonId);
		normalRewardList = DataUtil.ParseRangeRewardConfig(TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData(m_staminaChestId).rewardDisplay);
		RefreshDungeonCondition();
		RefreshRewards();
	}

	private void RefreshDungeonCondition()
	{
		m_listFinishCondition.totalCount = 3;
		m_listFinishCondition.ReloadData();
	}

	private void RefreshRewards()
	{
		m_listFirstReward.totalCount = firstRewardList.Count;
		m_listFirstReward.ReloadData();
		if (!StoreManager.GetStore<GameActReDungeonStore>().IsLevelFreeStaminaFetched(m_levelId, m_levelModel))
		{
			m_activeCostIcon.Value = false;
			m_activeCostNum.Value = false;
			m_textCostTitle.Value = TDWordsTable.GetValue("ui_repeat_event_reward_free");
		}
		else
		{
			m_textCostTitle.Value = TDWordsTable.GetValue("ui_repeat_event_reward_cost");
			m_activeCostIcon.Value = true;
			m_activeCostNum.Value = true;
			RewardData data = DataUtil.ParseRewardConfig(TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData(m_staminaChestId).need).get_Item(0);
			m_textCostNum.Value = data.itemNum.ToString();
			m_imgCostIcon.Value = RewardUtil.GetRewardIcon(data);
		}
		if (m_lastExtraDropNum > 0)
		{
			m_listCommonReward.totalCount = normalRewardList.Count + extraRewardList.Count;
		}
		else
		{
			m_listCommonReward.totalCount = normalRewardList.Count;
		}
		m_listCommonReward.ReloadData();
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectRewardHorizontal);
	}

	private void OnConditionListAddCell(GameObject go, int index, bool isAnim)
	{
		CellEntrustDungeonCondition cellEntrustDungeonCondition = m_DungeonConditionTable.Spawn(go, index);
		if (index < 0)
		{
			return;
		}
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(m_dungeonId);
		List<string> challengeConditionList = data.GetChallengeConditionList();
		LangString langString = data.challengeDes.SafeGetDataSlient(index);
		_ = challengeConditionList?.Count;
		if (challengeConditionList != null)
		{
			string condition = string.Empty;
			if (index < challengeConditionList.Count)
			{
				condition = langString.value;
			}
			int num = 1 << index;
			bool flag = (m_starNum & num) == num;
			cellEntrustDungeonCondition.Refresh2(condition, flag, index, flag ? conditionFinishColor : conditionUnFinishColor);
		}
		else
		{
			cellEntrustDungeonCondition.Refresh2(string.Empty, isOn: false, index, conditionUnFinishColor);
		}
	}

	private void OnFirstRewardListAddCell(GameObject go, int index, bool isAnim)
	{
		CellGameActReDungeonReward cellGameActReDungeonReward = m_EntrustRewardTable.Spawn(go, index);
		RangeRewardData rangeRewardData = firstRewardList.get_Item(index);
		cellGameActReDungeonReward.Refresh((uint)rangeRewardData.itemId, (uint)rangeRewardData.itemType, rangeRewardData.itemNumTxt, isFirstPassRewardFetched, playFx: false);
		cellGameActReDungeonReward.activeExtra = false;
	}

	private void OnCommonRewardListAddCell(GameObject go, int index, bool isAnim)
	{
		CellGameActReDungeonReward cellGameActReDungeonReward = m_ChestRewardTable.Spawn(go, index);
		RangeRewardData rangeRewardData = ((index >= extraRewardList.Count) ? normalRewardList.get_Item(index - extraRewardList.Count) : extraRewardList.get_Item(index));
		cellGameActReDungeonReward.Refresh((uint)rangeRewardData.itemId, (uint)rangeRewardData.itemType, rangeRewardData.itemNumTxt, isFinish: false, playFx: false);
		cellGameActReDungeonReward.activeExtra = index < extraRewardList.Count;
	}

	private void OnSelectedModelGroup(int index)
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_levelId);
		if (data.isHardOpen == 1 && data.hardDungeonId > 0 && store.IsLevelPass(data.id))
		{
			if (index == 1)
			{
				m_levelModel = RepeatEventLevelMode.Normal;
			}
			else
			{
				m_levelModel = RepeatEventLevelMode.Hard;
			}
			store.SetLevelModel(data.id, m_levelModel);
			OnRefreshModel();
			m_callBackRefreshModel?.Invoke();
		}
	}

	private void OnClickRank()
	{
		PageGameActRedungeonRankParam pageGameActRedungeonRankParam = ClassManager.Get<PageGameActRedungeonRankParam>();
		pageGameActRedungeonRankParam.levelId = m_levelId;
		UIManager.Open<PageGameActRedungeonRank>(pageGameActRedungeonRankParam);
	}

	private void OnClickLockHard()
	{
		if (!StoreManager.GetStore<GameActReDungeonStore>().IsLevelPass(m_levelId))
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_repeat_event_hard_unlock"));
		}
	}
}
