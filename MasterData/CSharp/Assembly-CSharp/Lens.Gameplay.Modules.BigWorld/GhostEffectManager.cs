using System.Collections.Generic;
using Gameplay.Utility;
using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Profiling;

namespace Lens.Gameplay.Modules.BigWorld;

public class GhostEffectManager : Singleton<GhostEffectManager>
{
	private bool m_acceptingGhosts;

	private static bool s_diagnosticLoggingEnabled;

	private static float s_nextDiagnosticTime;

	private List<GhostEffect.GhostData> m_ghostsPool = new List<GhostEffect.GhostData>();

	public const int countLimit = 30;

	public static int usingCount = 0;

	private static float s_fPoolTime = 30f;

	public static Transform parent { get; private set; }

	public static bool acceptingGhosts
	{
		get
		{
			if (Singleton<GhostEffectManager>.p_instance != null)
			{
				return Singleton<GhostEffectManager>.p_instance.m_acceptingGhosts;
			}
			return false;
		}
	}

	public static bool diagnosticLoggingEnabled
	{
		get
		{
			return s_diagnosticLoggingEnabled;
		}
		set
		{
			if (s_diagnosticLoggingEnabled != value)
			{
				s_diagnosticLoggingEnabled = value;
				s_nextDiagnosticTime = Time.unscaledTime + 5f;
				ReportDiagnostics("Enabled");
			}
		}
	}

	public static int freeCount => Singleton<GhostEffectManager>.p_instance?.m_ghostsPool.Count ?? 0;

	public static void ReportDiagnostics(string reason)
	{
		if (!s_diagnosticLoggingEnabled)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		long num3 = 0L;
		if (Singleton<GhostEffectManager>.p_instance == null)
		{
			return;
		}
		foreach (GhostEffect.GhostData item in Singleton<GhostEffectManager>.p_instance.m_ghostsPool)
		{
			if (item.filter != null && item.filter.sharedMesh != null)
			{
				num++;
				num3 += Profiler.GetRuntimeMemorySizeLong(item.filter.sharedMesh);
			}
			if (item.combine == null)
			{
				continue;
			}
			CombineInstance[] combine = item.combine;
			for (int i = 0; i < combine.Length; i++)
			{
				CombineInstance combineInstance = combine[i];
				if (!(combineInstance.mesh == null))
				{
					num2++;
					num3 += Profiler.GetRuntimeMemorySizeLong(combineInstance.mesh);
				}
			}
		}
	}

	public override void Initialize(Options options = null)
	{
		parent = new GameObject("[GhostEffectManager]").transform;
		parent.gameObject.SetActive(value: false);
		m_acceptingGhosts = true;
	}

	public override void EnterGame()
	{
		base.EnterGame();
		m_acceptingGhosts = true;
		ReportDiagnostics("EnterGame");
	}

	public override void LateUpdate()
	{
		using (new ProfilerScopeName("GhostEffectManager::LateUpdate"))
		{
			base.LateUpdate();
			for (int num = m_ghostsPool.Count - 1; num >= 0; num--)
			{
				if (Macro.isLoadingSceneClearPool || Time.time > m_ghostsPool.get_Item(num).poolTime + s_fPoolTime)
				{
					GhostEffect._RealDestroyGhost(m_ghostsPool.get_Item(num));
					m_ghostsPool.RemoveAt(num);
				}
			}
			if (s_diagnosticLoggingEnabled && Time.unscaledTime >= s_nextDiagnosticTime)
			{
				s_nextDiagnosticTime = Time.unscaledTime + 5f;
				ReportDiagnostics("LateUpdate");
			}
		}
	}

	public void ManualGC()
	{
		bool isLoadingSceneClearPool = Macro.isLoadingSceneClearPool;
		Macro.isLoadingSceneClearPool = true;
		Singleton<GhostEffectManager>.p_instance?.Update();
		Singleton<GhostEffectManager>.p_instance?.LateUpdate();
		Macro.isLoadingSceneClearPool = isLoadingSceneClearPool;
	}

	public override void ExitGame()
	{
		base.ExitGame();
		m_acceptingGhosts = false;
		ReportDiagnostics("ExitGameBeforeClear");
		ClearAll();
		ReportDiagnostics("ExitGameAfterClear");
	}

	public override void Dispose()
	{
		m_acceptingGhosts = false;
		ReportDiagnostics("DisposeBeforeClear");
		ClearAll();
		ReportDiagnostics("DisposeAfterClear");
		if (parent != null)
		{
			ExternalManager.Destroy(parent.gameObject);
		}
		parent = null;
		Singleton<GhostEffectManager>.p_instance = null;
	}

	public static void ClearAll()
	{
		if (Singleton<GhostEffectManager>.p_instance != null)
		{
			for (int num = Singleton<GhostEffectManager>.p_instance.m_ghostsPool.Count - 1; num >= 0; num--)
			{
				GhostEffect._RealDestroyGhost(Singleton<GhostEffectManager>.p_instance.m_ghostsPool.get_Item(num));
			}
			Singleton<GhostEffectManager>.p_instance.m_ghostsPool.Clear();
		}
	}

	public static bool CheckCountLimit()
	{
		int num;
		if (acceptingGhosts)
		{
			num = ((usingCount + freeCount < 30) ? 1 : 0);
			if (num != 0)
			{
				goto IL_0049;
			}
		}
		else
		{
			num = 0;
		}
		if (s_diagnosticLoggingEnabled && Time.unscaledTime >= s_nextDiagnosticTime)
		{
			s_nextDiagnosticTime = Time.unscaledTime + 5f;
			ReportDiagnostics("CreateBlocked");
		}
		goto IL_0049;
		IL_0049:
		return (byte)num != 0;
	}

	public static GhostEffect.GhostData Get()
	{
		GhostEffect.GhostData ghostData = null;
		if (acceptingGhosts && Singleton<GhostEffectManager>.p_instance.m_ghostsPool.Count > 0)
		{
			int index = Singleton<GhostEffectManager>.p_instance.m_ghostsPool.Count - 1;
			ghostData = Singleton<GhostEffectManager>.p_instance.m_ghostsPool.get_Item(index);
			Singleton<GhostEffectManager>.p_instance.m_ghostsPool.RemoveAt(index);
			ghostData.root.transform.SetParent(null);
		}
		return ghostData;
	}

	public static void Free(GhostEffect.GhostData data)
	{
		if (!acceptingGhosts || parent == null)
		{
			_ = s_diagnosticLoggingEnabled;
			GhostEffect._RealDestroyGhost(data);
			ReportDiagnostics("DirectDestroyPoolClosed");
		}
		else
		{
			data.poolTime = Time.time;
			data.root.SetActive(value: false);
			data.root.transform.SetParent(parent);
			Singleton<GhostEffectManager>.p_instance.m_ghostsPool.Add(data);
		}
	}
}
