using System;

namespace CustomGamePlay;

[Serializable]
public struct DecorationInfo(PDecorationInfo pDecorationInfo)
{
	public int decorationId = pDecorationInfo.Id;

	public int socketId = pDecorationInfo.SocketID;
}
