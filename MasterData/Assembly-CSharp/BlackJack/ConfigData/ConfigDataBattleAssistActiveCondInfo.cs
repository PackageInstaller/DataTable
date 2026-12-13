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

	public string ConditionDesc => ConfigDataUtils._0024MGb(ConditionDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistActiveCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistActiveCondInfo(ConfigDataBattleAssistActiveCondInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActiveCondType_ = _1.ActiveCondType_;
		CondParam1_ = _1.CondParam1_;
		CondParam2_ = _1.CondParam2_;
		CondParam3_ = _1.CondParam3_;
		Icon_ = _1.Icon_;
		ConditionDescStrKey_ = _1.ConditionDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistActiveCondInfo Clone()
	{
		return new ConfigDataBattleAssistActiveCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleAssistActiveCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleAssistActiveCondInfo _1)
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
		if (ActiveCondType != _1.ActiveCondType)
		{
			return false;
		}
		if (CondParam1 != _1.CondParam1)
		{
			return false;
		}
		if (CondParam2 != _1.CondParam2)
		{
			return false;
		}
		if (CondParam3 != _1.CondParam3)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (ConditionDescStrKey != _1.ConditionDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ActiveCondType != BattleAssistActiveCondType.BattleAssistActiveCondType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ActiveCondType);
		}
		if (CondParam1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CondParam1);
		}
		if (CondParam2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CondParam2);
		}
		if (CondParam3 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CondParam3);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Icon);
		}
		if (ConditionDescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(ConditionDescStrKey);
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
	public void MergeFrom(ConfigDataBattleAssistActiveCondInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ActiveCondType != BattleAssistActiveCondType.BattleAssistActiveCondType_Unknow)
			{
				ActiveCondType = _1.ActiveCondType;
			}
			if (_1.CondParam1 != 0)
			{
				CondParam1 = _1.CondParam1;
			}
			if (_1.CondParam2 != 0)
			{
				CondParam2 = _1.CondParam2;
			}
			if (_1.CondParam3 != 0)
			{
				CondParam3 = _1.CondParam3;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.ConditionDescStrKey.Length != 0)
			{
				ConditionDescStrKey = _1.ConditionDescStrKey;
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
				ActiveCondType_ = (BattleAssistActiveCondType)_1.ReadEnum();
				break;
			case 32u:
				CondParam1 = _1.ReadInt32();
				break;
			case 40u:
				CondParam2 = _1.ReadInt32();
				break;
			case 48u:
				CondParam3 = _1.ReadInt32();
				break;
			case 58u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 66u:
				ConditionDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
