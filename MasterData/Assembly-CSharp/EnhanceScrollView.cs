using System.Collections.Generic;
using UnityEngine;

public class EnhanceScrollView : MonoBehaviour
{
	public enum InputSystemType
	{
		NGUIAndWorldInput,
		UGUIInput
	}

	public InputSystemType inputType = InputSystemType.UGUIInput;

	public AnimationCurve scaleCurve;

	public AnimationCurve positionCurve;

	public AnimationCurve depthCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

	public AnimationCurve alphaCurve;

	[Tooltip("Alpha曲线是否生效")]
	public bool enableAlphaCurve;

	[Tooltip("The Start center index")]
	public int startCenterIndex;

	public float cellWidth = 10f;

	public float totalHorizontalWidth = 500f;

	public float yFixedPositionValue = 46f;

	public float lerpDuration = 0.2f;

	private float mCurrentDuration;

	private int mCenterIndex;

	public bool enableLerpTween = true;

	private EnhanceItem curCenterItem;

	private EnhanceItem preCenterItem;

	private bool canChangeItem = true;

	public bool m_isFixFactor;

	public float dFactor = 0.2f;

	private float originHorizontalValue = 0.1f;

	public float curHorizontalValue = 0.5f;

	private int depthFactor = 5;

	[Tooltip("滑动时是否重复循环")]
	public bool isRepeat = true;

	private float m_maxVerticalValue = 1f;

	private float m_minVerticalValue;

	private float m_intervalVerticalValue;

	private EnhanceScrollViewDragController dragController;

	public List<EnhanceItem> listEnhanceItems;

	private List<EnhanceItem> listSortedItems = new List<EnhanceItem>();

	private bool m_isInit;

	private static EnhanceScrollView instance;

	public float factor = 0.001f;

	public EnhanceItem CurCenterItem => curCenterItem;

	public static EnhanceScrollView GetInstance => instance;

	public void EnableDrag(bool _1)
	{
		if (!_1 && dragController != null)
		{
			dragController.enabled = false;
		}
	}

