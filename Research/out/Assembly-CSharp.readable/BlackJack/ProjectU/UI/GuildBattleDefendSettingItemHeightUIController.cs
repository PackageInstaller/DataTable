using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendSettingItemHeightUIController : MonoBehaviour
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

	private float CurHeight => LayoutElement.preferredHeight;

	public void ExpendItem(bool p1, bool p2 = false, GameObject p3 = null, GameObject p4 = null)
	{
		if (p3 != null)
		{
			m_expendRect = p3.GetComponent<RectTransform>();
		}
		if (p4 != null)
		{
			m_foldRect = p4.GetComponent<RectTransform>();
		}
		if (FoldSize > ExpendSize)
		{
			float foldSize = FoldSize;
			FoldSize = ExpendSize;
			ExpendSize = foldSize;
		}
		m_targetSize = (p1 ? ExpendSize : FoldSize);
		m_startSize = (p1 ? FoldSize : ExpendSize);
		if (p2)
		{
			m_isExpending = false;
			SetItemHeight(m_targetSize);
		}
		else
		{
			m_expendTime = Mathf.Clamp01(1f - Mathf.Abs((CurHeight - m_targetSize) / (FoldSize - ExpendSize))) * TotalTime;
			m_isExpending = true;
		}
	}

	private void SetItemHeight(float p1)
	{
		Rect.SetHeight(p1);
		LayoutElement.preferredHeight = p1;
		if (m_expendRect != null)
		{
			m_expendRect.localScale = new Vector3(1f, p1 / m_expendRect.rect.height);
		}
		if (m_foldRect != null)
		{
			m_foldRect.localScale = new Vector3(1f, p1 / m_foldRect.rect.height);
		}
	}

	private void LateUpdate()
	{
		if (m_isExpending)
		{
			m_expendTime += Time.deltaTime;
			float time = Mathf.Clamp01(m_expendTime / TotalTime);
			float t = FunctionCurve.Evaluate(time);
			float itemHeight = Mathf.Lerp(m_startSize, m_targetSize, t);
			SetItemHeight(itemHeight);
			if (m_expendTime >= TotalTime)
			{
				m_isExpending = false;
			}
		}
	}
}
