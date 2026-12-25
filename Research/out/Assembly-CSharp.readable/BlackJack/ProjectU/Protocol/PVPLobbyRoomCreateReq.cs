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
	public PVPLobbyRoomCreateReq(PVPLobbyRoomCreateReq p1)
		: this()
	{
		InitInfo_ = ((p1.InitInfo_ != null) ? p1.InitInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomCreateReq Clone()
	{
		return new PVPLobbyRoomCreateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyRoomCreateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomCreateReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(InitInfo, p1.InitInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InitInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(InitInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(PVPLobbyRoomCreateReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.InitInfo_ != null)
		{
			if (InitInfo_ == null)
			{
				InitInfo_ = new ProPVPLobbyRoomInitInfo();
			}
			InitInfo.MergeFrom(p1.InitInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 34)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (InitInfo_ == null)
			{
				InitInfo_ = new ProPVPLobbyRoomInitInfo();
			}
			p1.ReadMessage(InitInfo_);
		}
	}
}
