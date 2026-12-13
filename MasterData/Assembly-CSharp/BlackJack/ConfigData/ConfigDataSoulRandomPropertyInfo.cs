using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulRandomPropertyInfo : IMessage<ConfigDataSoulRandomPropertyInfo>, IMessage, IEquatable<ConfigDataSoulRandomPropertyInfo>, IDeepCloneable<ConfigDataSoulRandomPropertyInfo>
{
	private static readonly MessageParser<ConfigDataSoulRandomPropertyInfo> _parser = new MessageParser<ConfigDataSoulRandomPropertyInfo>(() => new ConfigDataSoulRandomPropertyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int SubGroupFieldNumber = 4;

	private int SubGroup_;

	public const int PropertyIdFieldNumber = 5;

	private PropertiesId PropertyId_;

	public const int PropertyValueFieldNumber = 6;

	private int PropertyValue_;

	public const int WeightFieldNumber = 7;

	private int Weight_;

	public const int AggregateProbabilityFieldNumber = 8;

	private int AggregateProbability_;

	public const int IconFieldNumber = 9;

	private string Icon_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulRandomPropertyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulRandomPropertyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SubGroup
	{
		get
		{
			return SubGroup_;
		}
		set
		{
			SubGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PropertiesId PropertyId
	{
		get
		{
			return PropertyId_;
		}
		set
		{
			PropertyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PropertyValue
	{
		get
		{
			return PropertyValue_;
		}
		set
		{
			PropertyValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AggregateProbability
	{
		get
		{
			return AggregateProbability_;
		}
		set
		{
			AggregateProbability_ = value;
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
	public ConfigDataSoulRandomPropertyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRandomPropertyInfo(ConfigDataSoulRandomPropertyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupId_ = _1.GroupId_;
		SubGroup_ = _1.SubGroup_;
		PropertyId_ = _1.PropertyId_;
		PropertyValue_ = _1.PropertyValue_;
		Weight_ = _1.Weight_;
		AggregateProbability_ = _1.AggregateProbability_;
		Icon_ = _1.Icon_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRandomPropertyInfo Clone()
	{
		return new ConfigDataSoulRandomPropertyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulRandomPropertyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulRandomPropertyInfo _1)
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
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (SubGroup != _1.SubGroup)
		{
			return false;
		}
		if (PropertyId != _1.PropertyId)
		{
			return false;
		}
		if (PropertyValue != _1.PropertyValue)
		{
			return false;
		}
		if (Weight != _1.Weight)
		{
			return false;
		}
		if (AggregateProbability != _1.AggregateProbability)
		{
			return false;
		}
		if (Icon != _1.Icon)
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (SubGroup != 0)
		{
			num ^= SubGroup.GetHashCode();
		}
		if (PropertyId != PropertiesId.PropertiesId_Level)
		{
			num ^= PropertyId.GetHashCode();
		}
		if (PropertyValue != 0)
		{
			num ^= PropertyValue.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		if (AggregateProbability != 0)
		{
			num ^= AggregateProbability.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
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
		if (GroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GroupId);
		}
		if (SubGroup != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SubGroup);
		}
		if (PropertyId != PropertiesId.PropertiesId_Level)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)PropertyId);
		}
		if (PropertyValue != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(PropertyValue);
		}
		if (Weight != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Weight);
		}
		if (AggregateProbability != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(AggregateProbability);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(Icon);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (SubGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubGroup);
		}
		if (PropertyId != PropertiesId.PropertiesId_Level)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PropertyId);
		}
		if (PropertyValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PropertyValue);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (AggregateProbability != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AggregateProbability);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulRandomPropertyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.SubGroup != 0)
			{
				SubGroup = _1.SubGroup;
			}
			if (_1.PropertyId != PropertiesId.PropertiesId_Level)
			{
				PropertyId = _1.PropertyId;
			}
			if (_1.PropertyValue != 0)
			{
				PropertyValue = _1.PropertyValue;
			}
			if (_1.Weight != 0)
			{
				Weight = _1.Weight;
			}
			if (_1.AggregateProbability != 0)
			{
				AggregateProbability = _1.AggregateProbability;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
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
				GroupId = _1.ReadInt32();
				break;
			case 32u:
				SubGroup = _1.ReadInt32();
				break;
			case 40u:
				PropertyId_ = (PropertiesId)_1.ReadEnum();
				break;
			case 48u:
				PropertyValue = _1.ReadInt32();
				break;
			case 56u:
				Weight = _1.ReadInt32();
				break;
			case 64u:
				AggregateProbability = _1.ReadInt32();
				break;
			case 74u:
				Icon = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
