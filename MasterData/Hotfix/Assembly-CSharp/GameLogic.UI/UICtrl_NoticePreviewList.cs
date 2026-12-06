using System.Collections.Generic;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_NoticePreviewList : MonoBehaviour
{
	private static readonly float _ITEM_START_POS_X = 0f;

	private static readonly float _ITEM_START_POS_Y = 0f;

	private static readonly float _ITEM_OFFSET_POS_Y = -140f;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	private List<UIComponent_noticeEditor> _listNotice = new List<UIComponent_noticeEditor>();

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
		for (int i = 0; i < _listNotice.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listNotice.get_Item(i));
		}
		_listNotice.Clear();
	}

	public void RefreshData(List<ProtoData_NoticeData> listNotice, NoticeClassify classify)
	{
		ClearComponent();
		if (listNotice == null)
		{
			return;
		}
		for (int i = 0; i < listNotice.Count; i++)
		{
			if (listNotice.get_Item(i) != null && listNotice.get_Item(i).classify == (byte)classify)
			{
				CreateComponent(listNotice.get_Item(i));
			}
		}
		Reposition();
	}

	public void Reposition()
	{
		RepositionComponent();
		ResetPanelPosition();
	}

	private void CreateComponent(ProtoData_NoticeData noticeData)
	{
		UIComponent_noticeEditor uIComponent = GLMisc.GetUIComponent<UIComponent_noticeEditor>(Name_UIComponent.UIComponent_noticeEditor, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_noticeEditor + "_" + _listNotice.Count;
			uIComponent.RefreshData(noticeData);
			_listNotice.Add(uIComponent);
		}
	}

	public void AddNoitce(ProtoData_NoticeData data)
	{
		if (data != null)
		{
			CreateComponent(data);
			Reposition();
		}
	}

	public void RemoveNoitce(int id)
	{
		for (int i = 0; i < _listNotice.Count; i++)
		{
			if (_listNotice.get_Item(i).ID == id)
			{
				UIComponent_noticeEditor in_component = _listNotice.get_Item(i);
				_listNotice.RemoveAt(i);
				GLMisc.ReleaseUIComponent(in_component);
				break;
			}
		}
		Reposition();
	}

	private void RepositionComponent()
	{
		Vector3 zero = Vector3.zero;
		zero.x = _ITEM_START_POS_X;
		float num = 0f;
		for (int i = 0; i < _listNotice.Count; i++)
		{
			num = _ITEM_START_POS_Y + _ITEM_OFFSET_POS_Y * (float)i;
			zero.y = num;
			if (_listNotice.get_Item(i).transform.localPosition != zero)
			{
				_listNotice.get_Item(i).transform.localPosition = zero;
			}
		}
	}
}
