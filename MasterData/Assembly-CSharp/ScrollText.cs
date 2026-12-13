using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

public class ScrollText : MonoBehaviour
{
	[Serializable]
	public enum AlignmentType
	{
		Left,
		Center,
		Right
	}

	public class Number
	{
		public int m_number;

		public bool m_isDirty;

		private readonly Text m_text;

		private readonly RectTransform m_rectTransform;

		private readonly CommonUIStateController m_commonUIStateController;

		private bool m_isEnable;

		public bool Enable
		{
			get
			{
				return m_isEnable;
			}
			set
			{
				if (m_isEnable != value)
				{
					m_isEnable = value;
					m_text.SetActiveSafely(m_isEnable);
				}
			}
		}

		public Number(Text _1, int _1)
		{
			m_text = _1;
			m_number = _1;
			m_rectTransform = _1.GetComponent<RectTransform>();
			m_commonUIStateController = _1.GetComponent<CommonUIStateController>();
			m_isDirty = true;
		}

		public void SetLocalPosition(Vector3 _1, Vector2 _1)
		{
			if (m_isEnable)
			{
				m_rectTransform.localPosition = _1;
				PlayAnimation();
			}
		}

		private void PlayAnimation()
		{
			if (m_isDirty)
			{
				m_isDirty = false;
				m_commonUIStateController.SetToUIStateExtra("Change");
				m_text.text = m_number.ToString();
			}
		}
	}

	private readonly List<Number> m_numbers = new List<Number>();

	private int preDamage;

	[SerializeField]
	public Text m_textPrefab;

	[SerializeField]
	public Transform m_content;

	[SerializeField]
	public float m_duration = 0.5f;

	[SerializeField]
	public int m_times = 3;

	[SerializeField]
	public AlignmentType m_alignment = AlignmentType.Center;

	[SerializeField]
	public CommonUIStateController m_mainUIState;

	[Header("Editor模式下按S键开始模拟滚动，按R键归零")]
	public bool m_debug;

	private int m_currentNumber;

	private float m_width;

	private float m_height;

	private int m_currentTimes;

	private bool m_isPlaying;

	private float m_timeSlice;

	private int m_value;

	private int m_totalValue;

	private Action m_onEnd;

	public void OnValueChange(int _1, Action _1 = null)
	{
		if (m_isPlaying && m_currentTimes < m_times)
		{
			ValueChange(m_totalValue + _1);
			RaiseOnEndEvent();
		}
		m_isPlaying = true;
		m_onEnd = _1;
		m_currentTimes = 0;
		m_value = _1;
		m_timeSlice = m_duration / (float)m_times;
	}

	public void OnReset()
	{
		m_isPlaying = false;
		m_totalValue = 0;
		m_value = 0;
		m_currentTimes = m_times;
		ValueChange(m_totalValue);
	}

	private void RaiseOnEndEvent()
	{
		preDamage = 0;
		m_totalValue += m_value;
		if (m_onEnd != null)
		{
			Action onEnd = m_onEnd;
			m_onEnd = null;
			onEnd();
		}
	}

	protected void Start()
	{
		if (m_textPrefab == null)
		{
			m_textPrefab = m_content.GetComponentInChildren<Text>();
		}
		RectTransform component = m_textPrefab.GetComponent<RectTransform>();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_width = component.sizeDelta.x;
		m_height = component.sizeDelta.y;
		m_textPrefab.SetActiveSafely(_1: false);
	}

	protected void Update()
	{
		if (!m_isPlaying)
		{
			return;
		}
		if (m_currentTimes >= m_times)
		{
			m_isPlaying = false;
			RaiseOnEndEvent();
			return;
		}
		m_timeSlice -= Time.deltaTime;
		if (m_timeSlice <= 0f)
		{
			m_timeSlice = m_duration / (float)m_times;
			int num = Mathf.FloorToInt((float)m_value * Easing.Sinusoidal.Out((float)(++m_currentTimes) * 1f / (float)m_times));
			while (num - preDamage == 0 && m_currentTimes < m_times)
			{
				num = Mathf.FloorToInt((float)m_value * Easing.Sinusoidal.Out((float)(++m_currentTimes) * 1f / (float)m_times));
			}
			if (m_currentTimes == m_times)
			{
				num = m_value;
			}
			preDamage = num;
			ValueChange(m_totalValue + num);
		}
	}

	private void ValueChange(int _1)
	{
		m_currentNumber = _1;
		int num = m_currentNumber;
		int num2 = ((m_currentNumber == 0) ? 1 : (Mathf.FloorToInt(Mathf.Log(m_currentNumber) / Mathf.Log(10f)) + 1));
		for (int i = 0; i < num2; i++)
		{
			int num3 = num % 10;
			num /= 10;
			if (m_numbers.Count <= i)
			{
				m_numbers.Add(new Number(CreateNumberText(), num3));
			}
			else if (m_numbers.get_Item(i).m_number != num3)
			{
				m_numbers.get_Item(i).m_number = num3;
				m_numbers.get_Item(i).m_isDirty = true;
			}
			m_numbers.get_Item(i).Enable = true;
		}
		for (int j = num2; j < m_numbers.Count; j++)
		{
			m_numbers.get_Item(j).Enable = false;
		}
		RectTransform component = m_content.GetComponent<RectTransform>();
		switch (m_alignment)
		{
		case AlignmentType.Center:
		{
			component.pivot = new Vector2(0.5f, 0.5f);
			component.sizeDelta = new Vector2((float)num2 * m_width, m_height);
			for (int l = 0; l < num2; l++)
			{
				Vector3 vector2 = new Vector3(((float)num2 - 0.5f - (float)l - (float)num2 / 2f) * m_width, 0f, 0f);
				m_numbers.get_Item(l).SetLocalPosition(vector2, new Vector2(0.5f, 0.5f));
			}
			break;
		}
		case AlignmentType.Left:
		{
			component.pivot = new Vector2(0f, 0.5f);
			component.sizeDelta = new Vector2((float)num2 * m_width, m_height);
			for (int m = 0; m < num2; m++)
			{
				Vector3 vector3 = new Vector3(((float)num2 - 0.5f - (float)m) * m_width, 0f, 0f);
				m_numbers.get_Item(m).SetLocalPosition(vector3, new Vector2(0.5f, 0.5f));
			}
			break;
		}
		case AlignmentType.Right:
		{
			component.pivot = new Vector2(1f, 0.5f);
			component.sizeDelta = new Vector2((float)num2 * m_width, m_height);
			for (int k = 0; k < num2; k++)
			{
				Vector3 vector = new Vector3(((float)num2 - 0.5f - (float)k - (float)num2) * m_width, 0f, 0f);
				m_numbers.get_Item(k).SetLocalPosition(vector, new Vector2(0.5f, 0.5f));
			}
			break;
		}
		}
		if (m_mainUIState != null)
		{
			m_mainUIState.SetToUIStateExtra("Show");
		}
	}

	private Text CreateNumberText()
	{
		return GameObjectInstanteUtil.Instantiate(m_textPrefab, m_content, _1: false);
	}
}
