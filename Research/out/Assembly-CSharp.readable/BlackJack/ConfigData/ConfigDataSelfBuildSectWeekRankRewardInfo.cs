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

	public string ForceShow => ConfigDataUtils._0024Shb(ForceShowStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectWeekRankRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectWeekRankRewardInfo(ConfigDataSelfBuildSectWeekRankRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ForceRange_ = p1.ForceRange_;
		RewardMailTemplateId_ = p1.RewardMailTemplateId_;
		DecreaseForcePerWeek_ = p1.DecreaseForcePerWeek_;
		ForceShowStrKey_ = p1.ForceShowStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectWeekRankRewardInfo Clone()
	{
		return new ConfigDataSelfBuildSectWeekRankRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectWeekRankRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectWeekRankRewardInfo p1)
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
		if (ForceRange != p1.ForceRange)
		{
			return false;
		}
		if (RewardMailTemplateId != p1.RewardMailTemplateId)
		{
			return false;
		}
		if (DecreaseForcePerWeek != p1.DecreaseForcePerWeek)
		{
			return false;
		}
		if (ForceShowStrKey != p1.ForceShowStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ForceRange != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ForceRange);
		}
		if (RewardMailTemplateId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RewardMailTemplateId);
		}
		if (DecreaseForcePerWeek != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DecreaseForcePerWeek);
		}
		if (ForceShowStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(ForceShowStrKey);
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
	public void MergeFrom(ConfigDataSelfBuildSectWeekRankRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ForceRange != 0)
			{
				ForceRange = p1.ForceRange;
			}
			if (p1.RewardMailTemplateId != 0)
			{
				RewardMailTemplateId = p1.RewardMailTemplateId;
			}
			if (p1.DecreaseForcePerWeek != 0)
			{
				DecreaseForcePerWeek = p1.DecreaseForcePerWeek;
			}
			if (p1.ForceShowStrKey.Length != 0)
			{
				ForceShowStrKey = p1.ForceShowStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				ForceRange = p1.ReadInt32();
				break;
			case 32u:
				RewardMailTemplateId = p1.ReadInt32();
				break;
			case 40u:
				DecreaseForcePerWeek = p1.ReadInt32();
				break;
			case 50u:
				ForceShowStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
