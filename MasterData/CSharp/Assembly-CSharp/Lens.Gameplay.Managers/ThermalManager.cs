using System;
using System.Collections.Concurrent;
using AzurEngine.Events;
using Lens.Framework.Core;

namespace Lens.Gameplay.Managers;

public class ThermalManager : SingletonMono<ThermalManager>
{
	private static bool _quitting;

	private readonly ConcurrentQueue<Action> _mainThreadQueue = new ConcurrentQueue<Action>();

	private ThermalStatus _latestStatus = ThermalStatus.Unknown;

	private bool _isSupported;

	public bool IsSupported => _isSupported;

	public ThermalStatus LatestStatus => _latestStatus;

	public ThermalStatus GetCurrentThermalStatus()
	{
		return ThermalStatus.Unknown;
	}

	public bool IsThrottlingRequired()
	{
		return GetCurrentThermalStatus() >= ThermalStatus.Severe;
	}

	public bool IsThrottlingRequiredCached()
	{
		return _latestStatus >= ThermalStatus.Severe;
	}

	public static ThermalLevel ToThermalLevel(ThermalStatus status)
	{
		if (status < ThermalStatus.Severe)
		{
			return ThermalLevel.Normal;
		}
		return ThermalLevel.Overheated;
	}

	protected override void Awake()
	{
		base.Awake();
		InitializePlatform();
	}

	private void Update()
	{
	}

	private void OnApplicationQuit()
	{
		_quitting = true;
	}

	protected override void OnDestroy()
	{
		if (SingletonMono<ThermalManager>.p_instance == this)
		{
			SingletonMono<ThermalManager>.p_instance = null;
		}
		base.OnDestroy();
	}

	private void InitializePlatform()
	{
	}
}
