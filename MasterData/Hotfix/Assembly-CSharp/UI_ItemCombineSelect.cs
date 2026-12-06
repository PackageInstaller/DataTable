using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

public class UI_ItemCombineSelect : UIBase
{
	public UIGrid grid_costItems;

	public UIGrid grid_selectItems;

	public UILabel label_numDes;

	private ItemCombineModel _itemCombineModel;

	private Dictionary<int, EventDelegate> removeCallbackDic = new Dictionary<int, EventDelegate>();

	private VecInt2[] selectInfos;

	private int TotalSelectTime
	{
		get
		{
			int num = 0;
			VecInt2[] array = selectInfos;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].x != 0)
				{
					num++;
				}
			}
			return num;
		}
	}

	private int GetItemSelectTime(VecInt2 itemVec)
	{
		int num = 0;
		VecInt2[] array = selectInfos;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].x == itemVec.x)
			{
				num++;
			}
		}
		return num;
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Synthetic_Replace", PrefabName);
	}

	public override void Init()
	{
		base.Init();
		_itemCombineModel = Singleton<DataModelManager>.Get().GetModel<ItemCombineModel>();
		selectInfos = new VecInt2[_itemCombineModel.ItemCombineData.NeedNum];
		for (int i = 0; i < _itemCombineModel.SureCostItems.Length; i++)
		{
			selectInfos[i] = _itemCombineModel.SureCostItems[i];
		}
		InitSelectList();
		RefreshCostItems();
	}

	private List<VecInt2> GetSelectShowList()
	{
		List<VecInt2> list = new List<VecInt2>(_itemCombineModel.ItemCombineData.UseItems);
		list.Sort((VecInt2 a, VecInt2 b) =>
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(a.x);
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(b.x);
			int itemNum = data.ItemNum;
			int itemNum2 = data2.ItemNum;
			return (itemNum > 0 != itemNum2 > 0) ? itemNum2.CompareTo(itemNum) : 0;
		});
		return list;
	}

	private void InitSelectList()
	{
		List<VecInt2> selectShowList = GetSelectShowList();
		GLMisc.HideAllChild(grid_selectItems.transform);
		for (int i = 0; i < 20; i++)
		{
			Transform childWithClone = GLMisc.GetChildWithClone(grid_selectItems.transform, i.ToString(), grid_selectItems.transform.GetChild(0));
			UIController component = childWithClone.GetComponent<UIController>();
			if (i < selectShowList.Count)
			{
				Transform transform = childWithClone.Find("item");
				VecInt2 useItem = selectShowList.get_Item(i);
				int x = useItem.x;
				GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
				if (itemData.ItemNum > 0)
				{
					component.Switch(1);
					GLMisc.AddButtonListener(childWithClone, () =>
					{
						AddSureCostItem(useItem);
					});
				}
				else
				{
					component.Switch(2);
					GLMisc.AddButtonListener(childWithClone, () =>
					{
						CommonUI.ShowCommonItemTips(itemData);
					});
				}
				GLMisc.SetUI2DSprite(transform, "spriteRarity", itemData.RewardBg);
				GLMisc.SetUI2DSprite(transform, "spriteIcon", itemData.TypeIcon);
				SetStarNum(transform.Find("Stars"), itemData.rare);
				GLMisc.SetText(transform, "label_itemNum", itemData.ItemNum.ToString(), (itemData.ItemNum > 0) ? Color.black : Color.red);
			}
			else
			{
				component.Switch(0);
				GLMisc.AddButtonListener(childWithClone, null);
			}
		}
		RefreshSelectList();
	}

	private void RefreshSelectList()
	{
		List<VecInt2> selectShowList = GetSelectShowList();
		for (int i = 0; i < selectShowList.Count; i++)
		{
			Transform child = GLMisc.GetChild(grid_selectItems.transform, i.ToString());
			if (i < selectShowList.Count)
			{
				Transform parent = child.Find("item");
				int x = selectShowList.get_Item(i).x;
				int itemSelectTime = GetItemSelectTime(selectShowList.get_Item(i));
				Transform child2 = GLMisc.GetChild(parent, "label_selectNum");
				if (itemSelectTime > 0)
				{
					child2.gameObject.SetActive(value: true);
					GLMisc.SetText(child2, itemSelectTime.ToString());
					GLMisc.AddButtonClickDelegate(GLMisc.GetChild(parent, "label_selectNum/btn_minus"), GetRemoveDelegate(x));
				}
				else
				{
					child2.gameObject.SetActive(value: false);
				}
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
				GLMisc.SetText(parent, "label_itemNum", data.ItemNum.ToString());
			}
		}
	}

	private void RefreshCostItems()
	{
		GLMisc.HideAllChild(grid_costItems.transform);
		VecInt2[] array = selectInfos;
		for (int i = 0; i < array.Length; i++)
		{
			Transform childWithClone = GLMisc.GetChildWithClone(grid_costItems.transform, i.ToString(), grid_costItems.transform.GetChild(0));
			int x = array[i].x;
			if (x != 0)
			{
				childWithClone.GetComponent<UIController>().Switch(0);
				GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
				GLMisc.SetUI2DSprite(childWithClone, "item/spriteRarity", itemData.RewardBg);
				GLMisc.SetUI2DSprite(childWithClone, "item/spriteIcon", itemData.TypeIcon);
				SetStarNum(childWithClone.Find("item/Stars"), itemData.rare);
				GLMisc.SetText(childWithClone, "item/label_itemCount", array[i].y.ToString());
				GLMisc.AddButtonListener(childWithClone, () =>
				{
					CommonUI.ShowCommonItemTips(itemData);
				});
			}
			else
			{
				childWithClone.GetComponent<UIController>().Switch(1);
				GLMisc.AddButtonListener(childWithClone, null);
			}
		}
		grid_costItems.Reposition();
		GLMisc.SetText(label_numDes, Localization.Format("UI_SyntheticSelectInfo", TotalSelectTime, _itemCombineModel.ItemCombineData.NeedNum));
	}

	private void AddSureCostItem(VecInt2 itemVec)
	{
		int num = GetItemSelectTime(itemVec) + 1;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemVec.x);
		if (itemVec.y * num > data.ItemNum)
		{
			return;
		}
		for (int i = 0; i < selectInfos.Length; i++)
		{
			if (selectInfos[i].x != 0)
			{
				continue;
			}
			foreach (VecInt2 useItem in _itemCombineModel.ItemCombineData.UseItems)
			{
				if (useItem.x == itemVec.x)
				{
					selectInfos[i] = useItem;
					break;
				}
			}
			break;
		}
		RefreshCostItems();
		RefreshSelectList();
	}

	public void RemoveSureCostItem(int itemId)
	{
		for (int num = selectInfos.Length - 1; num >= 0; num--)
		{
			if (selectInfos[num].x == itemId)
			{
				selectInfos[num].x = 0;
				selectInfos[num].y = 0;
				break;
			}
		}
		RefreshCostItems();
		RefreshSelectList();
	}

	private EventDelegate GetRemoveDelegate(int itemId)
	{
		if (!removeCallbackDic.TryGetValue(itemId, out var value))
		{
			value = new EventDelegate(() =>
			{
				RemoveSureCostItem(itemId);
			});
			removeCallbackDic.Add(itemId, value);
		}
		return value;
	}

	public void CB_ClickSure()
	{
		VecInt2[] array = selectInfos;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].x == 0)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_SyntheticTip1"));
				return;
			}
		}
		_itemCombineModel.SetSureCostItem(selectInfos);
		closeMe();
	}

	private void SetStarNum(Transform parent, int num)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			parent.GetChild(i).gameObject.SetActive(i < num);
		}
		SafeReposition(parent);
	}

	private void SafeReposition(Transform trans)
	{
		UIGrid component = trans.GetComponent<UIGrid>();
		if (component != null)
		{
			component.Reposition();
		}
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
