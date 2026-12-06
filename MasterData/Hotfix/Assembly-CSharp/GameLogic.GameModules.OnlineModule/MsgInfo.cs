using BProto.V;
using Google.Protobuf;

namespace GameLogic.GameModules.OnlineModule;

public class MsgInfo
{
	public Cmd cmd;

	public IMessage body;

	public bool withFlush;
}
