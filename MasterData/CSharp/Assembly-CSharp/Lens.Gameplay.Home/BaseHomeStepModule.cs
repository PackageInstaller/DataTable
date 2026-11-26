using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Protocal.ProtoID;

namespace Lens.Gameplay.Home;

public abstract class BaseHomeStepModule : IHomeStepModule
{
	protected IHomeStepHandle HomeHandle { get; set; }

	public bool IsInitialized { get; protected set; }

	public bool InHome { get; protected set; }

	private bool m_IsHadMonitor { get; set; }

	private bool m_IsHadMonitorScene { get; set; }

	protected abstract string MODULE_NAME { get; }

	public void Initialize(IHomeStepHandle homeHandle)
	{
		HomeHandle = homeHandle;
		if (!IsInitialized)
		{
			RegisterEvents();
			OnInitialize();
			IsInitialized = true;
			InHome = false;
		}
	}

	public void InitScene()
	{
		InHome = false;
		OnInitScene();
	}

	public void EnterScene()
	{
		InHome = true;
		RegisterSceneEvents();
		OnEnterScene();
	}

	public void ExitScene()
	{
		InHome = false;
		UnregisterSceneEvents();
		OnExitScene();
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	public void Dispose()
	{
		UnregisterEvents();
		OnDispose();
		IsInitialized = false;
		InHome = false;
	}

	protected virtual void OnInitialize()
	{
	}

	protected virtual void OnInitScene()
	{
	}

	protected virtual void OnEnterScene()
	{
	}

	protected virtual void OnExitScene()
	{
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnDispose()
	{
	}

	private void RegisterEvents()
	{
		if (m_IsHadMonitor)
		{
			UnregisterEvents();
		}
		m_IsHadMonitor = true;
		OnRegisterEvents();
	}

	private void UnregisterEvents()
	{
		m_IsHadMonitor = false;
		OnUnregisterEvents();
	}

	protected virtual void OnRegisterEvents()
	{
	}

	protected virtual void OnUnregisterEvents()
	{
	}

	private void RegisterSceneEvents()
	{
		if (m_IsHadMonitorScene)
		{
			UnregisterSceneEvents();
		}
		m_IsHadMonitorScene = true;
		OnRegisterSceneEvents();
	}

	private void UnregisterSceneEvents()
	{
		m_IsHadMonitorScene = false;
		OnUnregisterSceneEvents();
	}

	protected virtual void OnRegisterSceneEvents()
	{
	}

	protected virtual void OnUnregisterSceneEvents()
	{
	}

	public void OnDispatchEvent(EHomeServerEvents eventType, VarList args = null)
	{
	}

	public void OnListenNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
	}

	public void OnCancelNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
	}
}
