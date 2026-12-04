namespace CustomGamePlay;

public struct PDecorationInfo(DecorationInfo decorationInfo)
{
	public int Id = decorationInfo.decorationId;

	public int SocketID = decorationInfo.socketId;
}
