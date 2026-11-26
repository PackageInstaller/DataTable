using UnityEngine;

namespace Lens.Framework.UI;

[ExecuteInEditMode]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class SpineModelAdaption : MonoBehaviour
{
	public enum ScaleMode
	{
		EnvelopeParent,
		Height,
		Width
	}

	private const float Epsilon = 0.001f;

	[SerializeField]
	private ScaleMode m_scaleMode;

	[Tooltip("参考父节点尺寸。为 (0,0) 时，在首次获得有效父节点尺寸时自动记录，此时缩放系数为 1。")]
	[SerializeField]
	private Vector2 m_referenceParentSize = Vector2.zero;

	[SerializeField]
	private bool m_captureReferenceOnEnable = true;

	private float m_scaleValue = 1f;

	private RectTransform m_rectTransform;

	private RectTransform m_parentRectTransform;

	public float ScaleValue => m_scaleValue;

	public Vector2 ReferenceParentSize
	{
		get
		{
			return m_referenceParentSize;
		}
		set
		{
			m_referenceParentSize = value;
			RefreshScale(force: true);
		}
	}

	private void OnEnable()
	{
		m_rectTransform = transform as RectTransform;
		m_parentRectTransform = transform.parent as RectTransform;
		if (m_captureReferenceOnEnable)
		{
			TryCaptureReferenceSize();
		}
		RefreshScale(force: true);
	}

	private void Update()
	{
		RefreshScale(force: false);
	}

	private void OnRectTransformDimensionsChange()
	{
		RefreshScale(force: false);
	}

	[ContextMenu("Capture Reference Parent Size")]
	public void CaptureReferenceParentSize()
	{
		RectTransform rectTransform = transform.parent as RectTransform;
		if (!(rectTransform == null) && !(rectTransform.rect.width <= 0.001f) && !(rectTransform.rect.height <= 0.001f))
		{
			m_referenceParentSize = rectTransform.rect.size;
			RefreshScale(force: true);
		}
	}

	private void TryCaptureReferenceSize()
	{
		if (m_referenceParentSize.sqrMagnitude > 0.001f)
		{
			return;
		}
		RectTransform rectTransform = transform.parent as RectTransform;
		if (!(rectTransform == null))
		{
			Vector2 size = rectTransform.rect.size;
			if (!(size.x <= 0.001f) && !(size.y <= 0.001f))
			{
				m_referenceParentSize = size;
			}
		}
	}

	private void RefreshScale(bool force)
	{
		if (m_rectTransform == null)
		{
			m_rectTransform = transform as RectTransform;
		}
		m_parentRectTransform = transform.parent as RectTransform;
		if (m_parentRectTransform == null)
		{
			return;
		}
		TryCaptureReferenceSize();
		Vector2 size = m_parentRectTransform.rect.size;
		if (!(size.x <= 0.001f) && !(size.y <= 0.001f) && !(m_referenceParentSize.x <= 0.001f) && !(m_referenceParentSize.y <= 0.001f))
		{
			float num = size.x / m_referenceParentSize.x;
			float num2 = size.y / m_referenceParentSize.y;
			float num3 = m_scaleMode switch
			{
				ScaleMode.Height => num2, 
				ScaleMode.Width => num, 
				_ => Mathf.Max(num, num2), 
			};
			if (force || !(Mathf.Abs(m_scaleValue - num3) <= 0.001f))
			{
				m_scaleValue = num3;
				m_rectTransform.localScale = new Vector3(num3, num3, 1f);
			}
		}
	}
}
