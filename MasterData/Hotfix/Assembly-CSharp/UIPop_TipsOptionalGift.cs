using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using Unity.Mathematics;
using UnityEngine;

public class UIPop_TipsOptionalGift : UIBase
{
	[Header("道具详情")]
	public Transform trans_itemInfoPanel;

	public UI2DSprite sprite_itemInfoPanelBg;

	public UI2DSprite sprite_itemIcon;

	public UI2DSprite sprite_itemRarity;

	public UI2DSprite sprite_itemRarity1;

	public UILabel uilable_itemNum;

	public UILabel uilable_itemType;

	public UILabel label_itemDesc;

	public UILabel label_itemTitle;

	public UILabel label_itemTips;

	public Transform trans_starList;

	public UIGrid gird_previewReward;

	public GameObject uiObj_useBtn;

	public UILabel label_uesTips;

	[Header("批量使用")]
	public GameObject uiObj_batchUse;

	public UILabel label_batchUseNum;

	private int MAX_USE_COUNT = 1;

	private int _useCount = 1;

	[Header("选择界面")]
	public Transform trans_selectPanel;

	public UI2DSprite sprite_selectBg;

	public Transform trans_selectItem;

	public UIGrid grid_select;

	public UIScrollView scrollView_select;

	public UI2DSprite sprite_btnBg;

	public UILabel label_btnText;

	private Action _leaveAction;

	private TipsType _currTipsType;

	private ProtoData_Item _currProtoData;

	private GameData_Item _currItemData;

	private List<Component_OptionalGiftItem> _optionalGiftItems = new List<Component_OptionalGiftItem>();

	private int _selectId = -1;

	private int UseCount
	{
		get
		{
			return _useCount;
		}
		set
		{
			_useCount = value;
			GLMisc.SetText(label_batchUseNum, _useCount.ToString());
		}
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_TipsOptionalGift_RefreshItemData>(RefreshGift);
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_TipsOptionalGift_RefreshProtoData>(RefreshGift);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_TipsOptionalGift_RefreshItemData>(RefreshGift);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_TipsOptionalGift_RefreshProtoData>(RefreshGift);
	}

	public void RefreshGift(ProtoData_Item protoData, Action leaveAction = null, TipsType tipsType = TipsType.Package)
	{
		_currProtoData = protoData;
		if (_currProtoData == null)
		{
			closeMe();
			return;
		}
		_currItemData = Singleton<DataHub>.Get().GetData<GameData_Item>(_currProtoData.cItemId);
		if (_currItemData == null)
		{
			closeMe();
			return;
		}
		_currTipsType = tipsType;
		_leaveAction = leaveAction;
		UseCount = 1;
		MAX_USE_COUNT = protoData.itemNum;
		ShowItemInfoPanel();
		RefreshItemBase(_currItemData);
		RefreshPreviewReward();
	}

	public void RefreshGift(GameData_Item itemData, Action leaveAction = null, TipsType tipsType = TipsType.Preview)
	{
		_currItemData = itemData;
		if (_currItemData == null)
		{
			closeMe();
			return;
		}
		_currTipsType = tipsType;
		_leaveAction = leaveAction;
		UseCount = 1;
		MAX_USE_COUNT = 1;
		ShowItemInfoPanel();
		RefreshItemBase(_currItemData);
		RefreshPreviewReward();
	}

	private void RefreshItemBase(GameData_Item itemData)
	{
		GLMisc.SetUI2DSprite(sprite_itemIcon, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(itemData.icon));
		int rare = itemData.rare;
		Color rarity = CommonColor.GetRarity(rare);
		rarity.a = sprite_itemRarity.alpha;
		GLMisc.SetColor(sprite_itemRarity, rarity);
		rarity.a = sprite_itemRarity1.alpha;
		GLMisc.SetColor(sprite_itemRarity1, rarity);
		for (int i = 0; i < 5; i++)
		{
			GLMisc.SetActive(trans_starList, "spriteStar" + (i + 1), i < rare);
		}
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(itemData.ID);
		GLMisc.SetText(uilable_itemNum, Localization.Get("Prefab_AutoExportText176") + GLMisc.DealItemNum(itemNumber));
		GLMisc.SetText(label_itemDesc, GLMisc.ReplaceSpace(itemData.intro));
		GLMisc.SetText(label_itemTitle, itemData.name);
		GLMisc.SetText(label_itemTips, GLMisc.ReplaceSpace(itemData.desc));
		GLMisc.SetText(uilable_itemType, Localization.Get("UIPop_ItemType" + itemData.showType));
	}

