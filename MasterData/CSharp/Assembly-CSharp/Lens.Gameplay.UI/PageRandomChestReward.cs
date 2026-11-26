using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageRandomChestReward")]
public class PageRandomChestReward : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	protected class Const
	{
		public static string txt_content = "txt_content";

		public static string list_item = "list_item";

		public static string rect_moduleCommonTipSmall = "rect_moduleCommonTipSmall";
	}

	private TableComponent<CellIconBag> m_ItemList;

	private List<CellIconBag.CellIconBagParams> m_ItemListData;

	private bool m_ItemLack;

	public override void Created()
	{
		AddModule<ModuleCommonTip, GameObject>(this, bind.GetComponent<RectTransform>(Const.rect_moduleCommonTipSmall).gameObject);
		m_ItemList = AddComponent<TableComponent<CellIconBag>>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshPage();
	}

	public override void OnClose()
	{
		m_ItemList?.Clear();
		m_ItemListData?.Clear();
		m_ItemList = null;
		m_ItemListData = null;
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshPage();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			RefreshPage();
		}
	}

	private void RefreshPage()
	{
		if (!(options is PageRandomChestRewardParams pageRandomChestRewardParams))
		{
			return;
		}
		string[] array = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(pageRandomChestRewardParams.spawnerId).openBoxReward.Split('|');
		m_ItemListData = new List<CellIconBag.CellIconBagParams>();
		List<int> list = new List<int>();
		string[] array2 = array;
		foreach (string obj in array2)
		{
			CellIconBag.CellIconBagParams cellIconBagParams = new CellIconBag.CellIconBagParams();
			string[] array3 = obj.Split('#');
			int itemType = int.Parse(array3[0]);
			int itemId = int.Parse(array3[1]);
			int itemNum = int.Parse(array3[2]);
			cellIconBagParams.itemType = itemType;
			cellIconBagParams.itemId = itemId;
			cellIconBagParams.itemNum = itemNum;
			m_ItemListData.Add(cellIconBagParams);
		}
		foreach (CellIconBag.CellIconBagParams itemListDatum in m_ItemListData)
		{
			list.Add(itemListDatum.itemNum);
			itemListDatum.itemNum = AzurWorld.BagMgr.getItemNumByItemId(itemListDatum.itemId);
		}
		string arg = string.Empty;
		m_ItemLack = true;
		if (m_ItemListData.Count > 0)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_ItemListData.get_Item(0).itemId);
			if (data != null)
			{
				m_ItemLack = m_ItemListData.get_Item(0).itemNum < list.get_Item(0);
				arg = ((!m_ItemLack) ? $"【{data.name}×{m_ItemListData.get_Item(0).itemNum}】" : $"<color=#D9425E>【{data.name}×{m_ItemListData.get_Item(0).itemNum}】</color>");
			}
		}
		bind.SetString(Const.txt_content, TDWordsTable.Get("reward_chest_consume_confirm", arg));
		LList component = bind.GetComponent<LList>(Const.list_item);
		component.onAddHandler = OnList_AddCell;
		component.totalCount = m_ItemListData.Count;
		component.ReloadData();
	}

	private void OnList_AddCell(GameObject go, int index, bool isAnim)
	{
		if (options is PageRandomChestRewardParams)
		{
			CellIconBag.CellIconBagParams cellIconBagParams = m_ItemListData.get_Item(index);
			CellIconBag cellIconBag = m_ItemList.Spawn(go, index);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNum", cellIconBagParams.itemNum);
			luaTable.Set("itemNumTxt", cellIconBagParams.itemNumTxt);
			cellIconBag.scriptObject.DoAction("setGeneralContent", cellIconBagParams.itemType, cellIconBagParams.itemId, luaTable);
			luaTable.Dispose();
		}
	}

	private void OnClick_Close()
	{
		UIManager.Close(name);
	}

	private void OnClick_Confirm()
	{
		if (!(options is PageRandomChestRewardParams pageRandomChestRewardParams))
		{
			return;
		}
		if (m_ItemLack)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_ItemListData.get_Item(0).itemId);
			if (data != null)
			{
				LangString arg = data.name;
				WorldAdapter.ShowFlyMsg(TDWordsTable.Get("reward_chest_item_not_owned", arg));
			}
		}
		else if (AzurWorld.WorldMapMgr.GetWorldMapUnit(pageRandomChestRewardParams.worldMapId) == null)
		{
			WorldAdapter.ShowFlyMsg("ui_data_update", isWordsKey: true);
		}
		else
		{
			AzurWorld.service.map.TryInteractObject(pageRandomChestRewardParams.worldMapId);
			UIManager.Close(name);
			if (pageRandomChestRewardParams.worldEntityHandle != null && pageRandomChestRewardParams.worldEntityHandle.GetEntity<WorldEntity>() != null)
			{
				AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(pageRandomChestRewardParams.worldEntityHandle);
			}
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickConfirm:
			OnClick_Confirm();
			break;
		case EModuleCommonTipEvent.ClickCancel:
			OnClick_Cancel();
			break;
		case EModuleCommonTipEvent.ClickClose:
			OnClick_Close();
			break;
		case EModuleCommonTipEvent.ClickBg:
			OnClick_Close();
			break;
		}
	}

	private void OnClick_Cancel()
	{
		UIManager.Close(name);
	}
}
