using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDeviceSetting : IMessage<ConfigDataDeviceSetting>, IMessage, IEquatable<ConfigDataDeviceSetting>, IDeepCloneable<ConfigDataDeviceSetting>
{
	private static readonly MessageParser<ConfigDataDeviceSetting> _parser = new MessageParser<ConfigDataDeviceSetting>(() => new ConfigDataDeviceSetting());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int DeviceModelFieldNumber = 4;

	private string DeviceModel_ = "";

	public const int MarginFixHorizontalFieldNumber = 5;

	private bool MarginFixHorizontal_;

	public const int MarginFixVerticalFieldNumber = 6;

	private bool MarginFixVertical_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDeviceSetting> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDeviceSettingReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DeviceModel
	{
		get
		{
			return DeviceModel_;
		}
		set
		{
			DeviceModel_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool MarginFixHorizontal
	{
		get
		{
			return MarginFixHorizontal_;
		}
		set
		{
			MarginFixHorizontal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MarginFixVertical
	{
		get
		{
			return MarginFixVertical_;
		}
		set
		{
			MarginFixVertical_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDeviceSetting()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDeviceSetting(ConfigDataDeviceSetting p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		DeviceModel_ = p1.DeviceModel_;
		MarginFixHorizontal_ = p1.MarginFixHorizontal_;
		MarginFixVertical_ = p1.MarginFixVertical_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDeviceSetting Clone()
	{
		return new ConfigDataDeviceSetting(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDeviceSetting);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDeviceSetting p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (DeviceModel != p1.DeviceModel)
		{
			return false;
		}
		if (MarginFixHorizontal != p1.MarginFixHorizontal)
		{
			return false;
		}
		if (MarginFixVertical != p1.MarginFixVertical)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (DeviceModel.Length != 0)
		{
			num ^= DeviceModel.GetHashCode();
		}
		if (MarginFixHorizontal)
		{
			num ^= MarginFixHorizontal.GetHashCode();
		}
		if (MarginFixVertical)
		{
			num ^= MarginFixVertical.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (DeviceModel.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(DeviceModel);
		}
		if (MarginFixHorizontal)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(MarginFixHorizontal);
		}
		if (MarginFixVertical)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(MarginFixVertical);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (DeviceModel.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DeviceModel);
		}
		if (MarginFixHorizontal)
		{
			num += 2;
		}
		if (MarginFixVertical)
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
	public void MergeFrom(ConfigDataDeviceSetting p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.DeviceModel.Length != 0)
			{
				DeviceModel = p1.DeviceModel;
			}
			if (p1.MarginFixHorizontal)
			{
				MarginFixHorizontal = p1.MarginFixHorizontal;
			}
			if (p1.MarginFixVertical)
			{
				MarginFixVertical = p1.MarginFixVertical;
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
			case 26u:
				Name = string.Intern(p1.ReadString());
				break;
			case 34u:
				DeviceModel = string.Intern(p1.ReadString());
				break;
			case 40u:
				MarginFixHorizontal = p1.ReadBool();
				break;
			case 48u:
				MarginFixVertical = p1.ReadBool();
				break;
			}
		}
	}
}
