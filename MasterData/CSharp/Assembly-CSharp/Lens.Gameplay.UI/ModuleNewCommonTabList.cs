using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Tea.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleNewCommonTabList : UIModule
{
	public Action<int> _callback;

	public List<CellNewCommonTabItemData> dataList = new List<CellNewCommonTabItemData>();

	public bool _suppressFirstCallback;

	public LTabGroup selectTab;

	public LList list_tab;

	public TableComponent<CellNewCommonTabItem> list_tab_tableComponent;

	public RectTransform bindComponents_root;

	public override void Created()
	{
		InitUIBinding();
	}

	public void SetData(List<int> idList, Action<int> callback, int selectId = 0, List<string> redKeys = null, bool skipFirstCallback = false)
	{
		_callback = null;
		if (idList != null && idList.Count != 0)
		{
			dataList.Clear();
			for (int i = 1; i <= idList.Count; i++)
			{
				int id = idList.get_Item(i - 1);
				CellNewCommonTabItemData item = new CellNewCommonTabItemData
				{
					id = id,
					isLast = (i == idList.Count),
					redKey = ((redKeys != null && redKeys.Count >= i) ? redKeys.get_Item(i - 1) : null)
				};
				dataList.Add(item);
			}
			list_tab.totalCount = dataList.Count;
			list_tab.ReloadData();
			_callback = callback;
			_suppressFirstCallback = skipFirstCallback;
			selectTab.SelectItemById(idList.get_Item(selectId));
			LayoutRebuilder.ForceRebuildLayoutImmediate(bindComponents_root);
		}
	}

	public void SetSelectTabId(int id)
	{
		selectTab.SelectItemById(id);
	}

	public void InitUIBinding()
	{
		Dictionary<string, UIBinding.BindConfig> label2BindConfigDic = uiBinding.GetLabel2BindConfigDic();
		selectTab = label2BindConfigDic.Get("selectTab").obj as LTabGroup;
		list_tab = label2BindConfigDic.Get("list_tab").obj as LList;
		list_tab_tableComponent = AddComponent<TableComponent<CellNewCommonTabItem>>();
		bindComponents_root = uiBinding.BindComponentMap.Get("root").GetComponent<RectTransform>();
		selectTab.SelectItemById(-1);
		list_tab.onAddHandler = OnAddCellNewCommonTabItem;
		selectTab.onSelectTabId.AddListener((int id) =>
		{
			if (_callback != null)
			{
				_callback(id);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(bindComponents_root);
		});
	}

	public void OnAddCellNewCommonTabItem(GameObject go, int index, bool isAnim)
	{
		CellNewCommonTabItem cellNewCommonTabItem = list_tab_tableComponent.Spawn(go, index);
		CellNewCommonTabItemData cellNewCommonTabItemData = dataList.get_Item(index);
		cellNewCommonTabItem.InitCell(cellNewCommonTabItemData);
	}
}
