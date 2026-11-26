using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

public class CellWishMaterial : UIModule
{
	private const string Img_IconFilter = "img_iconfilter";

	private const string rectCellIconCircle = "rectCellIconCircle";

	private const string BG_BUTTON = "BgButton";

	private const string selected = "selected";

	private int bagType;

	private int singleNeed;

	private int count;

	private int hasNum;

	private int itemId;

	private int groupId;

	private uint wish_uid;

	private CellIconCircle iconCircle;

	private LButton m_bgButton;

	private GameObject m_selected;

	private List<MaterialGroupItem> _groupData = new List<MaterialGroupItem>();

	private bool bFocus;

	public int enoughCount => hasNum / singleNeed;

	public override void Created()
	{
		groupId = 0;
		iconCircle = AddModule<CellIconCircle, GameObject>(this, bind.GetComponent<RectTransform>("rectCellIconCircle").gameObject);
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_bgButton = bind.GetComponent<LButton>("BgButton");
		m_selected = bind.Get<GameObject>("selected");
	}

	public void SetItem(int item_id, int item_type, int singleNeed, int count)
	{
		itemId = item_id;
		this.singleNeed = singleNeed;
		this.count = count;
		bagType = item_type;
		if (item_type == 3)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(item_id);
			if (data != null && data.filterIcon.Length != 0 && !string.IsNullOrEmpty(data.filterIcon[0]))
			{
				bind.Get<LImage>("img_iconfilter").LoadSprite(data.filterIcon[0]);
			}
		}
		LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", item_type, item_id);
		hasNum = luaTable.Get<int>("num");
		CellIconCircle.CellIconCircleParams cellIconCircleParams = new CellIconCircle.CellIconCircleParams();
		cellIconCircleParams.itemId = item_id;
		cellIconCircleParams.itemType = item_type;
		cellIconCircleParams.itemNum = singleNeed * count;
		cellIconCircleParams.itemReduceNum = hasNum;
		cellIconCircleParams.callback = OnClickItem;
		iconCircle.SetGeneralContent(item_type, item_id, cellIconCircleParams);
	}

	public void SetGroup(uint uid, int group_id)
	{
		wish_uid = uid;
		groupId = group_id;
		List<MaterialGroupItem> list = (_groupData = new List<MaterialGroupItem>());
		if (AzurWorld.HomeMgr.WishModule.TryGetWishItem(wish_uid, out var wishItem) && wishItem.IsFoodType)
		{
			TDFoodMaterialGroup data = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetData(groupId);
			if (data != null && data.includeItems.ContainsKey(itemId))
			{
				List<KeyValuePair<int, int>> list2 = data.includeItems.ToList();
				for (int i = 0; i < list2.Count; i++)
				{
					list.Add(new MaterialGroupItem
					{
						itemType = 3,
						itemId = list2.get_Item(i).Key,
						itemNum = singleNeed
					});
				}
			}
		}
		else
		{
			List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(groupId);
			List<int> list3 = new List<int>();
			for (int j = 0; j < materialGroupsByGroupID.Count; j++)
			{
				materialGroupsByGroupID.get_Item(j).material.ToListInt(list3);
				list.Add(new MaterialGroupItem
				{
					itemType = list3.get_Item(0),
					itemId = list3.get_Item(1),
					itemNum = list3.get_Item(2)
				});
			}
		}
		iconCircle.SetBtnTransActive(list.Count > 1);
		if (list.Count > 1)
		{
			iconCircle.setBtnTransCallback((LuaTable cellIconCircle) =>
			{
				OnClickItem(cellIconCircle);
			});
		}
		else
		{
			iconCircle.setBtnTransCallback(null);
		}
	}

	private void OnChangeGroupMaterial(int index)
	{
		List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(groupId);
		AzurWorld.HomeMgr.WishModule.SetWishSelect(wish_uid, groupId, (uint)materialGroupsByGroupID.get_Item(index - 1).id);
	}

	private void OnClickItem(LuaTable table)
	{
		if (groupId == 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", bagType, itemId);
			return;
		}
		int num = 1;
		Action<int> callback = null;
		if (AzurWorld.HomeMgr.WishModule.TryGetWishItem(wish_uid, out var wishItem) && wishItem.IsFoodType)
		{
			TDFoodMaterialGroup data = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetData(groupId);
			if (data != null && data.includeItems.ContainsKey(itemId))
			{
				for (int i = 0; i < _groupData.Count; i++)
				{
					if (_groupData.get_Item(i).itemId == itemId)
					{
						num = i + 1;
					}
				}
				callback = (int index) =>
				{
					AzurWorld.HomeMgr.WishModule.SetWishSelect(wish_uid, groupId, (uint)_groupData.get_Item(index - 1).itemId);
				};
			}
		}
		else
		{
			for (int num2 = 0; num2 < _groupData.Count; num2++)
			{
				if (_groupData.get_Item(num2).itemId == itemId)
				{
					num = num2 + 1;
				}
			}
			callback = OnChangeGroupMaterial;
		}
		if (_groupData.Count > 1)
		{
			PageCookSelectMaterialOptions pageCookSelectMaterialOptions = ClassManager.Get<PageCookSelectMaterialOptions>();
			pageCookSelectMaterialOptions.groupData = _groupData.ToList();
			pageCookSelectMaterialOptions.selectNum = count;
			pageCookSelectMaterialOptions.select = num;
			pageCookSelectMaterialOptions.callback = callback;
			UIManager.Open("pageCookSelectMaterial", pageCookSelectMaterialOptions);
		}
		else
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", bagType, itemId);
		}
	}

	public void OnUISubmit(bool bPress)
	{
		if (bPress && bFocus)
		{
			OnClickItem(null);
		}
	}

	public void OnUIGetFocus()
	{
		bFocus = true;
		if (m_selected != null)
		{
			m_selected?.SetActive(value: true);
			m_bgButton?.Select();
		}
	}

	public void OnUILoseFocus()
	{
		bFocus = false;
		if (m_selected != null)
		{
			m_selected?.SetActive(value: false);
			m_bgButton?.Deselect();
		}
	}
}