	private void RefreshPreviewReward()
	{
		GLMisc.HideAllChild(gird_previewReward.transform);
		if (_currItemData == null)
		{
			return;
		}
		List<VecInt2> list = new List<VecInt2>();
		if (_currItemData.showType == 23)
		{
			list = GLMisc.ParseMultiVec2FromStr_noCache(_currItemData.extraTip);
			GLMisc.SetText(label_uesTips, GLMisc.StringText("UIPop_TipsOptionalGift_RandomTips"));
		}
		else
		{
			GLMisc.SetText(label_uesTips, GLMisc.StringText("UIPop_TipsOptionalGift_AutoExportText190"));
			GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(_currItemData.ID);
			if (data == null)
			{
				return;
			}
			list = GLMisc.ParseMultiVec2FromStr_noCache(data.ext1);
		}
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data2 != null)
			{
				GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, gird_previewReward.transform).RefreshData(data2, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data2);
				});
			}
		}
		gird_previewReward.Reposition();
	}

	private void ShowItemInfoPanel()
	{
		GLMisc.SetActive(trans_itemInfoPanel, in_enable: true);
		GLMisc.SetActive(trans_selectPanel, in_enable: false);
		if (_currTipsType == TipsType.Package)
		{
			GLMisc.SetActive(uiObj_useBtn, in_enable: true);
			if (_currItemData.batchUse == 1)
			{
				GLMisc.SetActive(uiObj_batchUse, in_enable: true);
				sprite_itemInfoPanelBg.height = 1275;
				uiObj_useBtn.transform.localPosition = new Vector3(0f, -600f, 0f);
			}
			else
			{
				GLMisc.SetActive(uiObj_batchUse, in_enable: false);
				sprite_itemInfoPanelBg.height = 1246;
				uiObj_useBtn.transform.localPosition = new Vector3(0f, -542f, 0f);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_useBtn, in_enable: false);
			GLMisc.SetActive(uiObj_batchUse, in_enable: false);
			sprite_itemInfoPanelBg.height = 1110;
		}
	}

	private void ShowSelectPanel()
	{
		GLMisc.SetActive(trans_itemInfoPanel, in_enable: false);
		GLMisc.SetActive(trans_selectPanel, in_enable: true);
		RefreshSelectItemList();
		RefreshSureBtn();
	}

	private void SetSelectPanelBg(int selectNum)
	{
		selectNum = math.clamp(selectNum, 2, 5);
		sprite_selectBg.height = 640 + (selectNum - 2) * 150;
	}

	private void RefreshSelectItemList()
	{
		if (_currItemData == null)
		{
			return;
		}
		GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(_currItemData.ID);
		if (data == null)
		{
			return;
		}
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(data.ext1);
		SetSelectPanelBg(list.Count);
		_optionalGiftItems.Clear();
		_selectId = -1;
		GLMisc.HideAllChild(grid_select.transform);
		for (int i = 0; i < list.Count; i++)
		{
			VecInt2 data2 = list.get_Item(i);
			GameData_Item data3 = Singleton<DataHub>.Get().GetData<GameData_Item>(data2.x);
			Transform childWithClone = GLMisc.GetChildWithClone(grid_select.transform, i.ToString(), trans_selectItem);
			if (!(childWithClone == null) && data3 != null)
			{
				Component_OptionalGiftItem component = childWithClone.GetComponent<Component_OptionalGiftItem>();
				if (component == null)
				{
					return;
				}
				component.RefreshData(data3, data2.y * UseCount, () =>
				{
					_selectId = data2.x;
					RefreshSelect();
					RefreshSureBtn();
				});
				component.RefreshSelect(isSelect: false);
				_optionalGiftItems.Add(component);
			}
		}
		grid_select.Reposition();
		scrollView_select.ResetPosition();
	}

	private void RefreshSelect()
	{
		for (int i = 0; i < _optionalGiftItems.Count; i++)
		{
			_optionalGiftItems.get_Item(i).RefreshSelect(_optionalGiftItems.get_Item(i).GetItemId() == _selectId);
		}
	}

	private void RefreshSureBtn()
	{
		if (_selectId == -1)
		{
			GLMisc.SetColor(sprite_btnBg, CommonColor.C_929292);
			GLMisc.SetColor(label_btnText, CommonColor.C_FFFFFF);
		}
		else
		{
			GLMisc.SetColor(sprite_btnBg, CommonColor.C_FF8560);
			GLMisc.SetColor(label_btnText, Color.black);
		}
	}

	public void CB_ClickOpenOptionalGift()
	{
		if (_selectId == -1)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("TipsOptionalGiftNotSelect"));
			return;
		}
		Ctrl_BackPack controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BackPack>();
		if (controller != null && _currProtoData.Valid())
		{
			controller.DoUseOptionalGift(_currProtoData, _selectId, UseCount);
			closeMe();
		}
	}

	public void CB_ClickSelectCancelBtn()
	{
		ShowItemInfoPanel();
	}

	public void CB_ClickUseBtn()
	{
		ShowSelectPanel();
	}

	public void CB_Close()
	{
		closeMe();
	}

	public void CB_SweepDecrease()
	{
		if (UseCount != 1)
		{
			UseCount--;
		}
	}

	public void CB_SweepIncrease()
	{
		if (UseCount < MAX_USE_COUNT)
		{
			UseCount++;
		}
	}

	public void CB_ClickMaxBtn()
	{
		if (UseCount < MAX_USE_COUNT)
		{
			UseCount = MAX_USE_COUNT;
		}
	}

	public void CB_ClickMinBtn()
	{
		if (UseCount != 1)
		{
			UseCount = 1;
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
