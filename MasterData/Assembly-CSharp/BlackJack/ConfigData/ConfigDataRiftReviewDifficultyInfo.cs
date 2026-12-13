using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftReviewDifficultyInfo : IMessage<ConfigDataRiftReviewDifficultyInfo>, IMessage, IEquatable<ConfigDataRiftReviewDifficultyInfo>, IDeepCloneable<ConfigDataRiftReviewDifficultyInfo>
{
	private static readonly MessageParser<ConfigDataRiftReviewDifficultyInfo> _parser = new MessageParser<ConfigDataRiftReviewDifficultyInfo>(() => new ConfigDataRiftReviewDifficultyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DifficultyFieldNumber = 3;

	private RiftChapterDifficult Difficulty_;

	public const int RecommendLevelFieldNumber = 4;

	private int RecommendLevel_;

	public const int MaxRewardFieldNumber = 5;

	private static readonly FieldCodec<RiftShowReward> _repeated_MaxReward_codec = FieldCodec.ForMessage(42u, RiftShowReward.Parser);

	private RepeatedField<RiftShowReward> MaxReward_ = CommonFields.DefaultRiftShowRewards;

	public const int TreasureBoxIconPathFieldNumber = 6;

	private string TreasureBoxIconPath_ = "";

	public const int AchievementIconPathFieldNumber = 7;

	private string AchievementIconPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftReviewDifficultyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftReviewDifficultyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RiftChapterDifficult Difficulty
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
	public int RecommendLevel
	{
		get
		{
			return RecommendLevel_;
		}
		set
		{
			RecommendLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<RiftShowReward> MaxReward => MaxReward_;

	[DebuggerNonUserCode]
	public string TreasureBoxIconPath
	{
		get
		{
			return TreasureBoxIconPath_;
		}
		set
		{
			TreasureBoxIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AchievementIconPath
	{
		get
		{
			return AchievementIconPath_;
		}
		set
		{
			AchievementIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewDifficultyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewDifficultyInfo(ConfigDataRiftReviewDifficultyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Difficulty_ = _1.Difficulty_;
		RecommendLevel_ = _1.RecommendLevel_;
		MaxReward_ = _1.MaxReward_.Clone();
		TreasureBoxIconPath_ = _1.TreasureBoxIconPath_;
		AchievementIconPath_ = _1.AchievementIconPath_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewDifficultyInfo Clone()
	{
		return new ConfigDataRiftReviewDifficultyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRiftReviewDifficultyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftReviewDifficultyInfo _1)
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
		if (RecommendLevel != _1.RecommendLevel)
		{
			return false;
		}
		if (!MaxReward_.Equals(_1.MaxReward_))
		{
			return false;
		}
		if (TreasureBoxIconPath != _1.TreasureBoxIconPath)
		{
			return false;
		}
		if (AchievementIconPath != _1.AchievementIconPath)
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
		if (Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (RecommendLevel != 0)
		{
			num ^= RecommendLevel.GetHashCode();
		}
		num ^= MaxReward_.GetHashCode();
		if (TreasureBoxIconPath.Length != 0)
		{
			num ^= TreasureBoxIconPath.GetHashCode();
		}
		if (AchievementIconPath.Length != 0)
		{
			num ^= AchievementIconPath.GetHashCode();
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
		if (Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Difficulty);
		}
		if (RecommendLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RecommendLevel);
		}
		MaxReward_.WriteTo(_1, _repeated_MaxReward_codec);
		if (TreasureBoxIconPath.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(TreasureBoxIconPath);
		}
		if (AchievementIconPath.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(AchievementIconPath);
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
		if (Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Difficulty);
		}
		if (RecommendLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecommendLevel);
		}
		num += MaxReward_.CalculateSize(_repeated_MaxReward_codec);
		if (TreasureBoxIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TreasureBoxIconPath);
		}
		if (AchievementIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AchievementIconPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRiftReviewDifficultyInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			Difficulty = _1.Difficulty;
		}
		if (_1.RecommendLevel != 0)
		{
			RecommendLevel = _1.RecommendLevel;
		}
		if (MaxReward_ == CommonFields.DefaultRiftShowRewards)
		{
			MaxReward_ = CommonFields.TempRiftShowRewards;
			MaxReward_.Add(_1.MaxReward_);
			if (MaxReward_.Count != 0)
			{
				CommonFields.TempRiftShowRewards = new RepeatedField<RiftShowReward>();
			}
			else
			{
				MaxReward_ = CommonFields.DefaultRiftShowRewards;
			}
		}
		else
		{
			MaxReward_.Add(_1.MaxReward_);
		}
		if (_1.TreasureBoxIconPath.Length != 0)
		{
			TreasureBoxIconPath = _1.TreasureBoxIconPath;
		}
		if (_1.AchievementIconPath.Length != 0)
		{
			AchievementIconPath = _1.AchievementIconPath;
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
				Difficulty_ = (RiftChapterDifficult)_1.ReadEnum();
				break;
			case 32u:
				RecommendLevel = _1.ReadInt32();
				break;
			case 42u:
				if (MaxReward_ == CommonFields.DefaultRiftShowRewards)
				{
					MaxReward_ = CommonFields.TempRiftShowRewards;
					MaxReward_.AddEntriesFrom(_1, _repeated_MaxReward_codec);
					if (MaxReward_.Count != 0)
					{
						CommonFields.TempRiftShowRewards = new RepeatedField<RiftShowReward>();
					}
					else
					{
						MaxReward_ = CommonFields.DefaultRiftShowRewards;
					}
				}
				else
				{
					MaxReward_.AddEntriesFrom(_1, _repeated_MaxReward_codec);
				}
				break;
			case 50u:
				TreasureBoxIconPath = string.Intern(_1.ReadString());
				break;
			case 58u:
				AchievementIconPath = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
