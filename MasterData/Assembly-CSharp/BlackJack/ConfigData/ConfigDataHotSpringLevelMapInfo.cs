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
	public ConfigDataHotSpringLevelMapInfo(ConfigDataHotSpringLevelMapInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelSeconds_ = _1.LevelSeconds_;
		WishSpawnSpeed_ = _1.WishSpawnSpeed_;
		MaxWishesOnMap_ = _1.MaxWishesOnMap_;
		WishSpawnWeightList_ = _1.WishSpawnWeightList_.Clone();
		WishCompleteScore_ = _1.WishCompleteScore_;
		WishCountOnStart_ = _1.WishCountOnStart_;
		WishSpawnCDMillSeconds_ = _1.WishSpawnCDMillSeconds_;
		EnableLikebilityGet_ = _1.EnableLikebilityGet_;
		LikebilityGetValueOnWishComplete_ = _1.LikebilityGetValueOnWishComplete_;
		LikebilityBubbleDurationMillSeconds_ = _1.LikebilityBubbleDurationMillSeconds_;
		EnableCombo_ = _1.EnableCombo_;
		EnableSpaTime_ = _1.EnableSpaTime_;
		EnableTeaWish_ = _1.EnableTeaWish_;
		LikeBubbleSpawnProbabilityPerSecondPerActor_ = _1.LikeBubbleSpawnProbabilityPerSecondPerActor_;
		LikeBubbleGuaranteedDrawCount_ = _1.LikeBubbleGuaranteedDrawCount_;
		MaxTeaWishCountSameTime_ = _1.MaxTeaWishCountSameTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHotSpringLevelMapInfo Clone()
	{
		return new ConfigDataHotSpringLevelMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHotSpringLevelMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHotSpringLevelMapInfo _1)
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
		if (LevelSeconds != _1.LevelSeconds)
		{
			return false;
		}
		if (WishSpawnSpeed != _1.WishSpawnSpeed)
		{
			return false;
		}
		if (MaxWishesOnMap != _1.MaxWishesOnMap)
		{
			return false;
		}
		if (!WishSpawnWeightList_.Equals(_1.WishSpawnWeightList_))
		{
			return false;
		}
		if (WishCompleteScore != _1.WishCompleteScore)
		{
			return false;
		}
		if (WishCountOnStart != _1.WishCountOnStart)
		{
			return false;
		}
		if (WishSpawnCDMillSeconds != _1.WishSpawnCDMillSeconds)
		{
			return false;
		}
		if (EnableLikebilityGet != _1.EnableLikebilityGet)
		{
			return false;
		}
		if (LikebilityGetValueOnWishComplete != _1.LikebilityGetValueOnWishComplete)
		{
			return false;
		}
		if (LikebilityBubbleDurationMillSeconds != _1.LikebilityBubbleDurationMillSeconds)
		{
			return false;
		}
		if (EnableCombo != _1.EnableCombo)
		{
			return false;
		}
		if (EnableSpaTime != _1.EnableSpaTime)
		{
			return false;
		}
		if (EnableTeaWish != _1.EnableTeaWish)
		{
			return false;
		}
		if (LikeBubbleSpawnProbabilityPerSecondPerActor != _1.LikeBubbleSpawnProbabilityPerSecondPerActor)
		{
			return false;
		}
		if (LikeBubbleGuaranteedDrawCount != _1.LikeBubbleGuaranteedDrawCount)
		{
			return false;
		}
		if (MaxTeaWishCountSameTime != _1.MaxTeaWishCountSameTime)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LevelSeconds != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelSeconds);
		}
		if (WishSpawnSpeed != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(WishSpawnSpeed);
		}
		if (MaxWishesOnMap != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(MaxWishesOnMap);
		}
		WishSpawnWeightList_.WriteTo(_1, _repeated_WishSpawnWeightList_codec);
		if (WishCompleteScore != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(WishCompleteScore);
		}
		if (WishCountOnStart != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(WishCountOnStart);
		}
		if (WishSpawnCDMillSeconds != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(WishSpawnCDMillSeconds);
		}
		if (EnableLikebilityGet)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(EnableLikebilityGet);
		}
		if (LikebilityGetValueOnWishComplete != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(LikebilityGetValueOnWishComplete);
		}
		if (LikebilityBubbleDurationMillSeconds != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(LikebilityBubbleDurationMillSeconds);
		}
		if (EnableCombo)
		{
			_1.WriteRawTag(104);
			_1.WriteBool(EnableCombo);
		}
		if (EnableSpaTime)
		{
			_1.WriteRawTag(112);
			_1.WriteBool(EnableSpaTime);
		}
		if (EnableTeaWish)
		{
			_1.WriteRawTag(120);
			_1.WriteBool(EnableTeaWish);
		}
		if (LikeBubbleSpawnProbabilityPerSecondPerActor != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(LikeBubbleSpawnProbabilityPerSecondPerActor);
		}
		if (LikeBubbleGuaranteedDrawCount != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(LikeBubbleGuaranteedDrawCount);
		}
		if (MaxTeaWishCountSameTime != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(MaxTeaWishCountSameTime);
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
	public void MergeFrom(ConfigDataHotSpringLevelMapInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LevelSeconds != 0)
		{
			LevelSeconds = _1.LevelSeconds;
		}
		if (_1.WishSpawnSpeed != 0)
		{
			WishSpawnSpeed = _1.WishSpawnSpeed;
		}
		if (_1.MaxWishesOnMap != 0)
		{
			MaxWishesOnMap = _1.MaxWishesOnMap;
		}
		if (WishSpawnWeightList_ == CommonFields.DefaultWishSpawnWeights)
		{
			WishSpawnWeightList_ = CommonFields.TempWishSpawnWeights;
			WishSpawnWeightList_.Add(_1.WishSpawnWeightList_);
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
			WishSpawnWeightList_.Add(_1.WishSpawnWeightList_);
		}
		if (_1.WishCompleteScore != 0)
		{
			WishCompleteScore = _1.WishCompleteScore;
		}
		if (_1.WishCountOnStart != 0)
		{
			WishCountOnStart = _1.WishCountOnStart;
		}
		if (_1.WishSpawnCDMillSeconds != 0)
		{
			WishSpawnCDMillSeconds = _1.WishSpawnCDMillSeconds;
		}
		if (_1.EnableLikebilityGet)
		{
			EnableLikebilityGet = _1.EnableLikebilityGet;
		}
		if (_1.LikebilityGetValueOnWishComplete != 0)
		{
			LikebilityGetValueOnWishComplete = _1.LikebilityGetValueOnWishComplete;
		}
		if (_1.LikebilityBubbleDurationMillSeconds != 0)
		{
			LikebilityBubbleDurationMillSeconds = _1.LikebilityBubbleDurationMillSeconds;
		}
		if (_1.EnableCombo)
		{
			EnableCombo = _1.EnableCombo;
		}
		if (_1.EnableSpaTime)
		{
			EnableSpaTime = _1.EnableSpaTime;
		}
		if (_1.EnableTeaWish)
		{
			EnableTeaWish = _1.EnableTeaWish;
		}
		if (_1.LikeBubbleSpawnProbabilityPerSecondPerActor != 0)
		{
			LikeBubbleSpawnProbabilityPerSecondPerActor = _1.LikeBubbleSpawnProbabilityPerSecondPerActor;
		}
		if (_1.LikeBubbleGuaranteedDrawCount != 0)
		{
			LikeBubbleGuaranteedDrawCount = _1.LikeBubbleGuaranteedDrawCount;
		}
		if (_1.MaxTeaWishCountSameTime != 0)
		{
			MaxTeaWishCountSameTime = _1.MaxTeaWishCountSameTime;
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
				LevelSeconds = _1.ReadInt32();
				break;
			case 32u:
				WishSpawnSpeed = _1.ReadInt32();
				break;
			case 40u:
				MaxWishesOnMap = _1.ReadInt32();
				break;
			case 50u:
				if (WishSpawnWeightList_ == CommonFields.DefaultWishSpawnWeights)
				{
					WishSpawnWeightList_ = CommonFields.TempWishSpawnWeights;
					WishSpawnWeightList_.AddEntriesFrom(_1, _repeated_WishSpawnWeightList_codec);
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
					WishSpawnWeightList_.AddEntriesFrom(_1, _repeated_WishSpawnWeightList_codec);
				}
				break;
			case 56u:
				WishCompleteScore = _1.ReadInt32();
				break;
			case 64u:
				WishCountOnStart = _1.ReadInt32();
				break;
			case 72u:
				WishSpawnCDMillSeconds = _1.ReadInt32();
				break;
			case 80u:
				EnableLikebilityGet = _1.ReadBool();
				break;
			case 88u:
				LikebilityGetValueOnWishComplete = _1.ReadInt32();
				break;
			case 96u:
				LikebilityBubbleDurationMillSeconds = _1.ReadInt32();
				break;
			case 104u:
				EnableCombo = _1.ReadBool();
				break;
			case 112u:
				EnableSpaTime = _1.ReadBool();
				break;
			case 120u:
				EnableTeaWish = _1.ReadBool();
				break;
			case 128u:
				LikeBubbleSpawnProbabilityPerSecondPerActor = _1.ReadInt32();
				break;
			case 136u:
				LikeBubbleGuaranteedDrawCount = _1.ReadInt32();
				break;
			case 144u:
				MaxTeaWishCountSameTime = _1.ReadInt32();
				break;
			}
		}
	}
}
