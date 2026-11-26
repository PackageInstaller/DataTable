using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleGamepadCutHint : UIModule
{
	protected const string LIST = "list";

	protected LListBinderModuleWrap<CellBottomGamepadCut> m_list;

	private List<CellBottomGamepadCutParam> m_cellParams;

	public override void BindComponent()
	{
		base.BindComponent();
		m_list = new LListBinderModuleWrap<CellBottomGamepadCut>("list", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_list.Dispose();
	}

	public override void Created()
	{
		m_list.SetOnAddAction(OnListAdd);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		RefreshVisible();
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		base.OnClose();
	}

	public bool SetGroup(string groupName)
	{
		if (!BottomGamepadCutsDataAsset.TryBuildGroupCellParams(groupName, out var cellParams))
		{
			return false;
		}
		m_cellParams = cellParams;
		m_list.Count = cellParams.Count;
		return true;
	}

	public bool SetCut(string cutName)
	{
		if (!BottomGamepadCutsDataAsset.TryBuildCellParam(cutName, out var param))
		{
			return false;
		}
		m_cellParams = new List<CellBottomGamepadCutParam> { param };
		m_list.Count = 1;
		return true;
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		RefreshVisible();
	}

	private void RefreshVisible()
	{
		if (gameObject != null)
		{
			gameObject.SetActive(InputManager.IsEnableGamePad);
		}
	}

	private void OnListAdd(GameObject go, int index, bool isReload, CellBottomGamepadCut cell)
	{
		if (m_cellParams != null && index >= 0 && index < m_cellParams.Count)
		{
			cell?.Init(m_cellParams.get_Item(index));
		}
	}
}
