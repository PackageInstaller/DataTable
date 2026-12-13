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

	public void UpdateScollItem(float _1, float _1, float _1, int _1, int _1, float _1)
	{
		Vector3 zero = Vector3.zero;
		Vector3 one = Vector3.one;
		zero.x = _1;
		zero.y = _1;
		mTrs.localPosition = zero;
		SetItemDepth(_1, _1, _1);
		one.x = (one.y = _1);
		mTrs.localScale = one;
	}

	protected void SetItemDepth(float _1, int _1, float _1)
	{
		int siblingIndex = (int)(_1 * _1);
		transform.SetSiblingIndex(siblingIndex);
	}

	public virtual void SetSelectState(bool _1)
	{
	}
}
