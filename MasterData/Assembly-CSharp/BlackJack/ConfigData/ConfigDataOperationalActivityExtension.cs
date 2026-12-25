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
	public ConfigDataOperationalActivityExtension(ConfigDataOperationalActivityExtension p1)
		: this()
	{
		ID_ = p1.ID_;
		StrParam1_ = p1.StrParam1_;
		ShowPlatform_ = p1.ShowPlatform_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityExtension Clone()
	{
		return new ConfigDataOperationalActivityExtension(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataOperationalActivityExtension);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOperationalActivityExtension p1)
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
		if (StrParam1 != p1.StrParam1)
		{
			return false;
		}
		if (ShowPlatform != p1.ShowPlatform)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (StrParam1.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(StrParam1);
		}
		if (ShowPlatform != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ShowPlatform);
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
	public void MergeFrom(ConfigDataOperationalActivityExtension p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.StrParam1.Length != 0)
			{
				StrParam1 = p1.StrParam1;
			}
			if (p1.ShowPlatform != 0)
			{
				ShowPlatform = p1.ShowPlatform;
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
				StrParam1 = string.Intern(p1.ReadString());
				break;
			case 32u:
				ShowPlatform = p1.ReadInt32();
				break;
			}
		}
	}
}
