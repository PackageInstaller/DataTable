using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.World.Proxy;

public class SceneProxy
{
	protected List<SProxyComponent> m_Components;

	public int worldId { get; private set; }

	public EWorldType proxyType { get; protected set; }

	public SceneMode onlineMode { get; protected set; }

	public bool started { get; private set; }

	public void Create(VarList varList = null)
	{
		worldId = varList.GetInt(0);
		proxyType = (EWorldType)varList.GetInt(1);
		started = false;
		m_Components = new List<SProxyComponent>();
		onlineMode = SceneMode.SceneModeDefault;
		SetOnlineMode(WorldHelper.ConvertWorldType2DefaultOnlineMode(proxyType));
		OnCreate();
		AddDefaultComponent();
		AddComponents();
	}

	public void ScenePrepared(VarList args)
	{
		OnScenePrepared(args);
		GetComponent<PlayerAdapterSPC>().OnScenePrepared();
		GetComponent<GameTimeSPC>().OnScenePrepared();
		GetComponent<AudioSPC>().PlaySceneAudio();
		GetComponent<WorldMapSPC>().OnSceneLoaded();
		GetComponent<TaskSPC>().OnScenePrepared();
	}

	public void Start()
	{
		WorldSceneManager.SetLoadReady();
		OnStart();
		started = true;
	}

	public void Dispose(VarList varList = null)
	{
		for (int num = m_Components.Count - 1; num >= 0; num--)
		{
			m_Components.get_Item(num).Dispose();
			m_Components.RemoveAt(num);
		}
		m_Components.Clear();
		OnDispose(varList);
	}

	public void Update(float deltaTime)
	{
		foreach (SProxyComponent component in m_Components)
		{
			component.Update(deltaTime);
		}
	}

	private void AddDefaultComponent()
	{
		AddComponent<PlayerAdapterSPC>();
		AddComponent<OnlineSPC>();
		AddComponent<AudioSPC>();
		AddComponent<WorldMapSPC>();
		AddComponent<TaskSPC>();
		AddComponent<GameTimeSPC>();
		AddComponent<UISPC>();
		AddComponent<MediaPackSPC>();
		AddComponent<WorldSceneLayerSPC>();
	}

	public void SetOnlineMode(SceneMode mode)
	{
		if (onlineMode != mode)
		{
			onlineMode = mode;
			GetComponent<OnlineSPC>()?.UpdateOnlineMode(mode);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnOnlineModeChange);
		}
	}

	protected void AddComponent<T>() where T : SProxyComponent
	{
		if (GetComponent<T>() != null)
		{
			MJLog.LogError("{0}: 重复添加的组件{1}", "[Proxy Component]", typeof(T));
			return;
		}
		T val = Activator.CreateInstance<T>();
		val.targetProxy = this;
		val.Create();
		m_Components.Add(val);
	}

	public T GetComponent<T>() where T : SProxyComponent
	{
		foreach (SProxyComponent component in m_Components)
		{
			if (component is T)
			{
				return component as T;
			}
		}
		return null;
	}

	public virtual bool CanSwitch()
	{
		return true;
	}

	protected virtual void OnCreate()
	{
	}

	protected virtual void AddComponents()
	{
	}

	protected virtual void OnDispose(VarList varList)
	{
	}

	protected virtual void OnScenePrepared(VarList preparedArgs)
	{
	}

	protected virtual void OnStart()
	{
	}
}
