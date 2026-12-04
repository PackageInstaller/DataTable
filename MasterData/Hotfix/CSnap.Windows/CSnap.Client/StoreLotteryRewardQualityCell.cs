#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class StoreLotteryRewardQualityCell : AUILoopCell
{
	private MonoStoreLotteryRewardQualityCell _monoData;

	private UIButton _uiButton;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	private int _itemId;

	private int _count;

	private static readonly string[] BGQUALITYImage = new string[6]
	{
		string.Empty,
		string.Empty,
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_1.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_2.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_3.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_4.png"
	};

	protected const string StoreItemGolden_In = "StoreItemGolden_In";

	protected const string StoreItemGolden_Out = "StoreItemGolden_Out";

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoStoreLotteryRewardQualityCell>();
		}
		if (_uiButton == null)
		{
			_uiButton = gameObject.GetComponent<UIButton>();
		}
		_uiButton.onClick.AddListener(OnClick);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_uiButton.onClick.RemoveListener(OnClick);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		ResetClick();
		LotteryRewardData lotteryRewardData = (LotteryRewardData)dataList.get_Item(index);
		RewardData rewardData = lotteryRewardData.rewardData;
		_itemId = (int)rewardData.id;
		_count = (int)rewardData.count;
		if (_itemId == 0)
		{
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error($"找不到ItemsBase：{_itemId}");
			return;
		}
		UIUtils.SetActive(_monoData.rawimgSkinIcon.gameObject, flag: false);
		UIUtils.SetActive(_monoData.imgIcon.gameObject, flag: false);
		bool showFx = rewardData.showFx;
		bool isConvert = lotteryRewardData.isConvert;
		UIUtils.SetActive(_monoData.goConvert, showFx | isConvert);
		if (showFx | isConvert)
		{
			UIUtils.SetActive(_monoData.goConvertHint, showFx);
			int tBText = (showFx ? 8240 : 8693);
			_monoData.txtConvertTitle.SetTBText(tBText);
			bool flag = itemsBase.Transform.Count > 1;
			UIUtils.SetActive(_monoData.goConvert, flag);
			if (flag)
			{
				ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(itemsBase.Transform.get_Item(0));
				_monoData.txtConvertNum.SetText("×" + itemsBase.Transform.get_Item(1));
				UIUtils.SetImageAsync(itemsBase2.Icon, _monoData.imgConvertIcon);
			}
		}
		string itemName = GetItemName(itemsBase, _count);
		if (lotteryRewardData.isConvert)
		{
			string text = ((float)lotteryRewardData.percentage / 100f).ToString("F2");
			_monoData.txtSkinName.SetText(itemName + " <color=#ff6f30>" + text + "%</color>");
		}
		else
		{
			_monoData.txtSkinName.SetText(itemName);
		}
		UIUtils.SetActive(_monoData.goTrial, itemsBase.Type == 118);
		RefreshUI(_itemId);
	}

	protected string GetItemName(ItemsBase itemData, int num)
	{
		LocalizationManager.Instance.TryGetLanguage((ulong)itemData.Name, out var value);
		if (num > 1)
		{
			return $"{value}×{num}";
		}
		return value ?? "";
	}

	private void RefreshUI(int itemId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		switch (itemsBase.Type)
		{
		case 106:
			RefreshUIByWeasonSkin(itemsBase.Param1);
			break;
		case 118:
			RefreshUIByTrial(itemsBase.Param1);
			break;
		default:
			RefreshUIByItem(itemsBase);
			break;
		}
	}

	private void RefreshUIByWeasonSkin(int weaponId)
	{
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponId);
		if (weaponSkin == null)
		{
			CSnapLogInstance.Error("tbWeaponSkin 配置缺失" + weaponId);
			return;
		}
		UIUtils.SetActive(_monoData.rawimgSkinIcon.gameObject, flag: true);
		UIUtils.SetImageAsync(weaponSkin.SIcon, _monoData.rawimgSkinIcon);
		if (weaponSkin.Quality == 5)
		{
			_monoData.aniGolden.Play("StoreItemGolden_In");
		}
		else
		{
			_monoData.aniGolden.Play("StoreItemGolden_Out");
		}
		UIUtils.SetImageAsync(BGQUALITYImage[weaponSkin.Quality], _monoData.rawimgQuality);
		ResourceItem resourceItem = new ResourceItem(weaponId, EResourceItemType.WeaponSkin);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
		}
	}

	private void RefreshUIByTrial(int tbid)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(tbid);
		if (itemsBase.Type == 106)
		{
			RefreshUI(itemsBase.Param1);
		}
		else
		{
			RefreshUIByItem(itemsBase);
		}
	}

	private void RefreshUIByItem(ItemsBase itemData)
	{
		UIUtils.SetActive(_monoData.imgIcon.gameObject, flag: true);
		UIUtils.SetImageAsync(itemData.Icon, _monoData.imgIcon);
		UIUtils.SetImageAsync(BGQUALITYImage[itemData.Quality], _monoData.rawimgQuality);
		ResourceItem resourceItem = new ResourceItem(itemData.Id, EResourceItemType.Item);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
		}
	}

	private void OnClick()
	{
		_uiButton.interactable = false;
		ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(_itemId, _count, transform, ResetClick);
	}

	public void ResetClick()
	{
		if (_uiButton != null)
		{
			_uiButton.interactable = true;
		}
	}
}
