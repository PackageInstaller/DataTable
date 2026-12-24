namespace VGame.Model.Network
{
	public delegate bool MessageSend(uint cmdId, object message, uint serialNumber = 0u, int connID = -1);
}
