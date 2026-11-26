using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysEnemyDetail")]
public class pageAbbysEnemyDetail : Page
{
	private const string LIST_ENEMY = "list_enemy";

	private const string TXT_ENEMYNAME = "txt_enemyName";

	private const string TXT_ENEMYLEVEL = "txt_enemyLevel";

	private const string TXT_ENEMYDESC = "txt_enemyDesc";

	private const string ONSELECT_YABMENU_GROUP = "onSelect_TabMenu_Group";

	private const string SELECT_TAB_INDEX = "m_selectTabIndex";

	private const string TAB_LIST = "tab_list";

	private const string GO_GAMEPAD_L1_R1 = "go_gamepad_l1_r1";

	private LGridViewBinderModuleWrap<CellIconUnit> m_listEnemy;

	private LTextMeshProUGUIBinderWrap<string> m_txtEnemyName;

	private LTextMeshProUGUIBinderWrap<string> m_txtEnemyLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtEnemyDesc;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectTabMenuGroup;

	private LTabGroupBinderWrapInt m_selectTabIndex;

	private LListBinderModuleWrap<cellAbbysEnemyTabItemVertical> m_tabList;

	private GameObjectBinderWrapBool m_goGamepadL1R1;

	private const string RECT_MODEULCOMMONTIPBASE = "rect_moduleCommonTipBase";

	private const string ANIM_CONTENT = "anim_content";

	private RectTransform m_rectModuleCommonTipBase;

	private Animation m_animContent;

	private AbbysStore m_abbysStore;

	private ModuleCommonTipBase m_moduleCommonTipBase;

	private List<AbbysEnemyItemDaya> m_enemyInfos;

	private List<CellIconUnit> m_enemyEntiy;

	private AbyssModeType m_abyssMode;

	private int m_levelId;

	private int m_teamIndex;

	private int m_lastTeamIndex;

	private int m_selectIndex;

	private TimerComponent m_timer;

	private bool isInit;

	private Action m_closeCallBack;

