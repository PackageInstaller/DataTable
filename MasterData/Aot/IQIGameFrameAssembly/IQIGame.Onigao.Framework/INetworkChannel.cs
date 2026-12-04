using System;
using System.Net;
using System.Threading.Tasks;

namespace IQIGame.Onigao.Framework;

public interface INetworkChannel
{
	string Name { get; }

	bool Connected { get; }

	bool Active { get; }

	NetworkType NetworkType { get; }

	int SendPacketCount { get; }

	int SentPacketCount { get; }

	int ReceivedPacketCount { get; }

	bool ResetHeartBeatElapseSecondsWhenReceivePacket { get; set; }

	int MissHeartBeatCount { get; }

	float HeartBeatInterval { get; set; }

	float HeartBeatElapseSeconds { get; }

	long ConnectionGeneration { get; }

	bool IsAvailable { get; }

	void RegisterHandler(Action<BasePacket, INetworkChannel, long> handler);

	Task<bool> Connect(IPAddress ipAddress, int port, object userData);

	void Close(bool notify = true, long? generation = null);

	long BeginConnection();

	Task WaitForPendingCallbacks();

	Task<bool> Connect(long generation, IPAddress ipAddress, int port, object userData);

	void Send<T>(T packet) where T : BasePacket;
}
