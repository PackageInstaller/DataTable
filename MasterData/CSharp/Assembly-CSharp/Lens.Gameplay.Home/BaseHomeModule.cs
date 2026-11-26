using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Protocal.ProtoID;

namespace Lens.Gameplay.Home;

public abstract class BaseHomeModule : IHomeModule
{
	public bool IsInitialized { get; protected set; }

	public bool InHomeScene { get; protected set; }

	public bool InHomeSceneLoading { get; protected set; }

	private bool m_IsHadMonitor { get; set; }

	private bool m_IsHadMonitorScene { get; set; }

	protected abstract string MODULE_NAME { get; }

	public void Initialize()
	{
		if (!IsInitialized)
		{
			RegisterEvents();
			OnInitialize();
			IsInitialized = true;
			InHomeScene = false;
			InHomeSceneLoading = false;
		}
	}

	public void InitHomePreScene()
	{
		InHomeScene = false;
		InHomeSceneLoading = true;
		OnInitHomePreScene();
	}

	public void InitHomeScene()
	{
		OnInitHomeScene();
	}

	public void EnterHomeScene()
	{
		InHomeScene = true;
		InHomeSceneLoading = false;
		RegisterSceneEvents();
		OnEnterHomeScene();
	}

	public void ExitHomeScene()
	{
		InHomeScene = false;
		InHomeSceneLoading = false;
		UnregisterSceneEvents();
		OnExitHomeScene();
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
		InHomeScene = false;
		InHomeSceneLoading = false;
	}

	public int GetInitSceneResourceNumber()
	{
		return OnGetInitSceneResourceNumber();
	}

	public int GetLoadSceneResourceNumber()
	{
		return OnGetLoadSceneResourceNumber();
	}

	protected virtual void OnInitialize()
	{
	}

	protected virtual void OnInitHomePreScene()
	{
	}

	protected virtual void OnInitHomeScene()
	{
	}

	protected virtual int OnGetInitSceneResourceNumber()
	{
		return 0;
	}

	protected virtual int OnGetLoadSceneResourceNumber()
	{
		return 0;
	}

	protected virtual void OnEnterHomeScene()
	{
	}

	protected virtual void OnExitHomeScene()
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

	public void OnDispatchEvent(EHomeEvents eventType, VarList args = null)
	{
		AzurWorld.HomeMgr.DispatchEvent(eventType, args);
	}

	public void OnListenNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		AzurWorld.HomeMgr.ListenNetMsg(protoId, callback);
	}

	public void OnCancelNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		AzurWorld.HomeMgr.CancelNetMsg(protoId, callback);
	}
}
