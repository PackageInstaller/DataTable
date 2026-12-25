using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateFatigueRuleInfo : IMessage<ConfigDataTearlessGateFatigueRuleInfo>, IMessage, IEquatable<ConfigDataTearlessGateFatigueRuleInfo>, IDeepCloneable<ConfigDataTearlessGateFatigueRuleInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateFatigueRuleInfo> _parser = new MessageParser<ConfigDataTearlessGateFatigueRuleInfo>(() => new ConfigDataTearlessGateFatigueRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FatigueValueFieldNumber = 3;

	private int FatigueValue_;

	public const int BattleAssistIdFieldNumber = 4;

	private int BattleAssistId_;

	public const int GroupFieldNumber = 5;

	private int Group_;

	public const int CanStartBattleFieldNumber = 6;

	private bool CanStartBattle_;

	public const int DescStrKeyFieldNumber = 7;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateFatigueRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateFatigueRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FatigueValue
	{
		get
		{
			return FatigueValue_;
		}
		set
		{
			FatigueValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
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
	public bool CanStartBattle
	{
		get
		{
			return CanStartBattle_;
		}
		set
		{
			CanStartBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFatigueRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFatigueRuleInfo(ConfigDataTearlessGateFatigueRuleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FatigueValue_ = p1.FatigueValue_;
		BattleAssistId_ = p1.BattleAssistId_;
		Group_ = p1.Group_;
		CanStartBattle_ = p1.CanStartBattle_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFatigueRuleInfo Clone()
	{
		return new ConfigDataTearlessGateFatigueRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateFatigueRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateFatigueRuleInfo p1)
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
		if (FatigueValue != p1.FatigueValue)
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (Group != p1.Group)
		{
			return false;
		}
		if (CanStartBattle != p1.CanStartBattle)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (FatigueValue != 0)
		{
			num ^= FatigueValue.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (CanStartBattle)
		{
			num ^= CanStartBattle.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (FatigueValue != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FatigueValue);
		}
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BattleAssistId);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Group);
		}
		if (CanStartBattle)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(CanStartBattle);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(DescStrKey);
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
		if (FatigueValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FatigueValue);
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (CanStartBattle)
		{
			num += 2;
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateFatigueRuleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.FatigueValue != 0)
			{
				FatigueValue = p1.FatigueValue;
			}
			if (p1.BattleAssistId != 0)
			{
				BattleAssistId = p1.BattleAssistId;
			}
			if (p1.Group != 0)
			{
				Group = p1.Group;
			}
			if (p1.CanStartBattle)
			{
				CanStartBattle = p1.CanStartBattle;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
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
				FatigueValue = p1.ReadInt32();
				break;
			case 32u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 40u:
				Group = p1.ReadInt32();
				break;
			case 48u:
				CanStartBattle = p1.ReadBool();
				break;
			case 58u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
