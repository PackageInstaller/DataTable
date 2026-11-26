namespace Azur.Gameplay.Core.Net;

public interface INetMsgDispatcher
{
	void AddListenAll(OnNetMsgReceiveDelegate callback);

	void RemoveListenAll(OnNetMsgReceiveDelegate callback);

	void AddListener(int msgId, OnNetMsgCallback callback);

	void RemoveListener(int msgId, OnNetMsgCallback callback);

	void AddListenerOnce(INetMsg msg, OnNetMsgCallback callback);

	void RemoveListenerOnce(INetMsg msg);

	void ClearOnceListeners();

	void ReceiveNetMsg(INetMsg msg);

	void ClearAll();
}
