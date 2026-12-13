using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataOperationalActivityExtension : IMessage<ConfigDataOperationalActivityExtension>, IMessage, IEquatable<ConfigDataOperationalActivityExtension>, IDeepCloneable<ConfigDataOperationalActivityExtension>
{
	private static readonly MessageParser<ConfigDataOperationalActivityExtension> _parser = new MessageParser<ConfigDataOperationalActivityExtension>(() => new ConfigDataOperationalActivityExtension());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StrParam1FieldNumber = 3;

	private string StrParam1_ = "";

	public const int ShowPlatformFieldNumber = 4;

	private int ShowPlatform_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataOperationalActivityExtension> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataOperationalActivityExtensionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string StrParam1
	{
		get
		{
			return StrParam1_;
		}
		set
		{
			StrParam1_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ShowPlatform
	{
		get
		{
			return ShowPlatform_;
		}
		set
		{
			ShowPlatform_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityExtension()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityExtension(ConfigDataOperationalActivityExtension _1)
		: this()
	{
		ID_ = _1.ID_;
		StrParam1_ = _1.StrParam1_;
		ShowPlatform_ = _1.ShowPlatform_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityExtension Clone()
	{
		return new ConfigDataOperationalActivityExtension(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataOperationalActivityExtension);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOperationalActivityExtension _1)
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
		if (StrParam1 != _1.StrParam1)
		{
			return false;
		}
		if (ShowPlatform != _1.ShowPlatform)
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
		if (StrParam1.Length != 0)
		{
			num ^= StrParam1.GetHashCode();
		}
		if (ShowPlatform != 0)
		{
			num ^= ShowPlatform.GetHashCode();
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
		if (StrParam1.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(StrParam1);
		}
		if (ShowPlatform != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ShowPlatform);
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
		if (StrParam1.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StrParam1);
		}
		if (ShowPlatform != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowPlatform);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataOperationalActivityExtension _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StrParam1.Length != 0)
			{
				StrParam1 = _1.StrParam1;
			}
			if (_1.ShowPlatform != 0)
			{
				ShowPlatform = _1.ShowPlatform;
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
				StrParam1 = string.Intern(_1.ReadString());
				break;
			case 32u:
				ShowPlatform = _1.ReadInt32();
				break;
			}
		}
	}
}
