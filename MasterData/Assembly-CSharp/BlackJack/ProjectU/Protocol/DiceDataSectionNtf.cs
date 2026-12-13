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
	public DiceDataSectionNtf(DiceDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		FreeCount_ = _1.FreeCount_;
		CurrentSlot_ = _1.CurrentSlot_;
		DiceRound_ = _1.DiceRound_;
		LuckyValue_ = _1.LuckyValue_;
		ClaimedRoundList_ = _1.ClaimedRoundList_.Clone();
		DiceHistoryList_ = _1.DiceHistoryList_.Clone();
		ActivityId_ = _1.ActivityId_;
		DailyRollCount_ = _1.DailyRollCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DiceDataSectionNtf Clone()
	{
		return new DiceDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DiceDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(DiceDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (FreeCount != _1.FreeCount)
		{
			return false;
		}
		if (CurrentSlot != _1.CurrentSlot)
		{
			return false;
		}
		if (DiceRound != _1.DiceRound)
		{
			return false;
		}
		if (LuckyValue != _1.LuckyValue)
		{
			return false;
		}
		if (!ClaimedRoundList_.Equals(_1.ClaimedRoundList_))
		{
			return false;
		}
		if (!DiceHistoryList_.Equals(_1.DiceHistoryList_))
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (DailyRollCount != _1.DailyRollCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (FreeCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FreeCount);
		}
		if (CurrentSlot != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CurrentSlot);
		}
		if (DiceRound != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DiceRound);
		}
		if (LuckyValue != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(LuckyValue);
		}
		ClaimedRoundList_.WriteTo(_1, _repeated_ClaimedRoundList_codec);
		DiceHistoryList_.WriteTo(_1, _repeated_DiceHistoryList_codec);
		if (ActivityId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ActivityId);
		}
		if (DailyRollCount != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(DailyRollCount);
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
	public void MergeFrom(DiceDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.FreeCount != 0)
			{
				FreeCount = _1.FreeCount;
			}
			if (_1.CurrentSlot != 0)
			{
				CurrentSlot = _1.CurrentSlot;
			}
			if (_1.DiceRound != 0)
			{
				DiceRound = _1.DiceRound;
			}
			if (_1.LuckyValue != 0)
			{
				LuckyValue = _1.LuckyValue;
			}
			ClaimedRoundList_.Add(_1.ClaimedRoundList_);
			DiceHistoryList_.Add(_1.DiceHistoryList_);
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.DailyRollCount != 0)
			{
				DailyRollCount = _1.DailyRollCount;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Version = _1.ReadUInt32();
				break;
			case 16u:
				FreeCount = _1.ReadInt32();
				break;
			case 24u:
				CurrentSlot = _1.ReadInt32();
				break;
			case 32u:
				DiceRound = _1.ReadInt32();
				break;
			case 40u:
				LuckyValue = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				ClaimedRoundList_.AddEntriesFrom(_1, _repeated_ClaimedRoundList_codec);
				break;
			case 58u:
				DiceHistoryList_.AddEntriesFrom(_1, _repeated_DiceHistoryList_codec);
				break;
			case 64u:
				ActivityId = _1.ReadInt32();
				break;
			case 72u:
				DailyRollCount = _1.ReadInt32();
				break;
			}
		}
	}
}
