using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuRuProLevelInfo : IMessage<ConfigDataJiuRuProLevelInfo>, IMessage, IEquatable<ConfigDataJiuRuProLevelInfo>, IDeepCloneable<ConfigDataJiuRuProLevelInfo>
{
	private static readonly MessageParser<ConfigDataJiuRuProLevelInfo> _parser = new MessageParser<ConfigDataJiuRuProLevelInfo>(() => new ConfigDataJiuRuProLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelNumFieldNumber = 3;

	private int LevelNum_;

	public const int GroupIdFieldNumber = 4;

	private int GroupId_;

	public const int LevelRuleIdFieldNumber = 5;

	private int LevelRuleId_;

	public const int AffixNumFieldNumber = 6;

	private int AffixNum_;

	public const int IsNodeFieldNumber = 7;

	private bool IsNode_;

	public ConfigDataJiuRuProAffixGroupInfo LevelAffixGroup { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuRuProLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuRuProLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LevelNum
	{
		get
		{
			return LevelNum_;
		}
		set
		{
			LevelNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelRuleId
	{
		get
		{
			return LevelRuleId_;
		}
		set
		{
			LevelRuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AffixNum
	{
		get
		{
			return AffixNum_;
		}
		set
		{
			AffixNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsNode
	{
		get
		{
			return IsNode_;
		}
		set
		{
			IsNode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProLevelInfo(ConfigDataJiuRuProLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelNum_ = p1.LevelNum_;
		GroupId_ = p1.GroupId_;
		LevelRuleId_ = p1.LevelRuleId_;
		AffixNum_ = p1.AffixNum_;
		IsNode_ = p1.IsNode_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProLevelInfo Clone()
	{
		return new ConfigDataJiuRuProLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuRuProLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProLevelInfo p1)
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
		if (LevelNum != p1.LevelNum)
		{
			return false;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (LevelRuleId != p1.LevelRuleId)
		{
			return false;
		}
		if (AffixNum != p1.AffixNum)
		{
			return false;
		}
		if (IsNode != p1.IsNode)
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
		if (LevelNum != 0)
		{
			num ^= LevelNum.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (LevelRuleId != 0)
		{
			num ^= LevelRuleId.GetHashCode();
		}
		if (AffixNum != 0)
		{
			num ^= AffixNum.GetHashCode();
		}
		if (IsNode)
		{
			num ^= IsNode.GetHashCode();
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
		if (LevelNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelNum);
		}
		if (GroupId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GroupId);
		}
		if (LevelRuleId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LevelRuleId);
		}
		if (AffixNum != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(AffixNum);
		}
		if (IsNode)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsNode);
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
		if (LevelNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelNum);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (LevelRuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelRuleId);
		}
		if (AffixNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AffixNum);
		}
		if (IsNode)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuRuProLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.LevelNum != 0)
			{
				LevelNum = p1.LevelNum;
			}
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			if (p1.LevelRuleId != 0)
			{
				LevelRuleId = p1.LevelRuleId;
			}
			if (p1.AffixNum != 0)
			{
				AffixNum = p1.AffixNum;
			}
			if (p1.IsNode)
			{
				IsNode = p1.IsNode;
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
				LevelNum = p1.ReadInt32();
				break;
			case 32u:
				GroupId = p1.ReadInt32();
				break;
			case 40u:
				LevelRuleId = p1.ReadInt32();
				break;
			case 48u:
				AffixNum = p1.ReadInt32();
				break;
			case 56u:
				IsNode = p1.ReadBool();
				break;
			}
		}
	}
}