	private void OnDestroy()
	{
		instance = null;
	}

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
	}

	public void Initlize(int _1)
	{
		m_isInit = true;
		startCenterIndex = _1;
		canChangeItem = true;
		int count = listEnhanceItems.Count;
		dFactor = ((!m_isFixFactor) ? ((float)Mathf.RoundToInt(1f / (float)count * 10000f) * 0.0001f) : dFactor);
		mCenterIndex = count / 2;
		if (count % 2 == 0)
		{
			mCenterIndex = count / 2 - 1;
		}
		int num = 0;
		for (int num2 = count - 1; num2 >= 0; num2--)
		{
			if (!(listEnhanceItems.get_Item(num2) == null))
			{
				listEnhanceItems.get_Item(num2).CurveOffSetIndex = num2;
				listEnhanceItems.get_Item(num2).CenterOffSet = dFactor * (float)(mCenterIndex - num);
				listEnhanceItems.get_Item(num2).SetSelectState(_1: false);
				UDragEnhanceView component = listEnhanceItems.get_Item(num2).gameObject.GetComponent<UDragEnhanceView>();
				if (component != null)
				{
					component.SetScrollView(this);
				}
				num++;
			}
		}
		if (startCenterIndex < 0 || startCenterIndex >= count)
		{
			Debug.LogError("## startCenterIndex < 0 || startCenterIndex >= listEnhanceItems.Count  out of index ##");
			startCenterIndex = mCenterIndex;
		}
		m_maxVerticalValue = 0.5f - listEnhanceItems.get_Item(0).CenterOffSet;
		m_minVerticalValue = 0.5f - listEnhanceItems.get_Item(count - 1).CenterOffSet;
		if (listEnhanceItems.Count > 1)
		{
			m_intervalVerticalValue = Mathf.Abs(listEnhanceItems.get_Item(1).CenterOffSet - listEnhanceItems.get_Item(0).CenterOffSet) * 0.5f;
			factor = Mathf.Abs(listEnhanceItems.get_Item(1).CenterOffSet - listEnhanceItems.get_Item(0).CenterOffSet) / cellWidth;
		}
		listSortedItems = new List<EnhanceItem>(listEnhanceItems.ToArray());
		SortEnhanceItem();
		totalHorizontalWidth = ((!m_isFixFactor) ? (cellWidth * (float)count) : totalHorizontalWidth);
		curCenterItem = listEnhanceItems.get_Item(startCenterIndex);
		curHorizontalValue = 0.5f - curCenterItem.CenterOffSet;
		LerpTweenToTarget(0f, curHorizontalValue);
		EnableDrag(_1: true);
	}

	private void LerpTweenToTarget(float _1, float _1, bool _1 = false)
	{
		if (!_1)
		{
			SortEnhanceItem();
			originHorizontalValue = _1;
			UpdateEnhanceScrollView(_1);
			OnTweenOver();
		}
		else
		{
			originHorizontalValue = _1;
			curHorizontalValue = _1;
			mCurrentDuration = 0f;
		}
		enableLerpTween = _1;
	}

	public void DisableLerpTween()
	{
		enableLerpTween = false;
	}

	public void UpdateEnhanceScrollView(float _1)
	{
		for (int i = 0; i < listEnhanceItems.Count; i++)
		{
			EnhanceItem enhanceItem = listEnhanceItems.get_Item(i);
			float xPosValue = GetXPosValue(_1, enhanceItem.CenterOffSet);
			float scaleValue = GetScaleValue(_1, enhanceItem.CenterOffSet);
			float num = depthCurve.Evaluate(_1 + enhanceItem.CenterOffSet);
			if (enableAlphaCurve)
			{
				float alphaValue = GetAlphaValue(_1, enhanceItem.CenterOffSet);
				enhanceItem.SetAlpha(alphaValue);
			}
			enhanceItem.UpdateScrollViewItems(xPosValue, num, depthFactor, listEnhanceItems.Count, yFixedPositionValue, scaleValue);
		}
		List<EnhanceItem> list = new List<EnhanceItem>();
		list.AddRange(listEnhanceItems);
		list.Sort((EnhanceItem enhanceItem3, EnhanceItem enhanceItem2) => depthCurve.Evaluate(_1 + enhanceItem2.CenterOffSet).CompareTo(depthCurve.Evaluate(_1 + enhanceItem3.CenterOffSet)));
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			list.get_Item(num2).transform.SetSiblingIndex(0);
		}
	}

	private void Update()
	{
		if (enableLerpTween && m_isInit)
		{
			TweenViewToTarget();
		}
	}

	private void TweenViewToTarget()
	{
		if (curCenterItem == null)
		{
			Debug.LogError("in TweenViewToTarget, curCenterItem is null ");
			return;
		}
		mCurrentDuration += Time.deltaTime;
		if (mCurrentDuration > lerpDuration)
		{
			mCurrentDuration = lerpDuration;
		}
		float t = mCurrentDuration / lerpDuration;
		float num = Mathf.Lerp(originHorizontalValue, curHorizontalValue, t);
		UpdateEnhanceScrollView(num);
		if (mCurrentDuration >= lerpDuration)
		{
			canChangeItem = true;
			enableLerpTween = false;
			OnTweenOver();
		}
	}

	private void OnTweenOver()
	{
		for (int i = 0; i < listEnhanceItems.Count; i++)
		{
			EnhanceItem enhanceItem = listEnhanceItems.get_Item(i);
			if (enhanceItem != curCenterItem)
			{
				enhanceItem.SetSelectState(_1: false);
			}
		}
		if (curCenterItem != null)
		{
			curCenterItem.SetSelectState(_1: true);
		}
	}

	private float GetScaleValue(float _1, float _1)
	{
		return scaleCurve.Evaluate(_1 + _1);
	}

	private float GetAlphaValue(float _1, float _1)
	{
		return alphaCurve.Evaluate(_1 + _1);
	}

	private float GetXPosValue(float _1, float _1)
	{
		return positionCurve.Evaluate(_1 + _1) * totalHorizontalWidth - totalHorizontalWidth / 2f;
	}

	private int GetMoveCurveFactorCount(EnhanceItem _1, EnhanceItem _1)
	{
		SortEnhanceItem();
		return Mathf.Abs(Mathf.Abs(_1.RealIndex) - Mathf.Abs(_1.RealIndex));
	}

	public EnhanceItem GetItemByRealIndex(int _1)
	{
		for (int i = 0; i < listEnhanceItems.Count; i++)
		{
			if (i == _1)
			{
				return listEnhanceItems.get_Item(i);
			}
		}
		return null;
	}

	public static int SortPosition(EnhanceItem _1, EnhanceItem _1)
	{
		return _1.transform.localPosition.x.CompareTo(_1.transform.localPosition.x);
	}

	private void SortEnhanceItem()
	{
		listSortedItems.Sort(SortPosition);
		for (int num = listSortedItems.Count - 1; num >= 0; num--)
		{
			listSortedItems.get_Item(num).RealIndex = num;
		}
	}

	public void SetHorizontalTargetItemIndex(EnhanceItem _1)
	{
		if (canChangeItem && !(curCenterItem == _1))
		{
			canChangeItem = false;
			preCenterItem = curCenterItem;
			curCenterItem = _1;
			float num = positionCurve.Evaluate(0.5f) * totalHorizontalWidth - totalHorizontalWidth / 2f;
			bool flag = false;
			if (_1.transform.localPosition.x > num)
			{
				flag = true;
			}
			int moveCurveFactorCount = GetMoveCurveFactorCount(preCenterItem, _1);
			float num2 = 0f;
			num2 = ((!flag) ? (dFactor * (float)moveCurveFactorCount) : ((0f - dFactor) * (float)moveCurveFactorCount));
			float num3 = curHorizontalValue;
			LerpTweenToTarget(num3, curHorizontalValue + num2, _1: true);
		}
	}

	public void OnBtnRightClick()
	{
		if (canChangeItem)
		{
			int num = curCenterItem.CurveOffSetIndex + 1;
			if (num > listEnhanceItems.Count - 1)
			{
				num = 0;
			}
			SetHorizontalTargetItemIndex(listEnhanceItems.get_Item(num));
		}
	}

	public void OnBtnLeftClick()
	{
		if (canChangeItem)
		{
			int num = curCenterItem.CurveOffSetIndex - 1;
			if (num < 0)
			{
				num = listEnhanceItems.Count - 1;
			}
			SetHorizontalTargetItemIndex(listEnhanceItems.get_Item(num));
		}
	}

	public void OnDragEnhanceViewBegin()
	{
		preCenterItem = curCenterItem;
	}

	public void OnDragEnhanceViewMove(Vector2 _1)
	{
		if (!(Mathf.Abs(_1.x) > 0f))
		{
			return;
		}
		curHorizontalValue += _1.x * factor;
		if (!isRepeat)
		{
			if (curHorizontalValue > m_maxVerticalValue + m_intervalVerticalValue)
			{
				curHorizontalValue = m_maxVerticalValue + m_intervalVerticalValue;
			}
			if (curHorizontalValue < m_minVerticalValue - m_intervalVerticalValue)
			{
				curHorizontalValue = m_minVerticalValue - m_intervalVerticalValue;
			}
		}
		LerpTweenToTarget(0f, curHorizontalValue);
	}

	public void OnDragEnhanceViewEnd()
	{
		int index = 0;
		float num = float.MaxValue;
		for (int i = 0; i < listEnhanceItems.Count; i++)
		{
			float num2 = Mathf.Abs(0.5f - curHorizontalValue - listEnhanceItems.get_Item(i).CenterOffSet);
			if (num2 < num)
			{
				index = i;
				num = num2;
			}
		}
		originHorizontalValue = curHorizontalValue;
		float num3 = 0.5f - listEnhanceItems.get_Item(index).CenterOffSet;
		if (!isRepeat)
		{
			if (num3 > m_maxVerticalValue)
			{
				num3 = m_maxVerticalValue;
				index = 0;
			}
			if (num3 < m_minVerticalValue)
			{
				num3 = m_minVerticalValue;
				index = listEnhanceItems.Count - 1;
			}
		}
		curCenterItem = listEnhanceItems.get_Item(index);
		LerpTweenToTarget(originHorizontalValue, num3, _1: true);
		canChangeItem = false;
	}
}
