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

	public void UpdateScrollViewItems(float _1, float _1, int _1, float _1, float _1, float _1)
	{
		Vector3 one = Vector3.one;
		Vector3 one2 = Vector3.one;
		one.x = _1;
		one.y = _1;
		mTrs.localPosition = one;
		SetItemDepth(_1, _1, _1);
		one2.x = (one2.y = _1);
		mTrs.localScale = one2;
	}

	public void SetAlpha(float _1)
	{
		if (mCanvasGroup != null)
		{
			mCanvasGroup.alpha = _1;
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

	protected virtual void SetItemDepth(float _1, int _1, float _1)
	{
		int siblingIndex = (int)(_1 * _1);
		transform.SetSiblingIndex(siblingIndex);
	}

	public virtual void SetSelectState(bool _1)
	{
	}
}
