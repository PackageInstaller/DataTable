using System;
using System.Diagnostics;
using UnityEngine;

namespace Azur.Perf;

public class RuntimePerf
{
	private static RuntimePerf s_instance;

	public Action<MemoryLevelEvent> memoryLevelChanged;

	public Action<MemoryUsageEvent> memoryUsageChanged;

	private bool m_memoryLevelSimulation;

	private MemoryLevel m_memoryLevel;

	private MemoryUsage m_memoryUsage;

	public static RuntimePerf instance => s_instance ?? (s_instance = new RuntimePerf());

	public static MemoryLevel memoryLevel => instance.m_memoryLevel;

	public static MemoryUsage memoryUsage => instance.m_memoryUsage;

	public static Platform platform
	{
		get
		{
			switch (Application.platform)
			{
			case RuntimePlatform.WindowsPlayer:
			case RuntimePlatform.WindowsEditor:
				return Platform.Standalone;
			case RuntimePlatform.IPhonePlayer:
			case RuntimePlatform.Android:
				return Platform.Mobile;
			case RuntimePlatform.PS4:
			case RuntimePlatform.XboxOne:
			case RuntimePlatform.PS5:
				return Platform.Console;
			default:
				return Platform.Unknown;
			}
		}
	}

	public static OperatingSystem operatingSystem
	{
		get
		{
			switch (Application.platform)
			{
			case RuntimePlatform.WindowsPlayer:
			case RuntimePlatform.WindowsEditor:
				return OperatingSystem.Windows;
			case RuntimePlatform.Android:
				return OperatingSystem.Android;
			case RuntimePlatform.IPhonePlayer:
				return OperatingSystem.iOS;
			default:
				return OperatingSystem.Unknown;
			}
		}
	}

	public static int systemMemorySize => SystemInfo.systemMemorySize;

	public static int graphicsMemorySize => SystemInfo.graphicsMemorySize;

	public static int virtualMemorySize => (int)(Process.GetCurrentProcess().VirtualMemorySize64 >> 10);

	public static int privateMemorySize => (int)(Process.GetCurrentProcess().PrivateMemorySize64 >> 10);

	public static bool isDevelopment => false;

	private RuntimePerf()
	{
		RefreshRuntimeMemoryInfo();
		m_memoryUsage = MemoryUsage.Unknown;
		Application.lowMemory += OnLowMemory;
		Application.memoryUsageChanged += OnMemoryUsageChanged;
	}

	~RuntimePerf()
	{
		Application.lowMemory -= OnLowMemory;
		Application.memoryUsageChanged -= OnMemoryUsageChanged;
	}

	private void RefreshRuntimeMemoryInfo()
	{
		if (!m_memoryLevelSimulation)
		{
			m_memoryLevel = GetCurrentLevel();
		}
	}

	private MemoryLevel GetCurrentLevel()
	{
		if (systemMemorySize > 30720)
		{
			return MemoryLevel.ExtremelyHigh;
		}
		if (systemMemorySize <= 4096)
		{
			return MemoryLevel.ExtremelyLow;
		}
		if (systemMemorySize <= 6144)
		{
			return MemoryLevel.Low;
		}
		if (systemMemorySize <= 8192)
		{
			if (platform == Platform.Standalone)
			{
				return MemoryLevel.High;
			}
			return MemoryLevel.Medium;
		}
		return MemoryLevel.High;
	}

	public void SimulateMemoryLevel(MemoryLevel level, bool notifyEventForce)
	{
		m_memoryLevelSimulation = true;
		if ((m_memoryLevel != level) | notifyEventForce)
		{
			MemoryLevel preLevel = m_memoryLevel;
			m_memoryLevel = level;
			memoryLevelChanged?.Invoke(new MemoryLevelEvent(level, preLevel));
		}
	}

	public void StopSimulateMemoryLevel(bool notifyEventForce)
	{
		m_memoryLevelSimulation = false;
		MemoryLevel currentLevel = GetCurrentLevel();
		if ((m_memoryLevel != currentLevel) | notifyEventForce)
		{
			MemoryLevel preLevel = m_memoryLevel;
			m_memoryLevel = currentLevel;
			memoryLevelChanged?.Invoke(new MemoryLevelEvent(currentLevel, preLevel));
		}
	}

	private void OnLowMemory()
	{
		MemoryUsage preUsage = m_memoryUsage;
		m_memoryUsage = MemoryUsage.Fatal;
		memoryUsageChanged?.Invoke(new MemoryUsageEvent((float)virtualMemorySize / (float)systemMemorySize, m_memoryUsage, preUsage));
	}

	private void OnMemoryUsageChanged(in ApplicationMemoryUsageChange usage)
	{
		MemoryUsage memoryUsage = MemoryUsage.Unknown;
		switch (usage.memoryUsage)
		{
		case ApplicationMemoryUsage.Low:
			memoryUsage = MemoryUsage.Low;
			break;
		case ApplicationMemoryUsage.Medium:
			memoryUsage = MemoryUsage.Medium;
			break;
		case ApplicationMemoryUsage.High:
			memoryUsage = MemoryUsage.High;
			break;
		case ApplicationMemoryUsage.Critical:
			memoryUsage = MemoryUsage.Critical;
			break;
		}
		if (memoryUsage != m_memoryUsage)
		{
			MemoryUsage preUsage = m_memoryUsage;
			m_memoryUsage = memoryUsage;
			memoryUsageChanged?.Invoke(new MemoryUsageEvent((float)virtualMemorySize / (float)systemMemorySize, m_memoryUsage, preUsage));
		}
	}
}
