using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectWeekRankRewardInfo : IMessage<ConfigDataSelfBuildSectWeekRankRewardInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectWeekRankRewardInfo>, IDeepCloneable<ConfigDataSelfBuildSectWeekRankRewardInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectWeekRankRewardInfo> _parser = new MessageParser<ConfigDataSelfBuildSectWeekRankRewardInfo>(() => new ConfigDataSelfBuildSectWeekRankRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ForceRangeFieldNumber = 3;

	private int ForceRange_;

	public const int RewardMailTemplateIdFieldNumber = 4;

	private int RewardMailTemplateId_;

	public const int DecreaseForcePerWeekFieldNumber = 5;

	private int DecreaseForcePerWeek_;

	public const int ForceShowStrKeyFieldNumber = 6;

	private string ForceShowStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectWeekRankRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectWeekRankRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ForceRange
	{
		get
		{
			return ForceRange_;
		}
		set
		{
			ForceRange_ = value;
		}
	}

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
	public int DecreaseForcePerWeek
	{
		get
		{
			return DecreaseForcePerWeek_;
		}
		set
		{
			DecreaseForcePerWeek_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ForceShowStrKey
	{
		get
		{
			return ForceShowStrKey_;
		}
		set
		{
			ForceShowStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ForceShow => ConfigDataUtils._0024kGb(ForceShowStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectWeekRankRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectWeekRankRewardInfo(ConfigDataSelfBuildSectWeekRankRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ForceRange_ = _1.ForceRange_;
		RewardMailTemplateId_ = _1.RewardMailTemplateId_;
		DecreaseForcePerWeek_ = _1.DecreaseForcePerWeek_;
		ForceShowStrKey_ = _1.ForceShowStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectWeekRankRewardInfo Clone()
	{
		return new ConfigDataSelfBuildSectWeekRankRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectWeekRankRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectWeekRankRewardInfo _1)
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
		if (ForceRange != _1.ForceRange)
		{
			return false;
		}
		if (RewardMailTemplateId != _1.RewardMailTemplateId)
		{
			return false;
		}
		if (DecreaseForcePerWeek != _1.DecreaseForcePerWeek)
		{
			return false;
		}
		if (ForceShowStrKey != _1.ForceShowStrKey)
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
		if (ForceRange != 0)
		{
			num ^= ForceRange.GetHashCode();
		}
		if (RewardMailTemplateId != 0)
		{
			num ^= RewardMailTemplateId.GetHashCode();
		}
		if (DecreaseForcePerWeek != 0)
		{
			num ^= DecreaseForcePerWeek.GetHashCode();
		}
		if (ForceShowStrKey.Length != 0)
		{
			num ^= ForceShowStrKey.GetHashCode();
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
		if (ForceRange != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ForceRange);
		}
		if (RewardMailTemplateId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RewardMailTemplateId);
		}
		if (DecreaseForcePerWeek != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DecreaseForcePerWeek);
		}
		if (ForceShowStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(ForceShowStrKey);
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
		if (ForceRange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ForceRange);
		}
		if (RewardMailTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardMailTemplateId);
		}
		if (DecreaseForcePerWeek != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecreaseForcePerWeek);
		}
		if (ForceShowStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ForceShowStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectWeekRankRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ForceRange != 0)
			{
				ForceRange = _1.ForceRange;
			}
			if (_1.RewardMailTemplateId != 0)
			{
				RewardMailTemplateId = _1.RewardMailTemplateId;
			}
			if (_1.DecreaseForcePerWeek != 0)
			{
				DecreaseForcePerWeek = _1.DecreaseForcePerWeek;
			}
			if (_1.ForceShowStrKey.Length != 0)
			{
				ForceShowStrKey = _1.ForceShowStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				ForceRange = _1.ReadInt32();
				break;
			case 32u:
				RewardMailTemplateId = _1.ReadInt32();
				break;
			case 40u:
				DecreaseForcePerWeek = _1.ReadInt32();
				break;
			case 50u:
				ForceShowStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
