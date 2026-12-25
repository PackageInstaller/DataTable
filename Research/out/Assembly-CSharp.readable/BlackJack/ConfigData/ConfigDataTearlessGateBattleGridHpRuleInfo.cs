using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateBattleGridHpRuleInfo : IMessage<ConfigDataTearlessGateBattleGridHpRuleInfo>, IMessage, IEquatable<ConfigDataTearlessGateBattleGridHpRuleInfo>, IDeepCloneable<ConfigDataTearlessGateBattleGridHpRuleInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateBattleGridHpRuleInfo> _parser = new MessageParser<ConfigDataTearlessGateBattleGridHpRuleInfo>(() => new ConfigDataTearlessGateBattleGridHpRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExternalHpPercentFieldNumber = 3;

	private int ExternalHpPercent_;

	public const int InternalHpPercentFieldNumber = 4;

	private int InternalHpPercent_;

	public const int GroupFieldNumber = 5;

	private int Group_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateBattleGridHpRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateBattleGridHpRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ExternalHpPercent
	{
		get
		{
			return ExternalHpPercent_;
		}
		set
		{
			ExternalHpPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InternalHpPercent
	{
		get
		{
			return InternalHpPercent_;
		}
		set
		{
			InternalHpPercent_ = value;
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
	public ConfigDataTearlessGateBattleGridHpRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateBattleGridHpRuleInfo(ConfigDataTearlessGateBattleGridHpRuleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ExternalHpPercent_ = p1.ExternalHpPercent_;
		InternalHpPercent_ = p1.InternalHpPercent_;
		Group_ = p1.Group_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateBattleGridHpRuleInfo Clone()
	{
		return new ConfigDataTearlessGateBattleGridHpRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateBattleGridHpRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateBattleGridHpRuleInfo p1)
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
		if (ExternalHpPercent != p1.ExternalHpPercent)
		{
			return false;
		}
		if (InternalHpPercent != p1.InternalHpPercent)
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
		if (ExternalHpPercent != 0)
		{
			num ^= ExternalHpPercent.GetHashCode();
		}
		if (InternalHpPercent != 0)
		{
			num ^= InternalHpPercent.GetHashCode();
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
		if (ExternalHpPercent != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ExternalHpPercent);
		}
		if (InternalHpPercent != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(InternalHpPercent);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(40);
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
		if (ExternalHpPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExternalHpPercent);
		}
		if (InternalHpPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InternalHpPercent);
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
	public void MergeFrom(ConfigDataTearlessGateBattleGridHpRuleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ExternalHpPercent != 0)
			{
				ExternalHpPercent = p1.ExternalHpPercent;
			}
			if (p1.InternalHpPercent != 0)
			{
				InternalHpPercent = p1.InternalHpPercent;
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
				ExternalHpPercent = p1.ReadInt32();
				break;
			case 32u:
				InternalHpPercent = p1.ReadInt32();
				break;
			case 40u:
				Group = p1.ReadInt32();
				break;
			}
		}
	}
}
