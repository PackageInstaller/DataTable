using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomCreateReq : IMessage<PVPLobbyRoomCreateReq>, IMessage, IEquatable<PVPLobbyRoomCreateReq>, IDeepCloneable<PVPLobbyRoomCreateReq>
{
	private static readonly MessageParser<PVPLobbyRoomCreateReq> _parser = new MessageParser<PVPLobbyRoomCreateReq>(() => new PVPLobbyRoomCreateReq());

	private UnknownFieldSet _unknownFields;

	public const int InitInfoFieldNumber = 4;

	private ProPVPLobbyRoomInitInfo InitInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomCreateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomInitInfo InitInfo
	{
		get
		{
			return InitInfo_;
		}
		set
		{
			InitInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomCreateReq()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomCreateReq(PVPLobbyRoomCreateReq _1)
		: this()
	{
		InitInfo_ = ((_1.InitInfo_ != null) ? _1.InitInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomCreateReq Clone()
	{
		return new PVPLobbyRoomCreateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomCreateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomCreateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(InitInfo, _1.InitInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InitInfo_ != null)
		{
			num ^= InitInfo.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (InitInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(InitInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (InitInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(InitInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomCreateReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.InitInfo_ != null)
		{
			if (InitInfo_ == null)
			{
				InitInfo_ = new ProPVPLobbyRoomInitInfo();
			}
			InitInfo.MergeFrom(_1.InitInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 34)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (InitInfo_ == null)
			{
				InitInfo_ = new ProPVPLobbyRoomInitInfo();
			}
			_1.ReadMessage(InitInfo_);
		}
	}
}
