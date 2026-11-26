using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleAnnounceScrollView : UIModule
{
	private const string POS_SELECT = "pos_select";

	private RectTransformBinderWrapVector2 m_posSelect;

	private const string SCROLL_LIST_TYPE = "scrollList_type";

	private const string PAGEANNOUNCETWEENCURVE = "pageAnnounceTweenCurve";

	private const string MAINCONTENTANIM = "mainContentAnim";

	private LAnimationCurveHolder m_pageAnnounceTweenCurve;

	private Animation m_animation;

	private LList m_listType;

	private List<AnnouncementDataBase> m_titleList;

	private TableComponent<CellAnnouncementTitle> m_titleSlotComp;

	private int m_selectTitleId;

	private Action<int> m_checkTypeFunc;

	public override void BindComponent()
	{
		base.BindComponent();
		m_posSelect = new RectTransformBinderWrapVector2("pos_select", bind);
		m_pageAnnounceTweenCurve = bind.GetComponent<LAnimationCurveHolder>("pageAnnounceTweenCurve");
	}

	public override void Created()
	{
		m_titleSlotComp = AddComponent<TableComponent<CellAnnouncementTitle>>();
		m_listType = bind.GetComponent<LList>("scrollList_type");
		m_animation = bind.GetComponent<Animation>("mainContentAnim");
		m_listType.onAddHandler = OnList_AddTitleSlot;
	}

	private void OnList_AddTitleSlot(GameObject go, int index, bool isAnim)
	{
		m_titleSlotComp.Spawn(go, index).Refresh(m_titleList.get_Item(index).id);
	}

	public void OnClick_SelectTitle(int selectTitleId)
	{
		if (m_selectTitleId != selectTitleId)
		{
			m_checkTypeFunc?.Invoke(selectTitleId);
			m_selectTitleId = selectTitleId;
			SetTitleListActive();
		}
	}

	public void InitModule(List<AnnouncementDataBase> titleList, int selectTitleId, Action<int> checkTypeFunc)
	{
		m_checkTypeFunc = checkTypeFunc;
		m_titleList = titleList;
		InitTitleList();
		if (m_selectTitleId != selectTitleId)
		{
			m_selectTitleId = selectTitleId;
			m_checkTypeFunc?.Invoke(selectTitleId);
		}
		SetTitleListActive();
	}

	public int GetSelectTitleId()
	{
		return m_selectTitleId;
	}

	private void InitTitleList()
	{
		if (m_titleList != null)
		{
			m_listType.totalCount = m_titleList.Count;
			m_listType.ReloadData();
		}
	}

	public void SetTitleListActive()
	{
		if (m_listType == null)
		{
			return;
		}
		for (int i = 0; i < m_titleList.Count; i++)
		{
			CellAnnouncementTitle cellByIndex = m_titleSlotComp.GetCellByIndex(i);
			if (cellByIndex != null)
			{
				bool selectState = cellByIndex.GetTitleId() == m_selectTitleId;
				cellByIndex.SetSelectState(selectState);
			}
		}
	}

	public void SetTitleSelect()
	{
		if (m_listType == null)
		{
			return;
		}
		for (int i = 0; i < m_titleList.Count; i++)
		{
			CellAnnouncementTitle cellByIndex = m_titleSlotComp.GetCellByIndex(i);
			if (cellByIndex != null && cellByIndex.GetTitleId() == m_selectTitleId)
			{
				cellByIndex.DoSelectTween();
				break;
			}
		}
	}

	public bool CheckShowRedDot()
	{
		if (parent != null && parent is PageAnnouncement pageAnnouncement)
		{
			return pageAnnouncement.CheckShowRedDot();
		}
		return false;
	}

	public void SetPosSelect(Vector3 pos)
	{
		m_posSelect.Value = pos;
	}

	public Vector2 GetPosSelect()
	{
		return m_posSelect.Value;
	}

	public AnimationCurve OnGetAnnounceTweenCurve(int index)
	{
		return m_pageAnnounceTweenCurve.curves.get_Item(index);
	}

	public void OnPlayAnim()
	{
		m_animation.Stop();
		m_animation.Play();
	}

	public override void Destroy()
	{
		base.Destroy();
		m_listType.onDeleteHandler = OnList_AddTitleSlot;
	}
}
