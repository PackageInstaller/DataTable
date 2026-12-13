using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectSeasonRankRewardInfo : IMessage<ConfigDataSelfBuildSectSeasonRankRewardInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectSeasonRankRewardInfo>, IDeepCloneable<ConfigDataSelfBuildSectSeasonRankRewardInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectSeasonRankRewardInfo> _parser = new MessageParser<ConfigDataSelfBuildSectSeasonRankRewardInfo>(() => new ConfigDataSelfBuildSectSeasonRankRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RankRangeFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_RankRange_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> RankRange_ = CommonFields.DefaultInts;

	public const int RewardMailTemplateIdFieldNumber = 4;

	private int RewardMailTemplateId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectSeasonRankRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectSeasonRankRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> RankRange => RankRange_;

	[DebuggerNonUserCode]
	public int RewardMailTemplateId
	{
		get
		{
			return RewardMailTemplateId_;
		}
		set
		{
			RewardMailTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectSeasonRankRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectSeasonRankRewardInfo(ConfigDataSelfBuildSectSeasonRankRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RankRange_ = _1.RankRange_.Clone();
		RewardMailTemplateId_ = _1.RewardMailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectSeasonRankRewardInfo Clone()
	{
		return new ConfigDataSelfBuildSectSeasonRankRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectSeasonRankRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectSeasonRankRewardInfo _1)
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
		if (!RankRange_.Equals(_1.RankRange_))
		{
			return false;
		}
		if (RewardMailTemplateId != _1.RewardMailTemplateId)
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
		num ^= RankRange_.GetHashCode();
		if (RewardMailTemplateId != 0)
		{
			num ^= RewardMailTemplateId.GetHashCode();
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
		RankRange_.WriteTo(_1, _repeated_RankRange_codec);
		if (RewardMailTemplateId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RewardMailTemplateId);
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
		num += RankRange_.CalculateSize(_repeated_RankRange_codec);
		if (RewardMailTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardMailTemplateId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectSeasonRankRewardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (RankRange_ == CommonFields.DefaultInts)
		{
			RankRange_ = CommonFields.TempInts;
			RankRange_.Add(_1.RankRange_);
			if (RankRange_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RankRange_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RankRange_.Add(_1.RankRange_);
		}
		if (_1.RewardMailTemplateId != 0)
		{
			RewardMailTemplateId = _1.RewardMailTemplateId;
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
			case 26u:
				if (RankRange_ == CommonFields.DefaultInts)
				{
					RankRange_ = CommonFields.TempInts;
					RankRange_.AddEntriesFrom(_1, _repeated_RankRange_codec);
					if (RankRange_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RankRange_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RankRange_.AddEntriesFrom(_1, _repeated_RankRange_codec);
				}
				break;
			case 32u:
				RewardMailTemplateId = _1.ReadInt32();
				break;
			}
		}
	}
}
