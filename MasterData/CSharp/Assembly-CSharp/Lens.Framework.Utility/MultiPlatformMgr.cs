using System;
using System.Collections.Generic;
using System.IO;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Framework.Utility;

public class MultiPlatformMgr
{
	private const string PcImageSuffix = "_pc";

	private const string MobileImageSuffix = "_mobile";

	private const string PsImageSuffix = "_ps";

	public static uint pc = 9u;

	public static uint mobile = 16u;

	public static EMultiPlatformNodeRuntimeCheckMode NodeRuntimeCheckMode = EMultiPlatformNodeRuntimeCheckMode.ReportOnEnable;

	public static float NodeRuntimeCheckInterval = 0.5f;

	private static EPlatform m_platform = EPlatform.None;

	private static bool m_isIos = false;

	private static bool m_iosInited;

	private static bool m_isApplyMultiCfg;

	private static float m_nextNodeRuntimeCheckTime;

	private static readonly HashSet<string> s_reportedNodeGuardViolations = new HashSet<string>();

	private static bool m_runtimeNodeValidationSessionActive;

	[NonSerialized]
	public static Dictionary<EPlatform, Vector2> Platform2GameViewSize = new Dictionary<EPlatform, Vector2>
	{
		{
			EPlatform.Standalone,
			new Vector2(2400f, 1350f)
		},
		{
			EPlatform.Mobile,
			new Vector2(1920f, 1080f)
		}
	};

	public static bool IsIos
	{
		get
		{
			if (!m_iosInited)
			{
				m_isIos = false;
				m_iosInited = true;
			}
			return m_isIos;
		}
		set
		{
			m_isIos = value;
			m_iosInited = true;
		}
	}

	public static EPlatform platform
	{
		get
		{
			if (m_platform != EPlatform.None)
			{
				return m_platform;
			}
			return m_platform = ((!AppConfigManager.IsMobilePlatformForUI) ? EPlatform.Standalone : EPlatform.Mobile);
		}
		set
		{
			if (value != m_platform)
			{
				m_platform = value;
				ExternalManager.DispatchEvent(EExternalEventType.RefreshMultiPlatform);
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

	public static string GetRuntimeImagePath(string path)
	{
		return GetRuntimeImagePath(path, platform);
	}

	public static string GetRuntimeImagePath(string path, EPlatform targetPlatform)
	{
		return path;
	}

	public static string GetRuntimeImageBasePath(string path)
	{
		return StripRuntimeImageSuffix(path);
	}

	public static string GetRuntimeImageVariantSuffixFromPath(string path)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
		if (string.IsNullOrEmpty(fileNameWithoutExtension))
		{
			return string.Empty;
		}
		return GetExistingRuntimeImageSuffix(fileNameWithoutExtension);
	}

	public static string GetRuntimeImageSuffix(EPlatform targetPlatform)
	{
		return targetPlatform switch
		{
			EPlatform.Standalone => "_pc", 
			EPlatform.Mobile => "_mobile", 
			EPlatform.PS5 => "_ps", 
			_ => string.Empty, 
		};
	}

	private static string StripRuntimeImageSuffix(string path)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
		if (string.IsNullOrEmpty(fileNameWithoutExtension))
		{
			return path;
		}
		string existingRuntimeImageSuffix = GetExistingRuntimeImageSuffix(fileNameWithoutExtension);
		if (string.IsNullOrEmpty(existingRuntimeImageSuffix))
		{
			return path;
		}
		int num = path.LastIndexOf('.');
		int num2 = ((num >= 0) ? path.LastIndexOf(existingRuntimeImageSuffix, num, StringComparison.Ordinal) : path.LastIndexOf(existingRuntimeImageSuffix, StringComparison.Ordinal));
		if (num2 < 0)
		{
			return path;
		}
		return path.Remove(num2, existingRuntimeImageSuffix.Length);
	}

	private static string GetExistingRuntimeImageSuffix(string fileName)
	{
		if (fileName.EndsWith("_pc", StringComparison.OrdinalIgnoreCase))
		{
			return "_pc";
		}
		if (fileName.EndsWith("_mobile", StringComparison.OrdinalIgnoreCase))
		{
			return "_mobile";
		}
		if (fileName.EndsWith("_ps", StringComparison.OrdinalIgnoreCase))
		{
			return "_ps";
		}
		return string.Empty;
	}

	private static void ResetRuntimeNodeValidationStateInternal()
	{
		m_nextNodeRuntimeCheckTime = 0f;
		s_reportedNodeGuardViolations.Clear();
	}

	private static bool EnsureRuntimeNodeValidationReady()
	{
		return false;
	}

	internal static void OnRuntimeNodeValidationDriverDestroyed()
	{
	}

	public static void UpdateRuntimeNodeValidation()
	{
	}

	public static void NotifyNodeGuardEnabled(MultiPlatformNodeRuntimeGuard guard)
	{
	}

	public static void ClearNodeGuardViolation(MultiPlatformNodeRuntimeGuard guard)
	{
	}

	private static void ValidateNodeGuardsByPolling()
	{
		MultiPlatformNodeRuntimeGuard[] array = Resources.FindObjectsOfTypeAll<MultiPlatformNodeRuntimeGuard>();
		HashSet<string> currentViolations = new HashSet<string>(StringComparer.Ordinal);
		MultiPlatformNodeRuntimeGuard[] array2 = array;
		foreach (MultiPlatformNodeRuntimeGuard multiPlatformNodeRuntimeGuard in array2)
		{
			if (IsRuntimeGuardValid(multiPlatformNodeRuntimeGuard) && multiPlatformNodeRuntimeGuard.IsViolationByActiveSelf(platform))
			{
				string nodeGuardViolationKey = GetNodeGuardViolationKey(multiPlatformNodeRuntimeGuard);
				currentViolations.Add(nodeGuardViolationKey);
				if (!s_reportedNodeGuardViolations.Contains(nodeGuardViolationKey))
				{
					TryReportNodeGuardViolation(multiPlatformNodeRuntimeGuard);
				}
			}
		}
		s_reportedNodeGuardViolations.RemoveWhere((string key) => !currentViolations.Contains(key));
		foreach (string item in currentViolations)
		{
			s_reportedNodeGuardViolations.Add(item);
		}
	}

	private static bool TryReportNodeGuardViolation(MultiPlatformNodeRuntimeGuard guard)
	{
		if (!IsRuntimeGuardValid(guard))
		{
			return false;
		}
		if (!guard.IsViolationByActiveSelf(platform))
		{
			return false;
		}
		string nodeGuardViolationKey = GetNodeGuardViolationKey(guard);
		if (s_reportedNodeGuardViolations.Contains(nodeGuardViolationKey))
		{
			return false;
		}
		s_reportedNodeGuardViolations.Add(nodeGuardViolationKey);
		Debug.LogError($"[MultiPlatform] 节点 '{guard.GetNodePath()}' 在平台 [{platform}] 下已配置为隐藏/不生效，但运行时被主动设为了 activeSelf=true。请检查相关代码或动画控制。", guard.gameObject);
		return true;
	}

	private static bool IsRuntimeGuardValid(MultiPlatformNodeRuntimeGuard guard)
	{
		if (guard == null)
		{
			return false;
		}
		if (guard.OwnerConfig == null)
		{
			return false;
		}
		if (!guard.gameObject.scene.IsValid())
		{
			return false;
		}
		return true;
	}

	private static string GetNodeGuardViolationKey(MultiPlatformNodeRuntimeGuard guard)
	{
		return $"{guard.GetInstanceID()}_{(int)platform}";
	}
}
