using System;
using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Toggle")]
public class UIToggle : UIWidgetContainer
{
	public delegate bool Validate(bool choice);

	public static BetterList<UIToggle> list = new BetterList<UIToggle>();

	public static UIToggle current;

	public int group;

	public UIWidget activeSprite;

	public bool invertSpriteState;

	public Animation activeAnimation;

	public Animator animator;

	public UITweener tween;

	public bool startsActive;

	public bool instantTween;

	public bool optionCanBeNone;

	public List<EventDelegate> onChange = new List<EventDelegate>();

	public Validate validator;

	[HideInInspector]
	[SerializeField]
	private UISprite checkSprite;

	[HideInInspector]
	[SerializeField]
	private Animation checkAnimation;

	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	[HideInInspector]
	[SerializeField]
	private string functionName = "OnActivate";

	[HideInInspector]
	[SerializeField]
	private bool startsChecked;

	private bool mIsActive = true;

	private bool mStarted;

	public bool value
	{
		get
		{
			if (!mStarted)
			{
				return startsActive;
			}
			return mIsActive;
		}
		set
		{
			if (!mStarted)
			{
				startsActive = value;
			}
			else if (((group == 0) | value) || optionCanBeNone || !mStarted)
			{
				Set(value);
			}
		}
	}

	public bool isColliderEnabled
	{
		get
		{
			Collider component = GetComponent<Collider>();
			if (component != null)
			{
				return component.enabled;
			}
			Collider2D component2 = GetComponent<Collider2D>();
			if (component2 != null)
			{
				return component2.enabled;
			}
			return false;
		}
	}

	[Obsolete("Use 'value' instead")]
	public bool isChecked
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
		}
	}

	public static UIToggle GetActiveToggle(int group)
	{
		for (int i = 0; i < list.size; i++)
		{
			UIToggle uIToggle = list.buffer[i];
			if (uIToggle != null && uIToggle.group == group && uIToggle.mIsActive)
			{
				return uIToggle;
			}
		}
		return null;
	}

	private void OnEnable()
	{
		list.Add(this);
	}

	private void OnDisable()
	{
		list.Remove(this);
	}

	public void Start()
	{
		if (mStarted)
		{
			return;
		}
		if (startsChecked)
		{
			startsChecked = false;
			startsActive = true;
		}
		if (!Application.isPlaying)
		{
			if (checkSprite != null && activeSprite == null)
			{
				activeSprite = checkSprite;
				checkSprite = null;
			}
			if (checkAnimation != null && activeAnimation == null)
			{
				activeAnimation = checkAnimation;
				checkAnimation = null;
			}
			if (Application.isPlaying && activeSprite != null)
			{
				UIWidget uIWidget = activeSprite;
				float alpha;
				if (invertSpriteState)
				{
					alpha = (startsActive ? 0f : 1f);
				}
				else
				{
					alpha = (startsActive ? 1f : 0f);
				}
				uIWidget.alpha = alpha;
			}
			if (EventDelegate.IsValid(onChange))
			{
				eventReceiver = null;
				functionName = null;
			}
		}
		else
		{
			mIsActive = !startsActive;
			mStarted = true;
			bool flag = instantTween;
			instantTween = true;
			Set(startsActive);
			instantTween = flag;
		}
	}

	private void OnClick()
	{
		if (enabled && isColliderEnabled && UICamera.currentTouchID != -2)
		{
			value = !value;
		}
	}

	public void Set(bool state, bool notify = true)
	{
		if (validator != null && !validator(state))
		{
			return;
		}
		if (!mStarted)
		{
			mIsActive = state;
			startsActive = state;
			if (activeSprite != null)
			{
				UIWidget uIWidget = activeSprite;
				float alpha;
				if (invertSpriteState)
				{
					alpha = (state ? 0f : 1f);
				}
				else
				{
					alpha = (state ? 1f : 0f);
				}
				uIWidget.alpha = alpha;
			}
		}
		else
		{
			if (mIsActive == state)
			{
				return;
			}
			if ((group != 0) & state)
			{
				int num = 0;
				int size = list.size;
				while (num < size)
				{
					UIToggle uIToggle = list.buffer[num];
					if (uIToggle != this && uIToggle.group == group)
					{
						uIToggle.Set(state: false);
					}
					if (list.size != size)
					{
						size = list.size;
						num = 0;
					}
					else
					{
						num++;
					}
				}
			}
			mIsActive = state;
			if (activeSprite != null)
			{
				if (instantTween || !NGUITools.GetActive(this))
				{
					UIWidget uIWidget2 = activeSprite;
					float alpha2;
					if (invertSpriteState)
					{
						alpha2 = (mIsActive ? 0f : 1f);
					}
					else
					{
						alpha2 = (mIsActive ? 1f : 0f);
					}
					uIWidget2.alpha = alpha2;
				}
				else
				{
					GameObject go = activeSprite.gameObject;
					float alpha3;
					if (invertSpriteState)
					{
						alpha3 = (mIsActive ? 0f : 1f);
					}
					else
					{
						alpha3 = (mIsActive ? 1f : 0f);
					}
					TweenAlpha.Begin(go, 0.15f, alpha3);
				}
			}
			if (notify && current == null)
			{
				UIToggle uIToggle2 = current;
				current = this;
				if (EventDelegate.IsValid(onChange))
				{
					EventDelegate.Execute(onChange);
				}
				else if (eventReceiver != null && !string.IsNullOrEmpty(functionName))
				{
					eventReceiver.SendMessage(functionName, mIsActive, SendMessageOptions.DontRequireReceiver);
				}
				current = uIToggle2;
			}
			if (animator != null)
			{
				ActiveAnimation activeAnimation = ActiveAnimation.Play(animator, null, state ? Direction.Forward : Direction.Reverse, EnableCondition.IgnoreDisabledState, DisableCondition.DoNotDisable);
				if (activeAnimation != null && (instantTween || !NGUITools.GetActive(this)))
				{
					activeAnimation.Finish();
				}
			}
			if (this.activeAnimation != null)
			{
				ActiveAnimation activeAnimation2 = ActiveAnimation.Play(this.activeAnimation, null, state ? Direction.Forward : Direction.Reverse, EnableCondition.IgnoreDisabledState, DisableCondition.DoNotDisable);
				if (activeAnimation2 != null && (instantTween || !NGUITools.GetActive(this)))
				{
					activeAnimation2.Finish();
				}
			}
			if (!(tween != null))
			{
				return;
			}
			bool active = NGUITools.GetActive(this);
			tween.Play(state);
			if (instantTween || !active)
			{
				tween.tweenFactor = (state ? 1f : 0f);
			}
			if (tween.tweenGroup == 0)
			{
				return;
			}
			UITweener[] componentsInChildren = gameObject.GetComponentsInChildren<UITweener>(includeInactive: true);
			int i = 0;
			for (int num2 = componentsInChildren.Length; i < num2; i++)
			{
				UITweener uITweener = componentsInChildren[i];
				if (uITweener != tween && uITweener.tweenGroup == tween.tweenGroup)
				{
					uITweener.Play(state);
					if (instantTween || !active)
					{
						uITweener.tweenFactor = (state ? 1f : 0f);
					}
				}
			}
		}
	}
}
