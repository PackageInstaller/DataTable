using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class WaveLayoutGroup : LayoutGroup
{
	public enum WaveType
	{
		FirstUp,
		FirstDown
	}

	[Header("波浪布局属性")]
	[Tooltip("子元素之间的水平间距")]
	[SerializeField]
	private float m_Spacing = 10f;

	[Tooltip("波浪的振幅，上下浮动的最大距离")]
	[SerializeField]
	private float m_WaveAmplitude = 20f;

	[Tooltip("选择波浪类型")]
	[SerializeField]
	private WaveType m_WaveType;

	[Tooltip("纵向偏移")]
	[SerializeField]
	private float m_ElmentW;

	[Tooltip("横向偏移")]
	[SerializeField]
	private float m_ElmentH;

	[Header("分辨率缩放")]
	[Tooltip("设计UI时的参考分辨率，通常与Canvas Scaler中的设置一致")]
	[SerializeField]
	private Vector2 m_ReferenceResolution = new Vector2(1920f, 1080f);

	[Header("手动设置分辨率倍率，当不为1时，将按照这个倍率进行缩放，忽略分辨率配置")]
	[Tooltip("设计UI时的参考分辨率，通常与Canvas Scaler中的设置一致")]
	[SerializeField]
	private float m_ScaleFactor = 1f;

	private Canvas m_RootCanvas;

	public float spacing
	{
		get
		{
			return m_Spacing;
		}
		set
		{
			SetProperty(ref m_Spacing, value);
		}
	}

	public float waveAmplitude
	{
		get
		{
			return m_WaveAmplitude;
		}
		set
		{
			SetProperty(ref m_WaveAmplitude, value);
		}
	}

	public override void CalculateLayoutInputHorizontal()
	{
		base.CalculateLayoutInputHorizontal();
		UpdateScaleFactor();
		int count = rectChildren.Count;
		if (count != 0)
		{
			float num = m_Spacing;
			float num2 = 0f;
			for (int i = 0; i < count; i++)
			{
				num2 += LayoutUtility.GetPreferredWidth(rectChildren.get_Item(i));
			}
			num2 += (float)(count - 1) * num;
			SetLayoutInputForAxis(num2, num2, -1f, 0);
		}
	}

	public override void CalculateLayoutInputVertical()
	{
	}

	public override void SetLayoutHorizontal()
	{
		UpdateScaleFactor();
		SetChildPositions();
	}

	public override void SetLayoutVertical()
	{
	}

	private void UpdateScaleFactor()
	{
		if (m_RootCanvas == null)
		{
			m_RootCanvas = GetComponentInParent<Canvas>();
		}
		if (m_RootCanvas != null)
		{
			m_ScaleFactor = m_RootCanvas.GetComponent<RectTransform>().rect.width / m_ReferenceResolution.x;
		}
		else
		{
			m_ScaleFactor = 1f;
		}
		if (m_ReferenceResolution.x == 0f)
		{
			m_ScaleFactor = 1f;
		}
	}

	private void SetChildPositions()
	{
		int count = rectChildren.Count;
		if (count != 0)
		{
			GetAlignmentOnAxis(0);
			float num = m_ElmentW;
			for (int i = 0; i < count; i++)
			{
				RectTransform rectTransform = rectChildren.get_Item(i);
				float num2 = ((i % 2 == 0) ? m_WaveAmplitude : (0f - m_WaveAmplitude));
				num2 *= (float)((m_WaveType == WaveType.FirstUp) ? 1 : (-1));
				num2 += m_ElmentH;
				SetChildAlongAxis(rectTransform, 0, num, rectTransform.sizeDelta.x);
				Vector2 anchoredPosition = rectTransform.anchoredPosition;
				anchoredPosition.y = num2;
				rectTransform.anchoredPosition = anchoredPosition;
				num += rectTransform.sizeDelta.x + m_Spacing;
			}
		}
	}
}
