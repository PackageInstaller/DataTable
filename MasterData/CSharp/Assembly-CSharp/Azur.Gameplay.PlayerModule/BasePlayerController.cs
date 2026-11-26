using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Protocal.ProtoID;

namespace Azur.Gameplay.PlayerModule;

public abstract class BasePlayerController : IPlayerController
{
	protected ControllerBox m_ControllerBox { get; private set; }

	protected PlayerManager m_PlayerMgr => AzurWorld.playerMgr;

	public virtual bool NeedUpdate()
	{
		return false;
	}

	public void Create(ControllerBox controllerBox)
	{
		m_ControllerBox = controllerBox;
		OnCreate();
	}

	public void Destroy()
	{
		OnDestroy();
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	public void ListenNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		m_PlayerMgr.ListenNetMsg(protoId, callback);
	}

	public void CancelNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		m_PlayerMgr.CancelNetMsg(protoId, callback);
	}

	public void RegisterEvent(EPlayerEvent type, IEventDispatcher<EPlayerEvent>.Listener listener)
	{
		m_PlayerMgr.RegisterEvent(type, listener);
	}

	public void UnregisterEvent(EPlayerEvent type, IEventDispatcher<EPlayerEvent>.Listener listener)
	{
		m_PlayerMgr.UnregisterEvent(type, listener);
	}

	protected abstract void OnCreate();

	protected abstract void OnDestroy();

	protected virtual void OnUpdate(float deltaTime)
	{
	}
}
