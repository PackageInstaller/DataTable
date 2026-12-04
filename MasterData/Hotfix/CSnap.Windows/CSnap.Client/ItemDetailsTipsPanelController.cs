#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class ItemDetailsTipsPanelController : APanelController
{
	private enum LanguageID
	{
		AlreadyOwned = 8023,
		ExchangeContent = 165015
	}

	private MonoItemDetailsTipsPanelController monoData;

	private ModelItem _modelItem;

	private RectTransform rect_root;

	private int _itemId;

	private long _itemCount;

	private Transform _itemTransform;

	private Action _CloseCallback;

	public RectTransform targetTransform;

	public RectTransform panelTransform;

	public float margin = 50f;

	public float horizontalSpacing = 20f;

	protected override void OnOpen()
	{
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (Data != null)
		{
			ItemTipsParam itemTipsParam = Data as ItemTipsParam;
			_itemTransform = itemTipsParam.targetCast;
			_CloseCallback = itemTipsParam.CloseCallback;
			UIUtils.SetActive(monoData.btnBg.gameObject, !itemTipsParam.hideBgBtn);
		}
		Signals.Get<ShowRewardSimpleTipsSignal>().AddListener(OnShowRewardSimplePopupSignal);
		Signals.Get<ShowRewardPreviewTipsSignal>().AddListener(OnShowRewardPreviewPopupSignal);
		Signals.Get<ShowSimpleTipsSignal>().AddListener(OnShowSimpleTipPopupSignal);
		Signals.Get<ShowSimpleTipsWithObtainSignal>().AddListener(OnShowSimpleTipsWithObtainSignal);
		Signals.Get<ShowLotteryCollectRewardTipsSignal>().AddListener(ShowLotteryCollectReward);
		monoData.goTitleItem.SetActive(value: false);
		monoData.txtDesc.SetTBText(137);
	}

	protected override void OnClose()
	{
		Signals.Get<ShowRewardSimpleTipsSignal>().RemoveListener(OnShowRewardSimplePopupSignal);
		Signals.Get<ShowRewardPreviewTipsSignal>().RemoveListener(OnShowRewardPreviewPopupSignal);
		Signals.Get<ShowSimpleTipsSignal>().RemoveListener(OnShowSimpleTipPopupSignal);
		Signals.Get<ShowSimpleTipsWithObtainSignal>().RemoveListener(OnShowSimpleTipsWithObtainSignal);
		Signals.Get<ShowLotteryCollectRewardTipsSignal>().RemoveListener(ShowLotteryCollectReward);
		_CloseCallback?.Invoke();
		_CloseCallback = null;
	}

	private void OnShowSimpleTipPopupSignal(ulong title, ulong desc)
	{
		UIUtils.SetActive(monoData.goExDesc, flag: false);
		UIUtils.SetActive(monoData.btnGotoShow.gameObject, flag: false);
		UIUtils.SetActive(monoData.goLine, flag: false);
		UIUtils.SetActive(monoData.listItemDetailsSourceItem.gameObject, flag: false);
		UIUtils.SetActive(monoData.txtItemDes.gameObject, flag: false);
		UIUtils.SetActive(monoData.txtBigDes.gameObject, flag: true);
		monoData.txtItemName.SetText(title);
		monoData.txtBigDes.SetText(desc);
		UpdatePanelPosition();
	}

	private void OnShowSimpleTipsWithObtainSignal(ulong title, ulong desc, List<int> list)
	{
		UIUtils.SetActive(monoData.goExDesc, flag: false);
		UIUtils.SetActive(monoData.btnGotoShow.gameObject, flag: false);
		UIUtils.SetActive(monoData.goLine, list.Count > 0);
		UIUtils.SetActive(monoData.listItemDetailsSourceItem.gameObject, list.Count > 0);
		UIUtils.SetActive(monoData.txtItemDes.gameObject, flag: false);
		UIUtils.SetActive(monoData.txtBigDes.gameObject, flag: true);
		monoData.txtItemName.SetText(title);
		monoData.txtBigDes.SetText(desc);
		if (list.Count > 0)
		{
			monoData.listItemDetailsSourceItem.IdleAll();
			for (int i = 0; i < list.Count; i++)
			{
				monoData.listItemDetailsSourceItem.AddListItem().GetComponent<ItemDetailsSourceCellItem>().SetData(list.get_Item(i));
			}
		}
		UpdatePanelPosition();
	}

	private void ShowLotteryCollectReward(int id, int collectrewardid, ItemTipsParam tipsParam)
	{
		_itemId = id;
		_itemTransform = tipsParam.targetCast;
		_CloseCallback = tipsParam.CloseCallback;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		LotteryCollectReward lotteryCollectReward = PbConfigManager.GetTables().TbLotteryCollectReward.Get(collectrewardid);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("这个道具查不到了" + _itemId);
			return;
		}
		LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
		if (_itemCount > 0)
		{
			monoData.txtItemName.SetText(value + "×" + _itemCount);
		}
		else
		{
			monoData.txtItemName.SetText(value);
		}
		monoData.txtItemDes.SetTBText(itemsBase.Explain);
		monoData.txtItemDes.gameObject.SetActive(value: true);
		monoData.txtBigDes.gameObject.SetActive(value: false);
		int count = lotteryCollectReward.TargetIdList.Count;
		int num = 0;
		monoData.listItemDetailsSourceItem.IdleAll();
		foreach (int targetId in lotteryCollectReward.TargetIdList)
		{
			if (PbConfigManager.GetTables().TbLotteryTable.Get(targetId) == null)
			{
				CSnapLogInstance.Error("!! 当前id配置不存在 id：" + targetId);
				return;
			}
			monoData.listItemDetailsSourceItem.gameObject.SetActive(value: true);
			bool flag = ModelFacade4Lobby.GetModel<ModelLottery>().IsReceivedCollectRewardItem(targetId);
			ItemDetailsSourceCellItem component = monoData.listItemDetailsSourceItem.AddListItem().GetComponent<ItemDetailsSourceCellItem>();
			if (flag)
			{
				num++;
			}
			component.SetLotteryType(flag, targetId);
		}
		string languageText = UIUtils.GetLanguageText(43032);
		monoData.txtDesc.text = $"{languageText}{num}/<color=#a9a9a9>{count}</color>";
		monoData.goTitleItem.SetActive(value: true);
		monoData.btnGotoShow.gameObject.SetActive(value: false);
		monoData.goExDesc.gameObject.SetActive(value: false);
		monoData.goTitleItem.GetComponent<ComUserTitleItemView>().Refresh(itemsBase.Param1);
		monoData.goTitleItem.GetComponent<ComUserTitleItemView>().ResetRectTransMidCenter();
		UpdatePanelPosition();
	}

	private void OnShowRewardSimplePopupSignal(int id, long count, ItemTipsParam tipsParam)
	{
		_itemId = id;
		_itemCount = count;
		_itemTransform = tipsParam.targetCast;
		_CloseCallback = tipsParam.CloseCallback;
		UIUtils.SetActive(monoData.btnBg.gameObject, !tipsParam.hideBgBtn);
		RefreshData();
		UpdatePanelPosition();
	}

	private void OnShowRewardPreviewPopupSignal(RewardData data)
	{
		_itemId = (int)data.id;
		_itemCount = data.count;
		RefreshData();
		UpdatePanelPosition();
	}

	private void RefreshData()
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("这个道具查不到了" + _itemId);
			return;
		}
		LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
		if (_itemCount > 0)
		{
			monoData.txtItemName.SetText(value + "×" + _itemCount);
		}
		else
		{
			monoData.txtItemName.SetText(value);
		}
		UIUtils.SetActive(monoData.txtItemDes.gameObject, flag: true);
		UIUtils.SetActive(monoData.txtBigDes.gameObject, flag: false);
		monoData.txtItemDes.SetTBText(itemsBase.Explain);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("当前id查找不到配置  id:" + _itemId);
		}
		if (PbConfigManager.GetTables().TbItemType.Get(itemsBase.Type).NumShow != 1)
		{
			UIUtils.SetActive(monoData.goExDesc, flag: false);
		}
		else
		{
			UIUtils.SetActive(monoData.goExDesc, flag: true);
			UIUtils.SetActive(monoData.txtNumber.gameObject, flag: true);
			long itemCount = _modelItem.GetItemCount(_itemId);
			LocalizationManager.Instance.TryGetLanguage(Util.EnumValue(LanguageID.AlreadyOwned), out var value2);
			monoData.txtNumber.text = value2 + UIUtils.Number2String(itemCount);
		}
		if (MonoSingleton<UIViewManager>.Instance.IsInResultState())
		{
			UIUtils.SetActive(monoData.btnGotoShow.gameObject, flag: false);
		}
		else
		{
			int type = itemsBase.Type;
			if (type == 105 || type == 106)
			{
				UIUtils.SetActive(monoData.btnGotoShow.gameObject, flag: true);
			}
			else if (itemsBase.Type == 118)
			{
				type = PbConfigManager.GetTables().TbItemsBase.Get(itemsBase.Param1).Type;
				if (type == 105 || type == 106)
				{
					UIUtils.SetActive(monoData.btnGotoShow.gameObject, flag: true);
				}
				else
				{
					UIUtils.SetActive(monoData.btnGotoShow.gameObject, flag: false);
				}
			}
			else
			{
				UIUtils.SetActive(monoData.btnGotoShow.gameObject, flag: false);
			}
		}
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase2 == null || itemsBase2.ObtainId.Count == 0)
		{
			UIUtils.SetActive(monoData.goLine.gameObject, flag: false);
			UIUtils.SetActive(monoData.listItemDetailsSourceItem.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.goLine.gameObject, flag: true);
		UIUtils.SetActive(monoData.listItemDetailsSourceItem.gameObject, flag: true);
		monoData.listItemDetailsSourceItem.IdleAll();
		if (itemsBase2.Type == 106)
		{
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(itemsBase2.Param1);
			if (weaponSkin != null && weaponSkin.Splinter != null && weaponSkin.Splinter.Count >= 2)
			{
				monoData.listItemDetailsSourceItem.AddListItem().GetComponent<ItemDetailsSourceCellItem>().SetWeaponSkinSynthesis(itemsBase2.Param1);
			}
		}
		for (int i = 0; i < itemsBase2.ObtainId.Count; i++)
		{
			monoData.listItemDetailsSourceItem.AddListItem().GetComponent<ItemDetailsSourceCellItem>().SetData(itemsBase2.ObtainId.get_Item(i));
		}
	}

	private void OnBtnBgClick()
	{
		CloseUI();
	}

	private void OnBtnGotoShowClick()
	{
		Tables tables = PbConfigManager.GetTables();
		ItemsBase itemsBase = tables.TbItemsBase.Get(_itemId);
		if (itemsBase.Type == 118)
		{
			itemsBase = tables.TbItemsBase.Get(itemsBase.Param1);
		}
		int type = itemsBase.Type;
		if (type != 105 && type != 106)
		{
			return;
		}
		UISkinData uISkinData = new UISkinData();
		uISkinData.skinId = itemsBase.Param1;
		if (itemsBase.Type == 105)
		{
			uISkinData.uiType = 0;
			RoleSkin roleSkin = tables.TbRoleSkin.Get(itemsBase.Param1);
			if (roleSkin == null)
			{
				CSnapLogInstance.Error($"RoleSkin not found for Param1: {itemsBase.Param1}");
				return;
			}
			uISkinData.roleId = roleSkin.RoleId;
		}
		else if (itemsBase.Type == 106)
		{
			uISkinData.uiType = 1;
			WeaponSkin weaponSkin = tables.TbWeaponSkin.Get(itemsBase.Param1);
			if (weaponSkin == null)
			{
				CSnapLogInstance.Error($"WeaponSkin not found for Param1: {itemsBase.Param1}");
				return;
			}
			int weaponId = weaponSkin.WeaponId;
			foreach (RoleBaseConfig data in tables.TbRoleBase.DataList)
			{
				if (data.InitEquip.get_Item(0) == weaponId)
				{
					uISkinData.roleId = data.Id;
					break;
				}
			}
		}
		uISkinData.entry = 1;
		MonoSingleton<UIViewManager>.Instance.CloseAllFunctionPanels();
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinOtherJumpWindowController", uISkinData);
	}

	private void UpdatePanelPosition()
	{
		targetTransform = _itemTransform.GetComponent<RectTransform>();
		panelTransform = monoData.transMain as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(panelTransform);
		Vector2 vector = rect_root.InverseTransformPoint(targetTransform.position);
		bool flag = vector.x > 0f;
		bool flag2 = vector.y > 0f;
		int num = 0;
		if (!flag)
		{
			num += 2;
			if (!flag2)
			{
				num++;
			}
		}
		else if (flag2)
		{
			num++;
		}
		Vector3[] array = new Vector3[4];
		targetTransform.GetWorldCorners(array);
		Vector2 vector2 = rect_root.InverseTransformPoint(array[num]);
		if (flag)
		{
			vector2.x -= horizontalSpacing;
		}
		else
		{
			vector2.x += horizontalSpacing;
		}
		float num2 = 0f;
		float num3 = 0f;
		Vector2 vector3 = vector2;
		if (flag)
		{
			vector3.x -= panelTransform.rect.width;
			if (rect_root.rect.xMin + margin > vector3.x)
			{
				num2 = rect_root.rect.xMin + margin - vector3.x;
			}
		}
		else
		{
			vector3.x += panelTransform.rect.width;
			if (rect_root.rect.xMax - margin < vector3.x)
			{
				num2 = rect_root.rect.xMax - margin - vector3.x;
			}
		}
		if (flag2)
		{
			vector3.y -= panelTransform.rect.height;
			if (rect_root.rect.yMin + margin > vector3.y)
			{
				num3 = rect_root.rect.yMin + margin - vector3.y;
			}
		}
		else
		{
			vector3.y += panelTransform.rect.height;
			if (rect_root.rect.yMax - margin < vector3.y)
			{
				num3 = rect_root.rect.yMax - margin - vector3.y;
			}
		}
		vector2.x += num2;
		vector2.y += num3;
		if (flag)
		{
			vector2.x -= panelTransform.rect.width;
		}
		if (!flag2)
		{
			vector2.y += panelTransform.rect.height;
		}
		panelTransform.pivot = Vector2.up;
		panelTransform.anchoredPosition = vector2;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoItemDetailsTipsPanelController>();
			rect_root = GetComponent<RectTransform>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnGotoShow.onClick.AddListener(OnBtnGotoShowClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnGotoShow.onClick.RemoveListener(OnBtnGotoShowClick);
	}
}
