using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DiceDataSectionNtf : IMessage<DiceDataSectionNtf>, IMessage, IEquatable<DiceDataSectionNtf>, IDeepCloneable<DiceDataSectionNtf>
{
	private static readonly MessageParser<DiceDataSectionNtf> _parser = new MessageParser<DiceDataSectionNtf>(() => new DiceDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int FreeCountFieldNumber = 2;

	private int FreeCount_;

	public const int CurrentSlotFieldNumber = 3;

	private int CurrentSlot_;

	public const int DiceRoundFieldNumber = 4;

	private int DiceRound_;

	public const int LuckyValueFieldNumber = 5;

	private int LuckyValue_;

	public const int ClaimedRoundListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ClaimedRoundList_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> ClaimedRoundList_ = new RepeatedField<int>();

	public const int DiceHistoryListFieldNumber = 7;

	private static readonly FieldCodec<ProDiceHistoryInfo> _repeated_DiceHistoryList_codec = FieldCodec.ForMessage(58u, ProDiceHistoryInfo.Parser);

	private readonly RepeatedField<ProDiceHistoryInfo> DiceHistoryList_ = new RepeatedField<ProDiceHistoryInfo>();

	public const int ActivityIdFieldNumber = 8;

	private int ActivityId_;

	public const int DailyRollCountFieldNumber = 9;

	private int DailyRollCount_;

	[DebuggerNonUserCode]
	public static MessageParser<DiceDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FreeCount
	{
		get
		{
			return FreeCount_;
		}
		set
		{
			FreeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrentSlot
	{
		get
		{
			return CurrentSlot_;
		}
		set
		{
			CurrentSlot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DiceRound
	{
		get
		{
			return DiceRound_;
		}
		set
		{
			DiceRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LuckyValue
	{
		get
		{
			return LuckyValue_;
		}
		set
		{
			LuckyValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ClaimedRoundList => ClaimedRoundList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDiceHistoryInfo> DiceHistoryList => DiceHistoryList_;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyRollCount
	{
		get
		{
			return DailyRollCount_;
		}
		set
		{
			DailyRollCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DiceDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public DiceDataSectionNtf(DiceDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		FreeCount_ = p1.FreeCount_;
		CurrentSlot_ = p1.CurrentSlot_;
		DiceRound_ = p1.DiceRound_;
		LuckyValue_ = p1.LuckyValue_;
		ClaimedRoundList_ = p1.ClaimedRoundList_.Clone();
		DiceHistoryList_ = p1.DiceHistoryList_.Clone();
		ActivityId_ = p1.ActivityId_;
		DailyRollCount_ = p1.DailyRollCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DiceDataSectionNtf Clone()
	{
		return new DiceDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DiceDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(DiceDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (FreeCount != p1.FreeCount)
		{
			return false;
		}
		if (CurrentSlot != p1.CurrentSlot)
		{
			return false;
		}
		if (DiceRound != p1.DiceRound)
		{
			return false;
		}
		if (LuckyValue != p1.LuckyValue)
		{
			return false;
		}
		if (!ClaimedRoundList_.Equals(p1.ClaimedRoundList_))
		{
			return false;
		}
		if (!DiceHistoryList_.Equals(p1.DiceHistoryList_))
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (DailyRollCount != p1.DailyRollCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (FreeCount != 0)
		{
			num ^= FreeCount.GetHashCode();
		}
		if (CurrentSlot != 0)
		{
			num ^= CurrentSlot.GetHashCode();
		}
		if (DiceRound != 0)
		{
			num ^= DiceRound.GetHashCode();
		}
		if (LuckyValue != 0)
		{
			num ^= LuckyValue.GetHashCode();
		}
		num ^= ClaimedRoundList_.GetHashCode();
		num ^= DiceHistoryList_.GetHashCode();
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (DailyRollCount != 0)
		{
			num ^= DailyRollCount.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (FreeCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FreeCount);
		}
		if (CurrentSlot != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CurrentSlot);
		}
		if (DiceRound != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DiceRound);
		}
		if (LuckyValue != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LuckyValue);
		}
		ClaimedRoundList_.WriteTo(p1, _repeated_ClaimedRoundList_codec);
		DiceHistoryList_.WriteTo(p1, _repeated_DiceHistoryList_codec);
		if (ActivityId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ActivityId);
		}
		if (DailyRollCount != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(DailyRollCount);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (FreeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FreeCount);
		}
		if (CurrentSlot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentSlot);
		}
		if (DiceRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiceRound);
		}
		if (LuckyValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LuckyValue);
		}
		num += ClaimedRoundList_.CalculateSize(_repeated_ClaimedRoundList_codec);
		num += DiceHistoryList_.CalculateSize(_repeated_DiceHistoryList_codec);
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (DailyRollCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyRollCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DiceDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.FreeCount != 0)
			{
				FreeCount = p1.FreeCount;
			}
			if (p1.CurrentSlot != 0)
			{
				CurrentSlot = p1.CurrentSlot;
			}
			if (p1.DiceRound != 0)
			{
				DiceRound = p1.DiceRound;
			}
			if (p1.LuckyValue != 0)
			{
				LuckyValue = p1.LuckyValue;
			}
			ClaimedRoundList_.Add(p1.ClaimedRoundList_);
			DiceHistoryList_.Add(p1.DiceHistoryList_);
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.DailyRollCount != 0)
			{
				DailyRollCount = p1.DailyRollCount;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				Version = p1.ReadUInt32();
				break;
			case 16u:
				FreeCount = p1.ReadInt32();
				break;
			case 24u:
				CurrentSlot = p1.ReadInt32();
				break;
			case 32u:
				DiceRound = p1.ReadInt32();
				break;
			case 40u:
				LuckyValue = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				ClaimedRoundList_.AddEntriesFrom(p1, _repeated_ClaimedRoundList_codec);
				break;
			case 58u:
				DiceHistoryList_.AddEntriesFrom(p1, _repeated_DiceHistoryList_codec);
				break;
			case 64u:
				ActivityId = p1.ReadInt32();
				break;
			case 72u:
				DailyRollCount = p1.ReadInt32();
				break;
			}
		}
	}
}
