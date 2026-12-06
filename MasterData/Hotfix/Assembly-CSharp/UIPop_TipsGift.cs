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

public class UIPop_TipsGift : UIBase
{
	public int BG_LENGTH_PREVIEW = 750;

	public int BG_LENGTH_NOUSE = 405;

	public UI2DSprite sprite_bg;

	[Header("道具详情")]
	public UI2DSprite sprite_itemIcon;

	public UI2DSprite sprite_itemRarity;

	public UI2DSprite sprite_itemRarity1;

	public UILabel uilable_itemNum;

	public UILabel uilable_itemType;

	public UILabel label_itemDesc;

	public UILabel label_itemTitle;

	public UILabel label_itemTips;

	public Transform trans_starList;

	[Header("使用节点")]
	public Transform trans_useNode;

	public UILabel label_useNum;

	[Header("选择界面")]
	public Transform trans_selectPanel;

	public Transform trans_selectItem;

	public Transform trans_selectItemParent;

	public UIGrid grid_select;

	private Action _leaveAction;

	private TipsType _currTipsType;

	private ProtoData_Item _currProtoData;

	private GameData_Item _currItemData;

	private int _currSelectItemNum = 1;

	public float startPressTime = 1.5f;

	public float pressScale = 0.5f;

	private Action OnPressAction;

	private float nextInvokeTime;

	private Transform trans_selected;

	private int _selectItemId = -1;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_TipsGift_RefreshItemData>(RefreshGift);
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_TipsGift_RefreshProtoData>(RefreshGift);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_TipsGift_RefreshItemData>(RefreshGift);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_TipsGift_RefreshProtoData>(RefreshGift);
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
		RefreshItemBase(_currItemData);
		ShowGiftItemPanel();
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
		RefreshItemBase(_currItemData);
		ShowGiftItemPanel();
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

	private void ShowGiftItemPanel()
	{
		if (_currTipsType == TipsType.Package)
		{
			GLMisc.SetActive(trans_useNode, in_enable: true);
			GLMisc.SetActive(trans_selectPanel, in_enable: false);
			sprite_bg.height = BG_LENGTH_PREVIEW;
			ShowItemUseNode();
		}
		else
		{
			GLMisc.SetActive(trans_useNode, in_enable: false);
			GLMisc.SetActive(trans_selectPanel, in_enable: false);
			sprite_bg.height = BG_LENGTH_NOUSE;
		}
	}

	private void ShowItemUseNode()
	{
		SetSelectNumText();
	}

	private void SetSelectNumText()
	{
		GLMisc.SetText(label_useNum, _currSelectItemNum.ToString());
	}

	public void CB_ClickAddBtn()
	{
		if (_currProtoData != null)
		{
			if (_currSelectItemNum >= GetItemUseMaxCount())
			{
				CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText124"));
				return;
			}
			_currSelectItemNum++;
			SetSelectNumText();
			OnPressAction = CB_ClickAddBtn;
		}
	}

	public void CB_ClickReduceBtn()
	{
		if (_currSelectItemNum == 1)
		{
			CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText125"));
			return;
		}
		_currSelectItemNum--;
		SetSelectNumText();
		OnPressAction = CB_ClickReduceBtn;
	}

	public void onRelease()
	{
		nextInvokeTime = 0f;
		OnPressAction = null;
	}

	private void Update()
	{
		if (OnPressAction != null)
		{
			if (nextInvokeTime == 0f)
			{
				nextInvokeTime = Time.realtimeSinceStartup + startPressTime;
			}
			else if (nextInvokeTime <= Time.realtimeSinceStartup)
			{
				OnPressAction();
				nextInvokeTime = Time.realtimeSinceStartup + pressScale;
			}
		}
	}

	public void CB_ClickMinBtn()
	{
		_currSelectItemNum = 1;
		SetSelectNumText();
	}

	public void CB_ClickMaxBtn()
	{
		_currSelectItemNum = GetItemUseMaxCount();
		SetSelectNumText();
	}

