using System.Collections.Generic;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_gmEntryList : MonoBehaviour
{
	private static readonly float _ITEM_START_POS_X = -370f;

	private static readonly float _ITEM_START_POS_Y = 845f;

	private static readonly float _ITEM_OFFSET_X = 540f;

	private static readonly float _ITEM_OFFSET_Y = -180f;

	private static readonly int _NUMBER_PER_LINE = 2;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	private List<UIComponent_gmEntry> _listGMEntry = new List<UIComponent_gmEntry>();

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_hori(component);
		}
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listGMEntry.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listGMEntry.get_Item(i));
		}
		_listGMEntry.Clear();
	}

	public void RefreshData(GMEntry[] arrEntry)
	{
		ClearComponent();
		if (arrEntry != null)
		{
			for (int i = 0; i < arrEntry.Length; i++)
			{
				createComponent(arrEntry[i]);
			}
			repositionComponent();
			ResetPanelPosition();
		}
	}

	private void createComponent(GMEntry entry)
	{
		UIComponent_gmEntry uIComponent = GLMisc.GetUIComponent<UIComponent_gmEntry>(Name_UIComponent.UIComponent_gmEntry, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_gmEntry + "_" + _listGMEntry.Count;
			uIComponent.RefreshData(entry);
			_listGMEntry.Add(uIComponent);
		}
	}

	private void repositionComponent()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _listGMEntry.Count; i++)
		{
			zero.z = _listGMEntry.get_Item(i).transform.localPosition.z;
			zero.x = _ITEM_START_POS_X + (float)(i % _NUMBER_PER_LINE) * _ITEM_OFFSET_X;
			zero.y = _ITEM_START_POS_Y + (float)(i / _NUMBER_PER_LINE) * _ITEM_OFFSET_Y;
			if (_listGMEntry.get_Item(i).transform.localPosition != zero)
			{
				_listGMEntry.get_Item(i).transform.localPosition = zero;
			}
		}
	}
}
