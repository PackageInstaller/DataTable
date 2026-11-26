using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Protocal.ProtoID;

namespace Lens.Gameplay.Home;

public abstract class BaseHomeSeverModule : IHomeSeverModule
{
	protected IHomeSeverHandle HomeHandle { get; set; }

	public bool IsInitialized { get; protected set; }

	public bool InOpenSever { get; protected set; }

	private bool m_IsHadMonitor { get; set; }

	private bool m_IsHadMonitorSever { get; set; }

	protected abstract string MODULE_NAME { get; }

	public void Initialize(IHomeSeverHandle homeHandle)
	{
		HomeHandle = homeHandle;
		if (!IsInitialized)
		{
			RegisterEvents();
			OnInitialize();
			IsInitialized = true;
			InOpenSever = false;
		}
	}

	public void InitSever()
	{
		InOpenSever = false;
		OnInitSever();
	}

	public void OpenSever()
	{
		InOpenSever = true;
		RegisterSeverEvents();
		OnOpenSever();
	}

	public void CloseSever()
	{
		InOpenSever = false;
		UnregisterSeverEvents();
		OnCloseSever();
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
		InOpenSever = false;
	}

	protected virtual void OnInitialize()
	{
	}

	protected virtual void OnInitSever()
	{
	}

	protected virtual void OnOpenSever()
	{
	}

	protected virtual void OnCloseSever()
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

	private void RegisterSeverEvents()
	{
		if (m_IsHadMonitorSever)
		{
			UnregisterSeverEvents();
		}
		m_IsHadMonitorSever = true;
		OnRegisterSeverEvents();
	}

	private void UnregisterSeverEvents()
	{
		m_IsHadMonitorSever = false;
		OnUnregisterSeverEvents();
	}

	protected virtual void OnRegisterSeverEvents()
	{
	}

	protected virtual void OnUnregisterSeverEvents()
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
