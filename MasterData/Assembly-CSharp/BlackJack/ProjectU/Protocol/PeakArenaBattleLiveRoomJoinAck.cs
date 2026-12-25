using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBattleLiveRoomJoinAck : IMessage<PeakArenaBattleLiveRoomJoinAck>, IMessage, IEquatable<PeakArenaBattleLiveRoomJoinAck>, IDeepCloneable<PeakArenaBattleLiveRoomJoinAck>
{
	private static readonly MessageParser<PeakArenaBattleLiveRoomJoinAck> _parser = new MessageParser<PeakArenaBattleLiveRoomJoinAck>(() => new PeakArenaBattleLiveRoomJoinAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RoomIdFieldNumber = 2;

	private ulong RoomId_;

	public const int MatchIdFieldNumber = 3;

	private int MatchId_;

	public const int LiveInfoFieldNumber = 4;

	private ProPeakArenaBattleLiveRoomInfo LiveInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBattleLiveRoomJoinAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong RoomId
	{
		get
		{
			return RoomId_;
		}
		set
		{
			RoomId_ = value;
		}
	}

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
	public ProPeakArenaBattleLiveRoomInfo LiveInfo
	{
		get
		{
			return LiveInfo_;
		}
		set
		{
			LiveInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomJoinAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomJoinAck(PeakArenaBattleLiveRoomJoinAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RoomId_ = p1.RoomId_;
		MatchId_ = p1.MatchId_;
		LiveInfo_ = ((p1.LiveInfo_ != null) ? p1.LiveInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomJoinAck Clone()
	{
		return new PeakArenaBattleLiveRoomJoinAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaBattleLiveRoomJoinAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleLiveRoomJoinAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (RoomId != p1.RoomId)
		{
			return false;
		}
		if (MatchId != p1.MatchId)
		{
			return false;
		}
		if (!object.Equals(LiveInfo, p1.LiveInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (RoomId != 0L)
		{
			num ^= RoomId.GetHashCode();
		}
		if (MatchId != 0)
		{
			num ^= MatchId.GetHashCode();
		}
		if (LiveInfo_ != null)
		{
			num ^= LiveInfo.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (RoomId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(RoomId);
		}
		if (MatchId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MatchId);
		}
		if (LiveInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(LiveInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (RoomId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(RoomId);
		}
		if (MatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchId);
		}
		if (LiveInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LiveInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBattleLiveRoomJoinAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.RoomId != 0L)
		{
			RoomId = p1.RoomId;
		}
		if (p1.MatchId != 0)
		{
			MatchId = p1.MatchId;
		}
		if (p1.LiveInfo_ != null)
		{
			if (LiveInfo_ == null)
			{
				LiveInfo_ = new ProPeakArenaBattleLiveRoomInfo();
			}
			LiveInfo.MergeFrom(p1.LiveInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				RoomId = p1.ReadUInt64();
				break;
			case 24u:
				MatchId = p1.ReadInt32();
				break;
			case 34u:
				if (LiveInfo_ == null)
				{
					LiveInfo_ = new ProPeakArenaBattleLiveRoomInfo();
				}
				p1.ReadMessage(LiveInfo_);
				break;
			}
		}
	}
}
