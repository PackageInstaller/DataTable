using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDeviceSystemInfo : IMessage<ConfigDataDeviceSystemInfo>, IMessage, IEquatable<ConfigDataDeviceSystemInfo>, IDeepCloneable<ConfigDataDeviceSystemInfo>
{
	private static readonly MessageParser<ConfigDataDeviceSystemInfo> _parser = new MessageParser<ConfigDataDeviceSystemInfo>(() => new ConfigDataDeviceSystemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GpuNameMatchStrFieldNumber = 3;

	private string GpuNameMatchStr_ = "";

	public const int DeviceRatingLevelFieldNumber = 4;

	private DeviceRatingLevel DeviceRatingLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDeviceSystemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDeviceSystemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string GpuNameMatchStr
	{
		get
		{
			return GpuNameMatchStr_;
		}
		set
		{
			GpuNameMatchStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public DeviceRatingLevel DeviceRatingLevel
	{
		get
		{
			return DeviceRatingLevel_;
		}
		set
		{
			DeviceRatingLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDeviceSystemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDeviceSystemInfo(ConfigDataDeviceSystemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GpuNameMatchStr_ = p1.GpuNameMatchStr_;
		DeviceRatingLevel_ = p1.DeviceRatingLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDeviceSystemInfo Clone()
	{
		return new ConfigDataDeviceSystemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDeviceSystemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDeviceSystemInfo p1)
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
		if (GpuNameMatchStr != p1.GpuNameMatchStr)
		{
			return false;
		}
		if (DeviceRatingLevel != p1.DeviceRatingLevel)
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
		if (GpuNameMatchStr.Length != 0)
		{
			num ^= GpuNameMatchStr.GetHashCode();
		}
		if (DeviceRatingLevel != DeviceRatingLevel.DeviceRatingLevel_UnSupported)
		{
			num ^= DeviceRatingLevel.GetHashCode();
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
		if (GpuNameMatchStr.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(GpuNameMatchStr);
		}
		if (DeviceRatingLevel != DeviceRatingLevel.DeviceRatingLevel_UnSupported)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)DeviceRatingLevel);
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
		if (GpuNameMatchStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GpuNameMatchStr);
		}
		if (DeviceRatingLevel != DeviceRatingLevel.DeviceRatingLevel_UnSupported)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DeviceRatingLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDeviceSystemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.GpuNameMatchStr.Length != 0)
			{
				GpuNameMatchStr = p1.GpuNameMatchStr;
			}
			if (p1.DeviceRatingLevel != DeviceRatingLevel.DeviceRatingLevel_UnSupported)
			{
				DeviceRatingLevel = p1.DeviceRatingLevel;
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
				GpuNameMatchStr = string.Intern(p1.ReadString());
				break;
			case 32u:
				DeviceRatingLevel_ = (DeviceRatingLevel)p1.ReadEnum();
				break;
			}
		}
	}
}
