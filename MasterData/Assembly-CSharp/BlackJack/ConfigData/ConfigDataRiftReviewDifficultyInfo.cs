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
	public ConfigDataRiftReviewDifficultyInfo(ConfigDataRiftReviewDifficultyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Difficulty_ = p1.Difficulty_;
		RecommendLevel_ = p1.RecommendLevel_;
		MaxReward_ = p1.MaxReward_.Clone();
		TreasureBoxIconPath_ = p1.TreasureBoxIconPath_;
		AchievementIconPath_ = p1.AchievementIconPath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewDifficultyInfo Clone()
	{
		return new ConfigDataRiftReviewDifficultyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRiftReviewDifficultyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftReviewDifficultyInfo p1)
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
		if (RecommendLevel != p1.RecommendLevel)
		{
			return false;
		}
		if (!MaxReward_.Equals(p1.MaxReward_))
		{
			return false;
		}
		if (TreasureBoxIconPath != p1.TreasureBoxIconPath)
		{
			return false;
		}
		if (AchievementIconPath != p1.AchievementIconPath)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Difficulty);
		}
		if (RecommendLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RecommendLevel);
		}
		MaxReward_.WriteTo(p1, _repeated_MaxReward_codec);
		if (TreasureBoxIconPath.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(TreasureBoxIconPath);
		}
		if (AchievementIconPath.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(AchievementIconPath);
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
	public void MergeFrom(ConfigDataRiftReviewDifficultyInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			Difficulty = p1.Difficulty;
		}
		if (p1.RecommendLevel != 0)
		{
			RecommendLevel = p1.RecommendLevel;
		}
		if (MaxReward_ == CommonFields.DefaultRiftShowRewards)
		{
			MaxReward_ = CommonFields.TempRiftShowRewards;
			MaxReward_.Add(p1.MaxReward_);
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
			MaxReward_.Add(p1.MaxReward_);
		}
		if (p1.TreasureBoxIconPath.Length != 0)
		{
			TreasureBoxIconPath = p1.TreasureBoxIconPath;
		}
		if (p1.AchievementIconPath.Length != 0)
		{
			AchievementIconPath = p1.AchievementIconPath;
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
				Difficulty_ = (RiftChapterDifficult)p1.ReadEnum();
				break;
			case 32u:
				RecommendLevel = p1.ReadInt32();
				break;
			case 42u:
				if (MaxReward_ == CommonFields.DefaultRiftShowRewards)
				{
					MaxReward_ = CommonFields.TempRiftShowRewards;
					MaxReward_.AddEntriesFrom(p1, _repeated_MaxReward_codec);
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
					MaxReward_.AddEntriesFrom(p1, _repeated_MaxReward_codec);
				}
				break;
			case 50u:
				TreasureBoxIconPath = string.Intern(p1.ReadString());
				break;
			case 58u:
				AchievementIconPath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
