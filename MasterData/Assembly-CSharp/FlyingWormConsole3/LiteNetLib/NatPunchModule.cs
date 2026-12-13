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

	internal NatPunchModule(NetSocket _1)
	{
		_socket = _1;
		_netPacketProcessor.SubscribeReusable<NatIntroduceResponsePacket>(OnNatIntroductionResponse);
		_netPacketProcessor.SubscribeReusable<NatIntroduceRequestPacket, IPEndPoint>(OnNatIntroductionRequest);
		_netPacketProcessor.SubscribeReusable<NatPunchPacket, IPEndPoint>(OnNatPunch);
	}

	internal void ProcessMessage(IPEndPoint _1, NetPacket _1)
	{
		lock (_cacheReader)
		{
			_cacheReader.SetSource(_1.RawData, 1, _1.Size);
			_netPacketProcessor.ReadAllPackets(_cacheReader, _1);
		}
	}

	public void Init(INatPunchListener _1)
	{
		_natPunchListener = _1;
	}

	private void Send<T>(T _1, IPEndPoint _1) where T : class, new()
	{
		SocketError _2 = SocketError.Success;
		_cacheWriter.Reset();
		_cacheWriter.Put((byte)16);
		_netPacketProcessor.Write(_cacheWriter, _1);
		_socket.SendTo(_cacheWriter.Data, 0, _cacheWriter.Length, _1, ref _2);
	}

	public void NatIntroduce(IPEndPoint _1, IPEndPoint _1, IPEndPoint _1, IPEndPoint _1, string _1)
	{
		NatIntroduceResponsePacket natIntroduceResponsePacket = new NatIntroduceResponsePacket
		{
			Token = _1
		};
		natIntroduceResponsePacket.Internal = _1;
		natIntroduceResponsePacket.External = _1;
		Send(natIntroduceResponsePacket, _1);
		natIntroduceResponsePacket.Internal = _1;
		natIntroduceResponsePacket.External = _1;
		Send(natIntroduceResponsePacket, _1);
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

	public void SendNatIntroduceRequest(string _1, int _1, string _1)
	{
		SendNatIntroduceRequest(NetUtils.MakeEndPoint(_1, _1), _1);
	}

	public void SendNatIntroduceRequest(IPEndPoint _1, string _1)
	{
		string localIp = NetUtils.GetLocalIp(LocalAddrType.IPv4);
		if (string.IsNullOrEmpty(localIp))
		{
			localIp = NetUtils.GetLocalIp(LocalAddrType.IPv6);
		}
		Send(new NatIntroduceRequestPacket
		{
			Internal = NetUtils.MakeEndPoint(localIp, _socket.LocalPort),
			Token = _1
		}, _1);
	}

	private void OnNatIntroductionRequest(NatIntroduceRequestPacket _1, IPEndPoint _1)
	{
		lock (_requestEvents)
		{
			_requestEvents.Enqueue(new RequestEventData
			{
				LocalEndPoint = _1.Internal,
				RemoteEndPoint = _1,
				Token = _1.Token
			});
		}
	}

	private void OnNatIntroductionResponse(NatIntroduceResponsePacket _1)
	{
		NatPunchPacket natPunchPacket = new NatPunchPacket
		{
			Token = _1.Token
		};
		Send(natPunchPacket, _1.Internal);
		SocketError _2 = SocketError.Success;
		_socket.Ttl = 2;
		_socket.SendTo(new byte[1] { 17 }, 0, 1, _1.External, ref _2);
		_socket.Ttl = 255;
		natPunchPacket.IsExternal = true;
		Send(natPunchPacket, _1.External);
	}

	private void OnNatPunch(NatPunchPacket _1, IPEndPoint _1)
	{
		lock (_successEvents)
		{
			_successEvents.Enqueue(new SuccessEventData
			{
				TargetEndPoint = _1,
				Type = (_1.IsExternal ? NatAddressType.External : NatAddressType.Internal),
				Token = _1.Token
			});
		}
	}
}