	public void CB_ClickUseBtn()
	{
		CB_ClickSelectSureBtn();
		ShowSelectPanel();
	}

	public void CB_ClickPreviewReturn()
	{
		ShowGiftItemPanel();
	}

	private void ShowSelectPanel()
	{
		GLMisc.SetActive(trans_useNode, in_enable: false);
		GLMisc.SetActive(trans_selectPanel, in_enable: true);
		sprite_bg.height = BG_LENGTH_PREVIEW;
		RefreshSelectItemList();
	}

	private void RefreshSelectItemList()
	{
		List<ItemData> list = GLMisc.ParseItemListFromStr_noCache(_currItemData.extraTip);
		GLMisc.HideAllChild(trans_selectItemParent);
		for (int i = 0; i < list.Count; i++)
		{
			ItemData itemData = list.get_Item(i);
			GameData_Item itemData2 = Singleton<DataHub>.Get().GetData<GameData_Item>(itemData.itemId);
			Transform item = GLMisc.GetChildWithClone(trans_selectItemParent, i.ToString(), trans_selectItem);
			if (!(item == null) && itemData2 != null)
			{
				GLMisc.SetUI2DSprite(item, "spriteIcon", MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(itemData2.icon));
				int rare = itemData2.rare;
				GLMisc.SetUI2DSprite(item, "spriteRarity", MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite("RewardBg" + ((rare == 0) ? 1 : rare)));
				GLMisc.SetText(item, "Selected/label_number", "x" + itemData.itemNum * _currSelectItemNum);
				GLMisc.SetText(item, "UnSelect/label_number", "x" + itemData.itemNum * _currSelectItemNum);
				GLMisc.SetText(item, "Selected/label_itemName", itemData2.name);
				GLMisc.SetText(item, "UnSelect/label_itemName", itemData2.name);
				SetItemSelect(item, _selectItemId == itemData2.ID);
				GLMisc.AddButtonListener(item, () =>
				{
					SetItemSelect(trans_selected, isSelect: false);
					trans_selected = item;
					_selectItemId = itemData2.ID;
					SetItemSelect(trans_selected, isSelect: true);
				});
			}
		}
		grid_select.Reposition();
	}

	private void SetItemSelect(Transform trans, bool isSelect)
	{
		if (!(trans == null))
		{
			if (isSelect)
			{
				GLMisc.SetActive(trans, "Selected", in_enable: true);
				GLMisc.SetActive(trans, "UnSelect", in_enable: false);
			}
			else
			{
				GLMisc.SetActive(trans, "Selected", in_enable: false);
				GLMisc.SetActive(trans, "UnSelect", in_enable: true);
			}
		}
	}

	public void CB_ClickSelectSureBtn()
	{
		Ctrl_BackPack controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BackPack>();
		CompItemData itemData = new CompItemData(_currProtoData);
		if (controller != null && itemData.Valid())
		{
			controller.DoUse(itemData, _currSelectItemNum);
			closeMe();
		}
	}

	public void CB_ClickSelectCancelBtn()
	{
		ShowGiftItemPanel();
		_selectItemId = -1;
		trans_selected = null;
	}

	private int GetItemUseMaxCount()
	{
		if (DataMisc.GetStaminiaItems().Contains(_currProtoData.cItemId))
		{
			int staminaLimit = Singleton<PlayerManager>.Get().Master.StaminaLimit;
			int stamina = Singleton<PlayerManager>.Get().Master.Stamina;
			int itemStaminaValue = DataMisc.GetItemStaminaValue(_currProtoData.cItemId);
			int num = Mathf.FloorToInt((float)(staminaLimit - stamina) / (float)itemStaminaValue);
			if (num <= 0)
			{
				return 1;
			}
			return math.min(num, _currProtoData.itemNum);
		}
		return _currProtoData.itemNum;
	}

	public void CB_Close()
	{
		closeMe();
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
