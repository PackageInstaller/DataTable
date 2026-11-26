using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleGachaInfoHistory : UIModule
{
	private const string LIST_HISTORY_ITEM = "list_historyItem";

	private LListBinderModuleWrap<CellGachaInfoHistoryItem> m_listHistoryItem;

	private int startIndex;

	private int lastIndex;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listHistoryItem = new LListBinderModuleWrap<CellGachaInfoHistoryItem>("list_historyItem", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listHistoryItem.Dispose();
	}

	public override void Created()
	{
		m_listHistoryItem.SetOnAddAction(OnAddHistoryItem);
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(int startIndex, int endIndex)
	{
		this.startIndex = startIndex;
		lastIndex = endIndex;
		m_listHistoryItem.Count = endIndex - startIndex + 1;
	}

	private void OnAddHistoryItem(GameObject go, int index, bool isNew, CellGachaInfoHistoryItem cell)
	{
		List<GachaManager.GachaHistory> gachaHistoryList = AzurWorld.GachaMgr.GetGachaHistoryList();
		int num = Mathf.Min((int)AzurWorld.GachaMgr.GetGachaHistory().totalCount, gachaHistoryList.Count);
		if (gachaHistoryList != null)
		{
			cell.SetData((index + startIndex < num) ? gachaHistoryList.get_Item(index + startIndex) : null, index, index == num - 1);
		}
	}
}
