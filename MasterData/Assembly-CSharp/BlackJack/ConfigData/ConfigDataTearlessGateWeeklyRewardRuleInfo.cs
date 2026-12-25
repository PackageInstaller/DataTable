using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateWeeklyRewardRuleInfo : IMessage<ConfigDataTearlessGateWeeklyRewardRuleInfo>, IMessage, IEquatable<ConfigDataTearlessGateWeeklyRewardRuleInfo>, IDeepCloneable<ConfigDataTearlessGateWeeklyRewardRuleInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateWeeklyRewardRuleInfo> _parser = new MessageParser<ConfigDataTearlessGateWeeklyRewardRuleInfo>(() => new ConfigDataTearlessGateWeeklyRewardRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IndexFieldNumber = 3;

	private int Index_;

	public const int MinScoreFieldNumber = 4;

	private int MinScore_;

	public const int RewardIdFieldNumber = 5;

	private int RewardId_;

	public const int GroupFieldNumber = 6;

	private int Group_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateWeeklyRewardRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateWeeklyRewardRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinScore
	{
		get
		{
			return MinScore_;
		}
		set
		{
			MinScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardId
	{
		get
		{
			return RewardId_;
		}
		set
		{
			RewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateWeeklyRewardRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateWeeklyRewardRuleInfo(ConfigDataTearlessGateWeeklyRewardRuleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Index_ = p1.Index_;
		MinScore_ = p1.MinScore_;
		RewardId_ = p1.RewardId_;
		Group_ = p1.Group_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateWeeklyRewardRuleInfo Clone()
	{
		return new ConfigDataTearlessGateWeeklyRewardRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateWeeklyRewardRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateWeeklyRewardRuleInfo p1)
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
		if (Index != p1.Index)
		{
			return false;
		}
		if (MinScore != p1.MinScore)
		{
			return false;
		}
		if (RewardId != p1.RewardId)
		{
			return false;
		}
		if (Group != p1.Group)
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (MinScore != 0)
		{
			num ^= MinScore.GetHashCode();
		}
		if (RewardId != 0)
		{
			num ^= RewardId.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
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
		if (Index != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Index);
		}
		if (MinScore != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MinScore);
		}
		if (RewardId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RewardId);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Group);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (MinScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinScore);
		}
		if (RewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardId);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateWeeklyRewardRuleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.MinScore != 0)
			{
				MinScore = p1.MinScore;
			}
			if (p1.RewardId != 0)
			{
				RewardId = p1.RewardId;
			}
			if (p1.Group != 0)
			{
				Group = p1.Group;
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
				Index = p1.ReadInt32();
				break;
			case 32u:
				MinScore = p1.ReadInt32();
				break;
			case 40u:
				RewardId = p1.ReadInt32();
				break;
			case 48u:
				Group = p1.ReadInt32();
				break;
			}
		}
	}
}
