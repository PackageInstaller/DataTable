using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCloudGalleryEntryInfo : IMessage<ConfigDataCloudGalleryEntryInfo>, IMessage, IEquatable<ConfigDataCloudGalleryEntryInfo>, IDeepCloneable<ConfigDataCloudGalleryEntryInfo>
{
	public static Dictionary<int, ConfigDataCloudGalleryEntryInfo> ActivityId2EntryInfoDict = new Dictionary<int, ConfigDataCloudGalleryEntryInfo>();

	private static readonly MessageParser<ConfigDataCloudGalleryEntryInfo> _parser = new MessageParser<ConfigDataCloudGalleryEntryInfo>(() => new ConfigDataCloudGalleryEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int DifficultyIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DifficultyIdList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DifficultyIdList_ = CommonFields.DefaultInts;

	public const int ScoreRewardIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ScoreRewardIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ScoreRewardIdList_ = CommonFields.DefaultInts;

	public const int CharacterUseCountLimitFieldNumber = 6;

	private int CharacterUseCountLimit_;

	public const int ScoreUpCharacterIdListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ScoreUpCharacterIdList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ScoreUpCharacterIdList_ = CommonFields.DefaultInts;

	public const int ScoreUpCharacterAdditionFieldNumber = 8;

	private int ScoreUpCharacterAddition_;

	public const int ScoreAdditionLimitFieldNumber = 9;

	private int ScoreAdditionLimit_;

	public const int BonusTitleStrKeyFieldNumber = 10;

	private string BonusTitleStrKey_ = "";

	public const int BonusDesc1StrKeyFieldNumber = 11;

	private string BonusDesc1StrKey_ = "";

	public const int BonusDesc2StrKeyFieldNumber = 12;

	private string BonusDesc2StrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCloudGalleryEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCloudGalleryEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> DifficultyIdList => DifficultyIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ScoreRewardIdList => ScoreRewardIdList_;

	[DebuggerNonUserCode]
	public int CharacterUseCountLimit
	{
		get
		{
			return CharacterUseCountLimit_;
		}
		set
		{
			CharacterUseCountLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ScoreUpCharacterIdList => ScoreUpCharacterIdList_;

	[DebuggerNonUserCode]
	public int ScoreUpCharacterAddition
	{
		get
		{
			return ScoreUpCharacterAddition_;
		}
		set
		{
			ScoreUpCharacterAddition_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScoreAdditionLimit
	{
		get
		{
			return ScoreAdditionLimit_;
		}
		set
		{
			ScoreAdditionLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BonusTitleStrKey
	{
		get
		{
			return BonusTitleStrKey_;
		}
		set
		{
			BonusTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BonusTitle => ConfigDataUtils._0024kGb(BonusTitleStrKey);

	[DebuggerNonUserCode]
	public string BonusDesc1StrKey
	{
		get
		{
			return BonusDesc1StrKey_;
		}
		set
		{
			BonusDesc1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BonusDesc1 => ConfigDataUtils._0024kGb(BonusDesc1StrKey);

	[DebuggerNonUserCode]
	public string BonusDesc2StrKey
	{
		get
		{
			return BonusDesc2StrKey_;
		}
		set
		{
			BonusDesc2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BonusDesc2 => ConfigDataUtils._0024kGb(BonusDesc2StrKey);

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryEntryInfo(ConfigDataCloudGalleryEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityId_ = _1.ActivityId_;
		DifficultyIdList_ = _1.DifficultyIdList_.Clone();
		ScoreRewardIdList_ = _1.ScoreRewardIdList_.Clone();
		CharacterUseCountLimit_ = _1.CharacterUseCountLimit_;
		ScoreUpCharacterIdList_ = _1.ScoreUpCharacterIdList_.Clone();
		ScoreUpCharacterAddition_ = _1.ScoreUpCharacterAddition_;
		ScoreAdditionLimit_ = _1.ScoreAdditionLimit_;
		BonusTitleStrKey_ = _1.BonusTitleStrKey_;
		BonusDesc1StrKey_ = _1.BonusDesc1StrKey_;
		BonusDesc2StrKey_ = _1.BonusDesc2StrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryEntryInfo Clone()
	{
		return new ConfigDataCloudGalleryEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCloudGalleryEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCloudGalleryEntryInfo _1)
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
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (!DifficultyIdList_.Equals(_1.DifficultyIdList_))
		{
			return false;
		}
		if (!ScoreRewardIdList_.Equals(_1.ScoreRewardIdList_))
		{
			return false;
		}
		if (CharacterUseCountLimit != _1.CharacterUseCountLimit)
		{
			return false;
		}
		if (!ScoreUpCharacterIdList_.Equals(_1.ScoreUpCharacterIdList_))
		{
			return false;
		}
		if (ScoreUpCharacterAddition != _1.ScoreUpCharacterAddition)
		{
			return false;
		}
		if (ScoreAdditionLimit != _1.ScoreAdditionLimit)
		{
			return false;
		}
		if (BonusTitleStrKey != _1.BonusTitleStrKey)
		{
			return false;
		}
		if (BonusDesc1StrKey != _1.BonusDesc1StrKey)
		{
			return false;
		}
		if (BonusDesc2StrKey != _1.BonusDesc2StrKey)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= DifficultyIdList_.GetHashCode();
		num ^= ScoreRewardIdList_.GetHashCode();
		if (CharacterUseCountLimit != 0)
		{
			num ^= CharacterUseCountLimit.GetHashCode();
		}
		num ^= ScoreUpCharacterIdList_.GetHashCode();
		if (ScoreUpCharacterAddition != 0)
		{
			num ^= ScoreUpCharacterAddition.GetHashCode();
		}
		if (ScoreAdditionLimit != 0)
		{
			num ^= ScoreAdditionLimit.GetHashCode();
		}
		if (BonusTitleStrKey.Length != 0)
		{
			num ^= BonusTitleStrKey.GetHashCode();
		}
		if (BonusDesc1StrKey.Length != 0)
		{
			num ^= BonusDesc1StrKey.GetHashCode();
		}
		if (BonusDesc2StrKey.Length != 0)
		{
			num ^= BonusDesc2StrKey.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityId);
		}
		DifficultyIdList_.WriteTo(_1, _repeated_DifficultyIdList_codec);
		ScoreRewardIdList_.WriteTo(_1, _repeated_ScoreRewardIdList_codec);
		if (CharacterUseCountLimit != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CharacterUseCountLimit);
		}
		ScoreUpCharacterIdList_.WriteTo(_1, _repeated_ScoreUpCharacterIdList_codec);
		if (ScoreUpCharacterAddition != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ScoreUpCharacterAddition);
		}
		if (ScoreAdditionLimit != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ScoreAdditionLimit);
		}
		if (BonusTitleStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(BonusTitleStrKey);
		}
		if (BonusDesc1StrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(BonusDesc1StrKey);
		}
		if (BonusDesc2StrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(BonusDesc2StrKey);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += DifficultyIdList_.CalculateSize(_repeated_DifficultyIdList_codec);
		num += ScoreRewardIdList_.CalculateSize(_repeated_ScoreRewardIdList_codec);
		if (CharacterUseCountLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterUseCountLimit);
		}
		num += ScoreUpCharacterIdList_.CalculateSize(_repeated_ScoreUpCharacterIdList_codec);
		if (ScoreUpCharacterAddition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreUpCharacterAddition);
		}
		if (ScoreAdditionLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreAdditionLimit);
		}
		if (BonusTitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BonusTitleStrKey);
		}
		if (BonusDesc1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BonusDesc1StrKey);
		}
		if (BonusDesc2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BonusDesc2StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCloudGalleryEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (DifficultyIdList_ == CommonFields.DefaultInts)
		{
			DifficultyIdList_ = CommonFields.TempInts;
			DifficultyIdList_.Add(_1.DifficultyIdList_);
			if (DifficultyIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DifficultyIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DifficultyIdList_.Add(_1.DifficultyIdList_);
		}
		if (ScoreRewardIdList_ == CommonFields.DefaultInts)
		{
			ScoreRewardIdList_ = CommonFields.TempInts;
			ScoreRewardIdList_.Add(_1.ScoreRewardIdList_);
			if (ScoreRewardIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ScoreRewardIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ScoreRewardIdList_.Add(_1.ScoreRewardIdList_);
		}
		if (_1.CharacterUseCountLimit != 0)
		{
			CharacterUseCountLimit = _1.CharacterUseCountLimit;
		}
		if (ScoreUpCharacterIdList_ == CommonFields.DefaultInts)
		{
			ScoreUpCharacterIdList_ = CommonFields.TempInts;
			ScoreUpCharacterIdList_.Add(_1.ScoreUpCharacterIdList_);
			if (ScoreUpCharacterIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ScoreUpCharacterIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ScoreUpCharacterIdList_.Add(_1.ScoreUpCharacterIdList_);
		}
		if (_1.ScoreUpCharacterAddition != 0)
		{
			ScoreUpCharacterAddition = _1.ScoreUpCharacterAddition;
		}
		if (_1.ScoreAdditionLimit != 0)
		{
			ScoreAdditionLimit = _1.ScoreAdditionLimit;
		}
		if (_1.BonusTitleStrKey.Length != 0)
		{
			BonusTitleStrKey = _1.BonusTitleStrKey;
		}
		if (_1.BonusDesc1StrKey.Length != 0)
		{
			BonusDesc1StrKey = _1.BonusDesc1StrKey;
		}
		if (_1.BonusDesc2StrKey.Length != 0)
		{
			BonusDesc2StrKey = _1.BonusDesc2StrKey;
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
				ActivityId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (DifficultyIdList_ == CommonFields.DefaultInts)
				{
					DifficultyIdList_ = CommonFields.TempInts;
					DifficultyIdList_.AddEntriesFrom(_1, _repeated_DifficultyIdList_codec);
					if (DifficultyIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DifficultyIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DifficultyIdList_.AddEntriesFrom(_1, _repeated_DifficultyIdList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (ScoreRewardIdList_ == CommonFields.DefaultInts)
				{
					ScoreRewardIdList_ = CommonFields.TempInts;
					ScoreRewardIdList_.AddEntriesFrom(_1, _repeated_ScoreRewardIdList_codec);
					if (ScoreRewardIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ScoreRewardIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ScoreRewardIdList_.AddEntriesFrom(_1, _repeated_ScoreRewardIdList_codec);
				}
				break;
			case 48u:
				CharacterUseCountLimit = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (ScoreUpCharacterIdList_ == CommonFields.DefaultInts)
				{
					ScoreUpCharacterIdList_ = CommonFields.TempInts;
					ScoreUpCharacterIdList_.AddEntriesFrom(_1, _repeated_ScoreUpCharacterIdList_codec);
					if (ScoreUpCharacterIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ScoreUpCharacterIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ScoreUpCharacterIdList_.AddEntriesFrom(_1, _repeated_ScoreUpCharacterIdList_codec);
				}
				break;
			case 64u:
				ScoreUpCharacterAddition = _1.ReadInt32();
				break;
			case 72u:
				ScoreAdditionLimit = _1.ReadInt32();
				break;
			case 82u:
				BonusTitleStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				BonusDesc1StrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				BonusDesc2StrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
