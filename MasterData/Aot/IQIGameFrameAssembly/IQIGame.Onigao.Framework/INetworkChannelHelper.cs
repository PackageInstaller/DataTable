using System.IO;

namespace IQIGame.Onigao.Framework;

public interface INetworkChannelHelper
{
	int PacketHeaderLength { get; }

	void Initialize(INetworkChannel networkChannel);

	void Shutdown(INetworkChannel networkChannel);

	bool SendHeartBeat(INetworkChannel networkChannel);

	bool Serialize<T>(INetworkChannel networkChannel, T packet, Stream destination) where T : BasePacket;

	PacketHeader DeserializePacketHeader(INetworkChannel networkChannel, Stream source, out object customErrorData);

	BasePacket DeserializePacket(INetworkChannel networkChannel, PacketHeader packetHeader, Stream source, out object customErrorData);
}
