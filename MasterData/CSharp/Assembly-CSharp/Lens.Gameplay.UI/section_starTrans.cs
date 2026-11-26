using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class section_starTrans : SectionBodyBase
{
	protected const string GO_BIG_TRANS = "go_bigTrans";

	protected const string GO_LITTLE_TRANS = "go_littleTrans";

	protected const string GO_TITLE = "go_title";

	protected const string LIST_BIG_TRANS = "list_bigTrans";

	protected const string LIST_LITTLE_TRANS = "list_littleTrans";

	protected GameObjectBinderWrapBool m_goBigTrans;

	protected GameObjectBinderWrapBool m_goLittleTrans;

	protected GameObjectBinderWrapBool m_goTitle;

	protected LListBinderModuleWrap<cell_section_bigTrans> m_listBigTrans;

	protected LListBinderModuleWrap<cell_section_littleTrans> m_listLittleTrans;

	protected const string SECTION_STAR_TRANS_LAYOUT = "section_starTransLayout";

	protected const string CONTENT = "Content";

	protected LayoutElement m_sectionStarTransLayout;

	protected RectTransform m_content;

	protected LayoutGroup m_contentLayout;

	protected RectTransform m_bigTransListRect;

	protected RectTransform m_littleTransListRect;

	protected RectTransform m_titleRect;

	private const int LittleTransCellsPerRow = 3;

	private readonly List<MapExplorationTransferItemData> m_bigTransItems = new List<MapExplorationTransferItemData>();

	private readonly List<MapExplorationTransferItemData> m_littleTransItems = new List<MapExplorationTransferItemData>();

	protected override LayoutElement SectionLayout => m_sectionStarTransLayout;

	protected override RectTransform ContentRect => m_content;

	public override void BindComponent()
	{
		base.BindComponent();
		m_sectionStarTransLayout = bind.GetComponent<LayoutElement>("section_starTransLayout");
		m_content = bind.GetComponent<RectTransform>("Content");
		m_contentLayout = ((m_content != null) ? m_content.GetComponent<LayoutGroup>() : null);
		m_goBigTrans = new GameObjectBinderWrapBool("go_bigTrans", bind);
		m_goLittleTrans = new GameObjectBinderWrapBool("go_littleTrans", bind);
		m_goTitle = new GameObjectBinderWrapBool("go_title", bind);
		m_listBigTrans = new LListBinderModuleWrap<cell_section_bigTrans>("list_bigTrans", bind, this);
		m_listLittleTrans = new LListBinderModuleWrap<cell_section_littleTrans>("list_littleTrans", bind, this);
		m_bigTransListRect = (m_listBigTrans.bindData.obj as Component)?.transform as RectTransform;
		m_littleTransListRect = (m_listLittleTrans.bindData.obj as Component)?.transform as RectTransform;
		m_titleRect = (m_goTitle.bindData.obj as GameObject)?.transform as RectTransform;
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBigTrans.Dispose();
		m_listLittleTrans.Dispose();
	}

	public override void Created()
	{
		m_listBigTrans.SetOnAddAction(OnAddBigTrans);
		m_listLittleTrans.SetOnAddAction(OnAddLittleTrans);
	}

	public void SetDataContent(MapExplorationSectionBodyData data)
	{
		m_bigTransItems.Clear();
		m_littleTransItems.Clear();
		if (data != null)
		{
			m_bigTransItems.AddRange(data.BigTransferItems);
			m_littleTransItems.AddRange(data.LittleTransferItems);
		}
		bool flag = m_bigTransItems.Count > 0;
		bool flag2 = m_littleTransItems.Count > 0;
		m_goBigTrans.Value = flag;
		m_goLittleTrans.Value = flag2;
		m_goTitle.Value = flag & flag2;
		int littleTransDisplayCount = GetLittleTransDisplayCount(m_littleTransItems.Count);
		m_listBigTrans.Count = m_bigTransItems.Count;
		m_listLittleTrans.Count = littleTransDisplayCount;
		float titleHeight = ((m_titleRect != null) ? m_titleRect.rect.height : 0f);
		ApplyDualListBodyHeight(m_contentLayout, flag & flag2, titleHeight, m_bigTransListRect, m_bigTransItems.Count, m_littleTransListRect, littleTransDisplayCount);
	}

	private static int GetLittleTransDisplayCount(int itemCount)
	{
		if (itemCount <= 0)
		{
			return 0;
		}
		int num = itemCount % 3;
		if (num != 0)
		{
			return itemCount + (3 - num);
		}
		return itemCount;
	}

	private void OnAddBigTrans(GameObject go, int index, bool isReload, cell_section_bigTrans cell)
	{
		if (cell != null && index >= 0 && index < m_bigTransItems.Count)
		{
			cell.SetDataContent(m_bigTransItems.get_Item(index), index);
		}
	}

	private void OnAddLittleTrans(GameObject go, int index, bool isReload, cell_section_littleTrans cell)
	{
		if (cell != null && index >= 0)
		{
			if ((index + 1) % 3 == 0)
			{
				cell.HideLine();
			}
			if (index >= m_littleTransItems.Count)
			{
				cell.SetEmptyPlaceholder();
			}
			else
			{
				cell.SetDataContent(m_littleTransItems.get_Item(index), index);
			}
		}
	}
}
