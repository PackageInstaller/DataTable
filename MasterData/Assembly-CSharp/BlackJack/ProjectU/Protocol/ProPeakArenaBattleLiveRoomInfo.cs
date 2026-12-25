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
	public ProPeakArenaBattleLiveRoomInfo(ProPeakArenaBattleLiveRoomInfo p1)
		: this()
	{
		RoomStatus_ = p1.RoomStatus_;
		Players_ = p1.Players_.Clone();
		BattleInfo_ = ((p1.BattleInfo_ != null) ? p1.BattleInfo_.Clone() : null);
		Mode_ = p1.Mode_;
		Round_ = p1.Round_;
		BORound_ = p1.BORound_;
		BattleStartTurnActionTimeSpan_ = p1.BattleStartTurnActionTimeSpan_;
		BattleStartPublicTimeSpan_ = p1.BattleStartPublicTimeSpan_.Clone();
		PickHandTimeOut_ = p1.PickHandTimeOut_;
		AdjustmentTimeOut_ = p1.AdjustmentTimeOut_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleLiveRoomInfo Clone()
	{
		return new ProPeakArenaBattleLiveRoomInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaBattleLiveRoomInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBattleLiveRoomInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RoomStatus != p1.RoomStatus)
		{
			return false;
		}
		if (!Players_.Equals(p1.Players_))
		{
			return false;
		}
		if (!object.Equals(BattleInfo, p1.BattleInfo))
		{
			return false;
		}
		if (Mode != p1.Mode)
		{
			return false;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (BORound != p1.BORound)
		{
			return false;
		}
		if (BattleStartTurnActionTimeSpan != p1.BattleStartTurnActionTimeSpan)
		{
			return false;
		}
		if (!BattleStartPublicTimeSpan_.Equals(p1.BattleStartPublicTimeSpan_))
		{
			return false;
		}
		if (PickHandTimeOut != p1.PickHandTimeOut)
		{
			return false;
		}
		if (AdjustmentTimeOut != p1.AdjustmentTimeOut)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RoomStatus != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RoomStatus);
		}
		Players_.WriteTo(p1, _repeated_Players_codec);
		if (BattleInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(BattleInfo);
		}
		if (Mode != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Mode);
		}
		if (Round != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Round);
		}
		if (BORound != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BORound);
		}
		if (BattleStartTurnActionTimeSpan != 0L)
		{
			p1.WriteRawTag(56);
			p1.WriteInt64(BattleStartTurnActionTimeSpan);
		}
		BattleStartPublicTimeSpan_.WriteTo(p1, _repeated_BattleStartPublicTimeSpan_codec);
		if (PickHandTimeOut != 0L)
		{
			p1.WriteRawTag(72);
			p1.WriteInt64(PickHandTimeOut);
		}
		if (AdjustmentTimeOut != 0L)
		{
			p1.WriteRawTag(80);
			p1.WriteInt64(AdjustmentTimeOut);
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
	public void MergeFrom(ProPeakArenaBattleLiveRoomInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.RoomStatus != 0)
		{
			RoomStatus = p1.RoomStatus;
		}
		Players_.Add(p1.Players_);
		if (p1.BattleInfo_ != null)
		{
			if (BattleInfo_ == null)
			{
				BattleInfo_ = new ProPeakArenaBattleLiveRoomBattleInfo();
			}
			BattleInfo.MergeFrom(p1.BattleInfo);
		}
		if (p1.Mode != 0)
		{
			Mode = p1.Mode;
		}
		if (p1.Round != 0)
		{
			Round = p1.Round;
		}
		if (p1.BORound != 0)
		{
			BORound = p1.BORound;
		}
		if (p1.BattleStartTurnActionTimeSpan != 0L)
		{
			BattleStartTurnActionTimeSpan = p1.BattleStartTurnActionTimeSpan;
		}
		BattleStartPublicTimeSpan_.Add(p1.BattleStartPublicTimeSpan_);
		if (p1.PickHandTimeOut != 0L)
		{
			PickHandTimeOut = p1.PickHandTimeOut;
		}
		if (p1.AdjustmentTimeOut != 0L)
		{
			AdjustmentTimeOut = p1.AdjustmentTimeOut;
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
				RoomStatus = p1.ReadInt32();
				break;
			case 18u:
				Players_.AddEntriesFrom(p1, _repeated_Players_codec);
				break;
			case 26u:
				if (BattleInfo_ == null)
				{
					BattleInfo_ = new ProPeakArenaBattleLiveRoomBattleInfo();
				}
				p1.ReadMessage(BattleInfo_);
				break;
			case 32u:
				Mode = p1.ReadInt32();
				break;
			case 40u:
				Round = p1.ReadInt32();
				break;
			case 48u:
				BORound = p1.ReadInt32();
				break;
			case 56u:
				BattleStartTurnActionTimeSpan = p1.ReadInt64();
				break;
			case 64u:
			case 66u:
				BattleStartPublicTimeSpan_.AddEntriesFrom(p1, _repeated_BattleStartPublicTimeSpan_codec);
				break;
			case 72u:
				PickHandTimeOut = p1.ReadInt64();
				break;
			case 80u:
				AdjustmentTimeOut = p1.ReadInt64();
				break;
			}
		}
	}
}
