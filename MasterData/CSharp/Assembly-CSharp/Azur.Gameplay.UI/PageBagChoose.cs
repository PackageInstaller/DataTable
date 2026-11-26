using System.Collections.Generic;
using Azur.Gameplay.Log;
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

[CSPage("pageBagChoose")]
public class PageBagChoose : Page
{
	protected const string GO_NONE = "go_none";

	protected const string GO_OWN = "go_own";

	protected const string BTN_DETAIL1 = "btn_detail1";

	protected const string BTN_CHOOSE = "btn_choose";

	protected const string BTN_DETAIL = "btn_detail";

	protected const string LIST_HERO = "list_hero";

	protected const string TAB_HERO = "tab_hero";

	protected const string TAB_HERO_VAL = "tab_hero_val";

	protected const string BTN_CLOSE = "btn_close";

	protected const string GO_ONCLICK = "go_onclick";

	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_TIPS = "txt_tips";

	protected const string TXT_CLICK = "txt_click";

	protected GameObjectBinderWrapBool m_goNone;

	protected GameObjectBinderWrapBool m_goOwn;

	protected LButtonBinderWrap<UnityAction> m_btnDetail1;

	protected LButtonBinderWrap<UnityAction> m_btnChoose;

	protected LButtonBinderWrap<UnityAction> m_btnDetail;

	protected LListBinderModuleWrap<CellBagChooseItem> m_listHero;

	protected LTabGroupBinderWrap<UnityAction<int>> m_tabHero;

	protected LTabGroupBinderWrapInt m_tabHeroVal;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected GameObjectBinderWrapBool m_goOnclick;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected LTextMeshProUGUIBinderWrap<string> m_txtClick;

	protected const string RECT_HERO = "rect_hero";

	protected RectTransform m_rectHero;

	private int itemid;

	private bool preview;

	private List<RewardData> rewardDatas;

	private int m_currentSelectedIndex;

	private LTabGroup m_tabGroup;

	private Dictionary<int, CellBagChooseItem> m_CellBagChooseItemList = new Dictionary<int, CellBagChooseItem>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectHero = bind.GetComponent<RectTransform>("rect_hero");
		m_goNone = new GameObjectBinderWrapBool("go_none", bind);
		m_goOwn = new GameObjectBinderWrapBool("go_own", bind);
		m_btnDetail1 = new LButtonBinderWrap<UnityAction>("btn_detail1", bind);
		m_btnChoose = new LButtonBinderWrap<UnityAction>("btn_choose", bind);
		m_btnDetail = new LButtonBinderWrap<UnityAction>("btn_detail", bind);
		m_listHero = new LListBinderModuleWrap<CellBagChooseItem>("list_hero", bind, this);
		m_tabHero = new LTabGroupBinderWrap<UnityAction<int>>("tab_hero", bind);
		m_tabHeroVal = new LTabGroupBinderWrapInt("tab_hero_val", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_goOnclick = new GameObjectBinderWrapBool("go_onclick", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_tips", bind);
		m_txtClick = new LTextMeshProUGUIBinderWrap<string>("txt_click", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listHero.Dispose();
	}

	public override void Created()
	{
		m_tabGroup = m_rectHero.GetComponent<LTabGroup>();
		m_btnDetail1.Add = OnClickDetail;
		m_btnDetail.Add = OnClickDetail;
		m_btnChoose.Add = OnClickChoose;
		m_listHero.SetOnAddAction(OnAddCellBagChooseItem);
		m_listHero.SetOnDeleteAction(OnDeleteCellBagChooseItem);
		m_tabHero.Add = OnSelectTab;
		m_btnClose.Add = OnClickClose;
	}

	public override void Destroy()
	{
		m_btnDetail1.Remove = OnClickDetail;
		m_btnDetail.Remove = OnClickDetail;
		m_btnChoose.Remove = OnClickChoose;
		m_btnClose.Remove = OnClickClose;
		m_tabHero.Remove = OnSelectTab;
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options != null && options is PageBagChooseOptions)
		{
			PageBagChooseOptions pageBagChooseOptions = options as PageBagChooseOptions;
			preview = pageBagChooseOptions.preview;
			SetData(pageBagChooseOptions.itemId);
		}
		else if (options is LuaUIOptions { table: not null } luaUIOptions)
		{
			int data = luaUIOptions.Get<int>("itemId");
			preview = luaUIOptions.Get<bool>("preview");
			SetData(data);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
	}

	private void SetData(int itemid)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemid);
		if (data == null)
		{
			MJLog.LogError("PageBagChoose.SetData: hero_SSR is null or empty");
			return;
		}
		m_txtTitle.Value = data.name.ToString();
		m_txtTips.Value = data.desc.ToString();
		m_txtClick.Value = TDWordsTable.GetValue("ui_zixuanlibao_hero_bottom_text");
		List<RewardData> list = data.OnGetGiftBagRewardList();
		this.itemid = itemid;
		rewardDatas = list;
		m_listHero.Count = rewardDatas.Count;
		m_goOwn.Value = false;
		m_goNone.Value = false;
		m_goOnclick.Value = true;
	}

