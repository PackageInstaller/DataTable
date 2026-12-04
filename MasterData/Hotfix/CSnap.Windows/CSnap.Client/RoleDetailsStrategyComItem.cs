using System;
using System.Collections;
using CSnap.Gameplay;
using CSnap.Math;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsStrategyComItem : AUISelectLoopCell
{
	private MonoRoleDetailsStrategyComItem monoData;

	private ModelRole _modelRole;

	private RoleUpgradeItemData _upgradeItemData;

	private UIButton _uiBtn;

	[SerializeField]
	private ItemQualityItemView _qualityItem;

	[SerializeField]
	private float longPressTime = 0.5f;

	[SerializeField]
	private int longPressItemNum = 5;

	private bool canChangeNum;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsStrategyComItem>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		if (_uiBtn == null)
		{
			_uiBtn = GetComponent<UIButton>();
		}
	}

	protected override void OnClear()
	{
		base.OnClear();
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		RemoveBtnEvents();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		AddBtnEvents();
		canChangeNum = CanChangeNum(dataList);
		_upgradeItemData = (RoleUpgradeItemData)dataList.get_Item(index);
		RefreshItemInfo(_upgradeItemData.itemId, _upgradeItemData.totalCount);
		bool flag = _upgradeItemData.totalCount <= 0;
		UIUtils.SetActive(monoData.goLocked, flag);
		UIUtils.SetActive(monoData.goFavorTag, _upgradeItemData.IsFavor());
		monoData.txtSelectNum.SetText(LongToStringCache.ToStringCached(_upgradeItemData.useCount));
		UIUtils.SetActive(monoData.goSelecting, IsSelect);
		UpdateUseCount(_upgradeItemData.useCount);
	}

	private bool CanChangeNum(IList dataList)
	{
		for (int i = 0; i < dataList.Count; i++)
		{
			RoleUpgradeItemData roleUpgradeItemData = (RoleUpgradeItemData)dataList.get_Item(i);
			if (roleUpgradeItemData.useCount > roleUpgradeItemData.totalCount)
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshItemInfo(int itemId, long num)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase != null)
		{
			SetQualitySprite(monoData.imgQualityBg, itemsBase.Quality);
			if (_qualityItem != null)
			{
				_qualityItem.SetQuality(itemsBase.Quality);
			}
			UIUtils.SetImageAsync(itemsBase.Icon, monoData.imgItem);
			monoData.txtNumber.SetText(UIUtils.Number2String(num));
		}
	}

	public void SetQualitySprite(Image bg, int quality)
	{
		UIUtils.SetImage(220009 + quality, bg);
	}

	private void AddBtnEvents()
	{
		_uiBtn.onClick.RemoveAllListeners();
		_uiBtn.onClick.AddListener(OnItemClicked);
		monoData.btnRemove.isLongPressTriggerTime = longPressTime;
		monoData.btnRemove.longPressOnClick = null;
		monoData.btnRemove.onClick.RemoveAllListeners();
		monoData.btnRemove.onClick.AddListener(OnItemRemoveClick);
		UIButton btnRemove = monoData.btnRemove;
		btnRemove.longPressOnClick = (Action<bool>)Delegate.Combine(btnRemove.longPressOnClick, new Action<bool>(OnRemoveItemLongPressed));
		monoData.btnAdd.isLongPressTriggerTime = longPressTime;
		monoData.btnAdd.longPressOnClick = null;
		monoData.btnAdd.onClick.RemoveAllListeners();
		monoData.btnAdd.onClick.AddListener(OnItemAddClick);
		UIButton btnAdd = monoData.btnAdd;
		btnAdd.longPressOnClick = (Action<bool>)Delegate.Combine(btnAdd.longPressOnClick, new Action<bool>(OnAddItemLongPressed));
	}

	private void RemoveBtnEvents()
	{
		_uiBtn.onClick.RemoveListener(OnItemClicked);
		monoData.btnRemove.onClick.RemoveListener(OnItemRemoveClick);
		UIButton btnRemove = monoData.btnRemove;
		btnRemove.longPressOnClick = (Action<bool>)Delegate.Remove(btnRemove.longPressOnClick, new Action<bool>(OnRemoveItemLongPressed));
		monoData.btnAdd.onClick.RemoveListener(OnItemAddClick);
		UIButton btnAdd = monoData.btnAdd;
		btnAdd.longPressOnClick = (Action<bool>)Delegate.Remove(btnAdd.longPressOnClick, new Action<bool>(OnAddItemLongPressed));
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		UIUtils.SetActive(monoData.goSelecting, isSelect);
	}

	private void OnItemClicked()
	{
		_uiBtn.interactable = false;
		ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(_upgradeItemData.itemId, 0L, transform, ResetClick);
	}

	public void ResetClick()
	{
		if (_uiBtn != null)
		{
			_uiBtn.interactable = true;
		}
	}

	private void OnItemRemoveClick()
	{
		ChangeUseCount(-1L);
	}

	private void OnItemAddClick()
	{
		ChangeUseCount(1L);
	}

	private void OnAddItemLongPressed(bool isGray)
	{
		monoData.btnAdd.clickTime = 0f;
		ChangeUseCount(longPressItemNum);
	}

	private void OnRemoveItemLongPressed(bool isGray)
	{
		monoData.btnRemove.clickTime = 0f;
		ChangeUseCount(-longPressItemNum);
	}

	private void ChangeUseCount(long num)
	{
		long newCount = math.clamp(_upgradeItemData.useCount + num, 0L, _upgradeItemData.totalCount);
		UpdateUseCount(newCount);
		Signals.Get<RoleUpgradeSelectItemChanged>().Dispatch(_upgradeItemData.itemId, _upgradeItemData.useCount);
		_selectHandler.SetSelect(_index);
	}

	public void UpdateUseCount(long newCount)
	{
		_upgradeItemData.useCount = newCount;
		monoData.txtSelectNum.SetText(LongToStringCache.ToStringCached(_upgradeItemData.useCount));
		monoData.txtSelectNum.color = ((_upgradeItemData.useCount > _upgradeItemData.totalCount) ? Color.red : Color.white);
		UIUtils.SetActive(monoData.goRemoveLocked, _upgradeItemData.useCount <= 0 || canChangeNum);
		UIUtils.SetActive(monoData.goAddLocked, _upgradeItemData.useCount >= _upgradeItemData.totalCount || canChangeNum);
		if (_upgradeItemData.useCount <= 0)
		{
			monoData.btnRemove.isLongPress = false;
		}
	}
}
