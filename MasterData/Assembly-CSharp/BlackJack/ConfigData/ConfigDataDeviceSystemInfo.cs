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
	public ConfigDataDeviceSystemInfo(ConfigDataDeviceSystemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GpuNameMatchStr_ = _1.GpuNameMatchStr_;
		DeviceRatingLevel_ = _1.DeviceRatingLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDeviceSystemInfo Clone()
	{
		return new ConfigDataDeviceSystemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDeviceSystemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDeviceSystemInfo _1)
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
		if (GpuNameMatchStr != _1.GpuNameMatchStr)
		{
			return false;
		}
		if (DeviceRatingLevel != _1.DeviceRatingLevel)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (GpuNameMatchStr.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(GpuNameMatchStr);
		}
		if (DeviceRatingLevel != DeviceRatingLevel.DeviceRatingLevel_UnSupported)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)DeviceRatingLevel);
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
	public void MergeFrom(ConfigDataDeviceSystemInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.GpuNameMatchStr.Length != 0)
			{
				GpuNameMatchStr = _1.GpuNameMatchStr;
			}
			if (_1.DeviceRatingLevel != DeviceRatingLevel.DeviceRatingLevel_UnSupported)
			{
				DeviceRatingLevel = _1.DeviceRatingLevel;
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
			case 26u:
				GpuNameMatchStr = string.Intern(_1.ReadString());
				break;
			case 32u:
				DeviceRatingLevel_ = (DeviceRatingLevel)_1.ReadEnum();
				break;
			}
		}
	}
}
