using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Core.Play;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.UI;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public class HUDDispatcher : BasePlay<EHUDEvent>
{
	private readonly List<HUDDriver> m_Drivers = new List<HUDDriver>
	{
		new HUDVisibilityDriver(),
		new HUDAttachmentDriver(),
		new HUDTargetingDriver()
	};

	private bool m_IsTicking;

	[SerializeField]
	private HUDDispatchContext m_Context = new HUDDispatchContext();

	private Transform m_Root;

	private static readonly ProfilerMarker kOnAfterLateUpdateMarker = new ProfilerMarker("HUDDispatcher.OnAfterLateUpdate");

	private const uint kInvalidContainerId = 0u;

	private uint m_NextContainerId = 1u;

	public static HUDDispatcher Instance { get; private set; }

	public IReadOnlyList<HUDDriver> Drivers => m_Drivers;

	private Dictionary<uint, IHUDContainer> m_Containers { get; } = new Dictionary<uint, IHUDContainer>(256);

	public IReadOnlyDictionary<uint, IHUDContainer> Containers => m_Containers;

	public HUDDispatchContext Context => m_Context;

	public IReadOnlyDictionary<string, (int active, int pooled)> GetResourcePoolStats()
	{
		return m_Context.Resources?.GetPoolStats();
	}

	public void ClearResourcePool()
	{
		m_Context.Resources?.ClearPool();
	}

	private static void LogDispatchException(string _phase, object _source, Exception _exception, IHUDContainer _container = null)
	{
		Type type = _source.GetType();
		string text = ((type.DeclaringType != null) ? (type.DeclaringType.Name + "." + type.Name) : type.Name);
		string text2 = ((_container != null) ? $" on {_container}" : string.Empty);
		Debug.LogError("[HUDDispatcher] " + _phase + " " + text + " failed" + text2);
		Debug.LogException(_exception);
	}

	internal override void Create()
	{
		base.Create();
		m_NextContainerId = 1u;
		HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
		if (hudBlock == null)
		{
			Debug.LogError("[HUDDispatcher] Create failed: HudBlock not found");
			return;
		}
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			Debug.LogError("[HUDDispatcher] Create failed: Main camera not found");
			return;
		}
		Instance = this;
		GameObject gameObject = new GameObject("HUDDispatcher");
		gameObject.transform.SetParent(hudBlock.transform, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		m_Root = gameObject.transform;
		m_Context.Initialize(m_Root, new HUDResources(m_Root));
		m_Context.SetCamera(mainCamera);
		for (int i = 0; i < m_Drivers.Count; i++)
		{
			HUDDriver hUDDriver = m_Drivers.get_Item(i);
			if (hUDDriver is IDriverGlobalHook driverGlobalHook)
			{
				try
				{
					driverGlobalHook.OnDispatcherCreated(m_Context);
				}
				catch (Exception exception)
				{
					LogDispatchException("OnDispatcherCreated", hUDDriver, exception);
				}
			}
		}
		UpdateSource.AddAfterLateUpdateEventHandler(OnAfterLateUpdate, "HUDDispatcher");
	}

	internal override void Dispose()
	{
		UpdateSource.RemoveAfterLateUpdateEventHandler(OnAfterLateUpdate);
		foreach (IHUDContainer value in m_Containers.Values)
		{
			DisposeContainer(value);
		}
		m_Containers.Clear();
		for (int i = 0; i < m_Drivers.Count; i++)
		{
			HUDDriver hUDDriver = m_Drivers.get_Item(i);
			if (hUDDriver is IDriverGlobalHook driverGlobalHook)
			{
				try
				{
					driverGlobalHook.OnDispatcherDisposing(m_Context);
				}
				catch (Exception exception)
				{
					LogDispatchException("OnDispatcherDisposing", hUDDriver, exception);
				}
			}
		}
		m_Context.Clear();
		if (m_Root != null)
		{
			UnityEngine.Object.Destroy(m_Root.gameObject);
			m_Root = null;
		}
		Instance = null;
		base.Dispose();
	}

	public void SetVisible(bool _active)
	{
		m_Root.gameObject.SetActive(_active);
	}

	public bool Register(IHUDContainer _container)
	{
		if (m_IsTicking)
		{
			Debug.LogError(string.Format("[{0}] Register is not allowed during HUD tick {1}", "HUDDispatcher", _container));
			return false;
		}
		if (_container.m_ContainerId != 0)
		{
			Debug.LogError(string.Format("[{0}] Register failed {1} | ID {2} already registered", "HUDDispatcher", _container, _container.m_ContainerId));
			return false;
		}
		uint nextContainerId = m_NextContainerId;
		if (!m_Containers.TryAdd(nextContainerId, _container))
		{
			Debug.LogError(string.Format("[{0}] Register failed {1} | ID {2} already exists", "HUDDispatcher", _container, nextContainerId));
			return false;
		}
		_container.m_ContainerId = nextContainerId;
		_container.m_HUDContext = m_Context;
		HUDDispatchContext context = Context;
		for (int i = 0; i < m_Drivers.Count; i++)
		{
			HUDDriver hUDDriver = m_Drivers.get_Item(i);
			try
			{
				hUDDriver.Initialize(context, _container);
			}
			catch (Exception exception)
			{
				LogDispatchException("Initialize", hUDDriver, exception, _container);
			}
		}
		m_NextContainerId++;
		return true;
	}

	public bool Unregister(IHUDContainer _container)
	{
		if (m_IsTicking)
		{
			Debug.LogError(string.Format("[{0}] Unregister is not allowed during HUD tick {1}", "HUDDispatcher", _container));
			return false;
		}
		if (_container.m_ContainerId == 0)
		{
			Debug.LogError(string.Format("[{0}] Unregister failed {1} | ID {2} already unregistered", "HUDDispatcher", _container, _container.m_ContainerId));
			return false;
		}
		if (!m_Containers.TryRemove(_container.m_ContainerId))
		{
			Debug.LogError(string.Format("[{0}] Unregister failed {1} | ID {2} not found", "HUDDispatcher", _container, _container.m_ContainerId));
			return false;
		}
		DisposeContainer(_container);
		return true;
	}

	private void DisposeContainer(IHUDContainer _container)
	{
		HUDDispatchContext context = Context;
		for (int i = 0; i < m_Drivers.Count; i++)
		{
			HUDDriver hUDDriver = m_Drivers.get_Item(i);
			try
			{
				hUDDriver.Dispose(context, _container);
			}
			catch (Exception exception)
			{
				LogDispatchException("Dispose", hUDDriver, exception, _container);
			}
		}
		_container.m_ContainerId = 0u;
		_container.m_HUDContext = null;
	}

	private void OnAfterLateUpdate()
	{
		using (kOnAfterLateUpdateMarker.Auto())
		{
			if (!m_Context.Valid || m_Root == null || !m_Root.gameObject.activeInHierarchy)
			{
				return;
			}
			m_Context.SetCamera(CameraManager.mainCamera);
			m_Context.Resources?.Update();
			float deltaTime = Time.deltaTime * m_Context.m_Settings.timeScale;
			m_IsTicking = true;
			try
			{
				for (int i = 0; i < m_Drivers.Count; i++)
				{
					HUDDriver hUDDriver = m_Drivers.get_Item(i);
					if (hUDDriver is IDriverGlobalHook driverGlobalHook)
					{
						try
						{
							driverGlobalHook.OnDispatcherTick(m_Context);
						}
						catch (Exception exception)
						{
							LogDispatchException("OnDispatcherTick", hUDDriver, exception);
						}
					}
				}
				foreach (IHUDContainer value in m_Containers.Values)
				{
					if (value == null || value.m_ContainerId == 0)
					{
						continue;
					}
					try
					{
						value.OnHUDTick(deltaTime);
					}
					catch (Exception exception2)
					{
						LogDispatchException("OnHUDTick", value, exception2, value);
						continue;
					}
					for (int j = 0; j < m_Drivers.Count; j++)
					{
						HUDDriver hUDDriver2 = m_Drivers.get_Item(j);
						try
						{
							hUDDriver2.Tick(m_Context, value, deltaTime);
						}
						catch (Exception exception3)
						{
							LogDispatchException("Tick", hUDDriver2, exception3, value);
						}
					}
				}
			}
			finally
			{
				m_IsTicking = false;
			}
		}
	}
}
