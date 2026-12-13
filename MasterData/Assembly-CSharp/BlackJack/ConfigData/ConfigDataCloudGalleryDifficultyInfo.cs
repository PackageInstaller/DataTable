using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCloudGalleryDifficultyInfo : IMessage<ConfigDataCloudGalleryDifficultyInfo>, IMessage, IEquatable<ConfigDataCloudGalleryDifficultyInfo>, IDeepCloneable<ConfigDataCloudGalleryDifficultyInfo>
{
	private ConfigDataCloudGalleryEntryInfo m_entryInfo;

	private static readonly MessageParser<ConfigDataCloudGalleryDifficultyInfo> _parser = new MessageParser<ConfigDataCloudGalleryDifficultyInfo>(() => new ConfigDataCloudGalleryDifficultyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DifficultyFieldNumber = 3;

	private CloudGalleryDifficultyType Difficulty_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int LevelIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_LevelIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> LevelIdList_ = CommonFields.DefaultInts;

	public const int BasicScoreFieldNumber = 6;

	private int BasicScore_;

	public const int RandomLevelNumFieldNumber = 7;

	private int RandomLevelNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCloudGalleryDifficultyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCloudGalleryDifficultyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CloudGalleryDifficultyType Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelIdList => LevelIdList_;

	[DebuggerNonUserCode]
	public int BasicScore
	{
		get
		{
			return BasicScore_;
		}
		set
		{
			BasicScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RandomLevelNum
	{
		get
		{
			return RandomLevelNum_;
		}
		set
		{
			RandomLevelNum_ = value;
		}
	}

	public void SetEntryInfo(ConfigDataCloudGalleryEntryInfo _1)
	{
		m_entryInfo = _1;
	}

	public ConfigDataCloudGalleryEntryInfo GetEntryInfo()
	{
		ConfigDataLoader.Instance.GetAllConfigDataEightDiagramEntryInfo();
		return m_entryInfo;
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryDifficultyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryDifficultyInfo(ConfigDataCloudGalleryDifficultyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Difficulty_ = _1.Difficulty_;
		Level_ = _1.Level_;
		LevelIdList_ = _1.LevelIdList_.Clone();
		BasicScore_ = _1.BasicScore_;
		RandomLevelNum_ = _1.RandomLevelNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryDifficultyInfo Clone()
	{
		return new ConfigDataCloudGalleryDifficultyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCloudGalleryDifficultyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCloudGalleryDifficultyInfo _1)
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
		if (Difficulty != _1.Difficulty)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (!LevelIdList_.Equals(_1.LevelIdList_))
		{
			return false;
		}
		if (BasicScore != _1.BasicScore)
		{
			return false;
		}
		if (RandomLevelNum != _1.RandomLevelNum)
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
		if (Difficulty != CloudGalleryDifficultyType.CloudGalleryDifficultyType_Unknow)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= LevelIdList_.GetHashCode();
		if (BasicScore != 0)
		{
			num ^= BasicScore.GetHashCode();
		}
		if (RandomLevelNum != 0)
		{
			num ^= RandomLevelNum.GetHashCode();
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
		if (Difficulty != CloudGalleryDifficultyType.CloudGalleryDifficultyType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Difficulty);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		LevelIdList_.WriteTo(_1, _repeated_LevelIdList_codec);
		if (BasicScore != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BasicScore);
		}
		if (RandomLevelNum != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(RandomLevelNum);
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
		if (Difficulty != CloudGalleryDifficultyType.CloudGalleryDifficultyType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Difficulty);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += LevelIdList_.CalculateSize(_repeated_LevelIdList_codec);
		if (BasicScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BasicScore);
		}
		if (RandomLevelNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomLevelNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCloudGalleryDifficultyInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Difficulty != CloudGalleryDifficultyType.CloudGalleryDifficultyType_Unknow)
		{
			Difficulty = _1.Difficulty;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (LevelIdList_ == CommonFields.DefaultInts)
		{
			LevelIdList_ = CommonFields.TempInts;
			LevelIdList_.Add(_1.LevelIdList_);
			if (LevelIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelIdList_.Add(_1.LevelIdList_);
		}
		if (_1.BasicScore != 0)
		{
			BasicScore = _1.BasicScore;
		}
		if (_1.RandomLevelNum != 0)
		{
			RandomLevelNum = _1.RandomLevelNum;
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
				Difficulty_ = (CloudGalleryDifficultyType)_1.ReadEnum();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (LevelIdList_ == CommonFields.DefaultInts)
				{
					LevelIdList_ = CommonFields.TempInts;
					LevelIdList_.AddEntriesFrom(_1, _repeated_LevelIdList_codec);
					if (LevelIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelIdList_.AddEntriesFrom(_1, _repeated_LevelIdList_codec);
				}
				break;
			case 48u:
				BasicScore = _1.ReadInt32();
				break;
			case 56u:
				RandomLevelNum = _1.ReadInt32();
				break;
			}
		}
	}
}
