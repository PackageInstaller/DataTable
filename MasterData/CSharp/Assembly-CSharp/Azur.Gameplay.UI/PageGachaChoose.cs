using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("pageGachaChoose")]
public class PageGachaChoose : Page
{
	protected const string GO_OWN = "go_own";

	protected const string BTN_CHOOSE = "btn_choose";

	protected const string LIST_HERO = "list_hero";

	protected const string TXT_PROGRESS = "txt_progress";

	protected const string TAB_HERO = "tab_hero";

	protected const string TAB_HERO_VAL = "tab_hero_val";

	protected const string BTN_CLOSE = "btn_close";

	protected const string TXT_NUM = "txt_num";

	protected const string BTN_QUIT = "btn_quit";

	protected const string GO_QUIT = "go_quit";

	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_TIP = "txt_tip";

	protected const string TXT_PROGRESS_TIPS = "txt_progressTips";

	protected const string TXT_TOP_TIP = "txt_topTip";

	protected const string TXT_BOTTOM_TIP = "txt_bottomTip";

	protected const string GO_NUM = "go_num";

	protected const string GO_TIPS = "go_tips";

	protected GameObjectBinderWrapBool m_goOwn;

	protected LButtonBinderWrap<UnityAction> m_btnChoose;

	protected LListBinderModuleWrap<CellGachaChooseHero> m_listHero;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProgress;

	protected LTabGroupBinderWrap<UnityAction<int>> m_tabHero;

	protected LTabGroupBinderWrapInt m_tabHeroVal;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LButtonBinderWrap<UnityAction> m_btnQuit;

	protected GameObjectBinderWrapBool m_goQuit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProgressTips;

	protected LHyperTextBinderWrap<string> m_txtTopTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBottomTip;

	protected GameObjectBinderWrapBool m_goNum;

	protected GameObjectBinderWrapBool m_goTips;

	protected const string RECT_HERO = "rect_hero";

	protected RectTransform m_rectHero;

	private TDGachaPool tDGachaPool;

	private int m_currentSelectedIndex;

	private List<int> m_selectedHeroIds = new List<int>();

	private bool m_isMultiSelectMode;

	private int m_unclaimed;

	private LTabGroup m_tabGroup;

	private Dictionary<int, CellGachaChooseHero> m_cellGachaChooseItemList = new Dictionary<int, CellGachaChooseHero>();

	private const string GamepadBottomGroup_Default = "Default";

