using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ArealLevelLoopListEffect : MonoBehaviour
{
	[SerializeField]
	private float m_ScaleMin = 0.5f;

	[SerializeField]
	private float m_ScaleMax = 1f;

	[SerializeField]
	private AnimationCurve m_ScaleCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[SerializeField]
	private float m_OffsetX = 100f;

	[SerializeField]
	private AnimationCurve m_OffsetCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[SerializeField]
	private AnimationCurve m_alphaCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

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
		if (m_LoopListView == null || !m_LoopListView.ListViewInitialized)
		{
			return;
		}
		m_LoopListView.UpdateAllShownItemSnapData();
		float viewPortWidth = m_LoopListView.ViewPortWidth;
		int shownItemCount = m_LoopListView.ShownItemCount;
		for (int i = 0; i < shownItemCount; i++)
		{
			LoopListViewItem2 shownItemByIndex = m_LoopListView.GetShownItemByIndex(i);
			AreaLevelLoopListViewItemGallery componentNoAlloc = shownItemByIndex.gameObject.GetComponentNoAlloc<AreaLevelLoopListViewItemGallery>();
			if (!(componentNoAlloc != null))
			{
				continue;
			}
			float value = 1f - Mathf.Abs(shownItemByIndex.DistanceWithViewPortSnapCenter) / (viewPortWidth * 0.5f);
			value = Mathf.Clamp01(value);
			if ((bool)componentNoAlloc.ContentRoot)
			{
				float num = Mathf.Lerp(m_ScaleMin, m_ScaleMax, m_ScaleCurve.Evaluate(value));
				componentNoAlloc.ContentRoot.localScale = new Vector3(num, num, 1f);
				float num2 = ((shownItemByIndex.DistanceWithViewPortSnapCenter > 0f) ? 1f : (-1f)) * m_OffsetX * m_OffsetCurve.Evaluate(value);
				num2 = Mathf.Lerp(componentNoAlloc.initPos.x, componentNoAlloc.initPos.x - num2, m_ScaleCurve.Evaluate(1f - value));
				componentNoAlloc.ContentRoot.localPosition = new Vector3(num2, componentNoAlloc.initPos.y, componentNoAlloc.initPos.z);
				value = Mathf.Clamp01(1f - Mathf.Abs(shownItemByIndex.DistanceWithViewPortSnapCenter) / (viewPortWidth * 0.25f));
				float num3 = Mathf.Lerp(0f, 1f, m_alphaCurve.Evaluate(value));
				if ((bool)componentNoAlloc.GrayBgCanvasGroup)
				{
					componentNoAlloc.GrayBgCanvasGroup.alpha = 1f - num3;
				}
				if ((bool)componentNoAlloc.SelectBgCanvasGroup)
				{
					componentNoAlloc.SelectBgCanvasGroup.alpha = num3;
				}
			}
		}
	}
}
