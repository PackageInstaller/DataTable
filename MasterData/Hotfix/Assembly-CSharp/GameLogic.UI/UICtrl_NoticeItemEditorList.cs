using System.Collections.Generic;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_NoticeItemEditorList : MonoBehaviour
{
	private static readonly float _ITEM_START_POS_Y = 0f;

	private static readonly float _ITEM_OFFSET_POS_Y = -140f;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	private List<UIComponent_noticeItemEditor> _listNoticeItem = new List<UIComponent_noticeItemEditor>();

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_vert(component);
		}
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listNoticeItem.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listNoticeItem.get_Item(i));
		}
		_listNoticeItem.Clear();
	}

	public void RefreshData(List<ProtoData_NoticeItemData> noticeItems)
	{
		ClearComponent();
		if (noticeItems != null)
		{
			for (int i = 0; i < noticeItems.Count; i++)
			{
				CreateComponent(i, noticeItems.get_Item(i));
			}
			RepositionComponent();
			ResetPanelPosition();
		}
	}

	public void RefreshData(int sort, ProtoData_NoticeItemData noticeItem)
	{
		if (noticeItem != null && sort >= 0 && sort < _listNoticeItem.Count)
		{
			_listNoticeItem.get_Item(sort).RefreshData(sort, noticeItem);
		}
	}

	public void AddItem(ProtoData_NoticeItemData item)
	{
		CreateComponent(_listNoticeItem.Count, item);
		if (_listNoticeItem.Count > 0)
		{
			Vector3 zero = Vector3.zero;
			zero.y = _ITEM_START_POS_Y + (float)(_listNoticeItem.Count - 1) * _ITEM_OFFSET_POS_Y;
			_listNoticeItem.get_Item(_listNoticeItem.Count - 1).transform.localPosition = zero;
		}
	}

	public void SetItemSort(int ori, int aft)
	{
	}

	private void CreateComponent(int sort, ProtoData_NoticeItemData noticeData)
	{
		UIComponent_noticeItemEditor uIComponent_noticeItemEditor = (uIComponent_noticeItemEditor = GLMisc.GetUIComponent<UIComponent_noticeItemEditor>(Name_UIComponent.UIComponent_noticeItemEditor, uiTrans_addTo));
		if (!(uIComponent_noticeItemEditor == null))
		{
			uIComponent_noticeItemEditor.gameObject.name = Name_UIComponent.UIComponent_noticeItemEditor + "_" + _listNoticeItem.Count;
			uIComponent_noticeItemEditor.RefreshData(sort, noticeData);
			_listNoticeItem.Add(uIComponent_noticeItemEditor);
		}
	}

	private void RepositionComponent()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _listNoticeItem.Count; i++)
		{
			zero.y = _ITEM_START_POS_Y + (float)i * _ITEM_OFFSET_POS_Y;
			if (_listNoticeItem.get_Item(i).transform.localPosition != zero)
			{
				_listNoticeItem.get_Item(i).transform.localPosition = zero;
			}
		}
	}
}
