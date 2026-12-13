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
	public ConfigDataCloudGalleryScoreRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryScoreRewardInfo(ConfigDataCloudGalleryScoreRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Score_ = _1.Score_;
		RewardGroupId_ = _1.RewardGroupId_;
		UnlockConditions_ = _1.UnlockConditions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCloudGalleryScoreRewardInfo Clone()
	{
		return new ConfigDataCloudGalleryScoreRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCloudGalleryScoreRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCloudGalleryScoreRewardInfo _1)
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
		if (Score != _1.Score)
		{
			return false;
		}
		if (RewardGroupId != _1.RewardGroupId)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(_1.UnlockConditions_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Score);
		}
		if (RewardGroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RewardGroupId);
		}
		UnlockConditions_.WriteTo(_1, _repeated_UnlockConditions_codec);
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
	public void MergeFrom(ConfigDataCloudGalleryScoreRewardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		if (_1.RewardGroupId != 0)
		{
			RewardGroupId = _1.RewardGroupId;
		}
		if (UnlockConditions_ == CommonFields.DefaultCloudGalleryCondInfos)
		{
			UnlockConditions_ = CommonFields.TempCloudGalleryCondInfos;
			UnlockConditions_.Add(_1.UnlockConditions_);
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
			UnlockConditions_.Add(_1.UnlockConditions_);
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
				Score = _1.ReadInt32();
				break;
			case 32u:
				RewardGroupId = _1.ReadInt32();
				break;
			case 42u:
				if (UnlockConditions_ == CommonFields.DefaultCloudGalleryCondInfos)
				{
					UnlockConditions_ = CommonFields.TempCloudGalleryCondInfos;
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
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
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
				}
				break;
			}
		}
	}
}