	private Action m_openCallBack;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listEnemy = new LGridViewBinderModuleWrap<CellIconUnit>("list_enemy", bind, this);
		m_txtEnemyName = new LTextMeshProUGUIBinderWrap<string>("txt_enemyName", bind);
		m_txtEnemyLevel = new LTextMeshProUGUIBinderWrap<string>("txt_enemyLevel", bind);
		m_txtEnemyDesc = new LTextMeshProUGUIBinderWrap<string>("txt_enemyDesc", bind);
		m_onSelectTabMenuGroup = new LTabGroupBinderWrap<UnityAction<int>>("onSelect_TabMenu_Group", bind);
		m_selectTabIndex = new LTabGroupBinderWrapInt("m_selectTabIndex", bind);
		m_tabList = new LListBinderModuleWrap<cellAbbysEnemyTabItemVertical>("tab_list", bind, this);
		m_rectModuleCommonTipBase = bind.GetComponent<RectTransform>("rect_moduleCommonTipBase");
		m_animContent = bind.GetComponent<Animation>("anim_content");
		m_goGamepadL1R1 = new GameObjectBinderWrapBool("go_gamepad_l1_r1", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_tabList.Dispose();
		m_listEnemy.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_enemyEntiy = new List<CellIconUnit>();
		m_enemyInfos = new List<AbbysEnemyItemDaya>();
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_moduleCommonTipBase = AddModule<ModuleCommonTipBase, GameObject>(this, m_rectModuleCommonTipBase.gameObject);
		m_listEnemy.SetOnAddAction(OnRefreshCell);
		m_onSelectTabMenuGroup.Add = OnSelectedTabGroup;
		m_tabList.SetOnAddAction(OnRefreshTabItem);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L1, OnL1Key);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R1, OnR1Key);
	}

	public override void OnPreOpen()
	{
		base.OnOpen();
		ArgeAbbysEnemyDetailOption argeAbbysEnemyDetailOption = options as ArgeAbbysEnemyDetailOption;
		m_abyssMode = argeAbbysEnemyDetailOption.abyssMode;
		m_levelId = argeAbbysEnemyDetailOption.m_levelId;
		m_teamIndex = argeAbbysEnemyDetailOption.teamIndex;
		m_closeCallBack = argeAbbysEnemyDetailOption.closeCallBack;
		m_openCallBack = argeAbbysEnemyDetailOption.openCallBack;
		InitCommonTipModule();
		InitPage();
		TDAbbysLevel levelConfig = GetLevelConfig();
		m_tabList.Count = 0;
		m_tabList.Count = levelConfig.dungeonId.Count;
		m_goGamepadL1R1.Value = m_tabList.Count > 1;
		m_openCallBack?.Invoke();
	}

	public override void OnClose()
	{
		base.OnClose();
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L1, OnL1Key);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R1, OnR1Key);
		m_closeCallBack?.Invoke();
		m_enemyEntiy.Clear();
		m_enemyInfos.Clear();
	}

	private void InitCommonTipModule()
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = new ModuleCommonTipBase.ModuleCommonTipBaseParams();
		moduleCommonTipBaseParams.txtTitle = TDWordsTable.GetData("residual_code_pageentrustenemydetail_01").words.value;
		moduleCommonTipBaseParams.txtCancel = null;
		moduleCommonTipBaseParams.txtConfirm = null;
		moduleCommonTipBaseParams.hideConfirm = true;
		moduleCommonTipBaseParams.hideCancel = true;
		m_moduleCommonTipBase.SetInitModule(moduleCommonTipBaseParams);
		m_moduleCommonTipBase.SetGeneralCallBack(OnClosePage, OnClosePage, OnClosePage);
	}

	private void OnRefreshTabItem(GameObject obj, int index, bool flag, cellAbbysEnemyTabItemVertical cell)
	{
		cell.OnInit(index);
	}

	private void OnSelectedTabGroup(int tabID)
	{
		m_teamIndex = tabID;
		if (m_lastTeamIndex != m_teamIndex)
		{
			InitPage();
		}
		m_timer.AddTimerOnce("RefreshNavAfterTabSwitch", (float _) =>
		{
			navigationBinding?.ResetCurrentArea();
		}, 0.15f);
	}

	private void OnL1Key(bool isPressed)
	{
		if (InputManager.IsEnableGamePad)
		{
			int num = m_teamIndex - 1;
			if (num < 0)
			{
				num = m_tabList.Count - 1;
			}
			OnSelectedTabGroup(num);
		}
	}

	private void OnR1Key(bool isPressed)
	{
		if (InputManager.IsEnableGamePad)
		{
			int num = m_teamIndex + 1;
			if (num >= m_tabList.Count)
			{
				num = 0;
			}
			OnSelectedTabGroup(num);
		}
	}

	private void OnClosePage()
	{
		UIManager.Close(name);
	}

	private TDAbbysLevel GetLevelConfig()
	{
		List<TDAbbysLevel> modeLevelList = m_abbysStore.GetModeLevelList(m_abyssMode);
		TDAbbysLevel result = default;
		foreach (TDAbbysLevel item in modeLevelList)
		{
			if (item.id == m_levelId)
			{
				result = item;
				return result;
			}
		}
		return result;
	}

	private void InitPage()
	{
		m_selectIndex = 0;
		TDAbbysLevel levelConfig = GetLevelConfig();
		m_selectTabIndex.Value = ((m_teamIndex >= 0) ? m_teamIndex : 0);
		if (levelConfig.dungeonId.Count <= m_teamIndex)
		{
			MJLog.LogError("TeamIndex下标错误：{0}，当前关卡间数：{1}", m_teamIndex, levelConfig.dungeonId.Count);
		}
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(levelConfig.dungeonId.get_Item(m_teamIndex));
		List<int> dungeonEnemySortData = GetDungeonEnemySortData(data);
		m_enemyInfos.Clear();
		m_enemyEntiy.Clear();
		for (int i = 0; i < dungeonEnemySortData.Count; i++)
		{
			m_enemyInfos.Add(new AbbysEnemyItemDaya
			{
				selectIndex = m_selectIndex,
				index = i,
				id = dungeonEnemySortData.get_Item(i),
				level = data.diffType
			});
		}
		m_lastTeamIndex = m_teamIndex;
		m_listEnemy.Count = m_enemyInfos.Count;
		m_animContent.Stop();
		m_animContent.Rewind();
		m_animContent.Play();
		RefreshSelectInfo();
	}

	private void OnClick_select(LuaTable heroCell)
	{
		LuaTable luaTable = heroCell.SafeGet<LuaTable>("bind");
		if (luaTable == null)
		{
			return;
		}
		int num = luaTable.SafeGet<int>("index");
		if (m_selectIndex != num && heroCell != null)
		{
			m_selectIndex = num;
			m_animContent.Stop();
			m_animContent.Rewind();
			m_animContent.Play();
			for (int i = 0; i < m_enemyEntiy.Count; i++)
			{
				m_enemyEntiy.get_Item(i).SetSelectedShow(i == num);
			}
			RefreshSelectInfo();
		}
	}

	private void RefreshSelectInfo()
	{
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(m_enemyInfos.get_Item(m_selectIndex).id);
		m_txtEnemyName.Value = data.name.value;
		m_txtEnemyLevel.Value = $"Lv.{m_enemyInfos.get_Item(m_selectIndex).level}";
		m_txtEnemyDesc.Value = data.desc.value;
	}

	public List<int> GetDungeonEnemySortData(TDDungeon dungeonTpl)
	{
		List<List<int>> enemy = dungeonTpl.enemy;
		Dictionary<int, int> dictionary = new Dictionary<int, int>
		{
			{ 1, 3 },
			{ 2, 2 },
			{ 3, 1 }
		};
		List<AbbysEnemySortItem> list = new List<AbbysEnemySortItem>();
		for (int i = 0; i < enemy.Count; i++)
		{
			List<int> list2 = enemy.get_Item(i);
			if (list2 == null)
			{
				continue;
			}
			List<int> list3 = list2;
			if (list3.Count >= 2)
			{
				int num = Convert.ToInt32(list3.get_Item(0));
				TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(num);
				if (!(data == null))
				{
					dictionary.TryGetValue(data.enemyType, out var value);
					list.Add(new AbbysEnemySortItem
					{
						id = num,
						priority = value,
						originalIndex = i
					});
				}
			}
		}
		List<int> list4 = new List<int>();
		foreach (AbbysEnemySortItem item in list)
		{
			list4.Add(item.id);
		}
		return list4;
	}

	private void OnRefreshCell(GameObject obj, int index, bool flag, CellIconUnit cell)
	{
		Action<LuaTable> value = OnClick_select;
		AbbysEnemyItemDaya abbysEnemyItemDaya = m_enemyInfos.get_Item(index);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("level", abbysEnemyItemDaya.level);
		luaTable.Set("index", index);
		luaTable.Set("callback", value);
		cell.SetBossDataContent(abbysEnemyItemDaya.id, luaTable);
		m_enemyEntiy.Add(cell);
		cell.SetSelectedShow(m_selectIndex == index);
	}
}
