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

	public static void InitDailyTributeTimesMax(int _1)
	{
		DailyTributeTimesMax = _1;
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
	public ConfigDataShrineReward(ConfigDataShrineReward _1)
		: this()
	{
		ID_ = _1.ID_;
		RewardLevel_ = _1.RewardLevel_.Clone();
		RewardID_ = _1.RewardID_.Clone();
		BonusRewardWeight_ = _1.BonusRewardWeight_;
		OnlineTime_ = _1.OnlineTime_;
		Cost_ = _1.Cost_;
		Words_ = _1.Words_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineReward Clone()
	{
		return new ConfigDataShrineReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataShrineReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShrineReward _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (!RewardLevel_.Equals(_1.RewardLevel_))
		{
			return false;
		}
		if (!RewardID_.Equals(_1.RewardID_))
		{
			return false;
		}
		if (BonusRewardWeight != _1.BonusRewardWeight)
		{
			return false;
		}
		if (OnlineTime != _1.OnlineTime)
		{
			return false;
		}
		if (Cost != _1.Cost)
		{
			return false;
		}
		if (!Words_.Equals(_1.Words_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		RewardLevel_.WriteTo(_1, _repeated_RewardLevel_codec);
		RewardID_.WriteTo(_1, _repeated_RewardID_codec);
		if (BonusRewardWeight != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BonusRewardWeight);
		}
		if (OnlineTime != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(OnlineTime);
		}
		if (Cost != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Cost);
		}
		Words_.WriteTo(_1, _repeated_Words_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ConfigDataShrineReward _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (RewardLevel_ == CommonFields.DefaultInts)
		{
			RewardLevel_ = CommonFields.TempInts;
			RewardLevel_.Add(_1.RewardLevel_);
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
			RewardLevel_.Add(_1.RewardLevel_);
		}
		if (RewardID_ == CommonFields.DefaultInts)
		{
			RewardID_ = CommonFields.TempInts;
			RewardID_.Add(_1.RewardID_);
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
			RewardID_.Add(_1.RewardID_);
		}
		if (_1.BonusRewardWeight != 0)
		{
			BonusRewardWeight = _1.BonusRewardWeight;
		}
		if (_1.OnlineTime != 0)
		{
			OnlineTime = _1.OnlineTime;
		}
		if (_1.Cost != 0)
		{
			Cost = _1.Cost;
		}
		if (Words_ == CommonFields.DefaultInts)
		{
			Words_ = CommonFields.TempInts;
			Words_.Add(_1.Words_);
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
			Words_.Add(_1.Words_);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (RewardLevel_ == CommonFields.DefaultInts)
				{
					RewardLevel_ = CommonFields.TempInts;
					RewardLevel_.AddEntriesFrom(_1, _repeated_RewardLevel_codec);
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
					RewardLevel_.AddEntriesFrom(_1, _repeated_RewardLevel_codec);
				}
				break;
			case 32u:
			case 34u:
				if (RewardID_ == CommonFields.DefaultInts)
				{
					RewardID_ = CommonFields.TempInts;
					RewardID_.AddEntriesFrom(_1, _repeated_RewardID_codec);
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
					RewardID_.AddEntriesFrom(_1, _repeated_RewardID_codec);
				}
				break;
			case 40u:
				BonusRewardWeight = _1.ReadInt32();
				break;
			case 48u:
				OnlineTime = _1.ReadInt32();
				break;
			case 56u:
				Cost = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (Words_ == CommonFields.DefaultInts)
				{
					Words_ = CommonFields.TempInts;
					Words_.AddEntriesFrom(_1, _repeated_Words_codec);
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
					Words_.AddEntriesFrom(_1, _repeated_Words_codec);
				}
				break;
			}
		}
	}
}
