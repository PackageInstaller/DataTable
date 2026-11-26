using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class DispatchSetCellPetBox : UIModule
{
	private const string LIST_PET = "list_pet";

	private LListBinderModuleWrap<ActDispatchSetSlotListItem> m_listPet;

	private const string SCROLL_VIEW = "scrollView";

	private const string BOX_LIST = "boxList";

	private LScrollView m_scrollView;

	private LList m_boxList;

	private TableComponent<ActDispatchSetSlotListItem> petCell;

	private List<PageGameActkiboDispatchSet.SelectPetInfo> m_petList;

	private Action<PetData, bool> m_clickPetCall;

	private ActDispatchSetSlotListItem selectItem;

	private List<PageGameActkiboDispatchSet.SelectPetInfo> m_list = new List<PageGameActkiboDispatchSet.SelectPetInfo>();

	private Dictionary<int, ActDispatchSetSlotListItem> dict = new Dictionary<int, ActDispatchSetSlotListItem>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_scrollView = bind.GetComponent<LScrollView>("scrollView");
		m_boxList = bind.GetComponent<LList>("boxList");
		m_listPet = new LListBinderModuleWrap<ActDispatchSetSlotListItem>("list_pet", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPet.Dispose();
	}

	public override void Created()
	{
		petCell = AddComponent<TableComponent<ActDispatchSetSlotListItem>>();
		m_boxList.onAddHandler = OnAddToList;
		for (int i = 0; i < 30; i++)
		{
			m_list.Add(new PageGameActkiboDispatchSet.SelectPetInfo());
		}
	}

	public void SetData(List<PageGameActkiboDispatchSet.SelectPetInfo> petList, int index, Action<PetData, bool> clickPetCall)
	{
		m_petList = petList;
		m_clickPetCall = clickPetCall;
		Refresh();
	}

	public void Refresh()
	{
		foreach (PageGameActkiboDispatchSet.SelectPetInfo item in m_list)
		{
			item.Reset();
		}
		for (int i = 0; i < m_petList.Count; i++)
		{
			PageGameActkiboDispatchSet.SelectPetInfo selectPetInfo = m_list.get_Item(i);
			selectPetInfo.Pet = m_petList.get_Item(i).Pet;
			selectPetInfo.IsSelect = m_petList.get_Item(i).IsSelect;
		}
		m_boxList.totalCount = m_list.Count;
		m_boxList.ReloadData();
		gameObject.GetComponent<LScrollView>().enabled = false;
	}

	private void OnAddToList(GameObject obj, int index, bool isAnim)
	{
		ActDispatchSetSlotListItem actDispatchSetSlotListItem = petCell.Spawn(obj, obj.GetInstanceID());
		PageGameActkiboDispatchSet.SelectPetInfo pet = m_list.get_Item(index);
		dict.set_Item(obj.GetHashCode(), actDispatchSetSlotListItem);
		actDispatchSetSlotListItem.SetData(pet, index, null, OnClickCall);
	}

	private void OnClickCall(ActDispatchSetSlotListItem item)
	{
		if (StoreManager.GetStore<GameActDispatchSetStore>().IsDispatching(item.Pet))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_kibo_tour_text_1"));
			AzurWorld.PriorityQueueManager.Freeze(isFreeze: false, 1);
		}
		else if (!item.PetInfo.IsSelect && !LimitCheck())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_hero_commandMax"));
			AzurWorld.PriorityQueueManager.Freeze(isFreeze: false, 1);
		}
		else
		{
			item.Select(!item.PetInfo.IsSelect);
			m_clickPetCall(item.Pet, item.PetInfo.IsSelect);
		}
	}

	private bool LimitCheck()
	{
		if (StoreManager.GetStore<GameActDispatchSetStore>().slotPetList.Count >= 6)
		{
			return false;
		}
		return true;
	}
}
