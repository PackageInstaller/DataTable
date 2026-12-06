using Google.Protobuf;

namespace GameLogic.GameModules.OnlineModule;

public delegate void SocketMsgResponse<T>(T body) where T : IMessage;
