using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataNumberInfo : IMessage<ConfigDataNumberInfo>, IMessage, IEquatable<ConfigDataNumberInfo>, IDeepCloneable<ConfigDataNumberInfo>
{
	private static readonly MessageParser<ConfigDataNumberInfo> _parser = new MessageParser<ConfigDataNumberInfo>(() => new ConfigDataNumberInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ComplexStrKeyFieldNumber = 3;

	private string ComplexStrKey_ = "";

	public const int SimplifiedStrKeyFieldNumber = 4;

	private string SimplifiedStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataNumberInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataNumberInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ComplexStrKey
	{
		get
		{
			return ComplexStrKey_;
		}
		set
		{
			ComplexStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Complex => ConfigDataUtils._0024Shb(ComplexStrKey);

	[DebuggerNonUserCode]
	public string SimplifiedStrKey
	{
		get
		{
			return SimplifiedStrKey_;
		}
		set
		{
			SimplifiedStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Simplified => ConfigDataUtils._0024Shb(SimplifiedStrKey);

	[DebuggerNonUserCode]
	public ConfigDataNumberInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataNumberInfo(ConfigDataNumberInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ComplexStrKey_ = p1.ComplexStrKey_;
		SimplifiedStrKey_ = p1.SimplifiedStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataNumberInfo Clone()
	{
		return new ConfigDataNumberInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataNumberInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataNumberInfo p1)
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
		if (ComplexStrKey != p1.ComplexStrKey)
		{
			return false;
		}
		if (SimplifiedStrKey != p1.SimplifiedStrKey)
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
		if (ComplexStrKey.Length != 0)
		{
			num ^= ComplexStrKey.GetHashCode();
		}
		if (SimplifiedStrKey.Length != 0)
		{
			num ^= SimplifiedStrKey.GetHashCode();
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
		if (ComplexStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(ComplexStrKey);
		}
		if (SimplifiedStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(SimplifiedStrKey);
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
		if (ComplexStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ComplexStrKey);
		}
		if (SimplifiedStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SimplifiedStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataNumberInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ComplexStrKey.Length != 0)
			{
				ComplexStrKey = p1.ComplexStrKey;
			}
			if (p1.SimplifiedStrKey.Length != 0)
			{
				SimplifiedStrKey = p1.SimplifiedStrKey;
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
				ComplexStrKey = string.Intern(p1.ReadString());
				break;
			case 34u:
				SimplifiedStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
