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

	public void SetEntryInfo(ConfigDataCloudGalleryEntryInfo p1)
	{
		m_entryInfo = p1;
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
	public ConfigDataCloudGalleryDifficultyInfo(ConfigDataCloudGalleryDifficultyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Difficulty_ = p1.Difficulty_;
		Level_ = p1.Level_;
		LevelIdList_ = p1.LevelIdList_.Clone();
		BasicScore_ = p1.BasicScore_;
		RandomLevelNum_ = p1.RandomLevelNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryDifficultyInfo Clone()
	{
		return new ConfigDataCloudGalleryDifficultyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCloudGalleryDifficultyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCloudGalleryDifficultyInfo p1)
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
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (!LevelIdList_.Equals(p1.LevelIdList_))
		{
			return false;
		}
		if (BasicScore != p1.BasicScore)
		{
			return false;
		}
		if (RandomLevelNum != p1.RandomLevelNum)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Difficulty != CloudGalleryDifficultyType.CloudGalleryDifficultyType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Difficulty);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		LevelIdList_.WriteTo(p1, _repeated_LevelIdList_codec);
		if (BasicScore != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BasicScore);
		}
		if (RandomLevelNum != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(RandomLevelNum);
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
	public void MergeFrom(ConfigDataCloudGalleryDifficultyInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Difficulty != CloudGalleryDifficultyType.CloudGalleryDifficultyType_Unknow)
		{
			Difficulty = p1.Difficulty;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (LevelIdList_ == CommonFields.DefaultInts)
		{
			LevelIdList_ = CommonFields.TempInts;
			LevelIdList_.Add(p1.LevelIdList_);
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
			LevelIdList_.Add(p1.LevelIdList_);
		}
		if (p1.BasicScore != 0)
		{
			BasicScore = p1.BasicScore;
		}
		if (p1.RandomLevelNum != 0)
		{
			RandomLevelNum = p1.RandomLevelNum;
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
				Difficulty_ = (CloudGalleryDifficultyType)p1.ReadEnum();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (LevelIdList_ == CommonFields.DefaultInts)
				{
					LevelIdList_ = CommonFields.TempInts;
					LevelIdList_.AddEntriesFrom(p1, _repeated_LevelIdList_codec);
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
					LevelIdList_.AddEntriesFrom(p1, _repeated_LevelIdList_codec);
				}
				break;
			case 48u:
				BasicScore = p1.ReadInt32();
				break;
			case 56u:
				RandomLevelNum = p1.ReadInt32();
				break;
			}
		}
	}
}
