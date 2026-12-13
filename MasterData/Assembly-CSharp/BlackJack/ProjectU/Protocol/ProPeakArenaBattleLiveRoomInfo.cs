using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaBattleLiveRoomInfo : IMessage<ProPeakArenaBattleLiveRoomInfo>, IMessage, IEquatable<ProPeakArenaBattleLiveRoomInfo>, IDeepCloneable<ProPeakArenaBattleLiveRoomInfo>
{
	private static readonly MessageParser<ProPeakArenaBattleLiveRoomInfo> _parser = new MessageParser<ProPeakArenaBattleLiveRoomInfo>(() => new ProPeakArenaBattleLiveRoomInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoomStatusFieldNumber = 1;

	private int RoomStatus_;

	public const int PlayersFieldNumber = 2;

	private static readonly FieldCodec<ProUserSummary> _repeated_Players_codec = FieldCodec.ForMessage(18u, ProUserSummary.Parser);

	private readonly RepeatedField<ProUserSummary> Players_ = new RepeatedField<ProUserSummary>();

	public const int BattleInfoFieldNumber = 3;

	private ProPeakArenaBattleLiveRoomBattleInfo BattleInfo_;

	public const int ModeFieldNumber = 4;

	private int Mode_;

	public const int RoundFieldNumber = 5;

	private int Round_;

	public const int BORoundFieldNumber = 6;

	private int BORound_;

	public const int BattleStartTurnActionTimeSpanFieldNumber = 7;

	private long BattleStartTurnActionTimeSpan_;

	public const int BattleStartPublicTimeSpanFieldNumber = 8;

	private static readonly FieldCodec<long> _repeated_BattleStartPublicTimeSpan_codec = FieldCodec.ForInt64(66u);

	private readonly RepeatedField<long> BattleStartPublicTimeSpan_ = new RepeatedField<long>();

	public const int PickHandTimeOutFieldNumber = 9;

	private long PickHandTimeOut_;

	public const int AdjustmentTimeOutFieldNumber = 10;

	private long AdjustmentTimeOut_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaBattleLiveRoomInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(240);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RoomStatus
	{
		get
		{
			return RoomStatus_;
		}
		set
		{
			RoomStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProUserSummary> Players => Players_;

	[DebuggerNonUserCode]
	public ProPeakArenaBattleLiveRoomBattleInfo BattleInfo
	{
		get
		{
			return BattleInfo_;
		}
		set
		{
			BattleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Mode
	{
		get
		{
			return Mode_;
		}
		set
		{
			Mode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BORound
	{
		get
		{
			return BORound_;
		}
		set
		{
			BORound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BattleStartTurnActionTimeSpan
	{
		get
		{
			return BattleStartTurnActionTimeSpan_;
		}
		set
		{
			BattleStartTurnActionTimeSpan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> BattleStartPublicTimeSpan => BattleStartPublicTimeSpan_;

	[DebuggerNonUserCode]
	public long PickHandTimeOut
	{
		get
		{
			return PickHandTimeOut_;
		}
		set
		{
			PickHandTimeOut_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long AdjustmentTimeOut
	{
		get
		{
			return AdjustmentTimeOut_;
		}
		set
		{
			AdjustmentTimeOut_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleLiveRoomInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleLiveRoomInfo(ProPeakArenaBattleLiveRoomInfo _1)
		: this()
	{
		RoomStatus_ = _1.RoomStatus_;
		Players_ = _1.Players_.Clone();
		BattleInfo_ = ((_1.BattleInfo_ != null) ? _1.BattleInfo_.Clone() : null);
		Mode_ = _1.Mode_;
		Round_ = _1.Round_;
		BORound_ = _1.BORound_;
		BattleStartTurnActionTimeSpan_ = _1.BattleStartTurnActionTimeSpan_;
		BattleStartPublicTimeSpan_ = _1.BattleStartPublicTimeSpan_.Clone();
		PickHandTimeOut_ = _1.PickHandTimeOut_;
		AdjustmentTimeOut_ = _1.AdjustmentTimeOut_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleLiveRoomInfo Clone()
	{
		return new ProPeakArenaBattleLiveRoomInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaBattleLiveRoomInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBattleLiveRoomInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RoomStatus != _1.RoomStatus)
		{
			return false;
		}
		if (!Players_.Equals(_1.Players_))
		{
			return false;
		}
		if (!object.Equals(BattleInfo, _1.BattleInfo))
		{
			return false;
		}
		if (Mode != _1.Mode)
		{
			return false;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (BORound != _1.BORound)
		{
			return false;
		}
		if (BattleStartTurnActionTimeSpan != _1.BattleStartTurnActionTimeSpan)
		{
			return false;
		}
		if (!BattleStartPublicTimeSpan_.Equals(_1.BattleStartPublicTimeSpan_))
		{
			return false;
		}
		if (PickHandTimeOut != _1.PickHandTimeOut)
		{
			return false;
		}
		if (AdjustmentTimeOut != _1.AdjustmentTimeOut)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoomStatus != 0)
		{
			num ^= RoomStatus.GetHashCode();
		}
		num ^= Players_.GetHashCode();
		if (BattleInfo_ != null)
		{
			num ^= BattleInfo.GetHashCode();
		}
		if (Mode != 0)
		{
			num ^= Mode.GetHashCode();
		}
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (BORound != 0)
		{
			num ^= BORound.GetHashCode();
		}
		if (BattleStartTurnActionTimeSpan != 0L)
		{
			num ^= BattleStartTurnActionTimeSpan.GetHashCode();
		}
		num ^= BattleStartPublicTimeSpan_.GetHashCode();
		if (PickHandTimeOut != 0L)
		{
			num ^= PickHandTimeOut.GetHashCode();
		}
		if (AdjustmentTimeOut != 0L)
		{
			num ^= AdjustmentTimeOut.GetHashCode();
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
		if (RoomStatus != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RoomStatus);
		}
		Players_.WriteTo(_1, _repeated_Players_codec);
		if (BattleInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(BattleInfo);
		}
		if (Mode != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Mode);
		}
		if (Round != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Round);
		}
		if (BORound != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BORound);
		}
		if (BattleStartTurnActionTimeSpan != 0L)
		{
			_1.WriteRawTag(56);
			_1.WriteInt64(BattleStartTurnActionTimeSpan);
		}
		BattleStartPublicTimeSpan_.WriteTo(_1, _repeated_BattleStartPublicTimeSpan_codec);
		if (PickHandTimeOut != 0L)
		{
			_1.WriteRawTag(72);
			_1.WriteInt64(PickHandTimeOut);
		}
		if (AdjustmentTimeOut != 0L)
		{
			_1.WriteRawTag(80);
			_1.WriteInt64(AdjustmentTimeOut);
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
		if (RoomStatus != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomStatus);
		}
		num += Players_.CalculateSize(_repeated_Players_codec);
		if (BattleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleInfo);
		}
		if (Mode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Mode);
		}
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (BORound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BORound);
		}
		if (BattleStartTurnActionTimeSpan != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BattleStartTurnActionTimeSpan);
		}
		num += BattleStartPublicTimeSpan_.CalculateSize(_repeated_BattleStartPublicTimeSpan_codec);
		if (PickHandTimeOut != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PickHandTimeOut);
		}
		if (AdjustmentTimeOut != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AdjustmentTimeOut);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaBattleLiveRoomInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.RoomStatus != 0)
		{
			RoomStatus = _1.RoomStatus;
		}
		Players_.Add(_1.Players_);
		if (_1.BattleInfo_ != null)
		{
			if (BattleInfo_ == null)
			{
				BattleInfo_ = new ProPeakArenaBattleLiveRoomBattleInfo();
			}
			BattleInfo.MergeFrom(_1.BattleInfo);
		}
		if (_1.Mode != 0)
		{
			Mode = _1.Mode;
		}
		if (_1.Round != 0)
		{
			Round = _1.Round;
		}
		if (_1.BORound != 0)
		{
			BORound = _1.BORound;
		}
		if (_1.BattleStartTurnActionTimeSpan != 0L)
		{
			BattleStartTurnActionTimeSpan = _1.BattleStartTurnActionTimeSpan;
		}
		BattleStartPublicTimeSpan_.Add(_1.BattleStartPublicTimeSpan_);
		if (_1.PickHandTimeOut != 0L)
		{
			PickHandTimeOut = _1.PickHandTimeOut;
		}
		if (_1.AdjustmentTimeOut != 0L)
		{
			AdjustmentTimeOut = _1.AdjustmentTimeOut;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				RoomStatus = _1.ReadInt32();
				break;
			case 18u:
				Players_.AddEntriesFrom(_1, _repeated_Players_codec);
				break;
			case 26u:
				if (BattleInfo_ == null)
				{
					BattleInfo_ = new ProPeakArenaBattleLiveRoomBattleInfo();
				}
				_1.ReadMessage(BattleInfo_);
				break;
			case 32u:
				Mode = _1.ReadInt32();
				break;
			case 40u:
				Round = _1.ReadInt32();
				break;
			case 48u:
				BORound = _1.ReadInt32();
				break;
			case 56u:
				BattleStartTurnActionTimeSpan = _1.ReadInt64();
				break;
			case 64u:
			case 66u:
				BattleStartPublicTimeSpan_.AddEntriesFrom(_1, _repeated_BattleStartPublicTimeSpan_codec);
				break;
			case 72u:
				PickHandTimeOut = _1.ReadInt64();
				break;
			case 80u:
				AdjustmentTimeOut = _1.ReadInt64();
				break;
			}
		}
	}
}
