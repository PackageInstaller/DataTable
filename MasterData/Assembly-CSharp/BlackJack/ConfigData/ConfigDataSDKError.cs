using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSDKError : IMessage<ConfigDataSDKError>, IMessage, IEquatable<ConfigDataSDKError>, IDeepCloneable<ConfigDataSDKError>
{
	private static readonly MessageParser<ConfigDataSDKError> _parser = new MessageParser<ConfigDataSDKError>(() => new ConfigDataSDKError());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StringErrorFieldNumber = 3;

	private string StringError_ = "";

	public const int VoucherErrorStrKeyFieldNumber = 4;

	private string VoucherErrorStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSDKError> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSDKErrorReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string StringError
	{
		get
		{
			return StringError_;
		}
		set
		{
			StringError_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string VoucherErrorStrKey
	{
		get
		{
			return VoucherErrorStrKey_;
		}
		set
		{
			VoucherErrorStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string VoucherError => ConfigDataUtils._0024MGb(VoucherErrorStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSDKError()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSDKError(ConfigDataSDKError _1)
		: this()
	{
		ID_ = _1.ID_;
		StringError_ = _1.StringError_;
		VoucherErrorStrKey_ = _1.VoucherErrorStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSDKError Clone()
	{
		return new ConfigDataSDKError(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSDKError);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSDKError _1)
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
		if (StringError != _1.StringError)
		{
			return false;
		}
		if (VoucherErrorStrKey != _1.VoucherErrorStrKey)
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
		if (StringError.Length != 0)
		{
			num ^= StringError.GetHashCode();
		}
		if (VoucherErrorStrKey.Length != 0)
		{
			num ^= VoucherErrorStrKey.GetHashCode();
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
		if (StringError.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(StringError);
		}
		if (VoucherErrorStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(VoucherErrorStrKey);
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
		if (StringError.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StringError);
		}
		if (VoucherErrorStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(VoucherErrorStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSDKError _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StringError.Length != 0)
			{
				StringError = _1.StringError;
			}
			if (_1.VoucherErrorStrKey.Length != 0)
			{
				VoucherErrorStrKey = _1.VoucherErrorStrKey;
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
				StringError = string.Intern(_1.ReadString());
				break;
			case 34u:
				VoucherErrorStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
