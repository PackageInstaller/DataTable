using System.Collections.Generic;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_NoticeList : MonoBehaviour
{
	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	public UILayoutTable uiLayout_notice;

	private List<UIComponent_notice> _listNotice = new List<UIComponent_notice>();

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

	public void RefreshData(List<ProtoData_NoticeData> listNotice)
	{
		ClearComponent();
		if (listNotice != null && listNotice.Count != 0)
		{
			for (int i = 0; i < listNotice.Count; i++)
			{
				CreateComponent(listNotice.get_Item(i));
			}
			ResortComponent();
			ResetPanelPosition();
			RepositionComponent();
		}
	}

	public void AddData(ProtoData_NoticeData notice)
	{
		if (notice != null)
		{
			CreateComponent(notice);
			RepositionComponent();
		}
	}

	public void DeleteData(int noticeId)
	{
		if (_listNotice == null)
		{
			return;
		}
		for (int i = 0; i < _listNotice.Count; i++)
		{
			if (_listNotice.get_Item(i).ID == noticeId)
			{
				UIComponent_notice in_component = _listNotice.get_Item(i);
				_listNotice.RemoveAt(i);
				GLMisc.ReleaseUIComponent(in_component);
				break;
			}
		}
		RepositionComponent();
	}

	private void CreateComponent(ProtoData_NoticeData noticeData)
	{
		UIComponent_notice uIComponent = GLMisc.GetUIComponent<UIComponent_notice>(Name_UIComponent.UIComponent_notice, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_notice + "_" + _listNotice.Count;
			uIComponent.RefreshData(noticeData);
			_listNotice.Add(uIComponent);
		}
	}

	public void RepositionComponent()
	{
		uiLayout_notice.Reposition();
	}

	public void ResortComponent()
	{
		if (_listNotice != null)
		{
			_listNotice.Sort((UIComponent_notice x, UIComponent_notice y) => (x.Sort != y.Sort) ? (x.Sort - y.Sort) : (y.ID - x.ID));
		}
	}

	public void CopyComponentData(ProtoData_NoticeData copy, List<ProtoData_NoticeItemData> listItem)
	{
		UIComponent_notice uIComponent_notice = null;
		for (int i = 0; i < _listNotice.Count; i++)
		{
			if (_listNotice.get_Item(i).ID == copy.noticeId)
			{
				uIComponent_notice = _listNotice.get_Item(i);
				break;
			}
		}
		if (!(uIComponent_notice == null))
		{
			uIComponent_notice.EnterOrQuitEdit(copy, listItem);
		}
	}

	public void FixComponentData(NoticeEditUnit unit, int noticeId)
	{
		UIComponent_notice uIComponent_notice = null;
		for (int i = 0; i < _listNotice.Count; i++)
		{
			if (_listNotice.get_Item(i).ID == noticeId)
			{
				uIComponent_notice = _listNotice.get_Item(i);
				break;
			}
		}
		if (!(uIComponent_notice == null))
		{
			switch (unit)
			{
			case NoticeEditUnit.Sort:
				ResortComponent();
				RepositionComponent();
				break;
			case NoticeEditUnit.Title:
				uIComponent_notice.RefreshSubtitle();
				break;
			case NoticeEditUnit.Type:
				uIComponent_notice.RefreshTypeColor();
				break;
			case NoticeEditUnit.Banner:
				uIComponent_notice.RefreshBanner();
				RepositionComponent();
				break;
			case NoticeEditUnit.Brief:
				uIComponent_notice.RefreshBrief();
				break;
			case NoticeEditUnit.Timestamp:
				uIComponent_notice.EnableTimestamp();
				break;
			case NoticeEditUnit.All:
				uIComponent_notice.Flush();
				ResortComponent();
				RepositionComponent();
				break;
			}
		}
	}
}
