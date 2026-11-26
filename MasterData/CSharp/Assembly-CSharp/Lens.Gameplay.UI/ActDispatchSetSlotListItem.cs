using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ActDispatchSetSlotListItem : UIModule
{
	private const string TXT_LEVEL = "txt_level";

	private const string TXT_UP_LEVEL = "txt_upLevel";

	private const string IMG_LINE = "img_line";

	private const string CELL_PIXEL_PET = "cellPixelPet";

	private const string GB_PET_INFO = "gb_petInfo";

	private const string TXT_UP_EXP = "txt_upExp";

	private const string GB_SLOT_EMPTY_STATE = "gb_slotEmptyState";

	private const string GB_DISPATCHING = "gb_dispatching";

	private const string BTN_SLOT_SET = "btn_slotSet";

	private const string GB_SLOT_INFO = "gb_slotInfo";

	private const string GB_SLOT_INFO_EXP = "gb_slotInfoExp";

	private const string GB_SLOT_INFOUPLEVEL = "gb_slotInfouplevel";

	private const string GB_SLOT_CLICK_STATE = "gb_slotClickState";

	private const string LIST_ATT = "list_att";

	private const string GB_LIST_ATT = "gb_list_att";

	private LTextBinderWrap<string> m_txtLevel;

	private LTextBinderWrap<string> m_txtUpLevel;

	private LImageBinderWrapFloat m_imgLine;

	private GameObjectBinderWrapBool m_gbPetInfo;

	private LTextMeshProUGUIBinderWrap<string> m_txtUpExp;

	private GameObjectBinderWrapBool m_gbSlotEmptyState;

	private GameObjectBinderWrapBool m_gbDispatching;

	private LButtonBinderWrap<UnityAction> m_btnSlotSet;

	private GameObjectBinderWrapBool m_gbSlotInfo;

	private GameObjectBinderWrapBool m_gbSlotInfoExp;

	private GameObjectBinderWrapBool m_gbSlotInfouplevel;

	private GameObjectBinderWrapBool m_gbSlotClickState;

	private LGridViewBinderModuleWrap<ActDispatchAttListItem> m_listAtt;

	private GameObjectBinderWrapBool m_gbListAtt;

	private TableComponent<CellPixelPet> petCell;

	private GameObject item;

	private GameObject itemState;

	private Action<ActDispatchSetSlotListItem> m_ClickSlotCall;

	private Action<ActDispatchSetSlotListItem> m_clickPetCall;

	public int SlotIndex;

	public PetData Pet;

	public PageGameActkiboDispatchSet.SelectPetInfo PetInfo;

	private CellPixelPet cellPixelPet;

	private List<int> element;

	private GameActDispatchSetStore store;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLevel = new LTextBinderWrap<string>("txt_level", bind);
		m_txtUpLevel = new LTextBinderWrap<string>("txt_upLevel", bind);
		m_imgLine = new LImageBinderWrapFloat("img_line", bind);
		m_gbPetInfo = new GameObjectBinderWrapBool("gb_petInfo", bind);
		m_txtUpExp = new LTextMeshProUGUIBinderWrap<string>("txt_upExp", bind);
		m_gbSlotEmptyState = new GameObjectBinderWrapBool("gb_slotEmptyState", bind);
		m_gbDispatching = new GameObjectBinderWrapBool("gb_dispatching", bind);
		m_btnSlotSet = new LButtonBinderWrap<UnityAction>("btn_slotSet", bind);
		m_gbSlotInfo = new GameObjectBinderWrapBool("gb_slotInfo", bind);
		m_gbSlotInfoExp = new GameObjectBinderWrapBool("gb_slotInfoExp", bind);
		m_gbSlotInfouplevel = new GameObjectBinderWrapBool("gb_slotInfouplevel", bind);
		m_gbSlotClickState = new GameObjectBinderWrapBool("gb_slotClickState", bind);
		m_listAtt = new LGridViewBinderModuleWrap<ActDispatchAttListItem>("list_att", bind, this);
		m_gbListAtt = new GameObjectBinderWrapBool("gb_list_att", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listAtt.Dispose();
	}

	public override void Created()
	{
		petCell = AddComponent<TableComponent<CellPixelPet>>();
		item = bind.Get<RectTransform>("cellPixelPet").gameObject;
		m_btnSlotSet.Add = OnClickSlot;
		store = StoreManager.GetStore<GameActDispatchSetStore>();
		m_listAtt.SetOnAddAction(OnAttUpdateItem);
	}

	public void Refresh()
	{
		StoreManager.GetStore<GameActDispatchSetStore>();
		Select(PetInfo.IsSelect);
	}

	public void Select(bool select)
	{
		if (cellPixelPet != null)
		{
			cellPixelPet.SetGifPlay(select);
		}
		PetInfo.IsSelect = select;
	}

	public void SetData(PageGameActkiboDispatchSet.SelectPetInfo pet, int index, Action<ActDispatchSetSlotListItem> clickSlotCall = null, Action<ActDispatchSetSlotListItem> clickPetCall = null)
	{
		Pet = pet.Pet;
		PetInfo = pet;
		item.SetActive(value: false);
		m_gbPetInfo.Value = false;
		m_gbSlotEmptyState.Value = false;
		m_gbSlotInfo.Value = false;
		m_gbDispatching.Value = false;
		m_gbSlotClickState.Value = false;
		m_gbListAtt.Value = false;
		m_ClickSlotCall = clickSlotCall;
		SlotIndex = index;
		m_clickPetCall = clickPetCall;
		if (Pet != null)
		{
			ToPet(index);
		}
		else
		{
			ToEmpty();
		}
		if (IsSlotItem())
		{
			m_gbSlotClickState.Value = true;
		}
		Refresh();
	}

	private bool IsSlotItem()
	{
		return m_ClickSlotCall != null;
	}

	private void ToEmpty()
	{
		if (IsSlotItem())
		{
			m_gbSlotEmptyState.Value = true;
		}
	}

	private void OnClickSlot()
	{
		if (m_ClickSlotCall != null)
		{
			m_ClickSlotCall(this);
		}
	}

	private void ToPet(int index)
	{
		m_gbPetInfo.Value = true;
		item.SetActive(value: true);
		cellPixelPet = petCell.Spawn(item, index);
		ulong guid = Pet.guid;
		int configId = Pet.configId;
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("choice", value: true);
		luaTable.Set("filterType", 1);
		luaTable.Set("itemType", 5);
		luaTable.Set<string, Action>("callback", () =>
		{
			if (m_clickPetCall != null)
			{
				m_clickPetCall(this);
			}
		});
		cellPixelPet.SetPetDataContent(guid, luaTable);
		GameActDispatchSetStore gameActDispatchSetStore = StoreManager.GetStore<GameActDispatchSetStore>();
		int exp = (int)Pet.exp;
		int num = 0;
		element = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId).element;
		if (element == null)
		{
			element = new List<int>();
		}
		int lv = Pet.lv;
		m_txtLevel.Value = lv.ToString();
		int nextLevelExp = GetNextLevelExp(lv, exp);
		if (lv == gameActDispatchSetStore.PetMaxLevel(Pet))
		{
			m_imgLine.Value = 1f;
		}
		else
		{
			m_imgLine.Value = exp / nextLevelExp;
		}
		if (IsSlotItem())
		{
			bool flag = gameActDispatchSetStore.HasAreaElement(Pet);
			if (flag)
			{
				int dataByDefaultInt = TDGameTable.GetDataByDefaultInt("GAME_EVENT_KIBO_TOUR_KIBO_EXP", 0);
				float num2 = (float)TDGameTable.GetDataByDefaultInt("GAME_EVENT_KIBO_TOUR_KIBO_EXP_INCREASE", 0) * 0.0001f;
				num = Mathf.CeilToInt((float)dataByDefaultInt * (1f + num2));
			}
			m_gbSlotInfo.Value = true;
			_ = "Lv." + lv;
			string format = "Lv.{0}-Lv.{1}";
			int canUpLevel = GetCanUpLevel(num + exp);
			m_gbSlotInfoExp.Value = false;
			m_gbSlotInfouplevel.Value = false;
			if (flag && canUpLevel > lv)
			{
				m_txtUpLevel.Value = string.Format(format, lv, canUpLevel);
				m_gbSlotInfouplevel.Value = true;
			}
			if (lv >= gameActDispatchSetStore.PetMaxLevel(Pet))
			{
				m_txtUpLevel.Value = TDWordsTable.Get("notice_hero_levelMax");
			}
			if (num > 0)
			{
				m_gbSlotInfoExp.Value = true;
				m_txtUpExp.Value = "Exp +" + num;
			}
		}
		else
		{
			Select(PetInfo.IsSelect);
			m_gbListAtt.Value = true;
			m_listAtt.Count = element.Count;
			if (gameActDispatchSetStore.IsDispatching(Pet))
			{
				m_gbDispatching.Value = true;
			}
		}
	}

	private void OnAttUpdateItem(GameObject cell, int index, bool isReload, ActDispatchAttListItem item)
	{
		_ = cell.gameObject;
		item.SetData(element.get_Item(index), index);
	}

	private int GetNextLevelExp(int curLevel, int exp)
	{
		foreach (KeyValuePair<int, TDPetLevel> item in TDBaseTable<TDPetLevelTable, TDPetLevel, int>.GetInstance())
		{
			if (curLevel + 1 == item.Value.lv)
			{
				return item.Value.exp;
			}
		}
		return exp;
	}

	private int GetCanUpLevel(int exp)
	{
		TDPetLevel tDPetLevel = default;
		bool flag = false;
		foreach (KeyValuePair<int, TDPetLevel> item in TDBaseTable<TDPetLevelTable, TDPetLevel, int>.GetInstance())
		{
			if (exp >= item.Value.exp && store.IsUnlockLevel(item.Value))
			{
				tDPetLevel = item.Value;
				flag = true;
			}
		}
		if (flag)
		{
			return tDPetLevel.lv;
		}
		return 0;
	}
}
