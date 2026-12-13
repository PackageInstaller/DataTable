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
	public ConfigDataTearlessGateWeeklyRewardRuleInfo(ConfigDataTearlessGateWeeklyRewardRuleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Index_ = _1.Index_;
		MinScore_ = _1.MinScore_;
		RewardId_ = _1.RewardId_;
		Group_ = _1.Group_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateWeeklyRewardRuleInfo Clone()
	{
		return new ConfigDataTearlessGateWeeklyRewardRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateWeeklyRewardRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateWeeklyRewardRuleInfo _1)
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
		if (Index != _1.Index)
		{
			return false;
		}
		if (MinScore != _1.MinScore)
		{
			return false;
		}
		if (RewardId != _1.RewardId)
		{
			return false;
		}
		if (Group != _1.Group)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Index != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Index);
		}
		if (MinScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MinScore);
		}
		if (RewardId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RewardId);
		}
		if (Group != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Group);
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
	public void MergeFrom(ConfigDataTearlessGateWeeklyRewardRuleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Index != 0)
			{
				Index = _1.Index;
			}
			if (_1.MinScore != 0)
			{
				MinScore = _1.MinScore;
			}
			if (_1.RewardId != 0)
			{
				RewardId = _1.RewardId;
			}
			if (_1.Group != 0)
			{
				Group = _1.Group;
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
				Index = _1.ReadInt32();
				break;
			case 32u:
				MinScore = _1.ReadInt32();
				break;
			case 40u:
				RewardId = _1.ReadInt32();
				break;
			case 48u:
				Group = _1.ReadInt32();
				break;
			}
		}
	}
}
