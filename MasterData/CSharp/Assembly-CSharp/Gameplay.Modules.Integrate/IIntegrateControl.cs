using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Protocal.ProtoID;

namespace Gameplay.Modules.Integrate;

public interface IIntegrateControl
{
	void OnDispatchEvent(EIntegrateEvents eventType, VarList args = null);

	void OnListenNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback);

	void OnCancelNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback);
}
