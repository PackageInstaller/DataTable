namespace VGame.Model.Network
{
	public delegate void OnConnectErrorDelegate(GCloudConnection connection, int errorNum, NET_ERROR_TYPE errorType, OperationType operation);
}
