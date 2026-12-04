using System.Threading.Tasks;

namespace IQIGame.Onigao.Game;

public interface INetSessionConnector
{
	Task<SessionConnectResult> ConnectServer(NetSession session, string token, string gameServerId, string accountServerId);

	Task<SessionConnectResult> ReconnectServer(NetSession session, string reconnectToken, int lastReadMsgCount, string connectId);

	void OnSessionReconnected(NetSession session);

	void SendHeartBeat();

	void OnSessionClosed(NetSession session, bool active);

	void OnSessionDisconnected(NetSession session);
}