	private const string GamepadBottomGroup_More = "More";

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectHero = bind.GetComponent<RectTransform>("rect_hero");
		m_goOwn = new GameObjectBinderWrapBool("go_own", bind);
		m_btnChoose = new LButtonBinderWrap<UnityAction>("btn_choose", bind);
		m_listHero = new LListBinderModuleWrap<CellGachaChooseHero>("list_hero", bind, this);
		m_txtProgress = new LTextMeshProUGUIBinderWrap<string>("txt_progress", bind);
		m_tabHero = new LTabGroupBinderWrap<UnityAction<int>>("tab_hero", bind);
		m_tabHeroVal = new LTabGroupBinderWrapInt("tab_hero_val", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_btnQuit = new LButtonBinderWrap<UnityAction>("btn_quit", bind);
		m_goQuit = new GameObjectBinderWrapBool("go_quit", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtTip = new LTextMeshProUGUIBinderWrap<string>("txt_tip", bind);
		m_txtProgressTips = new LTextMeshProUGUIBinderWrap<string>("txt_progressTips", bind);
		m_txtTopTip = new LHyperTextBinderWrap<string>("txt_topTip", bind);
		m_txtBottomTip = new LTextMeshProUGUIBinderWrap<string>("txt_bottomTip", bind);
		m_goNum = new GameObjectBinderWrapBool("go_num", bind);
		m_goTips = new GameObjectBinderWrapBool("go_tips", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listHero.Dispose();
	}

	public override void Created()
	{
		m_tabGroup = m_rectHero.GetComponent<LTabGroup>();
		m_btnChoose.Add = OnClickChoose;
		m_listHero.SetOnAddAction(OnAddCellGachaChooseItem);
		m_listHero.SetOnDeleteAction(OnDeleteCellGachaChooseItem);
		m_tabHero.Add = OnSelectTab;
		m_btnClose.Add = OnClickClose;
		m_btnQuit.Add = OnClickQuit;
	}

	public override void Destroy()
	{
		m_btnChoose.Remove = OnClickChoose;
		m_btnClose.Remove = OnClickClose;
		m_btnQuit.Remove = OnClickQuit;
		m_tabHero.Remove = OnSelectTab;
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (options != null && options is PageGachaChooseOptions)
		{
			PageGachaChooseOptions pageGachaChooseOptions = options as PageGachaChooseOptions;
			SetData(pageGachaChooseOptions.tDGachaPool, pageGachaChooseOptions.tDGacha, pageGachaChooseOptions.poolInfo);
		}
	}

	public override void OnClose()
	{
	}

	private void SetData(TDGachaPool tDGachaPool, TDGacha tDGacha, GachaPoolInfo poolInfo)
	{
		if (tDGachaPool.hero_SSR == null || tDGachaPool.hero_SSR.Count == 0)
		{
			MJLog.LogError("PageGachaChoose.SetData: hero_SSR is null or empty");
			return;
		}
		this.tDGachaPool = tDGachaPool;
		int num = (m_unclaimed = AzurWorld.GachaMgr.GetSelfChooseClaimCount(tDGachaPool.gachaId) - (int)poolInfo.gachaPool.receivedSelfChooseCount);
		m_isMultiSelectMode = m_unclaimed > 1;
		m_selectedHeroIds.Clear();
		m_currentSelectedIndex = -1;
		m_listHero.Count = tDGachaPool.hero_SSR.Count;
		foreach (KeyValuePair<int, CellGachaChooseHero> cellGachaChooseItem in m_cellGachaChooseItemList)
		{
			CellGachaChooseHero value = cellGachaChooseItem.Value;
			value.SetSelect(isSelect: false, m_unclaimed == 1);
			value.SetMultiSelectState(0, m_isMultiSelectMode);
		}
		m_currentSelectedIndex = -1;
		int poolDrawCount = (int)poolInfo.gachaPool.poolDrawCount;
		int num2;
		int num3;
		if (poolDrawCount < tDGacha.selfChoose)
		{
			num2 = poolDrawCount;
			num3 = tDGacha.selfChoose;
		}
		else if (tDGacha.selfChooseLoop > 0)
		{
			num2 = (poolDrawCount - tDGacha.selfChoose) % tDGacha.selfChooseLoop;
			num3 = tDGacha.selfChooseLoop;
		}
		else
		{
			num2 = tDGacha.selfChoose;
			num3 = tDGacha.selfChoose;
		}
		m_txtTopTip.Value = (AppConfigManager.IsMobilePlatformForUI ? TDWordsTable.GetValue("ui_gacha_avatar_choice_actiontips_mobile") : string.Format(TDWordsTable.GetValue("ui_gacha_avatar_choice_actiontips_pc"), "UI/Page/GachaChoose/tex_gacha_selecet_icon_search.png"));
		m_txtProgress.Value = "<size=50>" + num2 + "</size>/" + num3;
		m_goTips.Value = num <= 0;
		m_txtBottomTip.Value = string.Format(TDWordsTable.GetValue("ui_gacha_avatar_choice_currentprogress"), num3 - num2);
		m_goOwn.Value = num > 0;
		m_goTips.Value = num <= 0;
		m_goQuit.Value = false;
		SetSelNum();
		m_txtTitle.Value = TDWordsTable.GetValue("ui_gacha_selfchoose_title");
		m_txtTip.Value = string.Format(TDWordsTable.GetValue("ui_gacha_selfchoose_desc"), tDGacha.gachaName.value, num3);
		m_txtProgressTips.Value = TDWordsTable.GetValue("ui_gacha_selfchoose_step");
		UpdateChooseButtonState();
	}

	private void OnAddCellGachaChooseItem(GameObject obj, int index, bool flag, CellGachaChooseHero cell)
	{
		if (tDGachaPool.hero_SSR == null || index < 0 || index >= tDGachaPool.hero_SSR.Count)
		{
			MJLog.LogError("PageGachaChoose.OnAddCellGachaChooseItem: invalid index or hero_SSR is null");
			return;
		}
		List<int> list = tDGachaPool.hero_SSR.get_Item(index);
		if (list == null || list.Count == 0)
		{
			MJLog.LogError("PageGachaChoose.OnAddCellGachaChooseItem: heroList is null or empty");
			return;
		}
		cell.SetData(list.get_Item(1), index, m_tabGroup);
		cell.SetMultiSelectState(0, m_isMultiSelectMode);
		cell.SetOnMinusClick(RemoveHeroFromSelection);
		cell.SetOnCellClick(OnCellClicked);
		GachaChooseTabHoverHandler gachaChooseTabHoverHandler = obj.GetComponent<GachaChooseTabHoverHandler>();
		if (gachaChooseTabHoverHandler == null)
		{
			gachaChooseTabHoverHandler = obj.AddComponent<GachaChooseTabHoverHandler>();
		}
		gachaChooseTabHoverHandler.SetHoverActions(() =>
		{
			OnTabHoverEnter(index);
		}, OnTabHoverExit);
		m_cellGachaChooseItemList.Add(index, cell);
	}

	private void OnDeleteCellGachaChooseItem(GameObject obj, int index, bool flag, CellGachaChooseHero cell)
	{
		GachaChooseTabHoverHandler component = obj.GetComponent<GachaChooseTabHoverHandler>();
		if (component != null)
		{
			component.SetHoverActions(null, null);
		}
		m_cellGachaChooseItemList.Remove(index);
	}

	public void OnTabHoverEnter(int index)
	{
		TabSelect(index, playAnimation: false);
	}

	private void OnTabHoverExit()
	{
		m_tabGroup.DeselectAll();
		if (!m_isMultiSelectMode)
		{
			UpdateSingleSelectUI(showTabSelection: false);
			return;
		}
		m_currentSelectedIndex = -1;
		foreach (KeyValuePair<int, CellGachaChooseHero> cellGachaChooseItem in m_cellGachaChooseItemList)
		{
			cellGachaChooseItem.Value.SetSelect(isSelect: false, showFrame: false, playAnimation: false);
		}
		UpdateChooseButtonState();
	}

	private void OnClickChoose()
	{
		ConfirmSelection();
	}

	private void OnClickChooseMore()
	{
		if (m_selectedHeroIds.Count == 0)
		{
			m_isMultiSelectMode = true;
			AddHeroAtIndexToSelection(m_currentSelectedIndex);
			UpdateMultiSelectUI();
		}
		else
		{
			ConfirmSelection();
		}
	}

	private void OnClickQuit()
	{
		m_selectedHeroIds.Clear();
		m_isMultiSelectMode = m_unclaimed > 1;
		m_goQuit.Value = false;
		SetSelNum();
		foreach (KeyValuePair<int, CellGachaChooseHero> cellGachaChooseItem in m_cellGachaChooseItemList)
		{
			cellGachaChooseItem.Value.SetMultiSelectState(0, m_isMultiSelectMode);
		}
		UpdateChooseButtonState();
	}

	private void AddHeroAtIndexToSelection(int index)
	{
		if (tDGachaPool.hero_SSR != null && index >= 0 && index < tDGachaPool.hero_SSR.Count)
		{
			List<int> list = tDGachaPool.hero_SSR.get_Item(index);
			if (list != null && list.Count != 0 && m_selectedHeroIds.Count < m_unclaimed)
			{
				m_selectedHeroIds.Add(list.get_Item(1));
			}
		}
	}

	private void RemoveHeroFromSelection(int heroId)
	{
		m_selectedHeroIds.Remove(heroId);
		UpdateMultiSelectUI();
	}

	private void UpdateMultiSelectUI()
	{
		SetSelNum();
		m_goQuit.Value = m_selectedHeroIds.Count > 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int selectedHeroId in m_selectedHeroIds)
		{
			if (dictionary.ContainsKey(selectedHeroId))
			{
				dictionary.get_Item(selectedHeroId)++;
			}
			else
			{
				dictionary.set_Item(selectedHeroId, 1);
			}
		}
		foreach (KeyValuePair<int, CellGachaChooseHero> cellGachaChooseItem in m_cellGachaChooseItemList)
		{
			int key = cellGachaChooseItem.Key;
			CellGachaChooseHero value = cellGachaChooseItem.Value;
			if (tDGachaPool.hero_SSR != null && key >= 0 && key < tDGachaPool.hero_SSR.Count)
			{
				List<int> list = tDGachaPool.hero_SSR.get_Item(key);
				if (list != null && list.Count != 0)
				{
					int key2 = list.get_Item(1);
					int selectCount = (dictionary.ContainsKey(key2) ? dictionary.get_Item(key2) : 0);
					value.SetMultiSelectState(selectCount, isMultiSelectMode: true);
				}
			}
		}
		UpdateChooseButtonState();
		if ((bool)inputActionBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName("More", "Default", bDispatchEvent: true);
		}
	}

	private void UpdateChooseButtonState()
	{
		if (m_btnChoose.bindData.obj is LButton lButton)
		{
			lButton.interactable = m_selectedHeroIds.Count > 0;
		}
	}

	private void UpdateSingleSelectUI(bool showTabSelection)
	{
		m_currentSelectedIndex = -1;
		bool flag = m_selectedHeroIds.Count > 0;
		int num = (flag ? m_selectedHeroIds.get_Item(0) : 0);
		foreach (KeyValuePair<int, CellGachaChooseHero> cellGachaChooseItem in m_cellGachaChooseItemList)
		{
			bool flag2 = false;
			int key = cellGachaChooseItem.Key;
			if (flag && tDGachaPool.hero_SSR != null && key >= 0 && key < tDGachaPool.hero_SSR.Count)
			{
				List<int> list = tDGachaPool.hero_SSR.get_Item(key);
				flag2 = list != null && list.Count > 0 && list.get_Item(1) == num;
			}
			cellGachaChooseItem.Value.SetSelect(flag2 & showTabSelection, showFrame: false, playAnimation: false);
			cellGachaChooseItem.Value.SetMultiSelectState(flag2 ? 1 : 0, isMultiSelectMode: false);
			if (flag2)
			{
				m_currentSelectedIndex = key;
			}
		}
		SetSelNum();
		UpdateChooseButtonState();
		if ((bool)inputActionBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName("Default", "Default", bDispatchEvent: true);
		}
	}

	private void SetSelNum()
	{
		m_txtNum.Value = ((m_unclaimed > 0) ? string.Format(TDWordsTable.Get("ui_gacha_avatar_choice_count", $"{m_selectedHeroIds.Count}/{m_unclaimed}")) : "");
	}

	private void ConfirmSelection()
	{
		if (m_selectedHeroIds.Count == 0)
		{
			return;
		}
		int intVal = TDGameTable.GetData("HERO_MAX_GRADE").intVal;
		List<int> list = new List<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int selectedHeroId in m_selectedHeroIds)
		{
			if (dictionary.ContainsKey(selectedHeroId))
			{
				dictionary.get_Item(selectedHeroId)++;
				continue;
			}
			dictionary.set_Item(selectedHeroId, 1);
			list.Add(selectedHeroId);
		}
		string text = "";
		for (int i = 0; i < list.Count; i++)
		{
			int key = list.get_Item(i);
			TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(key);
			if (!(data == null))
			{
				text = ((!string.IsNullOrEmpty(text)) ? (text + string.Format(TDWordsTable.GetValue("ui_gacha_avatar_choice_mutiwithdot"), data.name.value, dictionary.get_Item(key))) : (text + string.Format(TDWordsTable.GetValue("ui_gacha_avatar_choice_muti"), data.name.value, dictionary.get_Item(key))));
			}
		}
		string text2 = string.Format(TDWordsTable.GetValue("ui_gacha_avatar_choice"), text);
		string text3 = "";
		foreach (int item in list)
		{
			TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(item);
			if (data2 == null)
			{
				continue;
			}
			HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(item);
			bool num = heroByConfigId != null;
			int num2 = heroByConfigId?.heroGrade ?? 0;
			int canGradeUpCount = GetCanGradeUpCount(item);
			int num3 = (num ? 1 : 0) + num2 + canGradeUpCount + dictionary.get_Item(item) - (intVal + 1);
			if (num3 <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<int, TDGachaAddReward> item2 in TDBaseTable<TDGachaAddRewardTable, TDGachaAddReward, int>.GetInstance())
			{
				TDGachaAddReward value = item2.Value;
				if (value.type == 1 && value.rarity == data2.rarity && intVal + 1 < value.minCount)
				{
					List<RewardData> list2 = DataUtil.ParseRewardConfig(value.reward);
					if (list2 != null && list2.Count > 0)
					{
						RewardData data3 = list2.get_Item(0);
						int num4 = data3.itemNum * num3;
						string rewardName = RewardUtil.GetRewardName(data3);
						text3 = text3 + string.Format(TDWordsTable.GetValue("ui_gacha_avatar_choice_warning"), data2.name.value, rewardName, num4) + "\n";
					}
					break;
				}
			}
		}
		if (!string.IsNullOrEmpty(text3))
		{
			text2 = text2 + "\n" + text3;
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = text2;
		pageCommonTipParams.confirmCallback = () =>
		{
			AzurWorld.GachaMgr.ReqGachaPlayChooseerHero(tDGachaPool.gachaId, m_selectedHeroIds.ToArray());
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnClickDetail()
	{
		if (tDGachaPool == null || tDGachaPool.hero_SSR == null || tDGachaPool.hero_SSR.Count == 0)
		{
			return;
		}
		if (m_currentSelectedIndex < 0 || m_currentSelectedIndex >= tDGachaPool.hero_SSR.Count)
		{
			MJLog.LogError("PageGachaChoose.OnClickDetail: m_currentSelectedIndex out of range");
			return;
		}
		List<int> list = tDGachaPool.hero_SSR.get_Item(m_currentSelectedIndex);
		if (list == null || list.Count == 0)
		{
			MJLog.LogError("PageGachaChoose.OnClickDetail: heroList is null or empty");
			return;
		}
		int value = list.get_Item(1);
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		using LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set(1, value);
		luaOptions.table.Set("heroIdList", luaTable);
		luaOptions.table.Set("pageType", 2);
		UIManager.Open("pageHero", luaOptions);
	}

	private void OnSelectTab(int index)
	{
		if (m_unclaimed > 0)
		{
			TabSelect(index, playAnimation: true);
		}
	}

	private void TabSelect(int index, bool playAnimation)
	{
		m_currentSelectedIndex = index;
		foreach (KeyValuePair<int, CellGachaChooseHero> cellGachaChooseItem in m_cellGachaChooseItemList)
		{
			cellGachaChooseItem.Value.SetSelect(cellGachaChooseItem.Key == index, m_unclaimed == 1, playAnimation);
		}
		UpdateChooseButtonState();
	}

	private void OnCellClicked(int index)
	{
		if (m_unclaimed > 0)
		{
			if (!m_isMultiSelectMode)
			{
				m_selectedHeroIds.Clear();
				AddHeroAtIndexToSelection(index);
				UpdateSingleSelectUI(showTabSelection: true);
			}
			else if (m_selectedHeroIds.Count >= m_unclaimed)
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("tip_gacha_avatar_choice_max"));
			}
			else
			{
				AddHeroAtIndexToSelection(index);
				UpdateMultiSelectUI();
			}
		}
	}

	private void OnClickClose()
	{
		UIManager.Close("pageGachaChoose");
	}

	public static int GetCanGradeUpCount(int heroId)
	{
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId);
		if (data == null || data.gradeUpItem == null)
		{
			return 0;
		}
		int num = AzurWorld.heroMgr.GetHeroByConfigId(heroId)?.heroGrade ?? 0;
		int intVal = TDGameTable.GetData("HERO_MAX_GRADE").intVal;
		int num2 = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = num; i < Math.Min(data.gradeUpItem.Count, intVal); i++)
		{
			List<int> list = data.gradeUpItem.get_Item(i);
			if (list == null || list.Count < 2)
			{
				break;
			}
			int num3 = list.get_Item(0);
			int num4 = list.get_Item(1);
			if (!dictionary.ContainsKey(num3))
			{
				dictionary.set_Item(num3, AzurWorld.BagMgr.getItemNumByItemId(num3));
			}
			if (dictionary.get_Item(num3) < num4)
			{
				break;
			}
			dictionary.get_Item(num3) -= num4;
			num2++;
		}
		return num2;
	}

	public override bool GamepadEsc()
	{
		if (InputManager.IsEnableGamePad && m_goQuit.Value)
		{
			OnClickQuit();
			return true;
		}
		return base.GamepadEsc();
	}
}
