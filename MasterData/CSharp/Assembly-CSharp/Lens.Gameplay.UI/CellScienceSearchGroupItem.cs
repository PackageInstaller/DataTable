using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScienceSearchGroupItem : UIModule
{
	private const string LIST_BIND = "listBind";

	private const string TITLE = "title";

	private LListBinderModuleWrap<CellScienceSearchItem> m_listBind;

	private LTextMeshProUGUIBinderWrap<string> m_title;

	private const string ROOT = "root";

	private const string LIST_VIEW = "listView";

	private RectTransform m_root;

	private LList m_listView;

	private List<CellScienceSearchItem.CellScienceSearchData> m_dataList;

	private int m_index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_root = bind.GetComponent<RectTransform>("root");
		m_listView = bind.GetComponent<LList>("listView");
		m_listBind = new LListBinderModuleWrap<CellScienceSearchItem>("listBind", bind, this);
		m_title = new LTextMeshProUGUIBinderWrap<string>("title", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBind.Dispose();
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_listBind.SetOnAddAction(OnAddItem);
		m_listBind.SetOnDeleteAction(OnItemUnUse);
	}

	public void SetData(List<CellScienceSearchItem.CellScienceSearchData> dataList, int index)
	{
		m_dataList = dataList;
		m_index = index;
		Refresh();
	}

	private void Refresh()
	{
		gameObject.ActiveTrans(m_dataList.Count > 0);
		m_listBind.Count = m_dataList.Count;
		m_title.Value = TDWordsTable.Get($"home_technology_tips_0{m_index + 1}");
	}

	private void OnAddItem(GameObject go, int index, bool isAnima, CellScienceSearchItem cell)
	{
		cell.SetData(m_dataList.get_Item(index));
		PageScienceSearch pageScienceSearch = parent as PageScienceSearch;
		cell.OnSelecteItem(pageScienceSearch.SelectedTechTreeID);
		m_listView.SetTableComponent(bAdd: true, index, cell);
	}

	private void OnItemUnUse(GameObject go, int index, bool isAnima, CellScienceSearchItem cell)
	{
		m_listView.SetTableComponent(bAdd: false, index);
	}

	public void OnSelecteItem(int id)
	{
		if (m_listView.tableComponent == null)
		{
			return;
		}
		PageScienceSearch pageScienceSearch = parent as PageScienceSearch;
		foreach (KeyValuePair<int, UIModule> item in m_listView.tableComponent)
		{
			item.Deconstruct(out var _, out var value);
			if (value is CellScienceSearchItem cellScienceSearchItem)
			{
				cellScienceSearchItem.OnSelecteItem(pageScienceSearch.SelectedTechTreeID);
			}
		}
	}
}
