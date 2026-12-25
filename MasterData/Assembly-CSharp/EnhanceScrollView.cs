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

	public void EnableDrag(bool p1)
	{
		if (!p1 && dragController != null)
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

	public void Initlize(int p1)
	{
		m_isInit = true;
		startCenterIndex = p1;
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
				listEnhanceItems.get_Item(num2).SetSelectState(p1: false);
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
		EnableDrag(p1: true);
	}

	private void LerpTweenToTarget(float p1, float p2, bool p3 = false)
	{
		if (!p3)
		{
			SortEnhanceItem();
			originHorizontalValue = p2;
			UpdateEnhanceScrollView(p2);
			OnTweenOver();
		}
		else
		{
			originHorizontalValue = p1;
			curHorizontalValue = p2;
			mCurrentDuration = 0f;
		}
		enableLerpTween = p3;
	}

	public void DisableLerpTween()
	{
		enableLerpTween = false;
	}

	public void UpdateEnhanceScrollView(float p1)
	{
		for (int i = 0; i < listEnhanceItems.Count; i++)
		{
			EnhanceItem enhanceItem = listEnhanceItems.get_Item(i);
			float xPosValue = GetXPosValue(p1, enhanceItem.CenterOffSet);
			float scaleValue = GetScaleValue(p1, enhanceItem.CenterOffSet);
			float p2 = depthCurve.Evaluate(p1 + enhanceItem.CenterOffSet);
			if (enableAlphaCurve)
			{
				float alphaValue = GetAlphaValue(p1, enhanceItem.CenterOffSet);
				enhanceItem.SetAlpha(alphaValue);
			}
			enhanceItem.UpdateScrollViewItems(xPosValue, p2, depthFactor, listEnhanceItems.Count, yFixedPositionValue, scaleValue);
		}
		List<EnhanceItem> list = new List<EnhanceItem>();
		list.AddRange(listEnhanceItems);
		list.Sort((EnhanceItem enhanceItem3, EnhanceItem enhanceItem2) => depthCurve.Evaluate(p1 + enhanceItem2.CenterOffSet).CompareTo(depthCurve.Evaluate(p1 + enhanceItem3.CenterOffSet)));
		for (int num = 0; num < list.Count; num++)
		{
			list.get_Item(num).transform.SetSiblingIndex(0);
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
		float p = Mathf.Lerp(originHorizontalValue, curHorizontalValue, t);
		UpdateEnhanceScrollView(p);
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
				enhanceItem.SetSelectState(p1: false);
			}
		}
		if (curCenterItem != null)
		{
			curCenterItem.SetSelectState(p1: true);
		}
	}

	private float GetScaleValue(float p1, float p2)
	{
		return scaleCurve.Evaluate(p1 + p2);
	}

	private float GetAlphaValue(float p1, float p2)
	{
		return alphaCurve.Evaluate(p1 + p2);
	}

	private float GetXPosValue(float p1, float p2)
	{
		return positionCurve.Evaluate(p1 + p2) * totalHorizontalWidth - totalHorizontalWidth / 2f;
	}

	private int GetMoveCurveFactorCount(EnhanceItem p1, EnhanceItem p2)
	{
		SortEnhanceItem();
		return Mathf.Abs(Mathf.Abs(p2.RealIndex) - Mathf.Abs(p1.RealIndex));
	}

	public EnhanceItem GetItemByRealIndex(int p1)
	{
		for (int i = 0; i < listEnhanceItems.Count; i++)
		{
			if (i == p1)
			{
				return listEnhanceItems.get_Item(i);
			}
		}
		return null;
	}

	public static int SortPosition(EnhanceItem p1, EnhanceItem p2)
	{
		return p1.transform.localPosition.x.CompareTo(p2.transform.localPosition.x);
	}

	private void SortEnhanceItem()
	{
		listSortedItems.Sort(SortPosition);
		for (int num = listSortedItems.Count - 1; num >= 0; num--)
		{
			listSortedItems.get_Item(num).RealIndex = num;
		}
	}

	public void SetHorizontalTargetItemIndex(EnhanceItem p1)
	{
		if (canChangeItem && !(curCenterItem == p1))
		{
			canChangeItem = false;
			preCenterItem = curCenterItem;
			curCenterItem = p1;
			float num = positionCurve.Evaluate(0.5f) * totalHorizontalWidth - totalHorizontalWidth / 2f;
			bool flag = false;
			if (p1.transform.localPosition.x > num)
			{
				flag = true;
			}
			int moveCurveFactorCount = GetMoveCurveFactorCount(preCenterItem, p1);
			float num2 = 0f;
			num2 = ((!flag) ? (dFactor * (float)moveCurveFactorCount) : ((0f - dFactor) * (float)moveCurveFactorCount));
			float p2 = curHorizontalValue;
			LerpTweenToTarget(p2, curHorizontalValue + num2, p3: true);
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

	public void OnDragEnhanceViewMove(Vector2 p1)
	{
		if (!(Mathf.Abs(p1.x) > 0f))
		{
			return;
		}
		curHorizontalValue += p1.x * factor;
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
		LerpTweenToTarget(originHorizontalValue, num3, p3: true);
		canChangeItem = false;
	}
}
