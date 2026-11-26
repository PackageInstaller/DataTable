using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

namespace Lens.Gameplay.UI;

[CSPage("pageScenarioSelect")]
public class PageScenarioSelect : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	private class ScenarioSelectData : IClass
	{
		public int dataId;

		public int startingId;

		public bool isDifficult;

		public CellScenarioStoryItemOpts data;

		public List<int> AssistHeroList = new List<int>();

		public List<int> LockHeroList = new List<int>();

		public int MaxHeroNum = 3;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			data.Clear();
			AssistHeroList.Clear();
			AssistHeroList = null;
			LockHeroList.Clear();
			LockHeroList = null;
		}
	}

	private struct HeroCellData
	{
		public int id;

		public ModuleScenarioSelectAssistCell.AssistCellState state;
	}

	private class StartingIndexes
	{
		public int startingId;

		public int easyIdx;

		public int hardIdx;
	}

	protected const string GO_RIGHT = "go_right";

	protected const string TABLE_HERO = "table_hero";

	protected const string BTN_CLOSE_COMMON = "btn_close_common";

	protected const string BTN_HIDE_RIGHT = "btn_hide_right";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_ATTR = "txt_attr";

	protected const string POS_BUFF = "pos_buff";

	protected const string GO_MASK = "go_mask";

	protected const string BTN_MASK = "btn_mask";

	protected const string GO_BUFF = "go_buff";

	protected const string GO_BG_UNFOLD = "go_bg_unfold";

	protected const string GO_BG_FOLD = "go_bg_fold";

	protected const string GO_TITLE_FOLD = "go_title_fold";

	protected const string GO_TITLE_UNFOLD = "go_title_unfold";

	protected const string GO_CONFIRM_MASK = "go_confirm_mask";

	protected const string MODULE_CELL_1 = "module_cell_1";

	protected const string MODULE_CELL_2 = "module_cell_2";

	protected const string MODULE_CELL_3 = "module_cell_3";

	protected const string MODULE_CELL_4 = "module_cell_4";

	protected const string MODULE_CELL_5 = "module_cell_5";

	protected GameObjectBinderWrapBool m_goRight;

	protected ModuleScenarioSelectCell m_moduleCell1;

	protected ModuleScenarioSelectCell m_moduleCell2;

	protected ModuleScenarioSelectCell m_moduleCell3;

	protected ModuleScenarioSelectCell m_moduleCell4;

	protected ModuleScenarioSelectCell m_moduleCell5;

	protected LTableViewBinderWrapTable m_tableHero;

	protected LButtonBinderWrap<UnityAction> m_btnCloseCommon;

	protected LButtonBinderWrap<UnityAction> m_btnHideRight;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttr;

	protected GameObjectBinderWrapBool m_goMask;

	protected LButtonBinderWrap<UnityAction> m_btnMask;

	protected GameObjectBinderWrapBool m_goBuff;

	protected GameObjectBinderWrapBool m_goBgUnfold;

	protected GameObjectBinderWrapBool m_goBgFold;

	protected GameObjectBinderWrapBool m_goTitleFold;

	protected GameObjectBinderWrapBool m_goTitleUnfold;

	protected GameObjectBinderWrapBool m_goConfirmMask;

	private UnityAction<GameObject, int, bool, ModuleScenarioSelectAssistCell> m_table_hero_ModuleScenarioSelectAssistCell_action;

	private TableComponent<ModuleScenarioSelectAssistCell> m_table_heroModuleScenarioSelectAssistCellTable;

	protected const string PLATFORM_ROOT = "PlatformRoot";

	protected const string POS_TIP = "pos_tip";

	protected const string ANIM_ROOT = "AnimRoot";

	protected const string GO_MOVE_ROOT = "go_moveRoot";

	protected const string ROOT_ANIMATION = "root_animation";

	protected const string ANIM_ROOT_DOTWEEN = "anim_root_dotween";

	protected const string TOP_BAR_ROOT = "topBarRoot";

	protected DOTweenAnimation m_animDoTween;

	protected RectTransform m_platformRoot;

	protected RectTransform m_posTip;

	protected RectTransform m_animRoot;

	protected RectTransform m_goMoveRoot;

	protected Animation m_rootAnimation;

	protected RectTransform m_module1Root;

	protected RectTransform m_module2Root;

	protected RectTransform m_module3Root;

	protected RectTransform m_module4Root;

	protected RectTransform m_module5Root;

	protected RectTransform m_topBarRoot;

	private const float ANIM_ROOT_TWEEN_TIME = 0.6f;

	private List<HeroCellData> m_heroCellDataList = new List<HeroCellData>();

	private List<ScenarioSelectData> m_scenarioSelectDataList = new List<ScenarioSelectData>();

	private List<StartingIndexes> m_startingDataIds = new List<StartingIndexes>();

	private List<int> m_heroList = new List<int>();

	private List<ModuleScenarioSelectCell> m_card_list = new List<ModuleScenarioSelectCell>();

	private int m_curSelectDataId;

	private int m_curSelectStartingId;

	private int m_activityID;

	private Vector3 m_animRootInitialPos;

	public TimerComponent m_timer;

	private bool m_hasClickedConfirm;

	private int m_maskTimerHandle;

	private Tween m_animRootMoveTween;

	private Vector3 m_animRootTargetPos = Vector3.zero;

	private LTableView m_assistCellSizeTable;

	private readonly Dictionary<LTableViewCell, ScenarioAssistCellLayout> m_assistCellLayouts = new Dictionary<LTableViewCell, ScenarioAssistCellLayout>();

	public override Transform topBarRoot
	{
		get
		{
			if (!(m_topBarRoot != null))
			{
				return gameObject.transform;
			}
			return m_topBarRoot.transform;
		}
	}

	private void AddtableHeroAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "ModuleScenarioSelectAssistCell" || type == "ModuleScenarioSelectAssistCell_cul104001")
		{
			ModuleScenarioSelectAssistCell arg = m_table_heroModuleScenarioSelectAssistCellTable.Spawn(go, index);
			m_table_hero_ModuleScenarioSelectAssistCell_action?.Invoke(go, index, isAn, arg);
		}
	}

	protected void BindModule<T>() where T : ModuleScenarioSelectCell
	{
		m_moduleCell1 = AddModuleMulti<T, GameObject>(this, m_module1Root.gameObject);
		m_moduleCell2 = AddModuleMulti<T, GameObject>(this, m_module2Root.gameObject);
		m_moduleCell3 = AddModuleMulti<T, GameObject>(this, m_module3Root.gameObject);
		m_moduleCell4 = AddModuleMulti<T, GameObject>(this, m_module4Root.gameObject);
		m_moduleCell5 = AddModuleMulti<T, GameObject>(this, m_module5Root.gameObject);
	}

	protected virtual void BindModules()
	{
		BindModule<ModuleScenarioSelectCell>();
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_animDoTween = bind.GetComponent<DOTweenAnimation>("anim_root_dotween");
		m_platformRoot = bind.GetComponent<RectTransform>("PlatformRoot");
		m_posTip = bind.GetComponent<RectTransform>("pos_tip");
		m_animRoot = bind.GetComponent<RectTransform>("AnimRoot");
		m_goMoveRoot = bind.GetComponent<RectTransform>("go_moveRoot");
		m_rootAnimation = bind.GetComponent<Animation>("root_animation");
		m_topBarRoot = bind.GetComponent<RectTransform>("topBarRoot");
		m_goRight = new GameObjectBinderWrapBool("go_right", bind);
		m_tableHero = new LTableViewBinderWrapTable("table_hero", bind);
		m_btnCloseCommon = new LButtonBinderWrap<UnityAction>("btn_close_common", bind);
		m_btnHideRight = new LButtonBinderWrap<UnityAction>("btn_hide_right", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtAttr = new LTextMeshProUGUIBinderWrap<string>("txt_attr", bind);
		m_goMask = new GameObjectBinderWrapBool("go_mask", bind);
		m_btnMask = new LButtonBinderWrap<UnityAction>("btn_mask", bind);
		m_goBuff = new GameObjectBinderWrapBool("go_buff", bind);
		m_goBgUnfold = new GameObjectBinderWrapBool("go_bg_unfold", bind);
		m_goBgFold = new GameObjectBinderWrapBool("go_bg_fold", bind);
		m_goTitleFold = new GameObjectBinderWrapBool("go_title_fold", bind);
		m_goTitleUnfold = new GameObjectBinderWrapBool("go_title_unfold", bind);
		m_goConfirmMask = new GameObjectBinderWrapBool("go_confirm_mask", bind);
		m_module1Root = bind.GetComponent<RectTransform>("module_cell_1");
		m_module2Root = bind.GetComponent<RectTransform>("module_cell_2");
		m_module3Root = bind.GetComponent<RectTransform>("module_cell_3");
		m_module4Root = bind.GetComponent<RectTransform>("module_cell_4");
		m_module5Root = bind.GetComponent<RectTransform>("module_cell_5");
		BindModules();
		m_table_heroModuleScenarioSelectAssistCellTable = AddComponent<TableComponent<ModuleScenarioSelectAssistCell>>();
		m_tableHero.SetOnAddAction(AddtableHeroAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		ReleaseModule(m_moduleCell1, m_module1Root);
		ReleaseModule(m_moduleCell2, m_module2Root);
		ReleaseModule(m_moduleCell3, m_module3Root);
		ReleaseModule(m_moduleCell4, m_module4Root);
		ReleaseModule(m_moduleCell5, m_module5Root);
		m_moduleCell1 = null;
		m_moduleCell2 = null;
		m_moduleCell3 = null;
		m_moduleCell4 = null;
		m_moduleCell5 = null;
	}

	private void ReleaseModule(ModuleScenarioSelectCell module, RectTransform root)
	{
		if (module != null && root != null)
		{
			RemoveModuleMulti(root.gameObject, module.GetType());
		}
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_btnCloseCommon.Add = OnCloseRight;
		m_btnHideRight.Add = OnCloseRight;
		m_btnMask.Add = OnMaskClick;
		m_table_hero_ModuleScenarioSelectAssistCell_action = OnRefreshHeroCell;
		ConfigureAssistCellSizing();
		m_animRootInitialPos = m_animRoot?.localPosition ?? Vector3.zero;
		AzurWorld.IntegrateMgr.TopBarModule.SetIgnoreParentLayer(bIgnore: true);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarLayer("UI_TopLayer");
	}

	public override void Destroy()
	{
		if (m_assistCellSizeTable != null)
		{
			LTableView assistCellSizeTable = m_assistCellSizeTable;
			assistCellSizeTable.getCellSizeDelegate = (GetSizeForCellDelegate)Delegate.Remove(assistCellSizeTable.getCellSizeDelegate, new GetSizeForCellDelegate(GetAssistCellLayoutHeight));
			m_assistCellSizeTable = null;
		}
		m_assistCellLayouts.Clear();
		m_btnCloseCommon.Remove = OnCloseRight;
		m_btnHideRight.Remove = OnCloseRight;
		m_btnMask.Remove = OnMaskClick;
		AzurWorld.IntegrateMgr.TopBarModule.SetIgnoreParentLayer(bIgnore: false);
		AzurWorld.IntegrateMgr.TopBarModule.SetInteractable(enableClick: true);
		if (m_maskTimerHandle != 0)
		{
			m_timer.RemoveTimer(m_maskTimerHandle);
			m_maskTimerHandle = 0;
		}
		base.Destroy();
		if (InputManager.IsEnableGamePad)
		{
			_ = UIPageAreaStateMachine.instance.isPushing;
		}
	}

	public override void OnHide()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCanvasSortOrderOffset(9);
		base.OnHide();
	}

	public override void OnShow()
	{
		base.OnShow();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCanvasSortOrderOffset(8);
	}

	public override void OnClose()
	{
		ClearTrueEndingReddotOnClose();
		base.OnClose();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCanvasSortOrderOffset(9);
	}

	public override void OnOpen()
	{
		InitData();
		RefreshView();
	}

	public void OnEsc()
	{
		if (!m_hasClickedConfirm)
		{
			UIManager.Close(name);
		}
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetInteractable(!m_hasClickedConfirm);
	}

	private void ClearTrueEndingReddotOnClose()
	{
		if (m_activityID == 0)
		{
			return;
		}
		string registerKey_TrueEndingViewed = Const.GetRegisterKey_TrueEndingViewed(m_activityID);
		if (!GameUtil.GetLocalBoolValue(registerKey_TrueEndingViewed))
		{
			ScenarioDataHelper dataHelper = AzurWorld.scenarioManager.DataHelper;
			if (dataHelper != null && dataHelper.IsTrueEndingTimeUnlocked(m_activityID) && !dataHelper.IsTrueEndingCondUnlocked(m_activityID))
			{
				GameUtil.SetLocalBoolValue(registerKey_TrueEndingViewed, flag: true);
				AzurWorld.scenarioManager.MarkTrueEndingReddotDirty();
			}
		}
	}

	private void InitData()
	{
		m_startingDataIds.Clear();
		m_scenarioSelectDataList.Clear();
		m_activityID = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		foreach (KeyValuePair<int, TDGameEventsCulStarting> item2 in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
		{
			if (item2.Value.systemId != m_activityID)
			{
				continue;
			}
			CellScenarioStoryItemOpts cellScenarioStoryItemOpts = CellScenarioStoryItemOpts.SetData(item2.Value);
			ScenarioSelectData scenarioSelectData = ClassManager.Get<ScenarioSelectData>();
			scenarioSelectData.startingId = item2.Value.startingId;
			scenarioSelectData.isDifficult = item2.Value.difficult == 1;
			scenarioSelectData.dataId = item2.Key;
			scenarioSelectData.AssistHeroList.AddRange(item2.Value.initialCharacter);
			int num = 0;
			if (scenarioSelectData.isDifficult && item2.Value.exCharAdd != 0)
			{
				TDGameEventsCulExcultivation data = TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetData(item2.Value.exCharAdd);
				if (data != null && AzurWorld.scenarioManager.GlobalData.GetExcultivationLevel(m_activityID, data.type) >= data.lvl)
				{
					num = 1;
				}
			}
			scenarioSelectData.MaxHeroNum = item2.Value.initialCharacter.Count + item2.Value.exCharAmonut + num;
			ScenarioSelectData scenarioSelectData2 = scenarioSelectData;
			if (scenarioSelectData2.LockHeroList == null)
			{
				scenarioSelectData2.LockHeroList = new List<int>();
			}
			scenarioSelectData.LockHeroList.AddRange(item2.Value.lockCharacter);
			if (cellScenarioStoryItemOpts != null)
			{
				scenarioSelectData.data = cellScenarioStoryItemOpts;
			}
			m_scenarioSelectDataList.Add(scenarioSelectData);
		}
		m_scenarioSelectDataList.Sort((ScenarioSelectData x, ScenarioSelectData y) => x.data.unLockType.CompareTo(y.data.unLockType));
		Dictionary<int, StartingIndexes> dictionary = new Dictionary<int, StartingIndexes>();
		for (int num2 = 0; num2 < m_scenarioSelectDataList.Count; num2++)
		{
			ScenarioSelectData scenarioSelectData3 = m_scenarioSelectDataList.get_Item(num2);
			if (!dictionary.TryGetValue(scenarioSelectData3.startingId, out var value))
			{
				value = new StartingIndexes();
				dictionary.Add(scenarioSelectData3.startingId, value);
			}
			value.startingId = scenarioSelectData3.startingId;
			if (scenarioSelectData3.isDifficult)
			{
				value.hardIdx = num2;
			}
			else
			{
				value.easyIdx = num2;
			}
		}
		foreach (var (_, item) in dictionary)
		{
			m_startingDataIds.Add(item);
		}
		m_startingDataIds.Sort((StartingIndexes x, StartingIndexes y) => x.startingId.CompareTo(y.startingId));
		InitAssistHeroId();
		m_card_list.Clear();
		m_card_list.Add(m_moduleCell1);
		m_card_list.Add(m_moduleCell2);
		m_card_list.Add(m_moduleCell3);
		m_card_list.Add(m_moduleCell4);
		m_card_list.Add(m_moduleCell5);
		m_moduleCell1.SetConfirmAction(OnCellClickedConfirm);
		m_moduleCell2.SetConfirmAction(OnCellClickedConfirm);
		m_moduleCell3.SetConfirmAction(OnCellClickedConfirm);
		m_moduleCell4.SetConfirmAction(OnCellClickedConfirm);
		m_moduleCell5.SetConfirmAction(OnCellClickedConfirm);
	}

	private void RefreshView()
	{
		m_goConfirmMask.Value = false;
		RefreshAllCard();
	}

	private ScenarioSelectData GetDataByStartingId(int startingId)
	{
		foreach (ScenarioSelectData scenarioSelectData in m_scenarioSelectDataList)
		{
			if (scenarioSelectData.data.startingId == startingId)
			{
				return scenarioSelectData;
			}
		}
		return null;
	}

	private ScenarioSelectData GetDataByDataId(int dataId)
	{
		foreach (ScenarioSelectData scenarioSelectData in m_scenarioSelectDataList)
		{
			if (scenarioSelectData.dataId == dataId)
			{
				return scenarioSelectData;
			}
		}
		return null;
	}

	private void RefreshAllCard()
	{
		for (int i = 0; i < m_card_list.Count; i++)
		{
			if (i >= m_startingDataIds.Count)
			{
				continue;
			}
			int easyIdx = m_startingDataIds.get_Item(i).easyIdx;
			ScenarioSelectData scenarioSelectData = m_scenarioSelectDataList.get_Item(easyIdx);
			m_card_list.get_Item(i).RefreshView(m_activityID, scenarioSelectData.dataId, i, scenarioSelectData.data.startingId, scenarioSelectData.AssistHeroList, scenarioSelectData.MaxHeroNum);
			m_card_list.get_Item(i).SetAllAction((int id) =>
			{
				SetRightVisible(!m_goRight.Value);
			}, () =>
			{
			}, (int startingId, int cardIdx, bool isDifficult) =>
			{
				foreach (ModuleScenarioSelectCell item in m_card_list)
				{
					if (item.GetStartingId() == m_curSelectStartingId)
					{
						ResetAssistListForData(item.GetDataId());
						break;
					}
				}
				int dataId = m_card_list.get_Item(cardIdx).GetDataId();
				m_curSelectDataId = dataId;
				SelectCell(m_curSelectStartingId, startingId);
				RefreshSelect(m_curSelectStartingId != startingId, m_curSelectStartingId == 0);
				m_curSelectStartingId = ((m_curSelectStartingId != startingId) ? startingId : 0);
				RefreshFold(m_curSelectStartingId == 0);
				ScenarioSelectData startingDataForCard = GetStartingDataForCard(cardIdx, isDifficult);
				RefreshHeroCellDataList(startingDataForCard);
				m_card_list.get_Item(cardIdx).RefreshView(m_activityID, startingDataForCard.dataId, cardIdx, startingDataForCard.startingId, startingDataForCard.AssistHeroList, startingDataForCard.MaxHeroNum);
			});
			m_card_list.get_Item(i).SetBuffAction((bool isShow) =>
			{
				SetBuffVisible(isShow);
			}, (string name, string content, Vector3 tipPos) =>
			{
				SetBuffName(name);
				SetBuffContent(content);
				Vector3 buffPos = m_platformRoot.InverseTransformPoint(tipPos);
				SetBuffPos(buffPos);
			});
			m_card_list.get_Item(i).SetHardRefreshAction(RefreshCardDifficultyAtIndex);
		}
	}

	private void RefreshHeroCellDataList(ScenarioSelectData data)
	{
		if (m_curSelectStartingId == 0)
		{
			return;
		}
		m_heroCellDataList.Clear();
		foreach (int hero in m_heroList)
		{
			if (!data.LockHeroList.Contains(hero))
			{
				m_heroCellDataList.Add(new HeroCellData
				{
					id = hero,
					state = GetAssistCellState(hero)
				});
			}
		}
		m_heroCellDataList.Sort((HeroCellData a, HeroCellData b) =>
		{
			int num = a.state.CompareTo(b.state);
			return (num != 0) ? num : a.id.CompareTo(b.id);
		});
	}

	private ScenarioSelectData GetStartingDataForCard(int cardIdx, bool isDifficult)
	{
		if (cardIdx >= m_startingDataIds.Count)
		{
			return null;
		}
		int index = (isDifficult ? m_startingDataIds.get_Item(cardIdx).hardIdx : m_startingDataIds.get_Item(cardIdx).easyIdx);
		return m_scenarioSelectDataList.get_Item(index);
	}

	public void ResetAssistListForData(int dataId)
	{
		foreach (ScenarioSelectData scenarioSelectData in m_scenarioSelectDataList)
		{
			if (scenarioSelectData.dataId == dataId)
			{
				TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(dataId);
				if (data != null)
				{
					scenarioSelectData.AssistHeroList.Clear();
					scenarioSelectData.AssistHeroList.AddRange(data.initialCharacter);
				}
				break;
			}
		}
	}

	private void RefreshCardDifficultyAtIndex(int cardIdx, bool isDifficult)
	{
		if (cardIdx < m_card_list.Count)
		{
			ResetAssistListForData(m_card_list.get_Item(cardIdx).GetDataId());
			ScenarioSelectData startingDataForCard = GetStartingDataForCard(cardIdx, isDifficult);
			m_card_list.get_Item(cardIdx).RefreshView(m_activityID, startingDataForCard.dataId, cardIdx, startingDataForCard.data.startingId, startingDataForCard.AssistHeroList, startingDataForCard.MaxHeroNum);
			if (m_curSelectStartingId == m_card_list.get_Item(cardIdx).GetStartingId())
			{
				m_curSelectDataId = startingDataForCard.dataId;
			}
			RefreshHeroCellDataList(startingDataForCard);
			m_tableHero.Count = m_heroCellDataList.Count;
		}
	}

	private void SelectCell(int last_id, int curr_id)
	{
		int cardIndexByStartingId = GetCardIndexByStartingId(last_id);
		int cardIndexByStartingId2 = GetCardIndexByStartingId(curr_id);
		if (cardIndexByStartingId2 >= 0 && cardIndexByStartingId2 < m_card_list.Count)
		{
			m_card_list.get_Item(cardIndexByStartingId2).SetRightPanelVisible(isShow: true);
			m_card_list.get_Item(cardIndexByStartingId2).RefreshFoldState(isFold: false);
		}
		if (cardIndexByStartingId >= 0 && cardIndexByStartingId < m_card_list.Count)
		{
			m_card_list.get_Item(cardIndexByStartingId).StopAnimation();
			m_card_list.get_Item(cardIndexByStartingId).SetRightPanelVisible(isShow: false);
			m_card_list.get_Item(cardIndexByStartingId).RefreshFoldState(isFold: true);
		}
		if (curr_id != last_id)
		{
			m_card_list.get_Item(cardIndexByStartingId2).StopAnimation();
			m_card_list.get_Item(cardIndexByStartingId2).PlayOpenAnimation();
			if (cardIndexByStartingId >= 0 && cardIndexByStartingId < m_card_list.Count)
			{
				m_card_list.get_Item(cardIndexByStartingId).StopAnimation();
				m_card_list.get_Item(cardIndexByStartingId).PlayFoldAnimation();
			}
		}
		else
		{
			for (int i = 0; i <= cardIndexByStartingId2; i++)
			{
				m_card_list.get_Item(i).StopAnimation();
				m_card_list.get_Item(i).PlayFoldAnimation();
			}
		}
	}

	private int GetCardIndexByStartingId(int id)
	{
		for (int i = 0; i < m_card_list.Count; i++)
		{
			if (m_card_list.get_Item(i).GetStartingId() == id)
			{
				return i;
			}
		}
		return -1;
	}

	private void InitAssistHeroId()
	{
		m_heroList.Clear();
		TDGameEventsCulAssistTable instance = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetInstance();
		List<int> value;
		using (CollectionPool<List<int>, int>.Get(out value))
		{
			foreach (KeyValuePair<int, TDGameEventsCulAssist> item in instance)
			{
				if (item.Value.systemId == m_activityID && item.Value.assisttype == 1)
				{
					value.Add(item.Value.assistId);
				}
			}
			foreach (int item2 in value)
			{
				foreach (KeyValuePair<int, TDGameEventsCulAssistlevel> item3 in TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance())
				{
					if (item3.Value.assisId == item2 && item3.Value.bondLevel == 1 && !m_heroList.Contains(item3.Value.assisId))
					{
						m_heroList.Add(item3.Value.assisId);
					}
				}
			}
		}
	}

	private ModuleScenarioSelectAssistCell.AssistCellState GetAssistCellState(int assistId)
	{
		ModuleScenarioSelectAssistCell.AssistCellState result = ModuleScenarioSelectAssistCell.AssistCellState.None;
		ScenarioSelectData dataByDataId = GetDataByDataId(m_curSelectDataId);
		if (dataByDataId == null)
		{
			return result;
		}
		foreach (KeyValuePair<int, TDGameEventsCulStarting> item in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
		{
			if (item.Value.systemId == m_activityID && item.Value.startingId == dataByDataId.data.startingId && item.Value.initialCharacter.Contains(assistId))
			{
				return ModuleScenarioSelectAssistCell.AssistCellState.Default;
			}
		}
		TDGameEventsCulAssist data = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(assistId);
		if (data == null)
		{
			MJLog.LogError("无法找到assistId为{0}的协助配置!");
			return ModuleScenarioSelectAssistCell.AssistCellState.Locked;
		}
		if (data.unlockrule == 0)
		{
			if (!AzurWorld.scenarioManager.GlobalData.IsAssistCharacterUnlocked(m_activityID, assistId))
			{
				return ModuleScenarioSelectAssistCell.AssistCellState.Locked;
			}
		}
		else if (!IsAssistExcultivationRequirementMet(assistId))
		{
			return ModuleScenarioSelectAssistCell.AssistCellState.Locked;
		}
		if (dataByDataId.AssistHeroList.Contains(assistId))
		{
			return ModuleScenarioSelectAssistCell.AssistCellState.Quit;
		}
		return ModuleScenarioSelectAssistCell.AssistCellState.Enter;
	}

	private bool IsAssistExcultivationRequirementMet(int assistId)
	{
		TDGameEventsCulAssist data = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(assistId);
		if (data == null || data.unlockrule == 0)
		{
			return true;
		}
		foreach (KeyValuePair<int, TDGameEventsCulExcultivation> item in TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance())
		{
			TDGameEventsCulExcultivation value = item.Value;
			if (value.eventsid == m_activityID)
			{
				List<int> unlockasst = value.unlockasst;
				if (unlockasst != null && unlockasst.Contains(assistId) && AzurWorld.scenarioManager.GlobalData.GetExcultivationLevel(m_activityID, value.type) == value.lvl)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void RefreshAnimRoot(bool isMove)
	{
		if (isMove)
		{
			if (m_animRoot == null)
			{
				return;
			}
			int cardIndexByStartingId = GetCardIndexByStartingId(m_curSelectStartingId);
			if (cardIndexByStartingId < m_card_list.Count)
			{
				ModuleScenarioSelectCell moduleScenarioSelectCell = m_card_list.get_Item(cardIndexByStartingId);
				if (!(moduleScenarioSelectCell.gameObject == null) && !(m_goMoveRoot == null))
				{
					Vector3 vector = m_animRoot.InverseTransformPoint(moduleScenarioSelectCell.gameObject.transform.position);
					Vector3 vector2 = m_goMoveRoot.localPosition - vector;
					Vector3 localPos = m_animRootInitialPos + vector2;
					MoveAnimRoot(localPos);
				}
			}
		}
		else
		{
			MoveAnimRoot(m_animRootInitialPos);
		}
	}

	private void ConfigureAssistCellSizing()
	{
		LTableView value = m_tableHero.Value;
		if (value == null || m_assistCellSizeTable != null)
		{
			return;
		}
		LTableViewCell[] tableViewCellList = value.TableViewCellList;
		foreach (LTableViewCell lTableViewCell in tableViewCellList)
		{
			if (!(lTableViewCell == null) && !(lTableViewCell.name != "ModuleScenarioSelectAssistCell_cul104001"))
			{
				m_assistCellSizeTable = value;
				break;
			}
		}
	}

	private void EnsureAssistCellSizeCallback()
	{
		LTableView assistCellSizeTable = m_assistCellSizeTable;
		if (!(assistCellSizeTable == null))
		{
			GetSizeForCellDelegate getSizeForCellDelegate = GetAssistCellLayoutHeight;
			Delegate[] array = assistCellSizeTable.getCellSizeDelegate?.GetInvocationList();
			if (array == null || array.Length == 0 || !array[^1].Equals(getSizeForCellDelegate))
			{
				assistCellSizeTable.getCellSizeDelegate = (GetSizeForCellDelegate)Delegate.Remove(assistCellSizeTable.getCellSizeDelegate, getSizeForCellDelegate);
				assistCellSizeTable.getCellSizeDelegate = (GetSizeForCellDelegate)Delegate.Combine(assistCellSizeTable.getCellSizeDelegate, getSizeForCellDelegate);
			}
		}
	}

	private float GetAssistCellLayoutHeight(LScrollRect table, LTableViewCell cell)
	{
		if (!m_assistCellLayouts.TryGetValue(cell, out var value))
		{
			value = new ScenarioAssistCellLayout(cell.rectTransform);
			m_assistCellLayouts.Add(cell, value);
		}
		return value.GetHeight();
	}

	private void OnCellClickedConfirm()
	{
		m_hasClickedConfirm = true;
		OnRefreshTopBar();
		m_goConfirmMask.Value = true;
		m_maskTimerHandle = m_timer.AddTimerOnce((float _) =>
		{
			m_maskTimerHandle = 0;
			m_hasClickedConfirm = false;
			m_goConfirmMask.Value = false;
			OnRefreshTopBar();
		}, 8f);
	}

	private void OnRefreshHeroCell(GameObject obj, int index, bool flag, ModuleScenarioSelectAssistCell cell)
	{
		if (index < m_heroCellDataList.Count && GetDataByDataId(m_curSelectDataId) != null)
		{
			HeroCellData heroCellData = m_heroCellDataList.get_Item(index);
			cell.RefreshAssistInfo("", "", heroCellData.id, heroCellData.state);
			cell.SetAllAction(OnCellEnter, OnCellQuit);
		}
	}

	private void OnCloseRight()
	{
		SetRightVisible(visible: false);
	}

	private void OnCellEnter(int heroId)
	{
		ScenarioSelectData dataByDataId = GetDataByDataId(m_curSelectDataId);
		if (dataByDataId == null)
		{
			return;
		}
		if (dataByDataId.AssistHeroList.Count >= dataByDataId.MaxHeroNum)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_cul_asstmax");
		}
		else
		{
			if (dataByDataId.AssistHeroList.Contains(heroId) || dataByDataId.LockHeroList.Contains(heroId))
			{
				return;
			}
			dataByDataId.AssistHeroList.Add(heroId);
			foreach (ModuleScenarioSelectCell item in m_card_list)
			{
				if (item.GetStartingId() != m_curSelectStartingId)
				{
					continue;
				}
				item.AddAssistHero(heroId);
				item.RefreshShowNumber(dataByDataId.AssistHeroList.Count, dataByDataId.MaxHeroNum);
				{
					foreach (KeyValuePair<GameObject, ModuleScenarioSelectAssistCell> cell in m_table_heroModuleScenarioSelectAssistCellTable.GetCells())
					{
						if (cell.Value.GetAssistId() != heroId)
						{
							continue;
						}
						ModuleScenarioSelectAssistCell.AssistCellState assistCellState = GetAssistCellState(heroId);
						cell.Value.SetState(assistCellState);
						for (int i = 0; i < m_heroCellDataList.Count; i++)
						{
							if (m_heroCellDataList.get_Item(i).id == heroId)
							{
								m_heroCellDataList.set_Item(i, new HeroCellData
								{
									id = heroId,
									state = assistCellState
								});
								break;
							}
						}
						cell.Value.RefreshAssistInfo("", "", heroId, assistCellState);
						break;
					}
					break;
				}
			}
		}
	}

	private void OnCellQuit(int heroId)
	{
		ScenarioSelectData dataByDataId = GetDataByDataId(m_curSelectDataId);
		if (dataByDataId == null || !dataByDataId.AssistHeroList.Contains(heroId))
		{
			return;
		}
		dataByDataId.AssistHeroList.Remove(heroId);
		foreach (ModuleScenarioSelectCell item in m_card_list)
		{
			if (item.GetStartingId() != m_curSelectStartingId)
			{
				continue;
			}
			item.RemoveAssistHero(heroId);
			item.RefreshShowNumber(dataByDataId.AssistHeroList.Count, dataByDataId.MaxHeroNum);
			{
				foreach (KeyValuePair<GameObject, ModuleScenarioSelectAssistCell> cell in m_table_heroModuleScenarioSelectAssistCellTable.GetCells())
				{
					if (cell.Value.GetAssistId() != heroId)
					{
						continue;
					}
					ModuleScenarioSelectAssistCell.AssistCellState assistCellState = GetAssistCellState(heroId);
					cell.Value.SetState(assistCellState);
					for (int i = 0; i < m_heroCellDataList.Count; i++)
					{
						if (m_heroCellDataList.get_Item(i).id == heroId)
						{
							m_heroCellDataList.set_Item(i, new HeroCellData
							{
								id = heroId,
								state = assistCellState
							});
							break;
						}
					}
					cell.Value.RefreshAssistInfo("", "", heroId, assistCellState);
					break;
				}
				break;
			}
		}
	}

	private void OnMaskClick()
	{
		SetBuffVisible(isShow: false);
	}

	private void SetRightVisible(bool visible)
	{
		if (visible)
		{
			UnfoldPanel();
			EnsureAssistCellSizeCallback();
			m_tableHero.Count = m_heroCellDataList.Count;
			RefreshAnimRoot(isMove: true);
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_YuanQi_Right");
		}
		else
		{
			RefreshAnimRoot(isMove: false);
			PlayRightPanelFoldAnim();
		}
	}

	private void RefreshSelect(bool isSelect, bool isAnimation)
	{
		if (IsRootAnimationPlaying())
		{
			SkipRootAnimationToEnd();
		}
		m_rootAnimation?.Stop();
		if (isSelect)
		{
			if (isAnimation)
			{
				m_rootAnimation?.Play("anim_ScenarioSelect_choosebtn");
			}
		}
		else
		{
			m_rootAnimation?.Play("anim_ScenarioSelect_returnmain");
		}
	}

	protected virtual bool IsRootAnimationPlaying()
	{
		if (m_rootAnimation == null || m_rootAnimation.clip == null)
		{
			return false;
		}
		if (m_rootAnimation.isPlaying)
		{
			return m_rootAnimation.IsPlaying(m_rootAnimation.clip.name);
		}
		return false;
	}

	protected virtual void SkipRootAnimationToEnd()
	{
		if (!(m_rootAnimation == null) && !(m_rootAnimation.clip == null))
		{
			AnimationState animationState = m_rootAnimation.get_Item(m_rootAnimation.clip.name);
			if (!(animationState == null))
			{
				animationState.enabled = true;
				animationState.time = animationState.length;
				m_rootAnimation.Sample();
				m_rootAnimation.Stop();
			}
		}
	}

	private void SetBuffContent(string content)
	{
		if (!string.IsNullOrEmpty(content))
		{
			m_txtAttr.Value = content;
		}
	}

	private void SetBuffName(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			m_txtName.Value = name;
		}
	}

	private void SetBuffPos(Vector3 vector)
	{
		m_posTip.localPosition = vector;
	}

	private void SetBuffVisible(bool isShow)
	{
		if (isShow)
		{
			ShowBuffTip();
		}
		else
		{
			PlayBuffTipCloseAnim();
		}
		m_goMask.Value = isShow;
	}

	private void RefreshFold(bool isFold)
	{
		m_goBgUnfold.Value = !isFold;
		m_goTitleFold.Value = isFold;
		m_goTitleUnfold.Value = !isFold;
		if (!isFold)
		{
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_YuanQi_Left");
		}
	}

	private Vector3 GetAnimRootPos()
	{
		return m_animRoot?.localPosition ?? Vector3.zero;
	}

	private void SetAnimRootPos(Vector3 inPos)
	{
		if (!(m_animRoot == null))
		{
			m_animRoot.localPosition = inPos;
		}
	}

	private void MoveAnimRoot(Vector3 localPos)
	{
		if (!(m_animRoot == null))
		{
			if (m_animRootMoveTween != null)
			{
				m_animRootMoveTween.Kill();
				m_animRootMoveTween = null;
			}
			m_animRootTargetPos = localPos;
			m_animRootMoveTween = DOTween.To(GetAnimRootPos, SetAnimRootPos, localPos, 0.6f).SetEase(m_animDoTween?.easeCurve);
			m_animRootMoveTween.OnComplete(OnAnimRootTweenComplete);
		}
	}

	private void OnAnimRootTweenComplete()
	{
		m_animRootMoveTween = null;
		m_animRootTargetPos = Vector3.zero;
	}

	protected virtual void UnfoldPanel()
	{
		m_goRight.Value = true;
	}

	protected virtual void PlayRightPanelFoldAnim()
	{
		m_goRight.Value = false;
	}

	protected virtual void ShowBuffTip()
	{
		m_goBuff.Value = true;
	}

	protected virtual void PlayBuffTipCloseAnim()
	{
		m_goBuff.Value = false;
	}
}
