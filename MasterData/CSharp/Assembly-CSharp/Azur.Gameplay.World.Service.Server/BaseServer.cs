using ProtoBuf;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.Service.Server;

public abstract class BaseServer
{
	public abstract void OnCreate();

	public abstract void OnDispose();

	protected abstract void OnReceiveMsg(NetMsgData data);

	public abstract void BroadcastMsg(CSProtoIDType protoId, IExtensible protoData);

	protected abstract bool CallbackMsg(NetMsgData reqData, IExtensible rspData);
}
