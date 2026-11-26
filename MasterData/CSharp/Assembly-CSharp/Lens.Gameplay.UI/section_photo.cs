using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class section_photo : SectionBodyBase
{
	protected const string LIST_PHOTO = "list_photo";

	protected LListBinderModuleWrap<cell_section_photo> m_listPhoto;

	protected const string M_TRANSPHOTO = "m_Transphoto";

	protected const string SECTION_PHOTO_LAYOUT = "section_photoLayout";

	protected RectTransform m_mTransphoto;

	protected LayoutElement m_sectionPhotoLayout;

	protected LayoutGroup m_contentLayout;

	protected RectTransform m_photoListRect;

	private readonly List<MapExplorationCommonItemData> m_items = new List<MapExplorationCommonItemData>();

	protected override LayoutElement SectionLayout => m_sectionPhotoLayout;

	protected override RectTransform ContentRect => m_mTransphoto;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mTransphoto = bind.GetComponent<RectTransform>("m_Transphoto");
		m_sectionPhotoLayout = bind.GetComponent<LayoutElement>("section_photoLayout");
		m_contentLayout = ((m_mTransphoto != null) ? m_mTransphoto.GetComponent<LayoutGroup>() : null);
		m_listPhoto = new LListBinderModuleWrap<cell_section_photo>("list_photo", bind, this);
		m_photoListRect = (m_listPhoto.bindData.obj as Component)?.transform as RectTransform;
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPhoto.Dispose();
	}

	public override void Created()
	{
		m_listPhoto.SetOnAddAction(OnAddPhoto);
	}

	public void SetDataContent(MapExplorationSectionBodyData data)
	{
		m_items.Clear();
		if (data != null)
		{
			m_items.AddRange(data.PhotoItems);
		}
		m_listPhoto.Count = m_items.Count;
		ApplyBodyHeight(m_contentLayout, m_photoListRect, m_items.Count);
	}

	private void OnAddPhoto(GameObject go, int index, bool isReload, cell_section_photo cell)
	{
		if (cell != null && index >= 0 && index < m_items.Count)
		{
			cell.SetDataContent(m_items.get_Item(index), index);
		}
	}
}
