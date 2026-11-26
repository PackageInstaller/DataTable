using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Framework.UI;

[RequireComponent(typeof(LoopListView2))]
public class LoopListViewGalleryEffect : MonoBehaviour
{
	public float galleryWidth = 1920f;

	public bool useViewWidthAsGalleryWidth;

	[SerializeField]
	private float m_ScaleMin = 0.4f;

	[SerializeField]
	private float m_ScaleMax = 1f;

	[SerializeField]
	private AnimationCurve m_ScaleCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[SerializeField]
	private float m_AlphaMin = 1f;

	[SerializeField]
	private float m_AlphaMax = 1f;

	[SerializeField]
	private AnimationCurve m_AlphaCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[SerializeField]
	private float m_OffsetYMin = 100f;

	[SerializeField]
	private float m_OffsetYMax = 100f;

	[SerializeField]
	private AnimationCurve m_OffsetYCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	private LoopListView2 m_LoopListView;

	private void Awake()
	{
		m_LoopListView = GetComponent<LoopListView2>();
	}

	private void LateUpdate()
	{
		UpdateForGalleryEffect();
	}

	private void UpdateForGalleryEffect()
	{
		if (!m_LoopListView.ListViewInitialized)
		{
			return;
		}
		m_LoopListView.UpdateAllShownItemSnapData();
		float num = (useViewWidthAsGalleryWidth ? m_LoopListView.ViewPortWidth : galleryWidth);
		int shownItemCount = m_LoopListView.ShownItemCount;
		for (int i = 0; i < shownItemCount; i++)
		{
			LoopListViewItem2 shownItemByIndex = m_LoopListView.GetShownItemByIndex(i);
			LoopListViewItemGallery componentNoAlloc = shownItemByIndex.gameObject.GetComponentNoAlloc<LoopListViewItemGallery>();
			if (componentNoAlloc != null)
			{
				float value = 1f - Mathf.Abs(shownItemByIndex.DistanceWithViewPortSnapCenter) / (num * 0.5f);
				value = Mathf.Clamp01(value);
				if ((bool)componentNoAlloc.ContentRoot)
				{
					float num2 = Mathf.Lerp(m_ScaleMin, m_ScaleMax, m_ScaleCurve.Evaluate(value));
					componentNoAlloc.ContentRoot.localScale = new Vector3(num2, num2, 1f);
				}
				if ((bool)componentNoAlloc.ContentCanvasGroup)
				{
					float alpha = Mathf.Lerp(m_AlphaMin, m_AlphaMax, m_AlphaCurve.Evaluate(value));
					componentNoAlloc.ContentCanvasGroup.alpha = alpha;
				}
				if ((bool)componentNoAlloc.ContentRoot)
				{
					float num3 = Mathf.Lerp(m_OffsetYMin, m_OffsetYMax, m_OffsetYCurve.Evaluate(value));
					componentNoAlloc.ContentRoot.localPosition = new Vector3(componentNoAlloc.initPos.x, componentNoAlloc.initPos.y + 100f - num3, componentNoAlloc.initPos.z);
				}
			}
		}
	}
}