	private void OnAddCellBagChooseItem(GameObject obj, int index, bool flag, CellBagChooseItem cell)
	{
		if (rewardDatas == null || index < 0 || index >= rewardDatas.Count)
		{
			MJLog.LogError("PageBagChoose.OnAddCellBagChooseItem: invalid index or hero_SSR is null");
		}
		else
		{
			cell.SetData(style: (rewardDatas.Count < 10) ? ((rewardDatas.Count > 5) ? BagChooseStyle.narrow : BagChooseStyle.wide) : BagChooseStyle.sml, heroId: rewardDatas.get_Item(index).itemId, index: index, tabGroup: m_tabGroup);
			m_CellBagChooseItemList.Add(index, cell);
		}
	}

	private void OnDeleteCellBagChooseItem(GameObject obj, int index, bool flag, CellBagChooseItem cell)
	{
		m_CellBagChooseItemList.Remove(index);
	}

	private void OnClickChoose()
	{
		if (rewardDatas == null || m_currentSelectedIndex < 0 || m_currentSelectedIndex >= rewardDatas.Count)
		{
			MJLog.LogError("PageBagChoose.OnAddCellBagChooseItem: invalid index or hero_SSR is null");
			return;
		}
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(rewardDatas.get_Item(m_currentSelectedIndex).itemId);
		if (!(data != null))
		{
			return;
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = string.Format(TDWordsTable.GetValue("ui_zixuanlibao_hero_confirm_text"), data.name.value);
		pageCommonTipParams.confirmCallback = () =>
		{
			RewardData rewardData = rewardDatas.get_Item(m_currentSelectedIndex);
			ulong[] args = new ulong[2]
			{
				(ulong)rewardData.itemType,
				(ulong)rewardData.itemId
			};
			AzurWorld.BagMgr.ReqUseItem(itemid, (uint)rewardData.itemNum, args, (Rewards rewards) =>
			{
				if (rewards != null)
				{
					UIManager.Close("pageBagChoose");
					AzurWorld.RewardManager.ShowReward(rewards, 0, fromShop: false, sort: false);
				}
			});
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnClickDetail()
	{
		if (rewardDatas == null || rewardDatas.Count == 0)
		{
			return;
		}
		if (m_currentSelectedIndex < 0 || m_currentSelectedIndex >= rewardDatas.Count)
		{
			MJLog.LogError("PageBagChoose.OnClickDetail: m_currentSelectedIndex out of range");
			return;
		}
		int itemId = rewardDatas.get_Item(m_currentSelectedIndex).itemId;
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		using LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set(1, itemId);
		luaOptions.table.Set("heroIdList", luaTable);
		luaOptions.table.Set("pageType", 2);
		UIManager.Open("pageHero", luaOptions);
	}

	private void OnSelectTab(int index)
	{
		if (m_currentSelectedIndex == 0)
		{
			if (preview)
			{
				m_goOwn.Value = false;
				m_goNone.Value = true;
			}
			else
			{
				m_goOwn.Value = true;
				m_goNone.Value = false;
			}
			m_goOnclick.Value = false;
		}
		m_currentSelectedIndex = index;
		foreach (KeyValuePair<int, CellBagChooseItem> cellBagChooseItem in m_CellBagChooseItemList)
		{
			cellBagChooseItem.Value.SetSelect(cellBagChooseItem.Key == index);
		}
	}

	private void OnClickClose()
	{
		UIManager.Close("pageBagChoose");
	}
}
