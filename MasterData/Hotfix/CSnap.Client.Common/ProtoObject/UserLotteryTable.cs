using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserLotteryTable : IMessage<UserLotteryTable>, IMessage, IEquatable<UserLotteryTable>, IDeepCloneable<UserLotteryTable>
{
	private static readonly MessageParser<UserLotteryTable> _parser = new MessageParser<UserLotteryTable>(() => new UserLotteryTable());

	private UnknownFieldSet _unknownFields;

	public const int IndexListFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_indexList_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> indexList_ = new RepeatedField<int>();

	public const int FirstDrawFieldNumber = 2;

	private bool firstDraw_;

	public const int FirstGiftFieldNumber = 3;

	private bool firstGift_;

	public const int TotalCountFieldNumber = 4;

	private int totalCount_;

	public const int IsMainRewardFieldNumber = 5;

	private bool isMainReward_;

	public const int ResetCountFieldNumber = 6;

	private int resetCount_;

	public const int TotalCostCountFieldNumber = 7;

	private long totalCostCount_;

	public const int RewardRecordFieldNumber = 8;

	private static readonly MapField<int, bool>.Codec _map_rewardRecord_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 66u);

	private readonly MapField<int, bool> rewardRecord_ = new MapField<int, bool>();

	public const int MailFlagMapFieldNumber = 9;

	private static readonly MapField<int, bool>.Codec _map_mailFlagMap_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 74u);

	private readonly MapField<int, bool> mailFlagMap_ = new MapField<int, bool>();

	[DebuggerNonUserCode]
	public static MessageParser<UserLotteryTable> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> IndexList => indexList_;

	[DebuggerNonUserCode]
	public bool FirstDraw
	{
		get
		{
			return firstDraw_;
		}
		set
		{
			firstDraw_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FirstGift
	{
		get
		{
			return firstGift_;
		}
		set
		{
			firstGift_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsMainReward
	{
		get
		{
			return isMainReward_;
		}
		set
		{
			isMainReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ResetCount
	{
		get
		{
			return resetCount_;
		}
		set
		{
			resetCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long TotalCostCount
	{
		get
		{
			return totalCostCount_;
		}
		set
		{
			totalCostCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, bool> RewardRecord => rewardRecord_;

	[DebuggerNonUserCode]
	public MapField<int, bool> MailFlagMap => mailFlagMap_;

	[DebuggerNonUserCode]
	public UserLotteryTable()
	{
	}

	[DebuggerNonUserCode]
	public UserLotteryTable(UserLotteryTable other)
		: this()
	{
		indexList_ = other.indexList_.Clone();
		firstDraw_ = other.firstDraw_;
		firstGift_ = other.firstGift_;
		totalCount_ = other.totalCount_;
		isMainReward_ = other.isMainReward_;
		resetCount_ = other.resetCount_;
		totalCostCount_ = other.totalCostCount_;
		rewardRecord_ = other.rewardRecord_.Clone();
		mailFlagMap_ = other.mailFlagMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserLotteryTable Clone()
	{
		return new UserLotteryTable(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserLotteryTable);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserLotteryTable other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!indexList_.Equals(other.indexList_))
		{
			return false;
		}
		if (FirstDraw != other.FirstDraw)
		{
			return false;
		}
		if (FirstGift != other.FirstGift)
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
		{
			return false;
		}
		if (IsMainReward != other.IsMainReward)
		{
			return false;
		}
		if (ResetCount != other.ResetCount)
		{
			return false;
		}
		if (TotalCostCount != other.TotalCostCount)
		{
			return false;
		}
		if (!RewardRecord.Equals(other.RewardRecord))
		{
			return false;
		}
		if (!MailFlagMap.Equals(other.MailFlagMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= indexList_.GetHashCode();
		if (FirstDraw)
		{
			num ^= FirstDraw.GetHashCode();
		}
		if (FirstGift)
		{
			num ^= FirstGift.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
		}
		if (IsMainReward)
		{
			num ^= IsMainReward.GetHashCode();
		}
		if (ResetCount != 0)
		{
			num ^= ResetCount.GetHashCode();
		}
		if (TotalCostCount != 0L)
		{
			num ^= TotalCostCount.GetHashCode();
		}
		num ^= RewardRecord.GetHashCode();
		num ^= MailFlagMap.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		indexList_.WriteTo(output, _repeated_indexList_codec);
		if (FirstDraw)
		{
			output.WriteRawTag(16);
			output.WriteBool(FirstDraw);
		}
		if (FirstGift)
		{
			output.WriteRawTag(24);
			output.WriteBool(FirstGift);
		}
		if (TotalCount != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(TotalCount);
		}
		if (IsMainReward)
		{
			output.WriteRawTag(40);
			output.WriteBool(IsMainReward);
		}
		if (ResetCount != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(ResetCount);
		}
		if (TotalCostCount != 0L)
		{
			output.WriteRawTag(56);
			output.WriteInt64(TotalCostCount);
		}
		rewardRecord_.WriteTo(output, _map_rewardRecord_codec);
		mailFlagMap_.WriteTo(output, _map_mailFlagMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += indexList_.CalculateSize(_repeated_indexList_codec);
		if (FirstDraw)
		{
			num += 2;
		}
		if (FirstGift)
		{
			num += 2;
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (IsMainReward)
		{
			num += 2;
		}
		if (ResetCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ResetCount);
		}
		if (TotalCostCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalCostCount);
		}
		num += rewardRecord_.CalculateSize(_map_rewardRecord_codec);
		num += mailFlagMap_.CalculateSize(_map_mailFlagMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserLotteryTable other)
	{
		if (other != null)
		{
			indexList_.Add(other.indexList_);
			if (other.FirstDraw)
			{
				FirstDraw = other.FirstDraw;
			}
			if (other.FirstGift)
			{
				FirstGift = other.FirstGift;
			}
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
			}
			if (other.IsMainReward)
			{
				IsMainReward = other.IsMainReward;
			}
			if (other.ResetCount != 0)
			{
				ResetCount = other.ResetCount;
			}
			if (other.TotalCostCount != 0L)
			{
				TotalCostCount = other.TotalCostCount;
			}
			rewardRecord_.Add(other.rewardRecord_);
			mailFlagMap_.Add(other.mailFlagMap_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
			case 10u:
				indexList_.AddEntriesFrom(input, _repeated_indexList_codec);
				break;
			case 16u:
				FirstDraw = input.ReadBool();
				break;
			case 24u:
				FirstGift = input.ReadBool();
				break;
			case 32u:
				TotalCount = input.ReadInt32();
				break;
			case 40u:
				IsMainReward = input.ReadBool();
				break;
			case 48u:
				ResetCount = input.ReadInt32();
				break;
			case 56u:
				TotalCostCount = input.ReadInt64();
				break;
			case 66u:
				rewardRecord_.AddEntriesFrom(input, _map_rewardRecord_codec);
				break;
			case 74u:
				mailFlagMap_.AddEntriesFrom(input, _map_mailFlagMap_codec);
				break;
			}
		}
	}
}
