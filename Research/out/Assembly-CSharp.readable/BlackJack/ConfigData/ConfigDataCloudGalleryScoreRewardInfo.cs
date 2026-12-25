using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCloudGalleryScoreRewardInfo : IMessage<ConfigDataCloudGalleryScoreRewardInfo>, IMessage, IEquatable<ConfigDataCloudGalleryScoreRewardInfo>, IDeepCloneable<ConfigDataCloudGalleryScoreRewardInfo>
{
	private ConfigDataCloudGalleryEntryInfo m_entryInfo;

	private static readonly MessageParser<ConfigDataCloudGalleryScoreRewardInfo> _parser = new MessageParser<ConfigDataCloudGalleryScoreRewardInfo>(() => new ConfigDataCloudGalleryScoreRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ScoreFieldNumber = 3;

	private int Score_;

	public const int RewardGroupIdFieldNumber = 4;

	private int RewardGroupId_;

	public const int UnlockConditionsFieldNumber = 5;

	private static readonly FieldCodec<CloudGalleryCondInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(42u, CloudGalleryCondInfo.Parser);

	private RepeatedField<CloudGalleryCondInfo> UnlockConditions_ = CommonFields.DefaultCloudGalleryCondInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCloudGalleryScoreRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCloudGalleryScoreRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardGroupId
	{
		get
		{
			return RewardGroupId_;
		}
		set
		{
			RewardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CloudGalleryCondInfo> UnlockConditions => UnlockConditions_;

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
	public ConfigDataCloudGalleryScoreRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryScoreRewardInfo(ConfigDataCloudGalleryScoreRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Score_ = p1.Score_;
		RewardGroupId_ = p1.RewardGroupId_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryScoreRewardInfo Clone()
	{
		return new ConfigDataCloudGalleryScoreRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCloudGalleryScoreRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCloudGalleryScoreRewardInfo p1)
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
		if (Score != p1.Score)
		{
			return false;
		}
		if (RewardGroupId != p1.RewardGroupId)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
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
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (RewardGroupId != 0)
		{
			num ^= RewardGroupId.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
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
		if (Score != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Score);
		}
		if (RewardGroupId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RewardGroupId);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (RewardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardGroupId);
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCloudGalleryScoreRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
		}
		if (p1.RewardGroupId != 0)
		{
			RewardGroupId = p1.RewardGroupId;
		}
		if (UnlockConditions_ == CommonFields.DefaultCloudGalleryCondInfos)
		{
			UnlockConditions_ = CommonFields.TempCloudGalleryCondInfos;
			UnlockConditions_.Add(p1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempCloudGalleryCondInfos = new RepeatedField<CloudGalleryCondInfo>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultCloudGalleryCondInfos;
			}
		}
		else
		{
			UnlockConditions_.Add(p1.UnlockConditions_);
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
				Score = p1.ReadInt32();
				break;
			case 32u:
				RewardGroupId = p1.ReadInt32();
				break;
			case 42u:
				if (UnlockConditions_ == CommonFields.DefaultCloudGalleryCondInfos)
				{
					UnlockConditions_ = CommonFields.TempCloudGalleryCondInfos;
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempCloudGalleryCondInfos = new RepeatedField<CloudGalleryCondInfo>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultCloudGalleryCondInfos;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
				}
				break;
			}
		}
	}
}
