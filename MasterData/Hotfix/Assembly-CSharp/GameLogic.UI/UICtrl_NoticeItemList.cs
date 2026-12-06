using System.Collections.Generic;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_NoticeItemList : MonoBehaviour
{
	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	private List<UIComponent_noticeItem> _listNoticeItem = new List<UIComponent_noticeItem>();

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

	public void RefreshData(ProtoData_NoticeItemData[] noticeItems)
	{
		ClearComponent();
		if (noticeItems != null)
		{
			for (int i = 0; i < noticeItems.Length; i++)
			{
				CreateComponent(i, noticeItems[i]);
			}
			RepositionComponent();
			ResetPanelPosition();
		}
	}

	public void AddData(ProtoData_NoticeItemData item)
	{
		if (item != null)
		{
			CreateComponent(_listNoticeItem.Count, item);
			RepositionComponent();
		}
	}

	public void DeleteData(int sort)
	{
		if (_listNoticeItem == null)
		{
			return;
		}
		for (int i = 0; i < _listNoticeItem.Count; i++)
		{
			if (_listNoticeItem.get_Item(i).Sort == sort)
			{
				UIComponent_noticeItem in_component = _listNoticeItem.get_Item(i);
				_listNoticeItem.RemoveAt(i);
				GLMisc.ReleaseUIComponent(in_component);
				break;
			}
		}
		RepositionComponent();
	}

	private void CreateComponent(int sort, ProtoData_NoticeItemData noticeData)
	{
		UIComponent_noticeItem uIComponent_noticeItem = null;
		if (noticeData.item_tag == 0)
		{
			uIComponent_noticeItem = GLMisc.GetUIComponent<UIComponent_noticeBanner>(Name_UIComponent.UIComponent_noticeBanner, uiTrans_addTo);
		}
		if (!(uIComponent_noticeItem == null))
		{
			uIComponent_noticeItem.gameObject.name = Name_UIComponent.UIComponent_notice + "_" + _listNoticeItem.Count;
			uIComponent_noticeItem.RefreshData(sort, noticeData);
			_listNoticeItem.Add(uIComponent_noticeItem);
		}
	}

	private void RepositionComponent()
	{
	}

	public void FixComponentData(NoticeEditUnit unit, int sort)
	{
		if (_listNoticeItem != null && sort >= 0 && sort < _listNoticeItem.Count)
		{
			switch (unit)
			{
			case NoticeEditUnit.Banner:
				_listNoticeItem.get_Item(sort).RefreshBanner();
				RepositionComponent();
				break;
			case NoticeEditUnit.Context:
				_listNoticeItem.get_Item(sort).RefreshBrief();
				RepositionComponent();
				break;
			case NoticeEditUnit.Endings:
				_listNoticeItem.get_Item(sort).RefreshEndings();
				RepositionComponent();
				break;
			}
		}
	}

	public void SetItemSort(int sort, int offset)
	{
		if (sort >= 0 && sort <= _listNoticeItem.Count - 1)
		{
			int num = sort + offset;
			if (num < 0)
			{
				num = 0;
			}
			else if (num > _listNoticeItem.Count)
			{
				num = _listNoticeItem.Count - 1;
			}
			if (sort != num)
			{
				_listNoticeItem.get_Item(sort).Sort = num;
				_listNoticeItem.get_Item(num).Sort = sort;
				UIComponent_noticeItem value = _listNoticeItem.get_Item(sort);
				_listNoticeItem.set_Item(sort, _listNoticeItem.get_Item(num));
				_listNoticeItem.set_Item(num, value);
				RepositionComponent();
			}
		}
	}
}
