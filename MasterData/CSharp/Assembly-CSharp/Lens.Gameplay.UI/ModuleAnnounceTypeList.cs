using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleAnnounceTypeList : UIModule
{
	private const string SCROLLLIST_TYPE = "scrollList_type";

	private const string MAINRIGHTCONTENTANIM = "mainRightContentAnim";

	private const string MAINLEDTCONTENTANIM = "mainLeftContentAnim";

	private LList m_scrollListType;

	private Animation m_mainRightContentAnim;

	private Animation m_mainLeftContentAnim;

	private int m_announcementShowType;

	private Action<int, int> m_checkTypeFunc;

	private int selectType = -1;

	private TableComponent<CellAnnouncementType> m_titleSlotComp;

	private List<AnnouncementMenuData> m_titleList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_scrollListType = bind.GetComponent<LList>("scrollList_type");
		m_mainLeftContentAnim = bind.GetComponent<Animation>("mainLeftContentAnim");
		m_mainRightContentAnim = bind.GetComponent<Animation>("mainRightContentAnim");
	}

	public override void Created()
	{
		m_titleSlotComp = AddComponent<TableComponent<CellAnnouncementType>>();
		LList scrollListType = m_scrollListType;
		scrollListType.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(scrollListType.onAddHandler, new Action<GameObject, int, bool>(OnList_AddTitleSlot));
	}

	public override void OnClose()
	{
		base.OnClose();
		selectType = -1;
	}

	private void OnList_AddTitleSlot(GameObject go, int index, bool isAnim)
	{
		m_titleSlotComp.Spawn(go, index).Refresh(m_titleList.get_Item(index));
	}

	public void InitModule(List<AnnouncementMenuData> typeList, int announcementShowType, Action<int, int> checkTypeFunc)
	{
		m_announcementShowType = announcementShowType;
		m_checkTypeFunc = checkTypeFunc;
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < typeList.Count; i++)
		{
			bool flag = true;
			AnnouncementMenuData announcementMenuData = typeList.get_Item(i);
			if (announcementMenuData.type != 1 && announcementShowType == 1)
			{
				flag = false;
			}
			announcementMenuData.isShow = flag;
			if (flag)
			{
				if (num2 == -1)
				{
					num2 = announcementMenuData.type;
				}
				if (num == -1 && LuaShitManager.L_ReddotManager.DoFunc<string, string, bool>("getRedDotState", "Announcement_%s", $"tab_{announcementMenuData.type}"))
				{
					num = announcementMenuData.type;
				}
			}
		}
		if (num == -1)
		{
			num = num2;
		}
		m_titleList = typeList;
		if (selectType == -1 || !IsTypeShown(selectType))
		{
			selectType = num;
			checkTypeFunc?.Invoke(selectType, -1);
		}
		InitTypeList(typeList);
		SetTypeListActive();
	}

	private void InitTypeList(List<AnnouncementMenuData> typeList)
	{
		m_scrollListType.totalCount = typeList.Count;
		m_titleList = typeList;
		m_scrollListType.ReloadData();
	}

	public int GetSelectType()
	{
		if (selectType == -1)
		{
			if (m_announcementShowType == 1)
			{
				return 1;
			}
			return 0;
		}
		return selectType;
	}

	private void SetTypeListActive()
	{
		for (int i = 0; i < m_titleList.Count; i++)
		{
			bool isActive = false;
			CellAnnouncementType cellByIndex = m_titleSlotComp.GetCellByIndex(i);
			if (cellByIndex.GetSelectType() == selectType)
			{
				isActive = true;
			}
			cellByIndex.ChangeSelect(isActive);
		}
	}

	public void OnClick_SelectTitle(int selectTitleId)
	{
		if (selectType != selectTitleId && IsTypeShown(selectTitleId))
		{
			m_checkTypeFunc?.Invoke(selectTitleId, -1);
			selectType = selectTitleId;
			SetTypeListActive();
		}
	}

	private bool IsTypeShown(int type)
	{
		if (m_titleList == null)
		{
			return false;
		}
		for (int i = 0; i < m_titleList.Count; i++)
		{
			AnnouncementMenuData announcementMenuData = m_titleList.get_Item(i);
			if (announcementMenuData.type == type)
			{
				return announcementMenuData.isShow;
			}
		}
		return false;
	}

	public bool CheckShowRedDot()
	{
		if (parent != null && parent is PageAnnouncement pageAnnouncement)
		{
			return pageAnnouncement.CheckShowRedDot();
		}
		return false;
	}

	public void OnPlayAnim()
	{
		m_mainRightContentAnim.Stop();
		m_mainRightContentAnim.Play();
		m_mainLeftContentAnim.Stop();
		m_mainLeftContentAnim.Play();
	}
}
