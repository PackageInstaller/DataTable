using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataShrineReward : IMessage<ConfigDataShrineReward>, IMessage, IEquatable<ConfigDataShrineReward>, IDeepCloneable<ConfigDataShrineReward>
{
	private static int DailyTributeTimesMax;

	private static readonly MessageParser<ConfigDataShrineReward> _parser = new MessageParser<ConfigDataShrineReward>(() => new ConfigDataShrineReward());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RewardLevelFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_RewardLevel_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> RewardLevel_ = CommonFields.DefaultInts;

	public const int RewardIDFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RewardID_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> RewardID_ = CommonFields.DefaultInts;

	public const int BonusRewardWeightFieldNumber = 5;

	private int BonusRewardWeight_;

	public const int OnlineTimeFieldNumber = 6;

	private int OnlineTime_;

	public const int CostFieldNumber = 7;

	private int Cost_;

	public const int WordsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_Words_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> Words_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataShrineReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataShrineRewardReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardLevel => RewardLevel_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardID => RewardID_;

	[DebuggerNonUserCode]
	public int BonusRewardWeight
	{
		get
		{
			return BonusRewardWeight_;
		}
		set
		{
			BonusRewardWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OnlineTime
	{
		get
		{
			return OnlineTime_;
		}
		set
		{
			OnlineTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Cost
	{
		get
		{
			return Cost_;
		}
		set
		{
			Cost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Words => Words_;

	public static void InitDailyTributeTimesMax(int p1)
	{
		DailyTributeTimesMax = p1;
	}

	public static int GetDailyTributeTimesMax()
	{
		return DailyTributeTimesMax;
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineReward()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineReward(ConfigDataShrineReward p1)
		: this()
	{
		ID_ = p1.ID_;
		RewardLevel_ = p1.RewardLevel_.Clone();
		RewardID_ = p1.RewardID_.Clone();
		BonusRewardWeight_ = p1.BonusRewardWeight_;
		OnlineTime_ = p1.OnlineTime_;
		Cost_ = p1.Cost_;
		Words_ = p1.Words_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineReward Clone()
	{
		return new ConfigDataShrineReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataShrineReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShrineReward p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!RewardLevel_.Equals(p1.RewardLevel_))
		{
			return false;
		}
		if (!RewardID_.Equals(p1.RewardID_))
		{
			return false;
		}
		if (BonusRewardWeight != p1.BonusRewardWeight)
		{
			return false;
		}
		if (OnlineTime != p1.OnlineTime)
		{
			return false;
		}
		if (Cost != p1.Cost)
		{
			return false;
		}
		if (!Words_.Equals(p1.Words_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= RewardLevel_.GetHashCode();
		num ^= RewardID_.GetHashCode();
		if (BonusRewardWeight != 0)
		{
			num ^= BonusRewardWeight.GetHashCode();
		}
		if (OnlineTime != 0)
		{
			num ^= OnlineTime.GetHashCode();
		}
		if (Cost != 0)
		{
			num ^= Cost.GetHashCode();
		}
		num ^= Words_.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		RewardLevel_.WriteTo(p1, _repeated_RewardLevel_codec);
		RewardID_.WriteTo(p1, _repeated_RewardID_codec);
		if (BonusRewardWeight != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BonusRewardWeight);
		}
		if (OnlineTime != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(OnlineTime);
		}
		if (Cost != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Cost);
		}
		Words_.WriteTo(p1, _repeated_Words_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += RewardLevel_.CalculateSize(_repeated_RewardLevel_codec);
		num += RewardID_.CalculateSize(_repeated_RewardID_codec);
		if (BonusRewardWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BonusRewardWeight);
		}
		if (OnlineTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OnlineTime);
		}
		if (Cost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cost);
		}
		num += Words_.CalculateSize(_repeated_Words_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataShrineReward p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (RewardLevel_ == CommonFields.DefaultInts)
		{
			RewardLevel_ = CommonFields.TempInts;
			RewardLevel_.Add(p1.RewardLevel_);
			if (RewardLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RewardLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RewardLevel_.Add(p1.RewardLevel_);
		}
		if (RewardID_ == CommonFields.DefaultInts)
		{
			RewardID_ = CommonFields.TempInts;
			RewardID_.Add(p1.RewardID_);
			if (RewardID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RewardID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RewardID_.Add(p1.RewardID_);
		}
		if (p1.BonusRewardWeight != 0)
		{
			BonusRewardWeight = p1.BonusRewardWeight;
		}
		if (p1.OnlineTime != 0)
		{
			OnlineTime = p1.OnlineTime;
		}
		if (p1.Cost != 0)
		{
			Cost = p1.Cost;
		}
		if (Words_ == CommonFields.DefaultInts)
		{
			Words_ = CommonFields.TempInts;
			Words_.Add(p1.Words_);
			if (Words_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Words_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Words_.Add(p1.Words_);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (RewardLevel_ == CommonFields.DefaultInts)
				{
					RewardLevel_ = CommonFields.TempInts;
					RewardLevel_.AddEntriesFrom(p1, _repeated_RewardLevel_codec);
					if (RewardLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RewardLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RewardLevel_.AddEntriesFrom(p1, _repeated_RewardLevel_codec);
				}
				break;
			case 32u:
			case 34u:
				if (RewardID_ == CommonFields.DefaultInts)
				{
					RewardID_ = CommonFields.TempInts;
					RewardID_.AddEntriesFrom(p1, _repeated_RewardID_codec);
					if (RewardID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RewardID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RewardID_.AddEntriesFrom(p1, _repeated_RewardID_codec);
				}
				break;
			case 40u:
				BonusRewardWeight = p1.ReadInt32();
				break;
			case 48u:
				OnlineTime = p1.ReadInt32();
				break;
			case 56u:
				Cost = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (Words_ == CommonFields.DefaultInts)
				{
					Words_ = CommonFields.TempInts;
					Words_.AddEntriesFrom(p1, _repeated_Words_codec);
					if (Words_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Words_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Words_.AddEntriesFrom(p1, _repeated_Words_codec);
				}
				break;
			}
		}
	}
}
