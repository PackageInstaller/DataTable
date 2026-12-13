using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectDailyForceRewardInfo : IMessage<ConfigDataSelfBuildSectDailyForceRewardInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectDailyForceRewardInfo>, IDeepCloneable<ConfigDataSelfBuildSectDailyForceRewardInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectDailyForceRewardInfo> _parser = new MessageParser<ConfigDataSelfBuildSectDailyForceRewardInfo>(() => new ConfigDataSelfBuildSectDailyForceRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ForceRangeFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ForceRange_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ForceRange_ = CommonFields.DefaultInts;

	public const int RewardMailTemplateIdFieldNumber = 4;

	private int RewardMailTemplateId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectDailyForceRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectDailyForceRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ForceRange => ForceRange_;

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
	public ConfigDataSelfBuildSectDailyForceRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectDailyForceRewardInfo(ConfigDataSelfBuildSectDailyForceRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ForceRange_ = _1.ForceRange_.Clone();
		RewardMailTemplateId_ = _1.RewardMailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectDailyForceRewardInfo Clone()
	{
		return new ConfigDataSelfBuildSectDailyForceRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectDailyForceRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectDailyForceRewardInfo _1)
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
		if (!ForceRange_.Equals(_1.ForceRange_))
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
		num ^= ForceRange_.GetHashCode();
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
		ForceRange_.WriteTo(_1, _repeated_ForceRange_codec);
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
		num += ForceRange_.CalculateSize(_repeated_ForceRange_codec);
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
	public void MergeFrom(ConfigDataSelfBuildSectDailyForceRewardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ForceRange_ == CommonFields.DefaultInts)
		{
			ForceRange_ = CommonFields.TempInts;
			ForceRange_.Add(_1.ForceRange_);
			if (ForceRange_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ForceRange_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ForceRange_.Add(_1.ForceRange_);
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
				if (ForceRange_ == CommonFields.DefaultInts)
				{
					ForceRange_ = CommonFields.TempInts;
					ForceRange_.AddEntriesFrom(_1, _repeated_ForceRange_codec);
					if (ForceRange_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ForceRange_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ForceRange_.AddEntriesFrom(_1, _repeated_ForceRange_codec);
				}
				break;
			case 32u:
				RewardMailTemplateId = _1.ReadInt32();
				break;
			}
		}
	}
}
