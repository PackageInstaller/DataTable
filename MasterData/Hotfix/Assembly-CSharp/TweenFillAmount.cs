using UnityEngine;

[RequireComponent(typeof(UIBasicSprite))]
[AddComponentMenu("NGUI/Tween/Tween Fill Amount")]
public class TweenFillAmount : UITweener
{
	[Range(0f, 1f)]
	public float from = 1f;

	[Range(0f, 1f)]
	public float to = 1f;

	private bool mCached;

	private UIBasicSprite mBasic;

	public float value
	{
		get
		{
			if (!mCached)
			{
				Cache();
			}
			if (!(mBasic != null))
			{
				return 1f;
			}
			return mBasic.fillAmount;
		}
		set
		{
			if (!mCached)
			{
				Cache();
			}
			if (mBasic != null)
			{
				mBasic.fillAmount = value;
			}
		}
	}

	private void Cache()
	{
		mCached = true;
		mBasic = GetComponent<UIBasicSprite>();
	}

	protected override void OnUpdate(float factor, bool isFinished)
	{
		value = Mathf.Lerp(from, to, factor);
	}

	public override void SetStartToCurrentValue()
	{
		from = value;
	}

	public override void SetEndToCurrentValue()
	{
		to = value;
	}
}
