using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

public class EnhanceItem : UIControllerBase
{
	private int curveOffSetIndex;

	private int curRealIndex;

	private float dCurveCenterOffset;

	private Transform mTrs;

	private CanvasGroup mCanvasGroup;

	public int CurveOffSetIndex
	{
		get
		{
			return curveOffSetIndex;
		}
		set
		{
			curveOffSetIndex = value;
		}
	}

	public int RealIndex
	{
		get
		{
			return curRealIndex;
		}
		set
		{
			curRealIndex = value;
		}
	}

	public float CenterOffSet
	{
		get
		{
			return dCurveCenterOffset;
		}
		set
		{
			dCurveCenterOffset = value;
		}
	}

	private void Awake()
	{
		mTrs = transform;
		mCanvasGroup = GetComponent<CanvasGroup>();
		OnAwake();
	}

	private void Start()
	{
		OnStart();
	}

	public void UpdateScrollViewItems(float p1, float p2, int p3, float p4, float p5, float p6)
	{
		Vector3 one = Vector3.one;
		Vector3 one2 = Vector3.one;
		one.x = p1;
		one.y = p5;
		mTrs.localPosition = one;
		SetItemDepth(p2, p3, p4);
		one2.x = (one2.y = p6);
		mTrs.localScale = one2;
	}

	public void SetAlpha(float p1)
	{
		if (mCanvasGroup != null)
		{
			mCanvasGroup.alpha = p1;
		}
	}

	protected virtual void OnClickEnhanceItem()
	{
		EnhanceScrollView.GetInstance.SetHorizontalTargetItemIndex(this);
	}

	public bool IsInDrag()
	{
		UDragEnhanceView component = GetComponent<UDragEnhanceView>();
		if (component == null)
		{
			return false;
		}
		return component.Drag();
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnAwake()
	{
	}

	protected virtual void SetItemDepth(float p1, int p2, float p3)
	{
		int siblingIndex = (int)(p1 * p3);
		transform.SetSiblingIndex(siblingIndex);
	}

	public virtual void SetSelectState(bool p1)
	{
	}
}
