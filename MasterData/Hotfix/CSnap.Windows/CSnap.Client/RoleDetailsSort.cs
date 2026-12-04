using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class RoleDetailsSort : AUIItemView
{
	private MonoRoleDetailsSort monoData;

	public RoleSortType sortType;

	public RoleSortOrder sortOrder;

	private List<RoleSortType> typeList;

	private ModelRole _modelRole;

	private int _arrowType = -1;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsSort>();
		}
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		monoData.toggleOrder.onValueChanged.AddListener(OnSortOrderToggled);
		monoData.btnSort.onClick.AddListener(OnButtonSortClick);
		typeList = CollectionPool<List<RoleSortType>, RoleSortType>.Get();
		typeList.Add(RoleSortType.Level);
		typeList.Add(RoleSortType.MaxHp);
		typeList.Add(RoleSortType.MaxArmor);
		typeList.Add(RoleSortType.BulletDamage);
		SetSortType(RoleSortType.Level);
		SetSortOrder(RoleSortOrder.Descending);
	}

	protected override void OnClear()
	{
		base.OnClear();
		monoData.toggleOrder.onValueChanged.RemoveAllListeners();
		monoData.btnSort.onClick.RemoveAllListeners();
		CollectionPool<List<RoleSortType>, RoleSortType>.Release(typeList);
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public void SetCurSort(RoleSortType _sortType, RoleSortOrder _sortOrder)
	{
		SetSortType(_sortType);
		SetSortOrder(_sortOrder);
		RefreshSortUI();
	}

	private void RefreshSortUI()
	{
		monoData.txtSortType.SetText((uint)sortType);
		bool flag = IsArrowDown();
		UIUtils.SetActive(monoData.imgUpType.gameObject, !flag);
		UIUtils.SetActive(monoData.imgArrowType.gameObject, flag);
		UIUtils.SetActive(monoData.scrollSort.gameObject, flag: false);
		monoData.toggleOrder.SetIsOnWithoutNotify(sortOrder == RoleSortOrder.Descending);
	}

	private void OnSortOrderToggled(bool isOn)
	{
		SetSortOrder((!isOn) ? RoleSortOrder.Ascending : RoleSortOrder.Descending);
		Signals.Get<RoleListSortChanged>().Dispatch((int)sortType, (int)sortOrder);
	}

	private void OnButtonSortClick()
	{
		bool activeSelf = monoData.scrollSort.gameObject.activeSelf;
		monoData.scrollSort.gameObject.SetActive(!activeSelf);
		if (activeSelf)
		{
			OnSortClose();
			return;
		}
		bool flag = IsArrowDown();
		UIUtils.SetActive(monoData.imgUpType.gameObject, flag);
		UIUtils.SetActive(monoData.imgArrowType.gameObject, !flag);
		UIPopMaskBlocker component = monoData.scrollSort.GetComponent<UIPopMaskBlocker>();
		if (component != null)
		{
			component.CreateMaskBlocker();
			component.SetOnClickFunc(OnSortClose);
		}
		monoData.scrollSort.SetUpdateFunc(UpdateTypeItem);
		monoData.scrollSort.SetSelectChangeCallback(OnSelectTypeCB);
		monoData.scrollSort.UpdateScrollView(typeList);
	}

	private void OnSortClose()
	{
		UIPopMaskBlocker component = monoData.scrollSort.GetComponent<UIPopMaskBlocker>();
		if (component != null)
		{
			component.ClearMaskBlocker();
		}
		RefreshSortUI();
	}

	private void UpdateTypeItem(int index, AUILoopCell cell)
	{
		cell.transform.GetChild(1)?.GetComponent<UITextMeshPro>()?.SetText((uint)typeList.get_Item(index));
		UIUtils.SetActive(cell.transform.GetChild(0).gameObject, sortType == typeList.get_Item(index));
	}

	private void OnSelectTypeCB(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && sortType != typeList.get_Item(newIndex))
		{
			SetSortType(typeList.get_Item(newIndex));
			Signals.Get<RoleListSortChanged>().Dispatch((int)sortType, (int)sortOrder);
			OnSortClose();
		}
	}

	public void SetArrowType(int arrowType)
	{
		_arrowType = arrowType;
	}

	public bool IsArrowDown()
	{
		return _arrowType == 1;
	}

	private void SetSortType(RoleSortType roleSortType)
	{
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		sortType = roleSortType;
		_modelRole.UI_RoleData.sortType = sortType;
	}

	private void SetSortOrder(RoleSortOrder roleSortOrder)
	{
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		sortOrder = roleSortOrder;
		_modelRole.UI_RoleData.sortOrder = sortOrder;
	}
}
