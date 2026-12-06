using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

public class UIPop_ItemCombineTip : UIBase
{
	[Header("道具合成提示")]
	public Transform trans_tipTargetItem;

	public Transform trans_oneCostItem;

	public Transform trans_twoCostItem;

	public UIController uictrl_state;

	private ItemCombineModel _itemCombineModel;

	public override void Init()
	{
		base.Init();
		_itemCombineModel = Singleton<DataModelManager>.Get().GetModel<ItemCombineModel>();
		ShowItemData(trans_tipTargetItem, _itemCombineModel.ItemCombineData.Item);
		Transform transform = null;
		if (_itemCombineModel.ShowCostItemList.Count == 1)
		{
			uictrl_state.Switch(0);
			transform = trans_oneCostItem;
		}
		else if (_itemCombineModel.ShowCostItemList.Count == 2)
		{
			uictrl_state.Switch(1);
			transform = trans_twoCostItem;
		}
		if (transform != null)
		{
			for (int i = 0; i < _itemCombineModel.ShowCostItemList.Count; i++)
			{
				ShowItemData(GLMisc.GetChild(transform, "Grid").GetChild(i), _itemCombineModel.ShowCostItemList.get_Item(i));
			}
		}
	}

	private void ShowItemData(Transform trans_item, VecInt2 item)
	{
		GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(item.x);
		GLMisc.SetUI2DSprite(trans_item, "spriteIcon", itemData.TypeIcon);
		GLMisc.SetUI2DSprite(trans_item, "spriteRarity", itemData.RewardBg);
		GLMisc.SetText(trans_item, "label_itemCount", (item.y * _itemCombineModel.CurrSelectTimes).ToString());
		SetStarNum(GLMisc.GetChild(trans_item, "Stars"), itemData.rare);
		GLMisc.AddButtonListener(trans_item, () =>
		{
			CommonUI.ShowCommonItemTips(itemData);
		});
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

	public void CB_ClickSure()
	{
		_itemCombineModel.Proto_Synthetic(CB_BottomBack);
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
