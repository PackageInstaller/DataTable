using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeCharacterGiveGiftInfo : IMessage<ConfigDataHomeCharacterGiveGiftInfo>, IMessage, IEquatable<ConfigDataHomeCharacterGiveGiftInfo>, IDeepCloneable<ConfigDataHomeCharacterGiveGiftInfo>
{
	private static readonly MessageParser<ConfigDataHomeCharacterGiveGiftInfo> _parser = new MessageParser<ConfigDataHomeCharacterGiveGiftInfo>(() => new ConfigDataHomeCharacterGiveGiftInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LoveListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_LoveList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> LoveList_ = CommonFields.DefaultInts;

	public const int LovePercentageFieldNumber = 4;

	private int LovePercentage_;

	public const int DisagreeableListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_DisagreeableList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> DisagreeableList_ = CommonFields.DefaultInts;

	public const int DisagreeablePercentageFieldNumber = 6;

	private int DisagreeablePercentage_;

	public const int LevelRewardsFieldNumber = 7;

	private static readonly FieldCodec<HomeCharacterLevelRewardInfo> _repeated_LevelRewards_codec = FieldCodec.ForMessage(58u, HomeCharacterLevelRewardInfo.Parser);

	private RepeatedField<HomeCharacterLevelRewardInfo> LevelRewards_ = CommonFields.DefaultHomeCharacterLevelRewardInfos;

	public const int ExceptDailyMissionListFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_ExceptDailyMissionList_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> ExceptDailyMissionList_ = CommonFields.DefaultInts;

	public const int EnjoyPerformanceFieldNumber = 9;

	private int EnjoyPerformance_;

	public const int NormalPerformanceFieldNumber = 10;

	private int NormalPerformance_;

	public const int DislikePerformanceFieldNumber = 11;

	private int DislikePerformance_;

	public const int LevelRewardsDescStrKeyFieldNumber = 12;

	private string LevelRewardsDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeCharacterGiveGiftInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeCharacterGiveGiftInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LoveList => LoveList_;

	[DebuggerNonUserCode]
	public int LovePercentage
	{
		get
		{
			return LovePercentage_;
		}
		set
		{
			LovePercentage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DisagreeableList => DisagreeableList_;

	[DebuggerNonUserCode]
	public int DisagreeablePercentage
	{
		get
		{
			return DisagreeablePercentage_;
		}
		set
		{
			DisagreeablePercentage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<HomeCharacterLevelRewardInfo> LevelRewards => LevelRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ExceptDailyMissionList => ExceptDailyMissionList_;

	[DebuggerNonUserCode]
	public int EnjoyPerformance
	{
		get
		{
			return EnjoyPerformance_;
		}
		set
		{
			EnjoyPerformance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalPerformance
	{
		get
		{
			return NormalPerformance_;
		}
		set
		{
			NormalPerformance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DislikePerformance
	{
		get
		{
			return DislikePerformance_;
		}
		set
		{
			DislikePerformance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string LevelRewardsDescStrKey
	{
		get
		{
			return LevelRewardsDescStrKey_;
		}
		set
		{
			LevelRewardsDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LevelRewardsDesc => ConfigDataUtils._0024kGb(LevelRewardsDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataHomeCharacterGiveGiftInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharacterGiveGiftInfo(ConfigDataHomeCharacterGiveGiftInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LoveList_ = _1.LoveList_.Clone();
		LovePercentage_ = _1.LovePercentage_;
		DisagreeableList_ = _1.DisagreeableList_.Clone();
		DisagreeablePercentage_ = _1.DisagreeablePercentage_;
		LevelRewards_ = _1.LevelRewards_.Clone();
		ExceptDailyMissionList_ = _1.ExceptDailyMissionList_.Clone();
		EnjoyPerformance_ = _1.EnjoyPerformance_;
		NormalPerformance_ = _1.NormalPerformance_;
		DislikePerformance_ = _1.DislikePerformance_;
		LevelRewardsDescStrKey_ = _1.LevelRewardsDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharacterGiveGiftInfo Clone()
	{
		return new ConfigDataHomeCharacterGiveGiftInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeCharacterGiveGiftInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeCharacterGiveGiftInfo _1)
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
		if (!LoveList_.Equals(_1.LoveList_))
		{
			return false;
		}
		if (LovePercentage != _1.LovePercentage)
		{
			return false;
		}
		if (!DisagreeableList_.Equals(_1.DisagreeableList_))
		{
			return false;
		}
		if (DisagreeablePercentage != _1.DisagreeablePercentage)
		{
			return false;
		}
		if (!LevelRewards_.Equals(_1.LevelRewards_))
		{
			return false;
		}
		if (!ExceptDailyMissionList_.Equals(_1.ExceptDailyMissionList_))
		{
			return false;
		}
		if (EnjoyPerformance != _1.EnjoyPerformance)
		{
			return false;
		}
		if (NormalPerformance != _1.NormalPerformance)
		{
			return false;
		}
		if (DislikePerformance != _1.DislikePerformance)
		{
			return false;
		}
		if (LevelRewardsDescStrKey != _1.LevelRewardsDescStrKey)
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
		num ^= LoveList_.GetHashCode();
		if (LovePercentage != 0)
		{
			num ^= LovePercentage.GetHashCode();
		}
		num ^= DisagreeableList_.GetHashCode();
		if (DisagreeablePercentage != 0)
		{
			num ^= DisagreeablePercentage.GetHashCode();
		}
		num ^= LevelRewards_.GetHashCode();
		num ^= ExceptDailyMissionList_.GetHashCode();
		if (EnjoyPerformance != 0)
		{
			num ^= EnjoyPerformance.GetHashCode();
		}
		if (NormalPerformance != 0)
		{
			num ^= NormalPerformance.GetHashCode();
		}
		if (DislikePerformance != 0)
		{
			num ^= DislikePerformance.GetHashCode();
		}
		if (LevelRewardsDescStrKey.Length != 0)
		{
			num ^= LevelRewardsDescStrKey.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		LoveList_.WriteTo(_1, _repeated_LoveList_codec);
		if (LovePercentage != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LovePercentage);
		}
		DisagreeableList_.WriteTo(_1, _repeated_DisagreeableList_codec);
		if (DisagreeablePercentage != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DisagreeablePercentage);
		}
		LevelRewards_.WriteTo(_1, _repeated_LevelRewards_codec);
		ExceptDailyMissionList_.WriteTo(_1, _repeated_ExceptDailyMissionList_codec);
		if (EnjoyPerformance != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(EnjoyPerformance);
		}
		if (NormalPerformance != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(NormalPerformance);
		}
		if (DislikePerformance != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(DislikePerformance);
		}
		if (LevelRewardsDescStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(LevelRewardsDescStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += LoveList_.CalculateSize(_repeated_LoveList_codec);
		if (LovePercentage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LovePercentage);
		}
		num += DisagreeableList_.CalculateSize(_repeated_DisagreeableList_codec);
		if (DisagreeablePercentage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DisagreeablePercentage);
		}
		num += LevelRewards_.CalculateSize(_repeated_LevelRewards_codec);
		num += ExceptDailyMissionList_.CalculateSize(_repeated_ExceptDailyMissionList_codec);
		if (EnjoyPerformance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnjoyPerformance);
		}
		if (NormalPerformance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalPerformance);
		}
		if (DislikePerformance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DislikePerformance);
		}
		if (LevelRewardsDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LevelRewardsDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeCharacterGiveGiftInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (LoveList_ == CommonFields.DefaultInts)
		{
			LoveList_ = CommonFields.TempInts;
			LoveList_.Add(_1.LoveList_);
			if (LoveList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LoveList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LoveList_.Add(_1.LoveList_);
		}
		if (_1.LovePercentage != 0)
		{
			LovePercentage = _1.LovePercentage;
		}
		if (DisagreeableList_ == CommonFields.DefaultInts)
		{
			DisagreeableList_ = CommonFields.TempInts;
			DisagreeableList_.Add(_1.DisagreeableList_);
			if (DisagreeableList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DisagreeableList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DisagreeableList_.Add(_1.DisagreeableList_);
		}
		if (_1.DisagreeablePercentage != 0)
		{
			DisagreeablePercentage = _1.DisagreeablePercentage;
		}
		if (LevelRewards_ == CommonFields.DefaultHomeCharacterLevelRewardInfos)
		{
			LevelRewards_ = CommonFields.TempHomeCharacterLevelRewardInfos;
			LevelRewards_.Add(_1.LevelRewards_);
			if (LevelRewards_.Count != 0)
			{
				CommonFields.TempHomeCharacterLevelRewardInfos = new RepeatedField<HomeCharacterLevelRewardInfo>();
			}
			else
			{
				LevelRewards_ = CommonFields.DefaultHomeCharacterLevelRewardInfos;
			}
		}
		else
		{
			LevelRewards_.Add(_1.LevelRewards_);
		}
		if (ExceptDailyMissionList_ == CommonFields.DefaultInts)
		{
			ExceptDailyMissionList_ = CommonFields.TempInts;
			ExceptDailyMissionList_.Add(_1.ExceptDailyMissionList_);
			if (ExceptDailyMissionList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExceptDailyMissionList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExceptDailyMissionList_.Add(_1.ExceptDailyMissionList_);
		}
		if (_1.EnjoyPerformance != 0)
		{
			EnjoyPerformance = _1.EnjoyPerformance;
		}
		if (_1.NormalPerformance != 0)
		{
			NormalPerformance = _1.NormalPerformance;
		}
		if (_1.DislikePerformance != 0)
		{
			DislikePerformance = _1.DislikePerformance;
		}
		if (_1.LevelRewardsDescStrKey.Length != 0)
		{
			LevelRewardsDescStrKey = _1.LevelRewardsDescStrKey;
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
				if (LoveList_ == CommonFields.DefaultInts)
				{
					LoveList_ = CommonFields.TempInts;
					LoveList_.AddEntriesFrom(_1, _repeated_LoveList_codec);
					if (LoveList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LoveList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LoveList_.AddEntriesFrom(_1, _repeated_LoveList_codec);
				}
				break;
			case 32u:
				LovePercentage = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (DisagreeableList_ == CommonFields.DefaultInts)
				{
					DisagreeableList_ = CommonFields.TempInts;
					DisagreeableList_.AddEntriesFrom(_1, _repeated_DisagreeableList_codec);
					if (DisagreeableList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DisagreeableList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DisagreeableList_.AddEntriesFrom(_1, _repeated_DisagreeableList_codec);
				}
				break;
			case 48u:
				DisagreeablePercentage = _1.ReadInt32();
				break;
			case 58u:
				if (LevelRewards_ == CommonFields.DefaultHomeCharacterLevelRewardInfos)
				{
					LevelRewards_ = CommonFields.TempHomeCharacterLevelRewardInfos;
					LevelRewards_.AddEntriesFrom(_1, _repeated_LevelRewards_codec);
					if (LevelRewards_.Count != 0)
					{
						CommonFields.TempHomeCharacterLevelRewardInfos = new RepeatedField<HomeCharacterLevelRewardInfo>();
					}
					else
					{
						LevelRewards_ = CommonFields.DefaultHomeCharacterLevelRewardInfos;
					}
				}
				else
				{
					LevelRewards_.AddEntriesFrom(_1, _repeated_LevelRewards_codec);
				}
				break;
			case 64u:
			case 66u:
				if (ExceptDailyMissionList_ == CommonFields.DefaultInts)
				{
					ExceptDailyMissionList_ = CommonFields.TempInts;
					ExceptDailyMissionList_.AddEntriesFrom(_1, _repeated_ExceptDailyMissionList_codec);
					if (ExceptDailyMissionList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExceptDailyMissionList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExceptDailyMissionList_.AddEntriesFrom(_1, _repeated_ExceptDailyMissionList_codec);
				}
				break;
			case 72u:
				EnjoyPerformance = _1.ReadInt32();
				break;
			case 80u:
				NormalPerformance = _1.ReadInt32();
				break;
			case 88u:
				DislikePerformance = _1.ReadInt32();
				break;
			case 98u:
				LevelRewardsDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
