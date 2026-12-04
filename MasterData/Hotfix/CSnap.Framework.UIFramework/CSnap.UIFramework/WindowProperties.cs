using System;
using UnityEngine;

namespace CSnap.UIFramework;

[Serializable]
public class WindowProperties : IWindowProperties, IScreenProperties
{
	[SerializeField]
	protected bool hideOnForegroundLost = true;

	[SerializeField]
	protected WindowPriority windowQueuePriority;

	[SerializeField]
	protected bool isPopup;

	[SerializeField]
	protected bool isUnique;

	[SerializeField]
	protected bool skipCloseEnStack;

	[SerializeField]
	private bool ignoreRaycasts;

	[SerializeField]
	protected bool alwaysPlayAnim;

	protected IParameterData data;

	public bool IgnoreRaycasts
	{
		get
		{
			return ignoreRaycasts;
		}
		set
		{
			ignoreRaycasts = value;
		}
	}

	public WindowPriority WindowQueuePriority
	{
		get
		{
			return windowQueuePriority;
		}
		set
		{
			windowQueuePriority = value;
		}
	}

	public bool HideOnForegroundLost
	{
		get
		{
			return hideOnForegroundLost;
		}
		set
		{
			hideOnForegroundLost = value;
		}
	}

	public bool SuppressPrefabProperties { get; set; }

	public bool IsPopup
	{
		get
		{
			return isPopup;
		}
		set
		{
			isPopup = value;
		}
	}

	public bool IsUnique
	{
		get
		{
			return isUnique;
		}
		set
		{
			isUnique = value;
		}
	}

	public bool AlwaysPlayAnim
	{
		get
		{
			return alwaysPlayAnim;
		}
		set
		{
			alwaysPlayAnim = value;
		}
	}

	public bool SkipCloseEnStack
	{
		get
		{
			return skipCloseEnStack;
		}
		set
		{
			skipCloseEnStack = value;
		}
	}

	public IParameterData Data
	{
		get
		{
			return data;
		}
		set
		{
			data = value;
		}
	}

	public WindowProperties()
	{
		hideOnForegroundLost = true;
		windowQueuePriority = WindowPriority.ForceForeground;
		isPopup = false;
		isUnique = false;
	}

	public WindowProperties(WindowPriority priority, bool hideOnForegroundLost = false, bool popup = false, bool unique = false, bool skipCloseEnStack = false, bool alwaysPlay = false, IParameterData param = null)
	{
		SuppressPrefabProperties = true;
		WindowQueuePriority = priority;
		HideOnForegroundLost = hideOnForegroundLost;
		IsPopup = popup;
		AlwaysPlayAnim = alwaysPlay;
		Data = param;
		isUnique = unique;
		SkipCloseEnStack = skipCloseEnStack;
	}

	public WindowProperties(bool suppressPrefabProperties = false)
	{
		WindowQueuePriority = WindowPriority.ForceForeground;
		HideOnForegroundLost = false;
		SuppressPrefabProperties = suppressPrefabProperties;
	}

	public WindowProperties(WindowPriority priority, bool hideOnForegroundLost = false, bool suppressPrefabProperties = false)
	{
		WindowQueuePriority = priority;
		HideOnForegroundLost = hideOnForegroundLost;
		SuppressPrefabProperties = suppressPrefabProperties;
	}
}
