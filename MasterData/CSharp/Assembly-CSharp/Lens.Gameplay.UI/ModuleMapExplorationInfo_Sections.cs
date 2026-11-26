using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleMapExplorationInfo_Sections : UIModule
{
	protected const string SECTIONS_LIST = "sections_list";

	protected LListBinderModuleWrap<cellExplorationSections> m_sectionsList;

	protected const string CONTENT = "Content";

	protected RectTransform m_content;

	protected RectTransform m_sectionsListRect;

	protected LayoutGroup m_sectionsListLayout;

	private BottomGamepadCutsEventArgs m_bottomInfoArgs = new BottomGamepadCutsEventArgs();

	private const string MODULE_NAME = "ModuleMapExplorationInfo";

	private const string GRP_DROP_UP_NAME = "GroupDropUp";

	private const string GRP_DROP_DOWN_NAME = "GroupDropDown";

	private readonly List<MapExplorationSectionCellData> m_sectionItems = new List<MapExplorationSectionCellData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_content = bind.GetComponent<RectTransform>("Content");
		m_sectionsList = new LListBinderModuleWrap<cellExplorationSections>("sections_list", bind, this);
		m_sectionsListRect = (m_sectionsList.bindData.obj as Component)?.transform as RectTransform;
		m_sectionsListLayout = ((m_sectionsListRect != null) ? m_sectionsListRect.GetComponent<LayoutGroup>() : null);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_sectionsList.Dispose();
	}

	public override void Created()
	{
		m_sectionsList.SetOnAddAction(OnAddSectionCell);
	}

	public void SetPageData(MapExplorationInfoPageData data)
	{
		m_sectionItems.Clear();
		if (data != null)
		{
			m_sectionItems.AddRange(data.SectionItems);
		}
		m_sectionsList.Count = m_sectionItems.Count;
		RefreshContentHeight();
	}

	public void ToggleSectionHeader(int index)
	{
		if (index < 0 || index >= m_sectionItems.Count)
		{
			return;
		}
		MapExplorationSectionCellData mapExplorationSectionCellData = m_sectionItems.get_Item(index);
		bool flag = !mapExplorationSectionCellData.Expanded;
		List<int> list = new List<int>();
		if (flag)
		{
			for (int i = 0; i < m_sectionItems.Count; i++)
			{
				bool flag2 = i == index;
				if (m_sectionItems.get_Item(i).Expanded != flag2)
				{
					m_sectionItems.get_Item(i).Expanded = flag2;
					list.Add(i);
				}
			}
			m_bottomInfoArgs.moduleOrPageName = "ModuleMapExplorationInfo";
			m_bottomInfoArgs.changeGroupName = "GroupDropDown";
			ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, m_bottomInfoArgs);
		}
		else
		{
			mapExplorationSectionCellData.Expanded = false;
			list.Add(index);
			m_bottomInfoArgs.moduleOrPageName = "ModuleMapExplorationInfo";
			m_bottomInfoArgs.changeGroupName = "GroupDropUp";
			ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, m_bottomInfoArgs);
		}
		for (int j = 0; j < list.Count; j++)
		{
			RefreshSectionCell(list.get_Item(j), playExpandAnimation: true);
		}
		RefreshContentHeight();
	}

	private void RefreshSectionCell(int index, bool playExpandAnimation)
	{
		if (index >= 0 && index < m_sectionItems.Count && m_sectionsList.ModuleTable.TryGetCell(index, out var cell))
		{
			cell.SetDataContent(m_sectionItems.get_Item(index), index, ToggleSectionHeader);
			if (playExpandAnimation && m_sectionItems.get_Item(index).Expanded)
			{
				cell.PlayExpandAnimation();
			}
		}
	}

	private void OnAddSectionCell(GameObject go, int index, bool isReload, cellExplorationSections cell)
	{
		if (cell != null && index >= 0 && index < m_sectionItems.Count)
		{
			cell.SetDataContent(m_sectionItems.get_Item(index), index, ToggleSectionHeader);
		}
	}

	private void RefreshContentHeight()
	{
		if (m_sectionsListRect == null)
		{
			return;
		}
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		if (m_sectionsListLayout is HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup)
		{
			num = horizontalOrVerticalLayoutGroup.spacing;
			num2 = horizontalOrVerticalLayoutGroup.padding.top;
			num3 = horizontalOrVerticalLayoutGroup.padding.bottom;
		}
		else if (m_sectionsListLayout != null)
		{
			num2 = m_sectionsListLayout.padding.top;
			num3 = m_sectionsListLayout.padding.bottom;
		}
		float num4 = num2;
		int count = m_sectionItems.Count;
		LList component = m_sectionsListRect.GetComponent<LList>();
		int num5 = (((object)component != null && component.hasIgnoreNode) ? 1 : 0);
		int num6 = 0;
		for (int i = 0; i < count; i++)
		{
			int num7 = i + num5;
			if (num7 >= m_sectionsListRect.childCount)
			{
				break;
			}
			RectTransform rectTransform = m_sectionsListRect.GetChild(num7) as RectTransform;
			if (!(rectTransform == null))
			{
				float y = rectTransform.sizeDelta.y;
				if (num6 > 0)
				{
					num4 += num;
				}
				num4 += y;
				num6++;
			}
		}
		num4 += num3;
		m_sectionsListRect.sizeDelta = new Vector2(m_sectionsListRect.sizeDelta.x, num4);
		if (m_content != null)
		{
			m_content.sizeDelta = new Vector2(m_content.sizeDelta.x, num4);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_sectionsListRect);
	}
}
