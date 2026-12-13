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
	public ConfigDataJiuRuProLevelInfo(ConfigDataJiuRuProLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelNum_ = _1.LevelNum_;
		GroupId_ = _1.GroupId_;
		LevelRuleId_ = _1.LevelRuleId_;
		AffixNum_ = _1.AffixNum_;
		IsNode_ = _1.IsNode_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProLevelInfo Clone()
	{
		return new ConfigDataJiuRuProLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataJiuRuProLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProLevelInfo _1)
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
		if (LevelNum != _1.LevelNum)
		{
			return false;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (LevelRuleId != _1.LevelRuleId)
		{
			return false;
		}
		if (AffixNum != _1.AffixNum)
		{
			return false;
		}
		if (IsNode != _1.IsNode)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LevelNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelNum);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GroupId);
		}
		if (LevelRuleId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(LevelRuleId);
		}
		if (AffixNum != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(AffixNum);
		}
		if (IsNode)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsNode);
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
	public void MergeFrom(ConfigDataJiuRuProLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.LevelNum != 0)
			{
				LevelNum = _1.LevelNum;
			}
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.LevelRuleId != 0)
			{
				LevelRuleId = _1.LevelRuleId;
			}
			if (_1.AffixNum != 0)
			{
				AffixNum = _1.AffixNum;
			}
			if (_1.IsNode)
			{
				IsNode = _1.IsNode;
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
				LevelNum = _1.ReadInt32();
				break;
			case 32u:
				GroupId = _1.ReadInt32();
				break;
			case 40u:
				LevelRuleId = _1.ReadInt32();
				break;
			case 48u:
				AffixNum = _1.ReadInt32();
				break;
			case 56u:
				IsNode = _1.ReadBool();
				break;
			}
		}
	}
}
