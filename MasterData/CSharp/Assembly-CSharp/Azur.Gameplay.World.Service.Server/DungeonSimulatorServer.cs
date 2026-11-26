using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using ProtoBuf;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.Service.Server;

public class DungeonSimulatorServer : BaseServer
{
	public override void OnCreate()
	{
	}

	public override void OnDispose()
	{
	}

	protected override void OnReceiveMsg(NetMsgData msg)
	{
	}

	public override void BroadcastMsg(CSProtoIDType protoId, IExtensible protoData)
	{
	}

	protected override bool CallbackMsg(NetMsgData reqData, IExtensible rspData)
	{
		return true;
	}

	public void EnterScene(EGameFlowEvent id, VarList args)
	{
		BroadCastPlayableAllSyncData();
	}

	private void BroadCastPlayableAllSyncData()
	{
	}

	private bool OnReceiveCSProtoWorldObjInteract(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSProtoPlayableStart(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCsProtoPlayableCancel(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSProtoPlayableFinish(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSProtoPlayableStep(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSProtoPlayableReqEnemyInfo(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSWorldObjAIHeroInfo(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSProtoWorldEcologyStep(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSProtoGMCmd(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSProtoTransformStart(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSProtoTransformEnd(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSProtoWorldMapPlayerStatus(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSProtoWorldMapPlayerRevive(NetMsgData msg)
	{
		return false;
	}

	private bool OnReceiveCSProtoWorldCommonRepair(NetMsgData msg)
	{
		return false;
	}

	private void OnReceiveC2SMsg(EServiceEvent id, VarList args)
	{
	}
}
