using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ItemWidthUIController : MonoBehaviour
{
	private bool m_isExpending;

	private float m_expendTime;

	private float m_targetSize;

	private float m_startSize;

	private RectTransform m_expendRect;

	private RectTransform m_foldRect;

	public AnimationCurve FunctionCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

	public float TotalTime = 1f;

	public float FoldSize = 116.12f;

	public float ExpendSize = 188.7f;

	private LayoutElement LayoutElement => gameObject.GetComponent<LayoutElement>();

	private RectTransform Rect => gameObject.GetComponent<RectTransform>();

	private float CurWidth
	{
		get
		{
			if (LayoutElement != null)
			{
				return LayoutElement.preferredWidth;
			}
			return Rect.rect.width;
		}
	}

	public void ExpendItem(bool _1, bool _1 = false, GameObject _1 = null, GameObject _1 = null)
	{
		if (_1 != null)
		{
			m_expendRect = _1.GetComponent<RectTransform>();
		}
		if (_1 != null)
		{
			m_foldRect = _1.GetComponent<RectTransform>();
		}
		if (FoldSize > ExpendSize)
		{
			float foldSize = FoldSize;
			FoldSize = ExpendSize;
			ExpendSize = foldSize;
		}
		m_targetSize = (_1 ? ExpendSize : FoldSize);
		m_startSize = (_1 ? FoldSize : ExpendSize);
		if (_1)
		{
			m_isExpending = false;
			SetItemWidth(m_targetSize);
		}
		else
		{
			m_expendTime = Mathf.Clamp01(1f - Mathf.Abs((CurWidth - m_targetSize) / (FoldSize - ExpendSize))) * TotalTime;
			m_isExpending = true;
		}
	}

	private void SetItemWidth(float _1)
	{
		Rect.SetWidth(_1);
		if (LayoutElement != null)
		{
			LayoutElement.preferredWidth = _1;
		}
		if (m_expendRect != null)
		{
			m_expendRect.localScale = new Vector3(_1 / m_expendRect.rect.width, 1f);
		}
		if (m_foldRect != null)
		{
			m_foldRect.localScale = new Vector3(_1 / m_foldRect.rect.width, 1f);
		}
	}

	private void LateUpdate()
	{
		if (m_isExpending)
		{
			m_expendTime += Time.deltaTime;
			float time = Mathf.Clamp01(m_expendTime / TotalTime);
			float t = FunctionCurve.Evaluate(time);
			float itemWidth = Mathf.Lerp(m_startSize, m_targetSize, t);
			SetItemWidth(itemWidth);
			if (m_expendTime >= TotalTime)
			{
				m_isExpending = false;
			}
		}
	}
}
