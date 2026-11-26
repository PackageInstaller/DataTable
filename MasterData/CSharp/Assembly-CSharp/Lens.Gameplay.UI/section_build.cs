using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class section_build : SectionBodyBase
{
	protected const string LIST_BUILD = "list_build";

	protected LListBinderModuleWrap<cell_section_build> m_listBuild;

	protected const string SECTION_BUILD_LAYOUT = "section_buildLayout";

	protected const string M_CONTENT = "m_content";

	protected LayoutElement m_sectionBuildLayout;

	protected RectTransform m_mContent;

	protected LayoutGroup m_contentLayout;

	protected RectTransform m_buildListRect;

	private readonly List<MapExplorationCommonItemData> m_items = new List<MapExplorationCommonItemData>();

	protected override LayoutElement SectionLayout => m_sectionBuildLayout;

	protected override RectTransform ContentRect => m_mContent;

	public override void BindComponent()
	{
		base.BindComponent();
		m_sectionBuildLayout = bind.GetComponent<LayoutElement>("section_buildLayout");
		m_mContent = bind.GetComponent<RectTransform>("m_content");
		m_contentLayout = ((m_mContent != null) ? m_mContent.GetComponent<LayoutGroup>() : null);
		m_listBuild = new LListBinderModuleWrap<cell_section_build>("list_build", bind, this);
		m_buildListRect = (m_listBuild.bindData.obj as Component)?.transform as RectTransform;
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBuild.Dispose();
	}

	public override void Created()
	{
		m_listBuild.SetOnAddAction(OnAddBuild);
	}

	public void SetDataContent(MapExplorationSectionBodyData data)
	{
		m_items.Clear();
		if (data != null)
		{
			m_items.AddRange(data.BuildItems);
		}
		m_listBuild.Count = m_items.Count;
		ApplyBodyHeight(m_contentLayout, m_buildListRect, m_items.Count);
	}

	private void OnAddBuild(GameObject go, int index, bool isReload, cell_section_build cell)
	{
		if (cell != null && index >= 0 && index < m_items.Count)
		{
			cell.SetDataContent(m_items.get_Item(index), index);
		}
	}
}
