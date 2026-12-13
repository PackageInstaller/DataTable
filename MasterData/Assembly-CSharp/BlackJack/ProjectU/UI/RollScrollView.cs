using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RollScrollView : MonoBehaviour, IRollScrollView
{
	public AnimationCurve m_positionYCurve;

	public AnimationCurve m_positionXCurve;

	public AnimationCurve m_scaleCurve;

	public AnimationCurve m_depthCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

	[Tooltip("The Start center index")]
	public int m_startCenterIndex;

	public float m_cellHeight = 10f;

	public float m_totlalHeight = 500f;

	public float m_xFixPositionValue = 50f;

	[Tooltip("x 轴偏移的比例")]
	public float m_xPositionFiexedItemValueRate = 0.4f;

	private float m_xPositionFiexedItemValue;

	public float m_lerpDurtion = 0.2f;

	private float m_currentDurtion;

	public int m_centerIndex;

	private bool m_enbaleLerpTween = true;

	private RollScrollItem m_curCenterItem;

	private bool m_canChangeItem = true;

	public bool m_isFixFactor;

	public float m_dFactor = 0.2f;

	private float m_originVerticalValue = 0.1f;

	private float m_curVerticalValue = 0.5f;

	private float m_maxVerticalValue = 1f;

	private float m_minVerticalValue;

	private float m_intervalVerticalValue;

	private float m_interVerticalFactor = 0.6f;

	private int m_depthFactor = 5;

	private float m_factor = 0.01f;

	[Header("滑动因子")]
	private float m_recordFactor = 0.01f;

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
		int num = 0;
		for (int num2 = count - 1; num2 >= 0; num2--)
		{
			if (!(m_listRollItems.get_Item(num2) == null))
			{
				m_listRollItems.get_Item(num2).CurveOffSetIndex = num2;
				m_listRollItems.get_Item(num2).CenterOffSet = m_dFactor * (float)(m_centerIndex - num);
				m_listRollItems.get_Item(num2).SetSelectState(_1: false);
				DragRollScrollView component = m_listRollItems.get_Item(num2).gameObject.GetComponent<DragRollScrollView>();
				if ((bool)component)
				{
					component.SetRollScrollView(this);
				}
				num++;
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
		m_totlalHeight = ((!m_isFixFactor) ? (m_cellHeight * (float)count) : m_totlalHeight);
		m_xPositionFiexedItemValue = m_xPositionFiexedItemValueRate * m_totlalHeight;
		m_maxVerticalValue = 0.5f - m_listRollItems.get_Item(0).CenterOffSet;
		m_minVerticalValue = 0.5f - m_listRollItems.get_Item(count - 1).CenterOffSet;
		if (m_listRollItems.Count > 1)
		{
			m_intervalVerticalValue = Mathf.Abs(m_listRollItems.get_Item(1).CenterOffSet - m_listRollItems.get_Item(0).CenterOffSet) * m_interVerticalFactor;
			m_factor = Mathf.Abs(m_listRollItems.get_Item(1).CenterOffSet - m_listRollItems.get_Item(0).CenterOffSet) / m_cellHeight;
		}
		m_listSortItems = new List<RollScrollItem>(m_listRollItems.ToArray());
		SortEnhanceItem();
		m_curCenterItem = m_listRollItems.get_Item(m_startCenterIndex);
		m_curVerticalValue = 0.5f - m_curCenterItem.CenterOffSet;
		LerpTweenToTarget(0f, m_curVerticalValue);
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
			m_originVerticalValue = _1;
			UpdateEnhanceScrollView(_1);
			m_canChangeItem = true;
			OnTweenOver();
		}
		else
		{
			m_originVerticalValue = _1;
			m_curVerticalValue = _1;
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
			float num2 = m_xFixPositionValue + GetXPosition(_1, rollScrollItem.CenterOffSet);
			rollScrollItem.UpdateScollItem(num2, yPosValue, num, m_depthFactor, m_listRollItems.Count, scaleValue);
		}
		Canvas.ForceUpdateCanvases();
	}

	private float GetScaleValue(float _1, float _1)
	{
		return m_scaleCurve.Evaluate(_1 + _1);
	}

	private float GetYPosValue(float _1, float _1)
	{
		return 0f - (m_positionYCurve.Evaluate(_1 + _1) * m_totlalHeight - m_totlalHeight / 2f);
	}

	private float GetXPosition(float _1, float _1)
	{
		return m_positionXCurve.Evaluate(_1 + _1) * m_xPositionFiexedItemValue;
	}

	private void TweenViewToTarget()
	{
		m_currentDurtion += Time.deltaTime;
		if (m_currentDurtion > m_lerpDurtion)
		{
			m_currentDurtion = m_lerpDurtion;
		}
		float t = Mathf.Sqrt(m_currentDurtion / m_lerpDurtion);
		float num = Mathf.Lerp(m_originVerticalValue, m_curVerticalValue, t);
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
		return _1.transform.localPosition.y.CompareTo(_1.transform.localPosition.y);
	}

	private void SortEnhanceItem()
	{
		m_listSortItems.Sort(SortPosition);
		for (int num = m_listSortItems.Count - 1; num >= 0; num--)
		{
			m_listSortItems.get_Item(num).RealIndex = num;
		}
	}

	private int GetMoveCurveFactorCount(RollScrollItem _1, RollScrollItem _1)
	{
		SortEnhanceItem();
		return Mathf.Abs(Mathf.Abs(_1.CurveOffSetIndex) - Mathf.Abs(_1.CurveOffSetIndex));
	}

	public RollScrollItem GetItemByRealIndex(int _1)
	{
		for (int i = 0; i < m_listRollItems.Count; i++)
		{
			if (i == _1)
			{
				return m_listRollItems.get_Item(i);
			}
		}
		return null;
	}

	public void SetTargetItemIndex(RollScrollItem _1)
	{
		if (m_canChangeItem && !(m_curCenterItem == _1))
		{
			m_canChangeItem = false;
			RollScrollItem curCenterItem = m_curCenterItem;
			m_curCenterItem = _1;
			float num = 0f - (m_positionYCurve.Evaluate(0.5f) * m_totlalHeight - m_totlalHeight / 2f);
			bool flag = false;
			if (_1.transform.localPosition.y > num)
			{
				flag = true;
			}
			float num2 = 0f;
			int moveCurveFactorCount = GetMoveCurveFactorCount(curCenterItem, _1);
			num2 = ((!flag) ? ((0f - m_dFactor) * (float)moveCurveFactorCount) : (m_dFactor * (float)moveCurveFactorCount));
			float curVerticalValue = m_curVerticalValue;
			LerpTweenToTarget(curVerticalValue, m_curVerticalValue + num2, _1: true);
		}
	}

	private bool IsCenterFirst()
	{
		_ = m_curCenterItem.CurveOffSetIndex;
		if (m_curCenterItem.CurveOffSetIndex == 0)
		{
			return true;
		}
		return false;
	}

	private bool IsCenterLast()
	{
		if (m_curCenterItem.CurveOffSetIndex == m_listRollItems.Count - 1)
		{
			return true;
		}
		return false;
	}

	public void OnDragScrollViewBegin()
	{
	}

	public void OnDragScrollViewMove(Vector2 _1)
	{
		if (Mathf.Abs(_1.y) > 0f)
		{
			m_curVerticalValue -= _1.y * m_factor;
			if (m_curVerticalValue > m_maxVerticalValue + m_intervalVerticalValue)
			{
				m_curVerticalValue = m_maxVerticalValue + m_intervalVerticalValue;
			}
			if (m_curVerticalValue < m_minVerticalValue - m_intervalVerticalValue)
			{
				m_curVerticalValue = m_minVerticalValue - m_intervalVerticalValue;
			}
			LerpTweenToTarget(0f, m_curVerticalValue);
		}
	}

	public void OnDragScrollViewEnd()
	{
		int index = 0;
		float num = float.MaxValue;
		for (int i = 0; i < m_listRollItems.Count; i++)
		{
			float num2 = Mathf.Abs(0.5f - m_curVerticalValue - m_listRollItems.get_Item(i).CenterOffSet);
			if (num2 < num)
			{
				index = i;
				num = num2;
			}
		}
		if (m_listRollItems.Count > 0)
		{
			m_originVerticalValue = m_curVerticalValue;
			float num3 = 0.5f - m_listRollItems.get_Item(index).CenterOffSet;
			if (num3 > m_maxVerticalValue)
			{
				num3 = m_maxVerticalValue;
				index = 0;
			}
			if (num3 < m_minVerticalValue)
			{
				num3 = m_minVerticalValue;
				index = m_listRollItems.Count - 1;
			}
			m_curCenterItem = m_listRollItems.get_Item(index);
			LerpTweenToTarget(m_originVerticalValue, num3, _1: true);
			m_canChangeItem = false;
		}
	}
}
