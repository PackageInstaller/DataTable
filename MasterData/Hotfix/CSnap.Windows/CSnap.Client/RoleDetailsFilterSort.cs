using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsFilterSort : AUIItemView
{
	private MonoRoleDetailsFilterSort monoData;

	private ModelRole _modelRole;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsFilterSort>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		monoData.btnExpand.onClick.AddListener(OnButtonSiftClick);
		monoData.btnFilterClear.onClick.AddListener(OnButtonClearSiftClick);
		monoData.btnFilterConfirm.onClick.AddListener(OnButtonConfirmClick);
		monoData.btnClose.onClick.AddListener(OnFilterCloseClick);
		monoData.transFilter.gameObject.SetActive(value: false);
	}

	protected override void OnClear()
	{
		monoData.btnExpand.onClick.RemoveListener(OnButtonSiftClick);
		monoData.btnFilterClear.onClick.RemoveListener(OnButtonClearSiftClick);
		monoData.btnFilterConfirm.onClick.RemoveListener(OnButtonConfirmClick);
		monoData.btnClose.onClick.RemoveListener(OnFilterCloseClick);
	}

	public void OnReset()
	{
		monoData.transFilter.gameObject.SetActive(value: false);
		RefreshFilterUI();
		monoData.scrollFilterInfo.verticalNormalizedPosition = 0f;
	}

	private void RefreshPanel()
	{
		RefreshGunTypeToggle();
		RefreshSortToggle();
		RefreshOtherToggles();
	}

	private void RefreshGunTypeToggle()
	{
		int filter = _modelRole.UI_RoleData.filter;
		List<RoleType> dataList = PbConfigManager.GetTables().TbRoleType.DataList;
		monoData.listGunType.Clear();
		int i = 0;
		for (int num = dataList.Count + 1; i < num; i++)
		{
			if (i == 0)
			{
				MonoRoleDetailsFilterItem component = monoData.listGunType.AddListItem().GetComponent<MonoRoleDetailsFilterItem>();
				if (component != null)
				{
					UIUtils.SetActive(component.goNml, flag: false);
					UIUtils.SetActive(component.goSel, flag: false);
					UIUtils.SetActive(component.txtItemType.gameObject, flag: true);
					UIUtils.SetActive(component.txtItemTypeSelect.gameObject, flag: true);
					component.txtItemType.SetTBText(5081);
					component.txtItemTypeSelect.SetTBText(5081);
				}
				continue;
			}
			RoleType roleType = dataList.get_Item(i - 1);
			GameObject gameObject = monoData.listGunType.AddListItem();
			MonoRoleDetailsFilterItem component2 = gameObject.GetComponent<MonoRoleDetailsFilterItem>();
			if (component2 != null)
			{
				UIUtils.SetActive(component2.goNml, flag: true);
				UIUtils.SetActive(component2.goSel, flag: true);
				UIUtils.SetActive(component2.txtItemType.gameObject, flag: false);
				UIUtils.SetActive(component2.txtItemTypeSelect.gameObject, flag: false);
				component2.txtType.SetText((ulong)roleType.Type);
				component2.txtTypeSelect.SetText((ulong)roleType.Type);
				UIUtils.SetImageAsync(roleType.TypeIcon, component2.imgToggleSelect);
				UIUtils.SetImageAsync(roleType.TypeIcon, component2.imgToggle);
				if (filter != int.MaxValue && (filter & (1 << i - 1)) > 0)
				{
					gameObject.GetComponent<UIToggleEx>().SetIsOnWithoutNotify(isOn: true);
				}
			}
		}
		if (filter == int.MaxValue)
		{
			monoData.listGunType.GetItemByIndex(0).GetComponent<UIToggleEx>()?.SetIsOnWithoutNotify(isOn: true);
			return;
		}
		for (int j = 1; j < dataList.Count + 1; j++)
		{
			if ((filter & (1 << j - 1)) > 0)
			{
				monoData.listGunType.GetItemByIndex(j).GetComponent<UIToggleEx>()?.SetIsOnWithoutNotify(isOn: true);
			}
		}
	}

	private void RefreshOtherToggles()
	{
		bool flag = _modelRole.UI_RoleData.roleListType == ERoleListType.Fold;
		monoData.toggleFoldList.SetIsOnWithoutNotify(flag);
		monoData.toggleExpandList.SetIsOnWithoutNotify(!flag);
		ERoleSelectLockType roleLockType = _modelRole.UI_RoleData.roleLockType;
		monoData.toggleLockAll.SetIsOnWithoutNotify(roleLockType == ERoleSelectLockType.All);
		monoData.toggleLock.SetIsOnWithoutNotify(roleLockType == ERoleSelectLockType.Lock);
		monoData.toggleUnlock.SetIsOnWithoutNotify(roleLockType == ERoleSelectLockType.Unlock);
		bool flag2 = _modelRole.UI_RoleData.sortOrder == RoleSortOrder.Descending;
		monoData.toggleDescending.SetIsOnWithoutNotify(flag2);
		monoData.toggleAscending.SetIsOnWithoutNotify(!flag2);
	}

	private void RefreshSortToggle()
	{
		RoleSortType sortType = _modelRole.UI_RoleData.sortType;
		monoData.listSortType.Clear();
		List<RoleSortType> list = (from RoleSortType e in Enum.GetValues(typeof(RoleSortType))
			orderby (int)e
			select e).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			MonoRoleDetailsFilterItem component = monoData.listSortType.AddListItem().GetComponent<MonoRoleDetailsFilterItem>();
			if (component != null)
			{
				component.txtItemType.SetText((ulong)list.get_Item(num));
				component.txtItemTypeSelect.SetText((ulong)list.get_Item(num));
			}
		}
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (sortType == list.get_Item(num2))
			{
				monoData.listSortType.GetItemByIndex(num2).GetComponent<UIToggleEx>().SetIsOnWithoutNotify(sortType == list.get_Item(num2));
			}
		}
	}

	private void RefreshFilterUI()
	{
	}

	private void OnButtonSiftClick()
	{
		bool activeSelf = monoData.transFilter.gameObject.activeSelf;
		monoData.transFilter.gameObject.SetActive(!activeSelf);
		int filter = _modelRole.UI_RoleData.filter;
		if (activeSelf)
		{
			AudioManager.Instance.PostVFXEvent("play_ui_exitaudiokey_big");
			SetFilterValue();
			SetSortTypeValue();
			SetOtherToggleValue();
			monoData.transFilter.GetComponent<UIPopMaskBlocker>().ClearMaskBlocker();
			Finished(filter);
			return;
		}
		AudioManager.Instance.PostVFXEvent("play_ui_entertype_big");
		UIPopMaskBlocker component = monoData.transFilter.GetComponent<UIPopMaskBlocker>();
		Canvas canvas = monoData.transFilter.GetComponent<Canvas>();
		if (canvas == null)
		{
			canvas = monoData.transFilter.gameObject.AddComponent<Canvas>();
		}
		Canvas component2 = transform.parent.GetComponent<Canvas>();
		component.CreateMaskBlocker();
		component.SetMaskBlockerSortingOrder(component2.sortingOrder);
		component.SetOnClickFunc(OnFilterCloseClick);
		canvas.sortingLayerID = component2.sortingLayerID;
		canvas.sortingOrder = component2.sortingOrder + 1;
		RefreshPanel();
	}

	private void OnButtonClearSiftClick()
	{
		_modelRole.UI_RoleData.ClearFilterData();
		RefreshPanel();
	}

	private void OnButtonConfirmClick()
	{
		OnButtonSiftClick();
	}

	private void OnFilterCloseClick()
	{
		AudioManager.Instance.PostVFXEvent("play_ui_exitaudiokey_big");
		bool activeSelf = monoData.transFilter.gameObject.activeSelf;
		monoData.transFilter.GetComponent<UIPopMaskBlocker>().ClearMaskBlocker();
		monoData.transFilter.gameObject.SetActive(!activeSelf);
		RefreshFilterUI();
	}

	private void Finished(int filterResult)
	{
		Signals.Get<RoleListFilterChanged>().Dispatch();
		RefreshFilterUI();
	}

	private void SetFilterValue()
	{
		int num = _modelRole.UI_RoleData.filter;
		List<RoleType> dataList = PbConfigManager.GetTables().TbRoleType.DataList;
		bool flag = false;
		int i = 0;
		for (int num2 = dataList.Count + 1; i < num2; i++)
		{
			bool isOn = monoData.listGunType.GetItemByIndex(i).GetComponent<UIToggleEx>().toggle.isOn;
			if (i == 0)
			{
				if (isOn)
				{
					flag = false;
					break;
				}
				num = int.MaxValue;
			}
			else if (isOn)
			{
				num |= 1 << i - 1;
				flag = true;
			}
			else
			{
				num ^= 1 << i - 1;
			}
		}
		if (!flag)
		{
			num = int.MaxValue;
		}
		_modelRole.UI_RoleData.filter = num;
	}

	private void SetSortTypeValue()
	{
		List<RoleSortType> list = (from RoleSortType e in Enum.GetValues(typeof(RoleSortType))
			orderby (int)e
			select e).ToList();
		int num = 0;
		for (int count = list.Count; num < count; num++)
		{
			if (monoData.listSortType.GetItemByIndex(num).GetComponent<UIToggleEx>().toggle.isOn)
			{
				_modelRole.UI_RoleData.sortType = list.get_Item(num);
			}
		}
	}

	private void SetOtherToggleValue()
	{
		bool isOn = monoData.toggleFoldList.toggle.isOn;
		_modelRole.UI_RoleData.SetFold((!isOn) ? ERoleListType.Expand : ERoleListType.Fold);
		bool isOn2 = monoData.toggleLockAll.toggle.isOn;
		bool isOn3 = monoData.toggleUnlock.toggle.isOn;
		_modelRole.UI_RoleData.roleLockType = ((!isOn2) ? (isOn3 ? ERoleSelectLockType.Unlock : ERoleSelectLockType.Lock) : ERoleSelectLockType.All);
		bool isOn4 = monoData.toggleDescending.toggle.isOn;
		_modelRole.UI_RoleData.sortOrder = ((!isOn4) ? RoleSortOrder.Ascending : RoleSortOrder.Descending);
	}
}
