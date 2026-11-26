using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class section_boss : SectionBodyBase
{
	protected const string GO_BIGBOSS = "go_bigboss";

	protected const string GO_TITLE = "go_title";

	protected const string GO_ELITEBOSS = "go_eliteboss";

	protected const string LIST_BIGBOSS = "list_bigboss";

	protected const string LIST_ELITEBOSS = "list_eliteboss";

	protected GameObjectBinderWrapBool m_goBigboss;

	protected GameObjectBinderWrapBool m_goTitle;

	protected GameObjectBinderWrapBool m_goEliteboss;

	protected LListBinderModuleWrap<cell_section_boss> m_listBigboss;

	protected LListBinderModuleWrap<cell_section_boss> m_listEliteboss;

	protected const string SECTION_BOSS_LAYOUT = "section_bossLayout";

	protected const string CONTENT = "Content";

	protected LayoutElement m_sectionBossLayout;

	protected RectTransform m_content;

	protected LayoutGroup m_contentLayout;

	protected RectTransform m_bigBossListRect;

	protected RectTransform m_eliteBossListRect;

	protected RectTransform m_titleRect;

	private readonly List<MapExplorationCommonItemData> m_bigBossItems = new List<MapExplorationCommonItemData>();

	private readonly List<MapExplorationCommonItemData> m_eliteBossItems = new List<MapExplorationCommonItemData>();

	protected override LayoutElement SectionLayout => m_sectionBossLayout;

	protected override RectTransform ContentRect => m_content;

	public override void BindComponent()
	{
		base.BindComponent();
		m_sectionBossLayout = bind.GetComponent<LayoutElement>("section_bossLayout");
		m_content = bind.GetComponent<RectTransform>("Content");
		m_contentLayout = ((m_content != null) ? m_content.GetComponent<LayoutGroup>() : null);
		m_goBigboss = new GameObjectBinderWrapBool("go_bigboss", bind);
		m_goTitle = new GameObjectBinderWrapBool("go_title", bind);
		m_goEliteboss = new GameObjectBinderWrapBool("go_eliteboss", bind);
		m_listBigboss = new LListBinderModuleWrap<cell_section_boss>("list_bigboss", bind, this);
		m_listEliteboss = new LListBinderModuleWrap<cell_section_boss>("list_eliteboss", bind, this);
		m_bigBossListRect = (m_listBigboss.bindData.obj as Component)?.transform as RectTransform;
		m_eliteBossListRect = (m_listEliteboss.bindData.obj as Component)?.transform as RectTransform;
		m_titleRect = (m_goTitle.bindData.obj as GameObject)?.transform as RectTransform;
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBigboss.Dispose();
		m_listEliteboss.Dispose();
	}

	public override void Created()
	{
		m_listBigboss.SetOnAddAction(OnAddBigBoss);
		m_listEliteboss.SetOnAddAction(OnAddEliteBoss);
	}

	public void SetDataContent(MapExplorationSectionBodyData data)
	{
		m_bigBossItems.Clear();
		m_eliteBossItems.Clear();
		if (data != null)
		{
			m_bigBossItems.AddRange(data.BigBossItems);
			m_eliteBossItems.AddRange(data.EliteBossItems);
		}
		bool flag = m_bigBossItems.Count > 0;
		bool flag2 = m_eliteBossItems.Count > 0;
		m_goBigboss.Value = flag;
		m_goEliteboss.Value = flag2;
		m_goTitle.Value = flag & flag2;
		m_listBigboss.Count = m_bigBossItems.Count;
		m_listEliteboss.Count = m_eliteBossItems.Count;
		float titleHeight = ((m_titleRect != null) ? m_titleRect.rect.height : 0f);
		ApplyDualListBodyHeight(m_contentLayout, flag & flag2, titleHeight, m_bigBossListRect, m_bigBossItems.Count, m_eliteBossListRect, m_eliteBossItems.Count);
	}

	private void OnAddBigBoss(GameObject go, int index, bool isReload, cell_section_boss cell)
	{
		if (cell != null && index >= 0 && index < m_bigBossItems.Count)
		{
			cell.SetDataContent(m_bigBossItems.get_Item(index), index, openDetailOnClick: true);
		}
	}

	private void OnAddEliteBoss(GameObject go, int index, bool isReload, cell_section_boss cell)
	{
		if (cell != null && index >= 0 && index < m_eliteBossItems.Count)
		{
			cell.SetDataContent(m_eliteBossItems.get_Item(index), index);
		}
	}
}
