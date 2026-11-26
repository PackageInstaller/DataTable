using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.HybridCLR;
using Framework.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using MJUnionSDK;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class ScreenAdapterManager : Singleton<ScreenAdapterManager>
{
	private const float SpecialFitThreshold = 1.7777778f;

	private Vector2Int m_lastResolution = Vector2Int.zero;

	private Rect m_lastSafeArea = Rect.zero;

	private bool m_useSpecialFitStrategy;

	private readonly HashSet<LSafeLayout> m_safeLayouts = new HashSet<LSafeLayout>();

	private readonly HashSet<LSafeLayout> m_pendingSafeLayouts = new HashSet<LSafeLayout>();

	private readonly List<LSafeLayout> m_refreshBuffer = new List<LSafeLayout>();

	private int m_refreshAllCount;

	private int m_lastRefreshAllFrame = -1;

	private int m_pendingSafeLayoutsDueFrame;

	private bool m_isUpdating;

	private static bool m_initCustomSafeArea;

	private static Vector2 m_customSafeAreaMargin;

	public bool Active { get; private set; }

	public override void Initialize(Options options = null)
	{
		if (!Active)
		{
			Active = true;
			UpdateSource.AddIndependentUpdate(Update, "ScreenAdapterManager.Update");
			m_refreshAllCount = 2;
			Update();
		}
	}

	public override void Update()
	{
		UpdateScreenStateAndLayouts();
	}

	private bool UpdateScreenStateAndLayouts()
	{
		if (!Active || m_isUpdating)
		{
			return false;
		}
		m_isUpdating = true;
		try
		{
			bool flag = false;
			Vector2Int vector2Int = new Vector2Int(Screen.width, Screen.height);
			Rect safeArea = UISafeAreaUtility.safeArea;
			if (vector2Int != m_lastResolution)
			{
				m_lastResolution = vector2Int;
				flag = true;
			}
			if (safeArea != m_lastSafeArea)
			{
				m_lastSafeArea = safeArea;
				flag = true;
			}
			if (flag)
			{
				_RefreshCanvasScaler();
				Canvas.ForceUpdateCanvases();
				m_refreshAllCount = 2;
			}
			if (m_refreshAllCount > 0)
			{
				if (!flag && m_lastRefreshAllFrame == Time.frameCount)
				{
					return false;
				}
				m_pendingSafeLayouts.Clear();
				RefreshSafeLayouts();
				m_refreshAllCount--;
				m_lastRefreshAllFrame = Time.frameCount;
				return true;
			}
			if (m_pendingSafeLayouts.Count == 0 || Time.frameCount < m_pendingSafeLayoutsDueFrame)
			{
				return false;
			}
			CopyLayoutsToRefreshBuffer(m_pendingSafeLayouts);
			m_pendingSafeLayouts.Clear();
			ApplyRefreshBuffer();
			return false;
		}
		finally
		{
			m_isUpdating = false;
		}
	}

	public void RegisterSafeLayout(LSafeLayout layout)
	{
		if (!(layout == null) && m_safeLayouts.Add(layout) && Active)
		{
			RefreshNewOrChangedLayout(layout);
		}
	}

	public void UnregisterSafeLayout(LSafeLayout layout)
	{
		m_safeLayouts.Remove(layout);
		m_pendingSafeLayouts.Remove(layout);
	}

	public void RequestSafeLayoutRefresh(LSafeLayout layout)
	{
		if (Active && !(layout == null) && m_safeLayouts.Contains(layout))
		{
			RefreshNewOrChangedLayout(layout);
		}
	}

	private void RefreshNewOrChangedLayout(LSafeLayout layout)
	{
		if (!UpdateScreenStateAndLayouts())
		{
			layout.RefreshFromScreenAdapter();
			m_pendingSafeLayouts.Add(layout);
			m_pendingSafeLayoutsDueFrame = Time.frameCount + 1;
		}
	}

	private void RefreshSafeLayouts()
	{
		CopyLayoutsToRefreshBuffer(m_safeLayouts);
		ApplyRefreshBuffer();
	}

	private void CopyLayoutsToRefreshBuffer(HashSet<LSafeLayout> source)
	{
		m_refreshBuffer.Clear();
		foreach (LSafeLayout item in source)
		{
			m_refreshBuffer.Add(item);
		}
	}

	private void ApplyRefreshBuffer()
	{
		try
		{
			for (int i = 0; i < m_refreshBuffer.Count; i++)
			{
				LSafeLayout lSafeLayout = m_refreshBuffer.get_Item(i);
				if (lSafeLayout != null && m_safeLayouts.Contains(lSafeLayout))
				{
					lSafeLayout.RefreshFromScreenAdapter();
				}
			}
		}
		finally
		{
			m_refreshBuffer.Clear();
		}
	}

	private void _RefreshCanvasScaler()
	{
		if ((float)Screen.width / (float)Screen.height < 1.7777778f)
		{
			_ApplySpecialFitStrategy();
		}
		else if (m_useSpecialFitStrategy)
		{
			_ResetReferenceResolution();
		}
	}

	[HybridCLRHotfix]
	private void _ApplySpecialFitStrategy()
	{
		Vector2 referenceResolution = _GetPlatformDefaultResolution();
		Rect safeArea = UISafeAreaUtility.safeArea;
		float num = Mathf.Max(safeArea.min.x, (float)Screen.width - safeArea.max.x);
		float num2 = ((float)Screen.width - 2f * num) / (float)Screen.width;
		referenceResolution.x /= num2;
		_ApplyReferenceResolution(referenceResolution);
		m_useSpecialFitStrategy = true;
	}

	private void _ResetReferenceResolution()
	{
		_ApplyReferenceResolution(_GetPlatformDefaultResolution());
		m_useSpecialFitStrategy = false;
	}

	private Vector2 _GetPlatformDefaultResolution()
	{
		EPlatform platform = MultiPlatformMgr.platform;
		if (!MultiPlatformMgr.Platform2GameViewSize.TryGetValue(platform, out var value))
		{
			return Vector2.zero;
		}
		return value;
	}

	private void _ApplyReferenceResolution(Vector2 referenceResolution)
	{
		UIManager.recorder.canvasScaler.referenceResolution = referenceResolution;
	}

	public static Vector2 GetCustomSafeAreaMargin()
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			return Vector2.zero;
		}
		if (!m_initCustomSafeArea)
		{
			MJSDKDeviceInfo deviceInfo = MJSDKManager.GetDeviceInfo();
			if (deviceInfo == null || string.IsNullOrEmpty(deviceInfo.device_model))
			{
				return Vector2.zero;
			}
			m_customSafeAreaMargin = Vector2.zero;
			m_initCustomSafeArea = true;
			string device_model = deviceInfo.device_model;
			foreach (KeyValuePair<int, TDMobileVersionAdaptation> item in TDBaseTable<TDMobileVersionAdaptationTable, TDMobileVersionAdaptation, int>.GetInstance())
			{
				if (item.Value.deviceName == device_model)
				{
					m_customSafeAreaMargin = new Vector2(item.Value.rangex, item.Value.range);
					break;
				}
			}
		}
		return m_customSafeAreaMargin;
	}
}
