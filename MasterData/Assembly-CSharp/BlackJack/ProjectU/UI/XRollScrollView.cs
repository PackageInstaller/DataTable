using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XRollScrollView : MonoBehaviour, IRollScrollView
{
	[Header("Y轴位置曲线 (控制Y轴位移)")]
	public AnimationCurve m_positionYCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

	[Header("缩放曲线 (控制缩放大小)")]
	public AnimationCurve m_scaleCurve = new AnimationCurve(new Keyframe(0f, 0.7f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0.7f));

	public AnimationCurve m_depthCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

	[Tooltip("The Start center index")]
	public int m_startCenterIndex;

	[Header("Y轴最大偏移量")]
	public float m_yOffsetMax = 100f;

	[Header("元素之间的X轴间距")]
	public float m_cellWidth = 200f;

	[Header("滚动区域总宽度")]
	public float m_totlalWidth = 1000f;

	public float m_lerpDurtion = 0.2f;

	private float m_currentDurtion;

	public int m_centerIndex;

	private bool m_enbaleLerpTween = true;

	private RollScrollItem m_curCenterItem;

	private bool m_canChangeItem = true;

	public bool m_isFixFactor;

	public float m_dFactor = 0.2f;

	private float m_originHorizontalValue = 0.1f;

	private float m_curHorizontalValue = 0.5f;

	private float m_maxHorizontalValue = 2f;

	private float m_minHorizontalValue;

	private float m_intervalHorizontalValue;

	private float m_interHorizontalFactor = 0.6f;

	private int m_depthFactor = 5;

	private float m_factor = 0.01f;

	public List<RollScrollItem> m_listRollItems = new List<RollScrollItem>();

	public List<RollScrollItem> m_listSortItems = new List<RollScrollItem>();

	private bool m_isInit;

	[Header("编辑器测试用")]
	public bool m_editorForTest;

	private void Awake()
	{
	}

	private void Start()
	{
		if (m_editorForTest)
		{
			Initlize(m_startCenterIndex);
		}
	}

	public void Initlize(int _1)
	{
		m_isInit = true;
		m_startCenterIndex = _1;
		m_canChangeItem = true;
		int count = m_listRollItems.Count;
		if (count <= 0)
		{
			return;
		}
		m_dFactor = ((!m_isFixFactor) ? ((float)Mathf.RoundToInt(1f / (float)count * 10000f) * 0.0001f) : m_dFactor);
		m_centerIndex = count / 2;
		if (count % 2 == 0)
		{
			m_centerIndex = count / 2 - 1;
		}
		for (int i = 0; i < count; i++)
		{
			if (!(m_listRollItems.get_Item(i) == null))
			{
				m_listRollItems.get_Item(i).CurveOffSetIndex = i;
				m_listRollItems.get_Item(i).CenterOffSet = (float)(i - m_centerIndex) / (float)count;
				m_listRollItems.get_Item(i).RealIndex = i;
				m_listRollItems.get_Item(i).SetSelectState(_1: false);
				DragRollScrollView component = m_listRollItems.get_Item(i).gameObject.GetComponent<DragRollScrollView>();
				if (component != null)
				{
					component.SetRollScrollView(this);
				}
			}
		}
		DragRollScrollView component2 = gameObject.GetComponent<DragRollScrollView>();
		if ((bool)component2)
		{
			component2.SetRollScrollView(this);
		}
		if (m_startCenterIndex < 0 || m_startCenterIndex >= count)
		{
			Debug.LogError("## startCenterIndex < 0 || startCenterIndex >= listEnhanceItems.Count  out of index ##");
			m_startCenterIndex = m_centerIndex;
		}
		m_totlalWidth = ((!m_isFixFactor) ? (m_cellWidth * (float)count) : m_totlalWidth);
		if (m_listRollItems.Count > 1)
		{
			m_intervalHorizontalValue = Mathf.Abs(m_listRollItems.get_Item(1).CenterOffSet - m_listRollItems.get_Item(0).CenterOffSet) * m_interHorizontalFactor;
			m_factor = Mathf.Abs(m_listRollItems.get_Item(1).CenterOffSet - m_listRollItems.get_Item(0).CenterOffSet) / m_cellWidth;
		}
		m_listSortItems = new List<RollScrollItem>(m_listRollItems.ToArray());
		SortEnhanceItem();
		m_curCenterItem = m_listRollItems.get_Item(m_startCenterIndex);
		m_curHorizontalValue = 0.5f - m_curCenterItem.CenterOffSet;
		LerpTweenToTarget(0f, m_curHorizontalValue);
	}

	public void DisableLerpTween()
	{
		m_enbaleLerpTween = false;
	}

	public void Clear()
	{
		m_listRollItems.Clear();
		m_listSortItems.Clear();
		m_isInit = false;
	}

	private void Update()
	{
		if (m_enbaleLerpTween && m_isInit)
		{
			TweenViewToTarget();
		}
	}

	private void LerpTweenToTarget(float _1, float _1, bool _1 = false)
	{
		if (!_1)
		{
			SortEnhanceItem();
			m_originHorizontalValue = _1;
			UpdateEnhanceScrollView(_1);
			m_canChangeItem = true;
			OnTweenOver();
		}
		else
		{
			m_originHorizontalValue = _1;
			m_curHorizontalValue = _1;
			m_currentDurtion = 0f;
		}
		m_enbaleLerpTween = _1;
	}

	public void UpdateEnhanceScrollView(float _1)
	{
		for (int i = 0; i < m_listRollItems.Count; i++)
		{
			RollScrollItem rollScrollItem = m_listRollItems.get_Item(i);
			float yPosValue = GetYPosValue(_1, rollScrollItem.CenterOffSet);
			float scaleValue = GetScaleValue(_1, rollScrollItem.CenterOffSet);
			float num = m_depthCurve.Evaluate(_1 + rollScrollItem.CenterOffSet);
			float xPosition = GetXPosition(_1, rollScrollItem.CenterOffSet);
			rollScrollItem.UpdateScollItem(xPosition, yPosValue, num, m_depthFactor, m_listRollItems.Count, scaleValue);
		}
		Canvas.ForceUpdateCanvases();
	}

	private float GetScaleValue(float _1, float _1)
	{
		float num = Mathf.Clamp01(_1 + _1);
		float num2 = m_scaleCurve.Evaluate(num);
		Debug.Log($"sliderValue: {_1}, added: {_1}, t: {num}, scale: {num2}");
		return num2;
	}

	private float GetYPosValue(float _1, float _1)
	{
		return m_positionYCurve.Evaluate(_1 + _1) * m_yOffsetMax;
	}

	private float GetXPosition(float _1, float _1)
	{
		return (_1 + _1 - 0.5f) * (float)m_listRollItems.Count * m_cellWidth;
	}

	private void TweenViewToTarget()
	{
		m_currentDurtion += Time.deltaTime;
		if (m_currentDurtion > m_lerpDurtion)
		{
			m_currentDurtion = m_lerpDurtion;
		}
		float t = Mathf.Sqrt(m_currentDurtion / m_lerpDurtion);
		float num = Mathf.Lerp(m_originHorizontalValue, m_curHorizontalValue, t);
		UpdateEnhanceScrollView(num);
		if (m_currentDurtion >= m_lerpDurtion)
		{
			m_canChangeItem = true;
			m_enbaleLerpTween = false;
			OnTweenOver();
		}
	}

	private void OnTweenOver()
	{
		for (int i = 0; i < m_listRollItems.Count; i++)
		{
			RollScrollItem rollScrollItem = m_listRollItems.get_Item(i);
			if (rollScrollItem != m_curCenterItem)
			{
				rollScrollItem.SetSelectState(_1: false);
			}
		}
		if (m_curCenterItem != null)
		{
			m_curCenterItem.SetSelectState(_1: true);
		}
	}

	public static int SortPosition(RollScrollItem _1, RollScrollItem _1)
	{
		return _1.transform.localPosition.x.CompareTo(_1.transform.localPosition.x);
	}

	private void SortEnhanceItem()
	{
		m_listSortItems.Sort(SortPosition);
		for (int num = m_listSortItems.Count - 1; num >= 0; num--)
		{
			m_listSortItems.get_Item(num).RealIndex = num;
		}
	}

	public void OnDragScrollViewBegin()
	{
	}

	public void OnDragScrollViewMove(Vector2 _1)
	{
		if (Mathf.Abs(_1.x) > 0f)
		{
			m_curHorizontalValue += _1.x * m_factor;
			if (m_curHorizontalValue > m_maxHorizontalValue + m_intervalHorizontalValue)
			{
				m_curHorizontalValue = m_maxHorizontalValue + m_intervalHorizontalValue;
			}
			if (m_curHorizontalValue < m_minHorizontalValue - m_intervalHorizontalValue)
			{
				m_curHorizontalValue = m_minHorizontalValue - m_intervalHorizontalValue;
			}
			LerpTweenToTarget(0f, m_curHorizontalValue);
		}
		UnityEngine.Debug.Log($"delta.x: {_1.x}, m_curHorizontalValue: {m_curHorizontalValue}, m_maxHorizontalValue: {m_maxHorizontalValue}, m_minHorizontalValue: {m_minHorizontalValue}, m_intervalHorizontalValue: {m_intervalHorizontalValue}");
	}

	public void OnDragScrollViewEnd()
	{
		int index = 0;
		float num = float.MaxValue;
		for (int i = 0; i < m_listRollItems.Count; i++)
		{
			float num2 = Mathf.Abs(0.5f - m_curHorizontalValue - m_listRollItems.get_Item(i).CenterOffSet);
			if (num2 < num)
			{
				index = i;
				num = num2;
			}
		}
		if (m_listRollItems.Count > 0)
		{
			m_originHorizontalValue = m_curHorizontalValue;
			float num3 = 0.5f - m_listRollItems.get_Item(index).CenterOffSet;
			if (num3 > m_maxHorizontalValue)
			{
				num3 = m_maxHorizontalValue;
				index = 0;
			}
			if (num3 < m_minHorizontalValue)
			{
				num3 = m_minHorizontalValue;
				index = m_listRollItems.Count - 1;
			}
			m_curCenterItem = m_listRollItems.get_Item(index);
			LerpTweenToTarget(m_originHorizontalValue, num3, _1: true);
			m_canChangeItem = false;
		}
	}
}
