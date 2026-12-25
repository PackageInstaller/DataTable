using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHotSpringLevelMapInfo : IMessage<ConfigDataHotSpringLevelMapInfo>, IMessage, IEquatable<ConfigDataHotSpringLevelMapInfo>, IDeepCloneable<ConfigDataHotSpringLevelMapInfo>
{
	private static readonly MessageParser<ConfigDataHotSpringLevelMapInfo> _parser = new MessageParser<ConfigDataHotSpringLevelMapInfo>(() => new ConfigDataHotSpringLevelMapInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelSecondsFieldNumber = 3;

	private int LevelSeconds_;

	public const int WishSpawnSpeedFieldNumber = 4;

	private int WishSpawnSpeed_;

	public const int MaxWishesOnMapFieldNumber = 5;

	private int MaxWishesOnMap_;

	public const int WishSpawnWeightListFieldNumber = 6;

	private static readonly FieldCodec<WishSpawnWeight> _repeated_WishSpawnWeightList_codec = FieldCodec.ForMessage(50u, WishSpawnWeight.Parser);

	private RepeatedField<WishSpawnWeight> WishSpawnWeightList_ = CommonFields.DefaultWishSpawnWeights;

	public const int WishCompleteScoreFieldNumber = 7;

	private int WishCompleteScore_;

	public const int WishCountOnStartFieldNumber = 8;

	private int WishCountOnStart_;

	public const int WishSpawnCDMillSecondsFieldNumber = 9;

	private int WishSpawnCDMillSeconds_;

	public const int EnableLikebilityGetFieldNumber = 10;

	private bool EnableLikebilityGet_;

	public const int LikebilityGetValueOnWishCompleteFieldNumber = 11;

	private int LikebilityGetValueOnWishComplete_;

	public const int LikebilityBubbleDurationMillSecondsFieldNumber = 12;

	private int LikebilityBubbleDurationMillSeconds_;

	public const int EnableComboFieldNumber = 13;

	private bool EnableCombo_;

	public const int EnableSpaTimeFieldNumber = 14;

	private bool EnableSpaTime_;

	public const int EnableTeaWishFieldNumber = 15;

	private bool EnableTeaWish_;

	public const int LikeBubbleSpawnProbabilityPerSecondPerActorFieldNumber = 16;

	private int LikeBubbleSpawnProbabilityPerSecondPerActor_;

	public const int LikeBubbleGuaranteedDrawCountFieldNumber = 17;

	private int LikeBubbleGuaranteedDrawCount_;

	public const int MaxTeaWishCountSameTimeFieldNumber = 18;

	private int MaxTeaWishCountSameTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHotSpringLevelMapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHotSpringLevelMapInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LevelSeconds
	{
		get
		{
			return LevelSeconds_;
		}
		set
		{
			LevelSeconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WishSpawnSpeed
	{
		get
		{
			return WishSpawnSpeed_;
		}
		set
		{
			WishSpawnSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxWishesOnMap
	{
		get
		{
			return MaxWishesOnMap_;
		}
		set
		{
			MaxWishesOnMap_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<WishSpawnWeight> WishSpawnWeightList => WishSpawnWeightList_;

	[DebuggerNonUserCode]
	public int WishCompleteScore
	{
		get
		{
			return WishCompleteScore_;
		}
		set
		{
			WishCompleteScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WishCountOnStart
	{
		get
		{
			return WishCountOnStart_;
		}
		set
		{
			WishCountOnStart_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WishSpawnCDMillSeconds
	{
		get
		{
			return WishSpawnCDMillSeconds_;
		}
		set
		{
			WishSpawnCDMillSeconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool EnableLikebilityGet
	{
		get
		{
			return EnableLikebilityGet_;
		}
		set
		{
			EnableLikebilityGet_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LikebilityGetValueOnWishComplete
	{
		get
		{
			return LikebilityGetValueOnWishComplete_;
		}
		set
		{
			LikebilityGetValueOnWishComplete_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LikebilityBubbleDurationMillSeconds
	{
		get
		{
			return LikebilityBubbleDurationMillSeconds_;
		}
		set
		{
			LikebilityBubbleDurationMillSeconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool EnableCombo
	{
		get
		{
			return EnableCombo_;
		}
		set
		{
			EnableCombo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool EnableSpaTime
	{
		get
		{
			return EnableSpaTime_;
		}
		set
		{
			EnableSpaTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool EnableTeaWish
	{
		get
		{
			return EnableTeaWish_;
		}
		set
		{
			EnableTeaWish_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LikeBubbleSpawnProbabilityPerSecondPerActor
	{
		get
		{
			return LikeBubbleSpawnProbabilityPerSecondPerActor_;
		}
		set
		{
			LikeBubbleSpawnProbabilityPerSecondPerActor_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LikeBubbleGuaranteedDrawCount
	{
		get
		{
			return LikeBubbleGuaranteedDrawCount_;
		}
		set
		{
			LikeBubbleGuaranteedDrawCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxTeaWishCountSameTime
	{
		get
		{
			return MaxTeaWishCountSameTime_;
		}
		set
		{
			MaxTeaWishCountSameTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringLevelMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringLevelMapInfo(ConfigDataHotSpringLevelMapInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelSeconds_ = p1.LevelSeconds_;
		WishSpawnSpeed_ = p1.WishSpawnSpeed_;
		MaxWishesOnMap_ = p1.MaxWishesOnMap_;
		WishSpawnWeightList_ = p1.WishSpawnWeightList_.Clone();
		WishCompleteScore_ = p1.WishCompleteScore_;
		WishCountOnStart_ = p1.WishCountOnStart_;
		WishSpawnCDMillSeconds_ = p1.WishSpawnCDMillSeconds_;
		EnableLikebilityGet_ = p1.EnableLikebilityGet_;
		LikebilityGetValueOnWishComplete_ = p1.LikebilityGetValueOnWishComplete_;
		LikebilityBubbleDurationMillSeconds_ = p1.LikebilityBubbleDurationMillSeconds_;
		EnableCombo_ = p1.EnableCombo_;
		EnableSpaTime_ = p1.EnableSpaTime_;
		EnableTeaWish_ = p1.EnableTeaWish_;
		LikeBubbleSpawnProbabilityPerSecondPerActor_ = p1.LikeBubbleSpawnProbabilityPerSecondPerActor_;
		LikeBubbleGuaranteedDrawCount_ = p1.LikeBubbleGuaranteedDrawCount_;
		MaxTeaWishCountSameTime_ = p1.MaxTeaWishCountSameTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringLevelMapInfo Clone()
	{
		return new ConfigDataHotSpringLevelMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHotSpringLevelMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHotSpringLevelMapInfo p1)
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
		if (LevelSeconds != p1.LevelSeconds)
		{
			return false;
		}
		if (WishSpawnSpeed != p1.WishSpawnSpeed)
		{
			return false;
		}
		if (MaxWishesOnMap != p1.MaxWishesOnMap)
		{
			return false;
		}
		if (!WishSpawnWeightList_.Equals(p1.WishSpawnWeightList_))
		{
			return false;
		}
		if (WishCompleteScore != p1.WishCompleteScore)
		{
			return false;
		}
		if (WishCountOnStart != p1.WishCountOnStart)
		{
			return false;
		}
		if (WishSpawnCDMillSeconds != p1.WishSpawnCDMillSeconds)
		{
			return false;
		}
		if (EnableLikebilityGet != p1.EnableLikebilityGet)
		{
			return false;
		}
		if (LikebilityGetValueOnWishComplete != p1.LikebilityGetValueOnWishComplete)
		{
			return false;
		}
		if (LikebilityBubbleDurationMillSeconds != p1.LikebilityBubbleDurationMillSeconds)
		{
			return false;
		}
		if (EnableCombo != p1.EnableCombo)
		{
			return false;
		}
		if (EnableSpaTime != p1.EnableSpaTime)
		{
			return false;
		}
		if (EnableTeaWish != p1.EnableTeaWish)
		{
			return false;
		}
		if (LikeBubbleSpawnProbabilityPerSecondPerActor != p1.LikeBubbleSpawnProbabilityPerSecondPerActor)
		{
			return false;
		}
		if (LikeBubbleGuaranteedDrawCount != p1.LikeBubbleGuaranteedDrawCount)
		{
			return false;
		}
		if (MaxTeaWishCountSameTime != p1.MaxTeaWishCountSameTime)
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
		if (LevelSeconds != 0)
		{
			num ^= LevelSeconds.GetHashCode();
		}
		if (WishSpawnSpeed != 0)
		{
			num ^= WishSpawnSpeed.GetHashCode();
		}
		if (MaxWishesOnMap != 0)
		{
			num ^= MaxWishesOnMap.GetHashCode();
		}
		num ^= WishSpawnWeightList_.GetHashCode();
		if (WishCompleteScore != 0)
		{
			num ^= WishCompleteScore.GetHashCode();
		}
		if (WishCountOnStart != 0)
		{
			num ^= WishCountOnStart.GetHashCode();
		}
		if (WishSpawnCDMillSeconds != 0)
		{
			num ^= WishSpawnCDMillSeconds.GetHashCode();
		}
		if (EnableLikebilityGet)
		{
			num ^= EnableLikebilityGet.GetHashCode();
		}
		if (LikebilityGetValueOnWishComplete != 0)
		{
			num ^= LikebilityGetValueOnWishComplete.GetHashCode();
		}
		if (LikebilityBubbleDurationMillSeconds != 0)
		{
			num ^= LikebilityBubbleDurationMillSeconds.GetHashCode();
		}
		if (EnableCombo)
		{
			num ^= EnableCombo.GetHashCode();
		}
		if (EnableSpaTime)
		{
			num ^= EnableSpaTime.GetHashCode();
		}
		if (EnableTeaWish)
		{
			num ^= EnableTeaWish.GetHashCode();
		}
		if (LikeBubbleSpawnProbabilityPerSecondPerActor != 0)
		{
			num ^= LikeBubbleSpawnProbabilityPerSecondPerActor.GetHashCode();
		}
		if (LikeBubbleGuaranteedDrawCount != 0)
		{
			num ^= LikeBubbleGuaranteedDrawCount.GetHashCode();
		}
		if (MaxTeaWishCountSameTime != 0)
		{
			num ^= MaxTeaWishCountSameTime.GetHashCode();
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
		if (LevelSeconds != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelSeconds);
		}
		if (WishSpawnSpeed != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(WishSpawnSpeed);
		}
		if (MaxWishesOnMap != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MaxWishesOnMap);
		}
		WishSpawnWeightList_.WriteTo(p1, _repeated_WishSpawnWeightList_codec);
		if (WishCompleteScore != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(WishCompleteScore);
		}
		if (WishCountOnStart != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(WishCountOnStart);
		}
		if (WishSpawnCDMillSeconds != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(WishSpawnCDMillSeconds);
		}
		if (EnableLikebilityGet)
		{
			p1.WriteRawTag(80);
			p1.WriteBool(EnableLikebilityGet);
		}
		if (LikebilityGetValueOnWishComplete != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(LikebilityGetValueOnWishComplete);
		}
		if (LikebilityBubbleDurationMillSeconds != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(LikebilityBubbleDurationMillSeconds);
		}
		if (EnableCombo)
		{
			p1.WriteRawTag(104);
			p1.WriteBool(EnableCombo);
		}
		if (EnableSpaTime)
		{
			p1.WriteRawTag(112);
			p1.WriteBool(EnableSpaTime);
		}
		if (EnableTeaWish)
		{
			p1.WriteRawTag(120);
			p1.WriteBool(EnableTeaWish);
		}
		if (LikeBubbleSpawnProbabilityPerSecondPerActor != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(LikeBubbleSpawnProbabilityPerSecondPerActor);
		}
		if (LikeBubbleGuaranteedDrawCount != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(LikeBubbleGuaranteedDrawCount);
		}
		if (MaxTeaWishCountSameTime != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(MaxTeaWishCountSameTime);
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
		if (LevelSeconds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelSeconds);
		}
		if (WishSpawnSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WishSpawnSpeed);
		}
		if (MaxWishesOnMap != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxWishesOnMap);
		}
		num += WishSpawnWeightList_.CalculateSize(_repeated_WishSpawnWeightList_codec);
		if (WishCompleteScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WishCompleteScore);
		}
		if (WishCountOnStart != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WishCountOnStart);
		}
		if (WishSpawnCDMillSeconds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WishSpawnCDMillSeconds);
		}
		if (EnableLikebilityGet)
		{
			num += 2;
		}
		if (LikebilityGetValueOnWishComplete != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LikebilityGetValueOnWishComplete);
		}
		if (LikebilityBubbleDurationMillSeconds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LikebilityBubbleDurationMillSeconds);
		}
		if (EnableCombo)
		{
			num += 2;
		}
		if (EnableSpaTime)
		{
			num += 2;
		}
		if (EnableTeaWish)
		{
			num += 2;
		}
		if (LikeBubbleSpawnProbabilityPerSecondPerActor != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LikeBubbleSpawnProbabilityPerSecondPerActor);
		}
		if (LikeBubbleGuaranteedDrawCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LikeBubbleGuaranteedDrawCount);
		}
		if (MaxTeaWishCountSameTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxTeaWishCountSameTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHotSpringLevelMapInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LevelSeconds != 0)
		{
			LevelSeconds = p1.LevelSeconds;
		}
		if (p1.WishSpawnSpeed != 0)
		{
			WishSpawnSpeed = p1.WishSpawnSpeed;
		}
		if (p1.MaxWishesOnMap != 0)
		{
			MaxWishesOnMap = p1.MaxWishesOnMap;
		}
		if (WishSpawnWeightList_ == CommonFields.DefaultWishSpawnWeights)
		{
			WishSpawnWeightList_ = CommonFields.TempWishSpawnWeights;
			WishSpawnWeightList_.Add(p1.WishSpawnWeightList_);
			if (WishSpawnWeightList_.Count != 0)
			{
				CommonFields.TempWishSpawnWeights = new RepeatedField<WishSpawnWeight>();
			}
			else
			{
				WishSpawnWeightList_ = CommonFields.DefaultWishSpawnWeights;
			}
		}
		else
		{
			WishSpawnWeightList_.Add(p1.WishSpawnWeightList_);
		}
		if (p1.WishCompleteScore != 0)
		{
			WishCompleteScore = p1.WishCompleteScore;
		}
		if (p1.WishCountOnStart != 0)
		{
			WishCountOnStart = p1.WishCountOnStart;
		}
		if (p1.WishSpawnCDMillSeconds != 0)
		{
			WishSpawnCDMillSeconds = p1.WishSpawnCDMillSeconds;
		}
		if (p1.EnableLikebilityGet)
		{
			EnableLikebilityGet = p1.EnableLikebilityGet;
		}
		if (p1.LikebilityGetValueOnWishComplete != 0)
		{
			LikebilityGetValueOnWishComplete = p1.LikebilityGetValueOnWishComplete;
		}
		if (p1.LikebilityBubbleDurationMillSeconds != 0)
		{
			LikebilityBubbleDurationMillSeconds = p1.LikebilityBubbleDurationMillSeconds;
		}
		if (p1.EnableCombo)
		{
			EnableCombo = p1.EnableCombo;
		}
		if (p1.EnableSpaTime)
		{
			EnableSpaTime = p1.EnableSpaTime;
		}
		if (p1.EnableTeaWish)
		{
			EnableTeaWish = p1.EnableTeaWish;
		}
		if (p1.LikeBubbleSpawnProbabilityPerSecondPerActor != 0)
		{
			LikeBubbleSpawnProbabilityPerSecondPerActor = p1.LikeBubbleSpawnProbabilityPerSecondPerActor;
		}
		if (p1.LikeBubbleGuaranteedDrawCount != 0)
		{
			LikeBubbleGuaranteedDrawCount = p1.LikeBubbleGuaranteedDrawCount;
		}
		if (p1.MaxTeaWishCountSameTime != 0)
		{
			MaxTeaWishCountSameTime = p1.MaxTeaWishCountSameTime;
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
				LevelSeconds = p1.ReadInt32();
				break;
			case 32u:
				WishSpawnSpeed = p1.ReadInt32();
				break;
			case 40u:
				MaxWishesOnMap = p1.ReadInt32();
				break;
			case 50u:
				if (WishSpawnWeightList_ == CommonFields.DefaultWishSpawnWeights)
				{
					WishSpawnWeightList_ = CommonFields.TempWishSpawnWeights;
					WishSpawnWeightList_.AddEntriesFrom(p1, _repeated_WishSpawnWeightList_codec);
					if (WishSpawnWeightList_.Count != 0)
					{
						CommonFields.TempWishSpawnWeights = new RepeatedField<WishSpawnWeight>();
					}
					else
					{
						WishSpawnWeightList_ = CommonFields.DefaultWishSpawnWeights;
					}
				}
				else
				{
					WishSpawnWeightList_.AddEntriesFrom(p1, _repeated_WishSpawnWeightList_codec);
				}
				break;
			case 56u:
				WishCompleteScore = p1.ReadInt32();
				break;
			case 64u:
				WishCountOnStart = p1.ReadInt32();
				break;
			case 72u:
				WishSpawnCDMillSeconds = p1.ReadInt32();
				break;
			case 80u:
				EnableLikebilityGet = p1.ReadBool();
				break;
			case 88u:
				LikebilityGetValueOnWishComplete = p1.ReadInt32();
				break;
			case 96u:
				LikebilityBubbleDurationMillSeconds = p1.ReadInt32();
				break;
			case 104u:
				EnableCombo = p1.ReadBool();
				break;
			case 112u:
				EnableSpaTime = p1.ReadBool();
				break;
			case 120u:
				EnableTeaWish = p1.ReadBool();
				break;
			case 128u:
				LikeBubbleSpawnProbabilityPerSecondPerActor = p1.ReadInt32();
				break;
			case 136u:
				LikeBubbleGuaranteedDrawCount = p1.ReadInt32();
				break;
			case 144u:
				MaxTeaWishCountSameTime = p1.ReadInt32();
				break;
			}
		}
	}
}
