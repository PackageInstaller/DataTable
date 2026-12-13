using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBattleLiveRoomMatchInfoGetAck : IMessage<PeakArenaBattleLiveRoomMatchInfoGetAck>, IMessage, IEquatable<PeakArenaBattleLiveRoomMatchInfoGetAck>, IDeepCloneable<PeakArenaBattleLiveRoomMatchInfoGetAck>
{
	private static readonly MessageParser<PeakArenaBattleLiveRoomMatchInfoGetAck> _parser = new MessageParser<PeakArenaBattleLiveRoomMatchInfoGetAck>(() => new PeakArenaBattleLiveRoomMatchInfoGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int MatchIdFieldNumber = 2;

	private int MatchId_;

	public const int RoomIdFieldNumber = 3;

	private ulong RoomId_;

	public const int RoomCreateTimeFieldNumber = 4;

	private long RoomCreateTime_;

	public const int WinPlayerUserIdsFieldNumber = 5;

	private static readonly FieldCodec<string> _repeated_WinPlayerUserIds_codec = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> WinPlayerUserIds_ = new RepeatedField<string>();

	public const int FirstHandUserIdsFieldNumber = 6;

	private static readonly FieldCodec<string> _repeated_FirstHandUserIds_codec = FieldCodec.ForString(50u);

	private readonly RepeatedField<string> FirstHandUserIds_ = new RepeatedField<string>();

	public const int PlayersFieldNumber = 7;

	private static readonly FieldCodec<ProUserSummary> _repeated_Players_codec = FieldCodec.ForMessage(58u, ProUserSummary.Parser);

	private readonly RepeatedField<ProUserSummary> Players_ = new RepeatedField<ProUserSummary>();

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBattleLiveRoomMatchInfoGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(57);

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
	public long RoomCreateTime
	{
		get
		{
			return RoomCreateTime_;
		}
		set
		{
			RoomCreateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> WinPlayerUserIds => WinPlayerUserIds_;

	[DebuggerNonUserCode]
	public RepeatedField<string> FirstHandUserIds => FirstHandUserIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProUserSummary> Players => Players_;

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomMatchInfoGetAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomMatchInfoGetAck(PeakArenaBattleLiveRoomMatchInfoGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		MatchId_ = _1.MatchId_;
		RoomId_ = _1.RoomId_;
		RoomCreateTime_ = _1.RoomCreateTime_;
		WinPlayerUserIds_ = _1.WinPlayerUserIds_.Clone();
		FirstHandUserIds_ = _1.FirstHandUserIds_.Clone();
		Players_ = _1.Players_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomMatchInfoGetAck Clone()
	{
		return new PeakArenaBattleLiveRoomMatchInfoGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaBattleLiveRoomMatchInfoGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleLiveRoomMatchInfoGetAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (MatchId != _1.MatchId)
		{
			return false;
		}
		if (RoomId != _1.RoomId)
		{
			return false;
		}
		if (RoomCreateTime != _1.RoomCreateTime)
		{
			return false;
		}
		if (!WinPlayerUserIds_.Equals(_1.WinPlayerUserIds_))
		{
			return false;
		}
		if (!FirstHandUserIds_.Equals(_1.FirstHandUserIds_))
		{
			return false;
		}
		if (!Players_.Equals(_1.Players_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (MatchId != 0)
		{
			num ^= MatchId.GetHashCode();
		}
		if (RoomId != 0L)
		{
			num ^= RoomId.GetHashCode();
		}
		if (RoomCreateTime != 0L)
		{
			num ^= RoomCreateTime.GetHashCode();
		}
		num ^= WinPlayerUserIds_.GetHashCode();
		num ^= FirstHandUserIds_.GetHashCode();
		num ^= Players_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (MatchId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MatchId);
		}
		if (RoomId != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteUInt64(RoomId);
		}
		if (RoomCreateTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(RoomCreateTime);
		}
		WinPlayerUserIds_.WriteTo(_1, _repeated_WinPlayerUserIds_codec);
		FirstHandUserIds_.WriteTo(_1, _repeated_FirstHandUserIds_codec);
		Players_.WriteTo(_1, _repeated_Players_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (MatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchId);
		}
		if (RoomId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(RoomId);
		}
		if (RoomCreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RoomCreateTime);
		}
		num += WinPlayerUserIds_.CalculateSize(_repeated_WinPlayerUserIds_codec);
		num += FirstHandUserIds_.CalculateSize(_repeated_FirstHandUserIds_codec);
		num += Players_.CalculateSize(_repeated_Players_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBattleLiveRoomMatchInfoGetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.MatchId != 0)
			{
				MatchId = _1.MatchId;
			}
			if (_1.RoomId != 0L)
			{
				RoomId = _1.RoomId;
			}
			if (_1.RoomCreateTime != 0L)
			{
				RoomCreateTime = _1.RoomCreateTime;
			}
			WinPlayerUserIds_.Add(_1.WinPlayerUserIds_);
			FirstHandUserIds_.Add(_1.FirstHandUserIds_);
			Players_.Add(_1.Players_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				MatchId = _1.ReadInt32();
				break;
			case 24u:
				RoomId = _1.ReadUInt64();
				break;
			case 32u:
				RoomCreateTime = _1.ReadInt64();
				break;
			case 42u:
				WinPlayerUserIds_.AddEntriesFrom(_1, _repeated_WinPlayerUserIds_codec);
				break;
			case 50u:
				FirstHandUserIds_.AddEntriesFrom(_1, _repeated_FirstHandUserIds_codec);
				break;
			case 58u:
				Players_.AddEntriesFrom(_1, _repeated_Players_codec);
				break;
			}
		}
	}
}
