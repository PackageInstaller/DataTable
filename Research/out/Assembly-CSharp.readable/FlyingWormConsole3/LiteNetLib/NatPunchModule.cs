using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

public sealed class NatPunchModule
{
	private struct RequestEventData
	{
		public IPEndPoint LocalEndPoint;

		public IPEndPoint RemoteEndPoint;

		public string Token;
	}

	private struct SuccessEventData
	{
		public IPEndPoint TargetEndPoint;

		public NatAddressType Type;

		public string Token;
	}

	private class NatIntroduceRequestPacket
	{
		public IPEndPoint Internal { get; set; }

		public string Token { get; set; }
	}

	private class NatIntroduceResponsePacket
	{
		public IPEndPoint Internal { get; set; }

		public IPEndPoint External { get; set; }

		public string Token { get; set; }
	}

	private class NatPunchPacket
	{
		public string Token { get; set; }

		public bool IsExternal { get; set; }
	}

	private readonly NetSocket _socket;

	private readonly Queue<RequestEventData> _requestEvents = new Queue<RequestEventData>();

	private readonly Queue<SuccessEventData> _successEvents = new Queue<SuccessEventData>();

	private readonly NetDataReader _cacheReader = new NetDataReader();

	private readonly NetDataWriter _cacheWriter = new NetDataWriter();

	private readonly NetPacketProcessor _netPacketProcessor = new NetPacketProcessor(256);

	private INatPunchListener _natPunchListener;

	public const int MaxTokenLength = 256;

	internal NatPunchModule(NetSocket p1)
	{
		_socket = p1;
		_netPacketProcessor.SubscribeReusable<NatIntroduceResponsePacket>(OnNatIntroductionResponse);
		_netPacketProcessor.SubscribeReusable<NatIntroduceRequestPacket, IPEndPoint>(OnNatIntroductionRequest);
		_netPacketProcessor.SubscribeReusable<NatPunchPacket, IPEndPoint>(OnNatPunch);
	}

	internal void ProcessMessage(IPEndPoint p1, NetPacket p2)
	{
		lock (_cacheReader)
		{
			_cacheReader.SetSource(p2.RawData, 1, p2.Size);
			_netPacketProcessor.ReadAllPackets(_cacheReader, p1);
		}
	}

	public void Init(INatPunchListener p1)
	{
		_natPunchListener = p1;
	}

	private void Send<T>(T p1, IPEndPoint p2) where T : class, new()
	{
		SocketError p3 = SocketError.Success;
		_cacheWriter.Reset();
		_cacheWriter.Put((byte)16);
		_netPacketProcessor.Write(_cacheWriter, p1);
		_socket.SendTo(_cacheWriter.Data, 0, _cacheWriter.Length, p2, ref p3);
	}

	public void NatIntroduce(IPEndPoint p1, IPEndPoint p2, IPEndPoint p3, IPEndPoint p4, string p5)
	{
		NatIntroduceResponsePacket natIntroduceResponsePacket = new NatIntroduceResponsePacket
		{
			Token = p5
		};
		natIntroduceResponsePacket.Internal = p1;
		natIntroduceResponsePacket.External = p2;
		Send(natIntroduceResponsePacket, p4);
		natIntroduceResponsePacket.Internal = p3;
		natIntroduceResponsePacket.External = p4;
		Send(natIntroduceResponsePacket, p2);
	}

	public void PollEvents()
	{
		if (_natPunchListener == null || (_successEvents.Count == 0 && _requestEvents.Count == 0))
		{
			return;
		}
		lock (_successEvents)
		{
			while (_successEvents.Count > 0)
			{
				SuccessEventData successEventData = _successEvents.Dequeue();
				_natPunchListener.OnNatIntroductionSuccess(successEventData.TargetEndPoint, successEventData.Type, successEventData.Token);
			}
		}
		lock (_requestEvents)
		{
			while (_requestEvents.Count > 0)
			{
				RequestEventData requestEventData = _requestEvents.Dequeue();
				_natPunchListener.OnNatIntroductionRequest(requestEventData.LocalEndPoint, requestEventData.RemoteEndPoint, requestEventData.Token);
			}
		}
	}

	public void SendNatIntroduceRequest(string p1, int p2, string p3)
	{
		SendNatIntroduceRequest(NetUtils.MakeEndPoint(p1, p2), p3);
	}

	public void SendNatIntroduceRequest(IPEndPoint p1, string p2)
	{
		string localIp = NetUtils.GetLocalIp(LocalAddrType.IPv4);
		if (string.IsNullOrEmpty(localIp))
		{
			localIp = NetUtils.GetLocalIp(LocalAddrType.IPv6);
		}
		Send(new NatIntroduceRequestPacket
		{
			Internal = NetUtils.MakeEndPoint(localIp, _socket.LocalPort),
			Token = p2
		}, p1);
	}

	private void OnNatIntroductionRequest(NatIntroduceRequestPacket p1, IPEndPoint p2)
	{
		lock (_requestEvents)
		{
			_requestEvents.Enqueue(new RequestEventData
			{
				LocalEndPoint = p1.Internal,
				RemoteEndPoint = p2,
				Token = p1.Token
			});
		}
	}

	private void OnNatIntroductionResponse(NatIntroduceResponsePacket p1)
	{
		NatPunchPacket natPunchPacket = new NatPunchPacket
		{
			Token = p1.Token
		};
		Send(natPunchPacket, p1.Internal);
		SocketError p2 = SocketError.Success;
		_socket.Ttl = 2;
		_socket.SendTo(new byte[1] { 17 }, 0, 1, p1.External, ref p2);
		_socket.Ttl = 255;
		natPunchPacket.IsExternal = true;
		Send(natPunchPacket, p1.External);
	}

	private void OnNatPunch(NatPunchPacket p1, IPEndPoint p2)
	{
		lock (_successEvents)
		{
			_successEvents.Enqueue(new SuccessEventData
			{
				TargetEndPoint = p2,
				Type = (p1.IsExternal ? NatAddressType.External : NatAddressType.Internal),
				Token = p1.Token
			});
		}
	}
}
