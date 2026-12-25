using UnityEngine;
using UnityEngine.UI;

public class LerpNumText : MonoBehaviour
{
	[SerializeField]
	private Text m_text;

	[SerializeField]
	private AnimationCurve m_curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[SerializeField]
	private float m_lerpTime = 0.5f;

	private bool m_hasTryGetText;

	private int m_showNum;

	private int m_endNum;

	private int m_startNum;

	private float m_curTime;

	private bool m_isStart;

	public void Ready(int p1)
	{
		m_startNum = p1;
		m_isStart = false;
		SetNumText(p1, p2: false);
	}

	public void Play(int p1, float p2)
	{
		m_lerpTime = p2;
		Play(p1);
	}

	public void Play(int p1)
	{
		m_curTime = 0f;
		m_isStart = true;
		m_endNum = p1;
	}

	public void SetNumText(int p1, bool p2 = true)
	{
		if (!((p1 == m_showNum) & p2))
		{
			m_showNum = p1;
			TryGetText();
			if (m_text != null)
			{
				m_text.text = p1.ToString();
			}
		}
	}

	private void Update()
	{
		Tick(Time.deltaTime);
	}

	private void Tick(float p1)
	{
		if (!m_isStart)
		{
			return;
		}
		m_curTime += p1;
		if (m_curTime > m_lerpTime)
		{
			m_isStart = false;
			SetNumText(m_endNum);
			return;
		}
		float time = 1f;
		if (m_lerpTime > float.Epsilon)
		{
			time = Mathf.Clamp01(m_curTime / m_lerpTime);
		}
		SetNumText((int)Mathf.Lerp(m_startNum, m_endNum, m_curve.Evaluate(time)));
	}

	private void TryGetText()
	{
		if (!m_hasTryGetText)
		{
			m_hasTryGetText = true;
			if (!(m_text != null))
			{
				m_text = GetComponent<Text>();
			}
		}
	}
}
