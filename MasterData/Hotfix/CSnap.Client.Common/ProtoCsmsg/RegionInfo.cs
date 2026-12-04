using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class RegionInfo : IMessage<RegionInfo>, IMessage, IEquatable<RegionInfo>, IDeepCloneable<RegionInfo>
{
	private static readonly MessageParser<RegionInfo> _parser = new MessageParser<RegionInfo>(() => new RegionInfo());

	private UnknownFieldSet _unknownFields;

	public const int RgCodeFieldNumber = 1;

	private string rgCode_ = "";

	public const int OpIdFieldNumber = 2;

	private string opId_ = "";

	public const int OpNameFieldNumber = 3;

	private string opName_ = "";

	public const int OsFieldNumber = 4;

	private string os_ = "";

	public const int IpFieldNumber = 5;

	private string ip_ = "";

	public const int DeviceIdFieldNumber = 6;

	private string deviceId_ = "";

	public const int DeviceModeFieldNumber = 7;

	private string deviceMode_ = "";

	public const int DeviceTypeFieldNumber = 8;

	private string deviceType_ = "";

	public const int BundleIdFieldNumber = 9;

	private string bundleId_ = "";

	public const int SystemLanguageFieldNumber = 10;

	private string systemLanguage_ = "";

	public const int SystemCountryFieldNumber = 11;

	private string systemCountry_ = "";

	public const int NetworkTypeFieldNumber = 12;

	private string networkType_ = "";

	public const int ScreenHeightFieldNumber = 13;

	private string screenHeight_ = "";

	public const int ScreenWidthFieldNumber = 14;

	private string screenWidth_ = "";

	public const int ManufacturerFieldNumber = 15;

	private string manufacturer_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<RegionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string RgCode
	{
		get
		{
			return rgCode_;
		}
		set
		{
			rgCode_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OpId
	{
		get
		{
			return opId_;
		}
		set
		{
			opId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OpName
	{
		get
		{
			return opName_;
		}
		set
		{
			opName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Os
	{
		get
		{
			return os_;
		}
		set
		{
			os_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Ip
	{
		get
		{
			return ip_;
		}
		set
		{
			ip_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DeviceId
	{
		get
		{
			return deviceId_;
		}
		set
		{
			deviceId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DeviceMode
	{
		get
		{
			return deviceMode_;
		}
		set
		{
			deviceMode_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DeviceType
	{
		get
		{
			return deviceType_;
		}
		set
		{
			deviceType_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BundleId
	{
		get
		{
			return bundleId_;
		}
		set
		{
			bundleId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SystemLanguage
	{
		get
		{
			return systemLanguage_;
		}
		set
		{
			systemLanguage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SystemCountry
	{
		get
		{
			return systemCountry_;
		}
		set
		{
			systemCountry_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NetworkType
	{
		get
		{
			return networkType_;
		}
		set
		{
			networkType_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ScreenHeight
	{
		get
		{
			return screenHeight_;
		}
		set
		{
			screenHeight_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ScreenWidth
	{
		get
		{
			return screenWidth_;
		}
		set
		{
			screenWidth_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Manufacturer
	{
		get
		{
			return manufacturer_;
		}
		set
		{
			manufacturer_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RegionInfo()
	{
	}

	[DebuggerNonUserCode]
	public RegionInfo(RegionInfo other)
		: this()
	{
		rgCode_ = other.rgCode_;
		opId_ = other.opId_;
		opName_ = other.opName_;
		os_ = other.os_;
		ip_ = other.ip_;
		deviceId_ = other.deviceId_;
		deviceMode_ = other.deviceMode_;
		deviceType_ = other.deviceType_;
		bundleId_ = other.bundleId_;
		systemLanguage_ = other.systemLanguage_;
		systemCountry_ = other.systemCountry_;
		networkType_ = other.networkType_;
		screenHeight_ = other.screenHeight_;
		screenWidth_ = other.screenWidth_;
		manufacturer_ = other.manufacturer_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RegionInfo Clone()
	{
		return new RegionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RegionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(RegionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RgCode != other.RgCode)
		{
			return false;
		}
		if (OpId != other.OpId)
		{
			return false;
		}
		if (OpName != other.OpName)
		{
			return false;
		}
		if (Os != other.Os)
		{
			return false;
		}
		if (Ip != other.Ip)
		{
			return false;
		}
		if (DeviceId != other.DeviceId)
		{
			return false;
		}
		if (DeviceMode != other.DeviceMode)
		{
			return false;
		}
		if (DeviceType != other.DeviceType)
		{
			return false;
		}
		if (BundleId != other.BundleId)
		{
			return false;
		}
		if (SystemLanguage != other.SystemLanguage)
		{
			return false;
		}
		if (SystemCountry != other.SystemCountry)
		{
			return false;
		}
		if (NetworkType != other.NetworkType)
		{
			return false;
		}
		if (ScreenHeight != other.ScreenHeight)
		{
			return false;
		}
		if (ScreenWidth != other.ScreenWidth)
		{
			return false;
		}
		if (Manufacturer != other.Manufacturer)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RgCode.Length != 0)
		{
			num ^= RgCode.GetHashCode();
		}
		if (OpId.Length != 0)
		{
			num ^= OpId.GetHashCode();
		}
		if (OpName.Length != 0)
		{
			num ^= OpName.GetHashCode();
		}
		if (Os.Length != 0)
		{
			num ^= Os.GetHashCode();
		}
		if (Ip.Length != 0)
		{
			num ^= Ip.GetHashCode();
		}
		if (DeviceId.Length != 0)
		{
			num ^= DeviceId.GetHashCode();
		}
		if (DeviceMode.Length != 0)
		{
			num ^= DeviceMode.GetHashCode();
		}
		if (DeviceType.Length != 0)
		{
			num ^= DeviceType.GetHashCode();
		}
		if (BundleId.Length != 0)
		{
			num ^= BundleId.GetHashCode();
		}
		if (SystemLanguage.Length != 0)
		{
			num ^= SystemLanguage.GetHashCode();
		}
		if (SystemCountry.Length != 0)
		{
			num ^= SystemCountry.GetHashCode();
		}
		if (NetworkType.Length != 0)
		{
			num ^= NetworkType.GetHashCode();
		}
		if (ScreenHeight.Length != 0)
		{
			num ^= ScreenHeight.GetHashCode();
		}
		if (ScreenWidth.Length != 0)
		{
			num ^= ScreenWidth.GetHashCode();
		}
		if (Manufacturer.Length != 0)
		{
			num ^= Manufacturer.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (RgCode.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(RgCode);
		}
		if (OpId.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(OpId);
		}
		if (OpName.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(OpName);
		}
		if (Os.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(Os);
		}
		if (Ip.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(Ip);
		}
		if (DeviceId.Length != 0)
		{
			output.WriteRawTag(50);
			output.WriteString(DeviceId);
		}
		if (DeviceMode.Length != 0)
		{
			output.WriteRawTag(58);
			output.WriteString(DeviceMode);
		}
		if (DeviceType.Length != 0)
		{
			output.WriteRawTag(66);
			output.WriteString(DeviceType);
		}
		if (BundleId.Length != 0)
		{
			output.WriteRawTag(74);
			output.WriteString(BundleId);
		}
		if (SystemLanguage.Length != 0)
		{
			output.WriteRawTag(82);
			output.WriteString(SystemLanguage);
		}
		if (SystemCountry.Length != 0)
		{
			output.WriteRawTag(90);
			output.WriteString(SystemCountry);
		}
		if (NetworkType.Length != 0)
		{
			output.WriteRawTag(98);
			output.WriteString(NetworkType);
		}
		if (ScreenHeight.Length != 0)
		{
			output.WriteRawTag(106);
			output.WriteString(ScreenHeight);
		}
		if (ScreenWidth.Length != 0)
		{
			output.WriteRawTag(114);
			output.WriteString(ScreenWidth);
		}
		if (Manufacturer.Length != 0)
		{
			output.WriteRawTag(122);
			output.WriteString(Manufacturer);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (RgCode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RgCode);
		}
		if (OpId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OpId);
		}
		if (OpName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OpName);
		}
		if (Os.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Os);
		}
		if (Ip.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Ip);
		}
		if (DeviceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DeviceId);
		}
		if (DeviceMode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DeviceMode);
		}
		if (DeviceType.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DeviceType);
		}
		if (BundleId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BundleId);
		}
		if (SystemLanguage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SystemLanguage);
		}
		if (SystemCountry.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SystemCountry);
		}
		if (NetworkType.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NetworkType);
		}
		if (ScreenHeight.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ScreenHeight);
		}
		if (ScreenWidth.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ScreenWidth);
		}
		if (Manufacturer.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Manufacturer);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RegionInfo other)
	{
		if (other != null)
		{
			if (other.RgCode.Length != 0)
			{
				RgCode = other.RgCode;
			}
			if (other.OpId.Length != 0)
			{
				OpId = other.OpId;
			}
			if (other.OpName.Length != 0)
			{
				OpName = other.OpName;
			}
			if (other.Os.Length != 0)
			{
				Os = other.Os;
			}
			if (other.Ip.Length != 0)
			{
				Ip = other.Ip;
			}
			if (other.DeviceId.Length != 0)
			{
				DeviceId = other.DeviceId;
			}
			if (other.DeviceMode.Length != 0)
			{
				DeviceMode = other.DeviceMode;
			}
			if (other.DeviceType.Length != 0)
			{
				DeviceType = other.DeviceType;
			}
			if (other.BundleId.Length != 0)
			{
				BundleId = other.BundleId;
			}
			if (other.SystemLanguage.Length != 0)
			{
				SystemLanguage = other.SystemLanguage;
			}
			if (other.SystemCountry.Length != 0)
			{
				SystemCountry = other.SystemCountry;
			}
			if (other.NetworkType.Length != 0)
			{
				NetworkType = other.NetworkType;
			}
			if (other.ScreenHeight.Length != 0)
			{
				ScreenHeight = other.ScreenHeight;
			}
			if (other.ScreenWidth.Length != 0)
			{
				ScreenWidth = other.ScreenWidth;
			}
			if (other.Manufacturer.Length != 0)
			{
				Manufacturer = other.Manufacturer;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				RgCode = input.ReadString();
				break;
			case 18u:
				OpId = input.ReadString();
				break;
			case 26u:
				OpName = input.ReadString();
				break;
			case 34u:
				Os = input.ReadString();
				break;
			case 42u:
				Ip = input.ReadString();
				break;
			case 50u:
				DeviceId = input.ReadString();
				break;
			case 58u:
				DeviceMode = input.ReadString();
				break;
			case 66u:
				DeviceType = input.ReadString();
				break;
			case 74u:
				BundleId = input.ReadString();
				break;
			case 82u:
				SystemLanguage = input.ReadString();
				break;
			case 90u:
				SystemCountry = input.ReadString();
				break;
			case 98u:
				NetworkType = input.ReadString();
				break;
			case 106u:
				ScreenHeight = input.ReadString();
				break;
			case 114u:
				ScreenWidth = input.ReadString();
				break;
			case 122u:
				Manufacturer = input.ReadString();
				break;
			}
		}
	}
}
