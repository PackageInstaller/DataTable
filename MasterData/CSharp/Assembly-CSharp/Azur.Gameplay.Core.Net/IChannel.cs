using System;
using Lens.Framework.Managers;

namespace Azur.Gameplay.Core.Net;

public interface IChannel
{
	string Name { get; }

	BaseSocket Socket { get; }

	bool Connected { get; }

	void Initialize(object param = null);

	void Connect(string ipOrHost, int port, Action sucCallback = null, Action failedCallback = null);

	void Disconnect(bool isBreak = false);

	void Reconnect();

	void DisposeSocket();

	void Send(INetMsg msg);

	void OnUpdate();

	void Dispose();

	void AddListenAll(OnNetMsgReceiveDelegate callback);

	void RemoveListenAll(OnNetMsgReceiveDelegate callback);

	void AddListener(int msgId, OnNetMsgCallback callback);

	void RemoveListener(int msgId, OnNetMsgCallback callback);

	void AddPlugin(NetPluginBase plugin);

	NetPluginBase GetPlugin(ENetPluginType type);
}
