using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class section_pet : SectionBodyBase
{
	protected const string LIST_BIG_PET = "list_bigPet";

	protected const string LIST_COMMON_PET = "list_commonPet";

	protected LListBinderModuleWrap<cell_section_bigPet> m_listBigPet;

	protected LListBinderModuleWrap<cell_section_commonPet> m_listCommonPet;

	protected const string SECTION_PET_LAYOUT = "section_petLayout";

	protected const string CONTENT = "Content";

	protected LayoutElement m_sectionPetLayout;

	protected RectTransform m_content;

	protected LayoutGroup m_contentLayout;

	protected RectTransform m_bigPetListRect;

	protected RectTransform m_commonPetListRect;

	private readonly List<MapExplorationCommonItemData> m_bigPetItems = new List<MapExplorationCommonItemData>();

	private readonly List<MapExplorationCommonItemData> m_commonPetItems = new List<MapExplorationCommonItemData>();

	private int m_openBigPetTipsIndex = -1;

	private int m_openCommonPetTipsIndex = -1;

	private LScrollView m_scrollRect;

	private float m_lastScrollPosY;

	protected override LayoutElement SectionLayout => m_sectionPetLayout;

	protected override RectTransform ContentRect => m_content;

	public override void BindComponent()
	{
		base.BindComponent();
		m_sectionPetLayout = bind.GetComponent<LayoutElement>("section_petLayout");
		m_content = bind.GetComponent<RectTransform>("Content");
		m_contentLayout = ((m_content != null) ? m_content.GetComponent<LayoutGroup>() : null);
		m_listBigPet = new LListBinderModuleWrap<cell_section_bigPet>("list_bigPet", bind, this);
		m_listCommonPet = new LListBinderModuleWrap<cell_section_commonPet>("list_commonPet", bind, this);
		m_bigPetListRect = (m_listBigPet.bindData.obj as Component)?.transform as RectTransform;
		m_commonPetListRect = (m_listCommonPet.bindData.obj as Component)?.transform as RectTransform;
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBigPet.Dispose();
		m_listCommonPet.Dispose();
	}

	public override void Created()
	{
		m_listBigPet.SetOnAddAction(OnAddBigPet);
		m_listCommonPet.SetOnAddAction(OnAddCommonPet);
		m_scrollRect = gameObject.GetComponent<LScrollView>();
		m_lastScrollPosY = m_scrollRect.content.anchoredPosition.y;
		m_scrollRect.onValueChanged.AddListener(OnPetListScroll);
	}

	public override void Destroy()
	{
		m_scrollRect.onValueChanged.RemoveListener(OnPetListScroll);
		base.Destroy();
	}

	public void SetDataContent(MapExplorationSectionBodyData data)
	{
		m_openBigPetTipsIndex = -1;
		m_openCommonPetTipsIndex = -1;
		m_bigPetItems.Clear();
		m_commonPetItems.Clear();
		if (data != null)
		{
			m_bigPetItems.AddRange(data.BigPetItems);
			m_commonPetItems.AddRange(data.CommonPetItems);
		}
		m_listBigPet.Count = m_bigPetItems.Count;
		m_listCommonPet.Count = m_commonPetItems.Count;
		ApplyDualListBodyHeight(m_contentLayout, m_bigPetItems.Count > 0 && m_commonPetItems.Count > 0, 0f, m_bigPetListRect, m_bigPetItems.Count, m_commonPetListRect, m_commonPetItems.Count);
	}

	private void OnAddBigPet(GameObject go, int index, bool isReload, cell_section_bigPet cell)
	{
		if (cell != null && index >= 0 && index < m_bigPetItems.Count)
		{
			cell.SetDataContent(m_bigPetItems.get_Item(index), index, OnBigPetTipsClick);
			cell.SetTipsVisible(index == m_openBigPetTipsIndex);
		}
	}

	private void OnAddCommonPet(GameObject go, int index, bool isReload, cell_section_commonPet cell)
	{
		if (cell != null && index >= 0 && index < m_commonPetItems.Count)
		{
			cell.SetDataContent(m_commonPetItems.get_Item(index), index, OnCommonPetTipsClick);
			cell.SetTipsVisible(index == m_openCommonPetTipsIndex);
		}
	}

	private void OnBigPetTipsClick(int index)
	{
		if (index >= 0 && index < m_bigPetItems.Count)
		{
			if (m_openBigPetTipsIndex == index)
			{
				GetBigPetCell(index)?.SetTipsVisible(show: false);
				m_openBigPetTipsIndex = -1;
			}
			else
			{
				CloseOpenPetTips();
				GetBigPetCell(index)?.SetTipsVisible(show: true);
				m_openBigPetTipsIndex = index;
			}
		}
	}

	private void OnCommonPetTipsClick(int index)
	{
		if (index >= 0 && index < m_commonPetItems.Count)
		{
			if (m_openCommonPetTipsIndex == index)
			{
				GetCommonPetCell(index)?.SetTipsVisible(show: false);
				m_openCommonPetTipsIndex = -1;
			}
			else
			{
				CloseOpenPetTips();
				GetCommonPetCell(index)?.SetTipsVisible(show: true);
				m_openCommonPetTipsIndex = index;
			}
		}
	}

	public void CloseOpenPetTips()
	{
		if (m_openBigPetTipsIndex >= 0)
		{
			GetBigPetCell(m_openBigPetTipsIndex)?.SetTipsVisible(show: false);
			m_openBigPetTipsIndex = -1;
		}
		if (m_openCommonPetTipsIndex >= 0)
		{
			GetCommonPetCell(m_openCommonPetTipsIndex)?.SetTipsVisible(show: false);
			m_openCommonPetTipsIndex = -1;
		}
	}

	private cell_section_bigPet GetBigPetCell(int index)
	{
		if (m_listBigPet.ModuleTable == null)
		{
			return null;
		}
		if (!m_listBigPet.ModuleTable.TryGetCell(index, out var cell))
		{
			return null;
		}
		return cell;
	}

	private cell_section_commonPet GetCommonPetCell(int index)
	{
		if (m_listCommonPet.ModuleTable == null)
		{
			return null;
		}
		if (!m_listCommonPet.ModuleTable.TryGetCell(index, out var cell))
		{
			return null;
		}
		return cell;
	}

	private void OnPetListScroll(Vector2 _)
	{
		float y = m_scrollRect.content.anchoredPosition.y;
		if (y != m_lastScrollPosY)
		{
			m_lastScrollPosY = y;
			CloseOpenPetTips();
		}
	}
}
