using System.Collections;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleBottomGamepadCut : UIModule
{
	protected const string LIST = "list";

	protected const string BG_IMAGE_COLOR = "bg_image_color";

	protected const string BG_ACTIVE = "bg_active";

	protected LListBinderModuleWrap<CellBottomGamepadCut> m_list;

	protected LImageBinderWrapColor m_bgImageColor;

	protected GameObjectBinderWrapBool m_bgActive;

	protected const string OFFSET_BG = "offset_bg";

	protected const string BG_RECT = "bg_rect";

	protected const string BG_RECT_FLIP = "bg_rect_flip";

	protected const string RECT = "rect";

	protected const string LAYOUT = "layout";

	protected RectTransform m_offsetBg;

	protected RectTransform m_bgRect;

	protected RectTransform m_bgRectFlip;

	protected RectTransform m_rect;

	protected HorizontalLayoutGroup m_layout;

	private const float BG_RECT_WIDTH_MULTIPLIER = 1f;

	private const float BG_SLICE_WIDTH_BASE = 100f;

	private ModuleBottomGamepadCutParam m_moduleParam;

	private Vector2 m_initialAnchoredPosition;

	private Vector2 m_initialBgSizeDelta;

	private bool m_layoutDirty;

	private bool m_layoutCoroutinePending;

	private Coroutine m_layoutCoroutine;

	private bool m_bgPendingActive;

	private bool CanStartLayoutCoroutine
	{
		get
		{
			if (m_layoutDirty && !m_layoutCoroutinePending && m_rect != null && gameObject != null && gameObject.activeInHierarchy)
			{
				return uiBinding != null;
			}
			return false;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_offsetBg = bind.GetComponent<RectTransform>("offset_bg");
		m_bgRect = bind.GetComponent<RectTransform>("bg_rect");
		m_bgRectFlip = bind.GetComponent<RectTransform>("bg_rect_flip");
		m_rect = bind.GetComponent<RectTransform>("rect");
		m_layout = bind.GetComponent<HorizontalLayoutGroup>("layout");
		m_list = new LListBinderModuleWrap<CellBottomGamepadCut>("list", bind, this);
		m_bgImageColor = new LImageBinderWrapColor("bg_image_color", bind);
		m_bgActive = new GameObjectBinderWrapBool("bg_active", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_list.Dispose();
	}

	public override void Created()
	{
		m_list.SetOnAddAction(OnListAdd);
		m_list.SetOnDeleteAction(OnListDelete);
		m_layoutCoroutinePending = false;
		m_initialAnchoredPosition = ((m_rect != null) ? m_rect.anchoredPosition : Vector2.zero);
		m_initialBgSizeDelta = ((m_bgRect != null) ? m_bgRect.sizeDelta : Vector2.zero);
		m_bgActive.Value = false;
	}

	public void Refresh(ModuleBottomGamepadCutParam moduleParam)
	{
		if (moduleParam != null)
		{
			m_moduleParam = moduleParam;
			if (m_rect != null && !moduleParam.keepLastOffset)
			{
				m_rect.anchoredPosition = m_initialAnchoredPosition + moduleParam.anchorOffset;
			}
			m_list.Count = m_moduleParam.cellParams?.Count ?? 0;
			bool flag = m_list.Count > 0;
			m_bgPendingActive = m_moduleParam.enableBg & flag;
			m_bgPendingActive = m_bgPendingActive && m_moduleParam.cutPos != EPageBottomGamepadCutsPos.RightVertical;
			if (!m_bgPendingActive)
			{
				m_bgActive.Value = m_bgPendingActive;
			}
			m_layoutDirty = true;
			TryStartDelayedRebuild();
		}
	}

	public void Clear()
	{
		m_list.Count = 0;
		m_bgActive.Value = false;
		m_layoutDirty = false;
		m_layoutCoroutinePending = false;
		m_bgPendingActive = false;
		StopLayoutCoroutine();
	}

	private void OnListAdd(GameObject go, int index, bool isReload, CellBottomGamepadCut cell)
	{
		if (m_moduleParam.cellParams != null && index >= 0 && index < m_moduleParam.cellParams.Count)
		{
			cell.onContentChanged = () =>
			{
				m_layoutDirty = true;
				TryStartDelayedRebuild();
			};
			cell?.Init(m_moduleParam.cellParams.get_Item(index));
			if (m_moduleParam.cutPos == EPageBottomGamepadCutsPos.RightVertical)
			{
				cell?.SetLayoutChildAlignment(TextAnchor.MiddleRight);
				cell?.SetKeyListLast(last: true);
			}
		}
	}

	private void TryStartDelayedRebuild()
	{
		if (CanStartLayoutCoroutine)
		{
			m_layoutCoroutinePending = true;
			m_layoutCoroutine = uiBinding.StartCoroutine(DelayedForceRebuildLayout());
		}
	}

	private void StopLayoutCoroutine()
	{
		if (m_layoutCoroutine != null)
		{
			uiBinding?.StopCoroutine(m_layoutCoroutine);
			m_layoutCoroutine = null;
		}
	}

	private IEnumerator DelayedForceRebuildLayout()
	{
		yield return null;
		m_layoutCoroutinePending = false;
		if (m_layoutDirty && m_rect != null)
		{
			m_layoutDirty = false;
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rect);
			SyncBgRect();
		}
		m_layoutCoroutine = null;
	}

	private void SyncBgRect()
	{
		if (m_offsetBg == null || m_bgRect == null || m_bgRectFlip == null || m_layout == null || !m_bgPendingActive)
		{
			return;
		}
		CalculateChildrenLayout(m_layout.transform as RectTransform, out var totalWidth, out var _, out var activeChildCount);
		if (activeChildCount <= 0)
		{
			m_bgRect.sizeDelta = Vector2.zero;
			m_bgRectFlip.sizeDelta = Vector2.zero;
			return;
		}
		totalWidth += m_layout.spacing * (float)(activeChildCount - 1);
		totalWidth += (float)(m_layout.padding.left + m_layout.padding.right);
		Vector2 vector = m_moduleParam?.anchorOffset ?? Vector2.zero;
		switch (LayoutAlignmentToCutPos(m_layout.childAlignment))
		{
		case EPageBottomGamepadCutsPos.Right:
			totalWidth -= vector.x;
			break;
		case EPageBottomGamepadCutsPos.Left:
			totalWidth += vector.x;
			break;
		}
		totalWidth *= 1f;
		totalWidth = ((!(totalWidth < m_initialBgSizeDelta.x)) ? (totalWidth + 100f) : m_initialBgSizeDelta.x);
		m_bgRect.sizeDelta = new Vector2(totalWidth, m_initialBgSizeDelta.y);
		m_bgRectFlip.sizeDelta = new Vector2(totalWidth, m_initialBgSizeDelta.y);
		Vector2 anchoredPosition = m_offsetBg.anchoredPosition;
		ModuleBottomGamepadCutParam moduleParam = m_moduleParam;
		if (moduleParam == null || !moduleParam.keepLastOffset)
		{
			anchoredPosition.y = vector.y;
		}
		m_offsetBg.anchoredPosition = anchoredPosition;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_bgRect);
		m_bgActive.Value = m_bgPendingActive;
	}

	private static void CalculateChildrenLayout(RectTransform layoutRect, out float totalWidth, out float maxHeight, out int activeChildCount)
	{
		totalWidth = 0f;
		maxHeight = 0f;
		activeChildCount = 0;
		for (int i = 0; i < layoutRect.childCount; i++)
		{
			RectTransform rectTransform = layoutRect.GetChild(i) as RectTransform;
			if (!(rectTransform == null) && rectTransform.gameObject.activeInHierarchy)
			{
				activeChildCount++;
				totalWidth += LayoutUtility.GetPreferredWidth(rectTransform);
				float preferredHeight = LayoutUtility.GetPreferredHeight(rectTransform);
				if (preferredHeight > maxHeight)
				{
					maxHeight = preferredHeight;
				}
			}
		}
	}

	private static EPageBottomGamepadCutsPos LayoutAlignmentToCutPos(TextAnchor alignment)
	{
		switch (alignment)
		{
		case TextAnchor.UpperLeft:
		case TextAnchor.MiddleLeft:
		case TextAnchor.LowerLeft:
			return EPageBottomGamepadCutsPos.Left;
		case TextAnchor.UpperRight:
		case TextAnchor.MiddleRight:
		case TextAnchor.LowerRight:
			return EPageBottomGamepadCutsPos.Right;
		default:
			return EPageBottomGamepadCutsPos.Center;
		}
	}

	private void OnListDelete(GameObject go, int index, bool isReload, CellBottomGamepadCut cell)
	{
	}
}
