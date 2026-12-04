using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class RoleDetailsScrollListItem : AUIItemView
{
	private MonoRoleDetailsScrollListItem monoData;

	private List<RoleSort> roleList4Show;

	private ModelRole modelRole;

	[SerializeField]
	private CanvasGroup canvasGroupFold;

	[SerializeField]
	private CanvasGroup canvasGroupExpand;

	public RoleDetailsFilterSort m_roleFilterComp;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsScrollListItem>();
		}
		roleList4Show = CollectionPool<List<RoleSort>, RoleSort>.Get();
		modelRole = ModelFacade4All.GetModel<ModelRole>();
		m_roleFilterComp = monoData.transRoleDetailsFilter?.GetComponent<RoleDetailsFilterSort>();
		InitListeners();
	}

	public void InitListeners()
	{
		Signals.Get<RoleListFilterChanged>().AddListener(FilterChanged);
		Signals.Get<RoleListSortChanged>().AddListener(OnSortChanged);
	}

	public void OnReset()
	{
		m_roleFilterComp.OnReset();
	}

	public void ClearListeners()
	{
		Signals.Get<RoleListFilterChanged>().RemoveListener(FilterChanged);
		Signals.Get<RoleListSortChanged>().RemoveListener(OnSortChanged);
	}

	protected override void OnClear()
	{
		ClearListeners();
		if (roleList4Show != null)
		{
			CollectionPool<List<RoleSort>, RoleSort>.Release(roleList4Show);
			roleList4Show = null;
		}
	}

	private void FilterChanged()
	{
		UpdateRoleList4ShowData();
		RefreshRoleListUI(modelRole.UI_RoleData.roleId, refreshRole: false);
	}

	private void OnSortChanged(int sortType, int sortOrder)
	{
		UpdateRoleList4ShowData();
		RefreshRoleListUI(modelRole.UI_RoleData.roleId, refreshRole: false);
	}

	private void UpdateRoleList4ShowData()
	{
		modelRole.GetRoleList4Show(ref roleList4Show);
	}

	public void Refresh(int roleId)
	{
		UpdateRoleList4ShowData();
		RefreshRoleListUI(roleId);
	}

	public void RefreshRoleListUI(int roleId = 0, bool refreshRole = true)
	{
		UIUtils.SetActive(monoData.txtListEmpty.gameObject, roleList4Show.Count == 0);
		if (roleList4Show.Count == 0)
		{
			canvasGroupFold.alpha = 0f;
			canvasGroupFold.blocksRaycasts = false;
			canvasGroupExpand.alpha = 0f;
			canvasGroupExpand.blocksRaycasts = false;
			return;
		}
		int num = 0;
		bool flag = false;
		if (roleId != 0)
		{
			for (int i = 0; i < roleList4Show.Count; i++)
			{
				if (roleList4Show.get_Item(i).id == roleId)
				{
					flag = true;
					num = i;
					break;
				}
			}
			if (!flag)
			{
				num = 0;
				roleId = roleList4Show.get_Item(0).id;
			}
		}
		else
		{
			roleId = roleList4Show.get_Item(0).id;
		}
		SetCanvasGroup();
		monoData.scrollFoldList.Clear();
		monoData.scrollFoldList.SetSelectChangeCallback(OnSelectRole);
		monoData.scrollFoldList.UpdateScrollView(roleList4Show, num);
		monoData.scrollFoldList.SetScrollTo(num);
		monoData.scrollExpandList.Clear();
		monoData.scrollExpandList.SetSelectChangeCallback(OnSelectRole);
		monoData.scrollExpandList.UpdateScrollView(roleList4Show, num);
		monoData.scrollExpandList.SetScrollTo(num);
		if (refreshRole || !flag)
		{
			SetSelectRole(roleId);
		}
	}

	private void SetCanvasGroup()
	{
		canvasGroupFold.alpha = 1f;
		canvasGroupFold.blocksRaycasts = true;
	}

	private void SetSelectRole(int roleId, bool dispatch = true, int index = -1)
	{
		if (roleId == 0)
		{
			roleId = roleList4Show.get_Item(0).id;
		}
		if (dispatch || roleId != modelRole.UI_RoleData.roleId)
		{
			Signals.Get<RoleSelectRoleChanged>().Dispatch(roleId);
		}
		if (roleId != modelRole.UI_RoleData.roleId)
		{
			SetRoleId(roleId);
			((modelRole.UI_RoleData.roleListType == ERoleListType.Expand) ? monoData.scrollFoldList : monoData.scrollExpandList).SetSelect(index);
		}
	}

	private void SetRoleId(int roleId)
	{
		modelRole.UI_RoleData.roleId = roleId;
	}

	private void OnSelectRole(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && oldIndex != newIndex)
		{
			SetSelectRole(roleList4Show.get_Item(newIndex).id, dispatch: false, newIndex);
		}
	}
}
