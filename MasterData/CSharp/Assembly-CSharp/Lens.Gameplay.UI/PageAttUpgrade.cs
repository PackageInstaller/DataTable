using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageAttUpgrade")]
public class PageAttUpgrade : Page
{
	protected const string MODULE_UPGRATE_BASE = "module_UpgrateBase";

	protected const string SCROLL_LIST_ATT = "scrollList_att";

	protected UIBindingBinderWrap<ModuleUpgrateBase> m_moduleUpgrateBase;

	protected LTableViewBinderWrapTable m_scrollListAtt;

	private UnityAction<GameObject, int, bool, CellAttUpgrate> m_scrollList_att_CellAttUpgrate_action;

	private TableComponent<CellAttUpgrate> m_scrollList_attCellAttUpgrateTable;

	private readonly List<CellAttUpgrateParams> m_attData = new List<CellAttUpgrateParams>();

	private Action m_callback;

	private void AddscrollListAttAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellAttUpgrateItem")
		{
			CellAttUpgrate arg = m_scrollList_attCellAttUpgrateTable.Spawn(go, index);
			m_scrollList_att_CellAttUpgrate_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleUpgrateBase = new UIBindingBinderWrap<ModuleUpgrateBase>("module_UpgrateBase", bind, this);
		m_scrollListAtt = new LTableViewBinderWrapTable("scrollList_att", bind);
		m_scrollList_attCellAttUpgrateTable = AddComponent<TableComponent<CellAttUpgrate>>();
		m_scrollListAtt.SetOnAddAction(AddscrollListAttAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleUpgrateBase.Dispose();
	}

	public override void Created()
	{
		m_scrollList_att_CellAttUpgrate_action = OnScrollListAttAdd;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_callback = null;
		m_attData.Clear();
		if (options is PageAttUpgradeOptions pageAttUpgradeOptions)
		{
			m_callback = pageAttUpgradeOptions.callback;
			RefreshHeroPage(pageAttUpgradeOptions.oldAttDic, pageAttUpgradeOptions.newAttDic, pageAttUpgradeOptions.txtTitle, pageAttUpgradeOptions.txtSubTitle);
		}
		else if (options is LuaUIOptions { table: not null } luaUIOptions)
		{
			m_callback = luaUIOptions.Get<Action>("callback");
			string title = luaUIOptions.Get<string>("txtTitle");
			string subTitle = luaUIOptions.Get<string>("txtSubTitle");
			Dictionary<int, float> oldAttDic = ParseAttDic(luaUIOptions.table?.Get<LuaTable>("oldAttDic"));
			Dictionary<int, float> newAttDic = ParseAttDic(luaUIOptions.table?.Get<LuaTable>("newAttDic"));
			RefreshHeroPage(oldAttDic, newAttDic, title, subTitle);
		}
	}

	public override void OnClose()
	{
		m_callback?.Invoke();
		m_callback = null;
		base.OnClose();
	}

	private void RefreshHeroPage(Dictionary<int, float> oldAttDic, Dictionary<int, float> newAttDic, string title, string subTitle)
	{
		RefreshUpgradeBase(title, subTitle);
		if (oldAttDic == null || newAttDic == null)
		{
			m_scrollListAtt.Count = 0;
			return;
		}
		List<int> attIdListByShowTypeLvUp = TDBattleInfoTable.getAttIdListByShowTypeLvUp();
		for (int i = 0; i < attIdListByShowTypeLvUp.Count; i++)
		{
			int num = attIdListByShowTypeLvUp.get_Item(i);
			oldAttDic.TryGetValue(num, out var value);
			newAttDic.TryGetValue(num, out var value2);
			if (!Mathf.Approximately(value, value2))
			{
				TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(num);
				m_attData.Add(new CellAttUpgrateParams
				{
					attId = num,
					name = data.name.value,
					bCompare = true,
					curAttr = TDBattleInfoTable.getShowTxt(num, value),
					nextAttr = TDBattleInfoTable.getShowTxt(num, value2)
				});
			}
		}
		SortAttData(m_attData);
		m_scrollListAtt.Count = m_attData.Count;
	}

	private void OnScrollListAttAdd(GameObject go, int index, bool isAnim, CellAttUpgrate cell)
	{
		if (cell != null && index >= 0 && index < m_attData.Count)
		{
			cell.Refresh(m_attData.get_Item(index), index);
		}
	}

	private void RefreshUpgradeBase(string title, string subTitle)
	{
		m_moduleUpgrateBase.Value.InitModule(new ModuleUpgrateBaseParams(title ?? "Lv", subTitle ?? string.Empty, TDWordsTable.Get("upgrade_feedback_attribute_upgrade"), () =>
		{
			UIManager.Close(name);
		}));
	}

	private static Dictionary<int, float> ParseAttDic(LuaTable attTable)
	{
		Dictionary<int, float> result = new Dictionary<int, float>();
		if (attTable == null)
		{
			return result;
		}
		attTable.ForEach((int key, double value) =>
		{
			result.set_Item(key, (float)value);
		});
		return result;
	}

	private static void SortAttData(List<CellAttUpgrateParams> datas)
	{
		List<AttrSortData> list = new List<AttrSortData>(datas.Count);
		for (int i = 0; i < datas.Count; i++)
		{
			list.Add(new AttrSortData
			{
				id = datas.get_Item(i).attId
			});
		}
		AzurWorld.heroMgr.SortAttrById(list);
		Dictionary<int, int> orderMap = new Dictionary<int, int>(list.Count);
		for (int j = 0; j < list.Count; j++)
		{
			orderMap.set_Item(list.get_Item(j).id, j);
		}
		datas.Sort((CellAttUpgrateParams a, CellAttUpgrateParams b) => orderMap.get_Item(a.attId).CompareTo(orderMap.get_Item(b.attId)));
	}
}
