using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleAssistActiveCondInfo : IMessage<ConfigDataBattleAssistActiveCondInfo>, IMessage, IEquatable<ConfigDataBattleAssistActiveCondInfo>, IDeepCloneable<ConfigDataBattleAssistActiveCondInfo>
{
	private static readonly MessageParser<ConfigDataBattleAssistActiveCondInfo> _parser = new MessageParser<ConfigDataBattleAssistActiveCondInfo>(() => new ConfigDataBattleAssistActiveCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActiveCondTypeFieldNumber = 3;

	private BattleAssistActiveCondType ActiveCondType_;

	public const int CondParam1FieldNumber = 4;

	private int CondParam1_;

	public const int CondParam2FieldNumber = 5;

	private int CondParam2_;

	public const int CondParam3FieldNumber = 6;

	private int CondParam3_;

	public const int IconFieldNumber = 7;

	private string Icon_ = "";

	public const int ConditionDescStrKeyFieldNumber = 8;

	private string ConditionDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleAssistActiveCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleAssistActiveCondInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleAssistActiveCondType ActiveCondType
	{
		get
		{
			return ActiveCondType_;
		}
		set
		{
			ActiveCondType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CondParam1
	{
		get
		{
			return CondParam1_;
		}
		set
		{
			CondParam1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CondParam2
	{
		get
		{
			return CondParam2_;
		}
		set
		{
			CondParam2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CondParam3
	{
		get
		{
			return CondParam3_;
		}
		set
		{
			CondParam3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ConditionDescStrKey
	{
		get
		{
			return ConditionDescStrKey_;
		}
		set
		{
			ConditionDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ConditionDesc => ConfigDataUtils._0024Shb(ConditionDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistActiveCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistActiveCondInfo(ConfigDataBattleAssistActiveCondInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActiveCondType_ = p1.ActiveCondType_;
		CondParam1_ = p1.CondParam1_;
		CondParam2_ = p1.CondParam2_;
		CondParam3_ = p1.CondParam3_;
		Icon_ = p1.Icon_;
		ConditionDescStrKey_ = p1.ConditionDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistActiveCondInfo Clone()
	{
		return new ConfigDataBattleAssistActiveCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleAssistActiveCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleAssistActiveCondInfo p1)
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
		if (ActiveCondType != p1.ActiveCondType)
		{
			return false;
		}
		if (CondParam1 != p1.CondParam1)
		{
			return false;
		}
		if (CondParam2 != p1.CondParam2)
		{
			return false;
		}
		if (CondParam3 != p1.CondParam3)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (ConditionDescStrKey != p1.ConditionDescStrKey)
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
		if (ActiveCondType != BattleAssistActiveCondType.BattleAssistActiveCondType_Unknow)
		{
			num ^= ActiveCondType.GetHashCode();
		}
		if (CondParam1 != 0)
		{
			num ^= CondParam1.GetHashCode();
		}
		if (CondParam2 != 0)
		{
			num ^= CondParam2.GetHashCode();
		}
		if (CondParam3 != 0)
		{
			num ^= CondParam3.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (ConditionDescStrKey.Length != 0)
		{
			num ^= ConditionDescStrKey.GetHashCode();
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
		if (ActiveCondType != BattleAssistActiveCondType.BattleAssistActiveCondType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ActiveCondType);
		}
		if (CondParam1 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CondParam1);
		}
		if (CondParam2 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CondParam2);
		}
		if (CondParam3 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CondParam3);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(Icon);
		}
		if (ConditionDescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(ConditionDescStrKey);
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
		if (ActiveCondType != BattleAssistActiveCondType.BattleAssistActiveCondType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActiveCondType);
		}
		if (CondParam1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondParam1);
		}
		if (CondParam2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondParam2);
		}
		if (CondParam3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondParam3);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (ConditionDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ConditionDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleAssistActiveCondInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ActiveCondType != BattleAssistActiveCondType.BattleAssistActiveCondType_Unknow)
			{
				ActiveCondType = p1.ActiveCondType;
			}
			if (p1.CondParam1 != 0)
			{
				CondParam1 = p1.CondParam1;
			}
			if (p1.CondParam2 != 0)
			{
				CondParam2 = p1.CondParam2;
			}
			if (p1.CondParam3 != 0)
			{
				CondParam3 = p1.CondParam3;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.ConditionDescStrKey.Length != 0)
			{
				ConditionDescStrKey = p1.ConditionDescStrKey;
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
				ActiveCondType_ = (BattleAssistActiveCondType)p1.ReadEnum();
				break;
			case 32u:
				CondParam1 = p1.ReadInt32();
				break;
			case 40u:
				CondParam2 = p1.ReadInt32();
				break;
			case 48u:
				CondParam3 = p1.ReadInt32();
				break;
			case 58u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 66u:
				ConditionDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
