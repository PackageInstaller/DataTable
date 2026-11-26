using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Framework.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(CanvasGroup), typeof(LRendererGroupController))]
public class LScrollFoldCell : UIBehaviour
{
	private CanvasGroup m_canvasGroup;

	private LRendererGroupController m_rendererGroupController;

	private RectTransform m_rect;

	private bool m_defaultInteractable;

	private bool m_defaultBlocksRaycasts;

	private bool m_isFolded;

	private float m_rendererAlpha = 1f;

	public LImage overlay;

	public float maxAlpha = 0.2f;

	private const float UnfoldAngleThreshold = 1f;

	private const float UnfoldAlphaThreshold = 0.99f;

	private new void Awake()
	{
		m_canvasGroup = GetComponent<CanvasGroup>();
		m_rendererGroupController = GetComponent<LRendererGroupController>();
		if (m_rendererGroupController == null && Application.isPlaying)
		{
			m_rendererGroupController = gameObject.AddComponent<LRendererGroupController>();
		}
		m_rect = GetComponent<RectTransform>();
		m_defaultInteractable = m_canvasGroup.interactable;
		m_defaultBlocksRaycasts = m_canvasGroup.blocksRaycasts;
		if (overlay != null)
		{
			overlay.raycastTarget = false;
		}
	}

	private new void OnEnable()
	{
		ApplyFoldState();
	}

	private void OnTransformChildrenChanged()
	{
		if (m_rendererGroupController != null)
		{
			m_rendererGroupController.ApplyValues();
		}
	}

	public void Hide()
	{
		m_canvasGroup.alpha = 0f;
		SetFoldState(folded: true, 0f);
	}

	public void Show()
	{
		m_canvasGroup.alpha = 1f;
	}

	public static bool IsFolding(float yEuler, float rendererAlpha)
	{
		if (!(Mathf.Abs(Mathf.DeltaAngle(yEuler, 0f)) > 1f))
		{
			return rendererAlpha < 0.99f;
		}
		return true;
	}

	public void SetFoldState(bool folded, float rendererAlpha)
	{
		rendererAlpha = Mathf.Clamp01(rendererAlpha);
		m_isFolded = folded;
		m_rendererAlpha = rendererAlpha;
		ApplyFoldState();
	}

	public void ResetFoldState()
	{
		SetFoldState(folded: false, 1f);
	}

	private void ApplyFoldState()
	{
		if (m_canvasGroup != null)
		{
			bool flag = !m_isFolded;
			m_canvasGroup.interactable = flag && m_defaultInteractable;
			m_canvasGroup.blocksRaycasts = flag && m_defaultBlocksRaycasts;
		}
		if (!(m_rendererGroupController == null))
		{
			m_rendererGroupController.alphaValue = m_rendererAlpha;
			m_rendererGroupController.ApplyValues();
		}
	}

	public void RefreshRendererGroupControllers()
	{
		if (!(m_rendererGroupController == null))
		{
			m_rendererGroupController.ApplyValues();
		}
	}

	public void UpdateOverlay()
	{
		float num = Mathf.Max((m_rect.localRotation * new Vector3(0f, 0f, 1f)).z, 0f);
		float num2 = 0f - (m_rect.localRotation * new Vector3((0.5f - m_rect.pivot.x) * 2f, 0f, 0f)).z;
		if (!(overlay == null))
		{
			Color color = overlay.color;
			float num3 = 0f;
			if (num2 >= 0f)
			{
				num3 = Mathf.Lerp(1f - num, 0f, num2);
			}
			else
			{
				float num4 = 1f + num2;
				num3 = Mathf.Lerp(1f - Mathf.Sqrt(num * num4), 1f - num * num4, num4);
			}
			color.a = num3 * maxAlpha;
			overlay.color = color;
		}
	}
}
