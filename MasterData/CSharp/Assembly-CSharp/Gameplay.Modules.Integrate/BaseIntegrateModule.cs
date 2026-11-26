using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Protocal.ProtoID;

namespace Gameplay.Modules.Integrate;

public abstract class BaseIntegrateModule
{
	protected abstract string MODULE_NAME { get; }

	protected IIntegrateControl m_IntegrateControl { get; private set; }

	public void Initialize(IIntegrateControl integrateControl)
	{
		m_IntegrateControl = integrateControl;
		OnInitialize();
		OnRegisterEvents();
	}

	public void Dispose()
	{
		OnUnregisterEvents();
		OnDispose();
	}

	protected virtual void OnInitialize()
	{
	}

	protected virtual void OnDispose()
	{
	}

	protected virtual void OnRegisterEvents()
	{
	}

	protected virtual void OnUnregisterEvents()
	{
	}

	public void OnDispatchEvent(EIntegrateEvents eventType, VarList args = null)
	{
		m_IntegrateControl?.OnDispatchEvent(eventType, args);
	}

	public void OnListenNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		m_IntegrateControl.OnListenNetMsg(protoId, callback);
	}

	public void OnCancelNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		m_IntegrateControl.OnCancelNetMsg(protoId, callback);
	}
}
