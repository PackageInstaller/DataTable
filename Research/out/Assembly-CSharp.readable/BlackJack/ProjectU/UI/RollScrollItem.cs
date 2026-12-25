using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RollScrollItem : UIControllerBase
{
	private Transform mTrs;

	public int m_curveOffSetIndex;

	private int m_curRealIndex;

	public float m_dCurveCenterOffset;

	public int CurveOffSetIndex
	{
		get
		{
			return m_curveOffSetIndex;
		}
		set
		{
			m_curveOffSetIndex = value;
		}
	}

	public int RealIndex
	{
		get
		{
			return m_curRealIndex;
		}
		set
		{
			m_curRealIndex = value;
		}
	}

	public float CenterOffSet
	{
		get
		{
			return m_dCurveCenterOffset;
		}
		set
		{
			m_dCurveCenterOffset = value;
		}
	}

	private void Awake()
	{
		mTrs = transform;
		OnAwake();
	}

	protected virtual void OnAwake()
	{
	}

	public bool IsInDrag()
	{
		DragRollScrollView component = GetComponent<DragRollScrollView>();
		if (component == null)
		{
			return false;
		}
		return component.Drag();
	}

	public void UpdateScollItem(float p1, float p2, float p3, int p4, int p5, float p6)
	{
		Vector3 zero = Vector3.zero;
		Vector3 one = Vector3.one;
		zero.x = p1;
		zero.y = p2;
		mTrs.localPosition = zero;
		SetItemDepth(p3, p4, p5);
		one.x = (one.y = p6);
		mTrs.localScale = one;
	}

	protected void SetItemDepth(float p1, int p2, float p3)
	{
		int siblingIndex = (int)(p1 * p3);
		transform.SetSiblingIndex(siblingIndex);
	}

	public virtual void SetSelectState(bool p1)
	{
	}
}
