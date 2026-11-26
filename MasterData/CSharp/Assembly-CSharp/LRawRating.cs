using UnityEngine;
using UnityEngine.EventSystems;

[AddComponentMenu("LUI/LRawRating", 11)]
public class LRawRating : UIBehaviour
{
	[SerializeField]
	private GameObject[] m_Highlight;

	[SerializeField]
	private GameObject[] m_Background;

	[SerializeField]
	[Range(0f, 30f)]
	private int m_Total;

	[SerializeField]
	[Range(0f, 30f)]
	private int m_Current;

	public GameObject[] Highlight
	{
		get
		{
			return m_Highlight;
		}
		set
		{
			m_Highlight = value;
		}
	}

	public GameObject[] Background
	{
		get
		{
			return m_Background;
		}
		set
		{
			m_Background = value;
		}
	}

	public int total
	{
		get
		{
			return m_Total;
		}
		set
		{
			if (m_Total != value)
			{
				m_Total = 0;
				if (Background != null)
				{
					m_Total = Mathf.Clamp(value, 0, Background.Length);
				}
				UpdateBackground();
				if (m_Current > m_Total)
				{
					m_Current = Mathf.Clamp(m_Current, 0, value);
					UpdateCurrent();
				}
			}
		}
	}

	public int current
	{
		get
		{
			return m_Current;
		}
		set
		{
			if (m_Current != value)
			{
				m_Current = Mathf.Clamp(value, 0, total);
				UpdateCurrent();
			}
		}
	}

	protected override void Awake()
	{
		m_Total = Mathf.Clamp(m_Total, 0, Background.Length);
		m_Current = Mathf.Clamp(m_Current, 0, m_Total);
		UpdateBackground();
		UpdateCurrent();
	}

	private void UpdateBackground()
	{
		if (Background == null)
		{
			return;
		}
		for (int i = 0; i < Background.Length; i++)
		{
			if (Background[i] != null)
			{
				Background[i].SetActive(i < total);
			}
		}
	}

	private void UpdateCurrent()
	{
		if (Highlight == null)
		{
			return;
		}
		for (int i = 0; i < Highlight.Length; i++)
		{
			if (Highlight[i] != null)
			{
				Highlight[i].SetActive(i < current);
			}
		}
	}
}
