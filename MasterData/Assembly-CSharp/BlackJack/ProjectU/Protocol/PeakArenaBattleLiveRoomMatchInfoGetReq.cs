using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBattleLiveRoomMatchInfoGetReq : IMessage<PeakArenaBattleLiveRoomMatchInfoGetReq>, IMessage, IEquatable<PeakArenaBattleLiveRoomMatchInfoGetReq>, IDeepCloneable<PeakArenaBattleLiveRoomMatchInfoGetReq>
{
	private static readonly MessageParser<PeakArenaBattleLiveRoomMatchInfoGetReq> _parser = new MessageParser<PeakArenaBattleLiveRoomMatchInfoGetReq>(() => new PeakArenaBattleLiveRoomMatchInfoGetReq());

	private UnknownFieldSet _unknownFields;

	public const int MatchIdFieldNumber = 1;

	private int MatchId_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBattleLiveRoomMatchInfoGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(56);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MatchId
	{
		get
		{
			return MatchId_;
		}
		set
		{
			MatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomMatchInfoGetReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomMatchInfoGetReq(PeakArenaBattleLiveRoomMatchInfoGetReq _1)
		: this()
	{
		MatchId_ = _1.MatchId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomMatchInfoGetReq Clone()
	{
		return new PeakArenaBattleLiveRoomMatchInfoGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaBattleLiveRoomMatchInfoGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleLiveRoomMatchInfoGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MatchId != _1.MatchId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MatchId != 0)
		{
			num ^= MatchId.GetHashCode();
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
		if (MatchId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MatchId);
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
		if (MatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBattleLiveRoomMatchInfoGetReq _1)
	{
		if (_1 != null)
		{
			if (_1.MatchId != 0)
			{
				MatchId = _1.MatchId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				MatchId = _1.ReadInt32();
			}
		}
	}
}
