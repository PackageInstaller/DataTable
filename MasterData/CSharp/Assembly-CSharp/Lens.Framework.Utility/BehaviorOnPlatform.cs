using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Framework.Utility;

[Obsolete]
public class BehaviorOnPlatform : MonoBehaviour
{
	private static EPlatform m_platform;

	private static Action m_platFormChanged;

	public List<PlatformBev> bevs = new List<PlatformBev>();

	public static EPlatform platform
	{
		get
		{
			if (m_platform == EPlatform.None)
			{
				if (new List<EAppPlatform>
				{
					EAppPlatform.Android,
					EAppPlatform.Harmony
				}.Contains(AppConfigManager.UIPlatform))
				{
					m_platform = EPlatform.Android;
				}
				else if (AppConfigManager.UIPlatform == EAppPlatform.IOS)
				{
					m_platform = EPlatform.iOS;
				}
				else if (AppConfigManager.UIPlatform == EAppPlatform.PS5)
				{
					m_platform = EPlatform.PS5;
				}
				else if (AppConfigManager.UIPlatform == EAppPlatform.Standalone)
				{
					m_platform = EPlatform.Standalone;
				}
			}
			return m_platform;
		}
		set
		{
			if (value != m_platform)
			{
				m_platform = value;
				m_platFormChanged?.Invoke();
			}
		}
	}

	public static int platformInt
	{
		get
		{
			return (int)platform;
		}
		set
		{
			platform = (EPlatform)value;
		}
	}

	public void Execute()
	{
		foreach (PlatformBev bev in bevs)
		{
			if ((bool)bev.gameObject)
			{
				bev.Refresh(platform);
			}
		}
	}

	public void ActiveExecute(EPlatform targetPlatform)
	{
		foreach (PlatformBev bev in bevs)
		{
			if ((bool)bev.gameObject)
			{
				bev.Refresh(targetPlatform);
			}
		}
	}

	public bool ActiveExecuteWithCb(EPlatform targetPlatform)
	{
		int num = 0;
		foreach (PlatformBev bev in bevs)
		{
			if ((bool)bev.gameObject)
			{
				bev.Refresh(targetPlatform);
				num++;
			}
		}
		return num > 0;
	}

	private void OnEnable()
	{
		m_platFormChanged = (Action)Delegate.Combine(m_platFormChanged, new Action(Execute));
		Execute();
	}

	private void OnDisable()
	{
		m_platFormChanged = (Action)Delegate.Remove(m_platFormChanged, new Action(Execute));
	}
}
