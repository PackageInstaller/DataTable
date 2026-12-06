using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/ToggleCustom")]
public class UIToggleCustom : UIWidgetContainer
{
	public delegate bool Validate(bool choice);

	public static BetterList<UIToggleCustom> list = new BetterList<UIToggleCustom>();

	public int group;

	public GameObject[] activate;

	public GameObject[] deactivate;

	public bool startsActive;

	public bool optionCanBeNone;

	public List<EventDelegate> onChange = new List<EventDelegate>();

	public Validate validator;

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

	public static UIToggleCustom GetActiveToggle(int group)
	{
		for (int i = 0; i < list.size; i++)
		{
			UIToggleCustom uIToggleCustom = list[i];
			if (uIToggleCustom != null && uIToggleCustom.group == group && uIToggleCustom.mIsActive)
			{
				return uIToggleCustom;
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
			Set(startsActive);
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
					UIToggleCustom uIToggleCustom = list[num];
					if (uIToggleCustom != this && uIToggleCustom.group == group)
					{
						uIToggleCustom.Set(state: false);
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
			for (int i = 0; i < activate.Length; i++)
			{
				SetObjects(activate[i], state);
			}
			for (int j = 0; j < deactivate.Length; j++)
			{
				SetObjects(deactivate[j], !state);
			}
			mIsActive = state;
			if (notify)
			{
				if (EventDelegate.IsValid(onChange))
				{
					EventDelegate.Execute(onChange);
				}
				else if (eventReceiver != null && !string.IsNullOrEmpty(functionName))
				{
					eventReceiver.SendMessage(functionName, mIsActive, SendMessageOptions.DontRequireReceiver);
				}
			}
		}
	}

	private void SetObjects(GameObject go, bool state)
	{
		if (go != null)
		{
			NGUITools.SetActive(go, state);
		}
	}
}
