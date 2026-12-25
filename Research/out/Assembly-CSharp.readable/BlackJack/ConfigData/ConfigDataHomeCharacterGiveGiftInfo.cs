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

	public string LevelRewardsDesc => ConfigDataUtils._0024Shb(LevelRewardsDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataHomeCharacterGiveGiftInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharacterGiveGiftInfo(ConfigDataHomeCharacterGiveGiftInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LoveList_ = p1.LoveList_.Clone();
		LovePercentage_ = p1.LovePercentage_;
		DisagreeableList_ = p1.DisagreeableList_.Clone();
		DisagreeablePercentage_ = p1.DisagreeablePercentage_;
		LevelRewards_ = p1.LevelRewards_.Clone();
		ExceptDailyMissionList_ = p1.ExceptDailyMissionList_.Clone();
		EnjoyPerformance_ = p1.EnjoyPerformance_;
		NormalPerformance_ = p1.NormalPerformance_;
		DislikePerformance_ = p1.DislikePerformance_;
		LevelRewardsDescStrKey_ = p1.LevelRewardsDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharacterGiveGiftInfo Clone()
	{
		return new ConfigDataHomeCharacterGiveGiftInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeCharacterGiveGiftInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeCharacterGiveGiftInfo p1)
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
		if (!LoveList_.Equals(p1.LoveList_))
		{
			return false;
		}
		if (LovePercentage != p1.LovePercentage)
		{
			return false;
		}
		if (!DisagreeableList_.Equals(p1.DisagreeableList_))
		{
			return false;
		}
		if (DisagreeablePercentage != p1.DisagreeablePercentage)
		{
			return false;
		}
		if (!LevelRewards_.Equals(p1.LevelRewards_))
		{
			return false;
		}
		if (!ExceptDailyMissionList_.Equals(p1.ExceptDailyMissionList_))
		{
			return false;
		}
		if (EnjoyPerformance != p1.EnjoyPerformance)
		{
			return false;
		}
		if (NormalPerformance != p1.NormalPerformance)
		{
			return false;
		}
		if (DislikePerformance != p1.DislikePerformance)
		{
			return false;
		}
		if (LevelRewardsDescStrKey != p1.LevelRewardsDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		LoveList_.WriteTo(p1, _repeated_LoveList_codec);
		if (LovePercentage != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LovePercentage);
		}
		DisagreeableList_.WriteTo(p1, _repeated_DisagreeableList_codec);
		if (DisagreeablePercentage != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DisagreeablePercentage);
		}
		LevelRewards_.WriteTo(p1, _repeated_LevelRewards_codec);
		ExceptDailyMissionList_.WriteTo(p1, _repeated_ExceptDailyMissionList_codec);
		if (EnjoyPerformance != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(EnjoyPerformance);
		}
		if (NormalPerformance != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(NormalPerformance);
		}
		if (DislikePerformance != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(DislikePerformance);
		}
		if (LevelRewardsDescStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(LevelRewardsDescStrKey);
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
	public void MergeFrom(ConfigDataHomeCharacterGiveGiftInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (LoveList_ == CommonFields.DefaultInts)
		{
			LoveList_ = CommonFields.TempInts;
			LoveList_.Add(p1.LoveList_);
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
			LoveList_.Add(p1.LoveList_);
		}
		if (p1.LovePercentage != 0)
		{
			LovePercentage = p1.LovePercentage;
		}
		if (DisagreeableList_ == CommonFields.DefaultInts)
		{
			DisagreeableList_ = CommonFields.TempInts;
			DisagreeableList_.Add(p1.DisagreeableList_);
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
			DisagreeableList_.Add(p1.DisagreeableList_);
		}
		if (p1.DisagreeablePercentage != 0)
		{
			DisagreeablePercentage = p1.DisagreeablePercentage;
		}
		if (LevelRewards_ == CommonFields.DefaultHomeCharacterLevelRewardInfos)
		{
			LevelRewards_ = CommonFields.TempHomeCharacterLevelRewardInfos;
			LevelRewards_.Add(p1.LevelRewards_);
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
			LevelRewards_.Add(p1.LevelRewards_);
		}
		if (ExceptDailyMissionList_ == CommonFields.DefaultInts)
		{
			ExceptDailyMissionList_ = CommonFields.TempInts;
			ExceptDailyMissionList_.Add(p1.ExceptDailyMissionList_);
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
			ExceptDailyMissionList_.Add(p1.ExceptDailyMissionList_);
		}
		if (p1.EnjoyPerformance != 0)
		{
			EnjoyPerformance = p1.EnjoyPerformance;
		}
		if (p1.NormalPerformance != 0)
		{
			NormalPerformance = p1.NormalPerformance;
		}
		if (p1.DislikePerformance != 0)
		{
			DislikePerformance = p1.DislikePerformance;
		}
		if (p1.LevelRewardsDescStrKey.Length != 0)
		{
			LevelRewardsDescStrKey = p1.LevelRewardsDescStrKey;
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
				if (LoveList_ == CommonFields.DefaultInts)
				{
					LoveList_ = CommonFields.TempInts;
					LoveList_.AddEntriesFrom(p1, _repeated_LoveList_codec);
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
					LoveList_.AddEntriesFrom(p1, _repeated_LoveList_codec);
				}
				break;
			case 32u:
				LovePercentage = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (DisagreeableList_ == CommonFields.DefaultInts)
				{
					DisagreeableList_ = CommonFields.TempInts;
					DisagreeableList_.AddEntriesFrom(p1, _repeated_DisagreeableList_codec);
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
					DisagreeableList_.AddEntriesFrom(p1, _repeated_DisagreeableList_codec);
				}
				break;
			case 48u:
				DisagreeablePercentage = p1.ReadInt32();
				break;
			case 58u:
				if (LevelRewards_ == CommonFields.DefaultHomeCharacterLevelRewardInfos)
				{
					LevelRewards_ = CommonFields.TempHomeCharacterLevelRewardInfos;
					LevelRewards_.AddEntriesFrom(p1, _repeated_LevelRewards_codec);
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
					LevelRewards_.AddEntriesFrom(p1, _repeated_LevelRewards_codec);
				}
				break;
			case 64u:
			case 66u:
				if (ExceptDailyMissionList_ == CommonFields.DefaultInts)
				{
					ExceptDailyMissionList_ = CommonFields.TempInts;
					ExceptDailyMissionList_.AddEntriesFrom(p1, _repeated_ExceptDailyMissionList_codec);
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
					ExceptDailyMissionList_.AddEntriesFrom(p1, _repeated_ExceptDailyMissionList_codec);
				}
				break;
			case 72u:
				EnjoyPerformance = p1.ReadInt32();
				break;
			case 80u:
				NormalPerformance = p1.ReadInt32();
				break;
			case 88u:
				DislikePerformance = p1.ReadInt32();
				break;
			case 98u:
				LevelRewardsDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
