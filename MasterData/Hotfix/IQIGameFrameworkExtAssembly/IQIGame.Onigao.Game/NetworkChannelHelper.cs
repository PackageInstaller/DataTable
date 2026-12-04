using System.IO;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class NetworkChannelHelper : Singleton<NetworkChannelHelper>, INetworkChannelHelper
{
	public int PacketHeaderLength => BasePacket.HEAD_LENGTH;

	private NetworkChannelHelper()
	{
	}

	public BasePacket DeserializePacket(INetworkChannel networkChannel, PacketHeader packetHeader, Stream source, out object customErrorData)
	{
		ReceivePackage receivePackage = ConcurrentClassPool<ReceivePackage>.Get();
		receivePackage.InitWithoutHeadLength((source as MemoryStream).GetBuffer(), 0, packetHeader.PacketLength);
		receivePackage.Header.Length = packetHeader.PacketLength + PacketHeaderLength - receivePackage.Header.HeaderSize;
		receivePackage.Active = true;
		customErrorData = null;
		return receivePackage;
	}

	public PacketHeader DeserializePacketHeader(INetworkChannel networkChannel, Stream source, out object customErrorData)
	{
		PacketHeader packetHeader = ConcurrentClassPool<PacketHeader>.Get();
		packetHeader.PacketLength = ReadInt((source as MemoryStream).GetBuffer()) - PacketHeaderLength;
		customErrorData = null;
		return packetHeader;
	}

	private static int ReadInt(byte[] bytes)
	{
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			num |= (bytes[i] & 0xFF) << i * 8;
		}
		return num;
	}

	public void Initialize(INetworkChannel networkChannel)
	{
	}

	public bool SendHeartBeat(INetworkChannel networkChannel)
	{
		Singleton<NetManager>.Instance.SendHeartBeat(networkChannel);
		return true;
	}

	public bool Serialize<T>(INetworkChannel networkChannel, T packet, Stream destination) where T : BasePacket
	{
		SendPackage sendPackage = packet as SendPackage;
		sendPackage.FinishWrite();
		destination.Write(sendPackage.OutputStream.Buf, 0, sendPackage.OutputStream.Size);
		return true;
	}

	public void Shutdown(INetworkChannel networkChannel)
	{
		Singleton<NetManager>.Instance.ReleaseChannel(networkChannel);
	}
}
