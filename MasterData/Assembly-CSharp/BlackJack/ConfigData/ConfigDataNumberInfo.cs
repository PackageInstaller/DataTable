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

	public string Complex => ConfigDataUtils._0024MGb(ComplexStrKey);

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

	public string Simplified => ConfigDataUtils._0024MGb(SimplifiedStrKey);

	[DebuggerNonUserCode]
	public ConfigDataNumberInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataNumberInfo(ConfigDataNumberInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ComplexStrKey_ = _1.ComplexStrKey_;
		SimplifiedStrKey_ = _1.SimplifiedStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataNumberInfo Clone()
	{
		return new ConfigDataNumberInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataNumberInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataNumberInfo _1)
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
		if (ComplexStrKey != _1.ComplexStrKey)
		{
			return false;
		}
		if (SimplifiedStrKey != _1.SimplifiedStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ComplexStrKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ComplexStrKey);
		}
		if (SimplifiedStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(SimplifiedStrKey);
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
	public void MergeFrom(ConfigDataNumberInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ComplexStrKey.Length != 0)
			{
				ComplexStrKey = _1.ComplexStrKey;
			}
			if (_1.SimplifiedStrKey.Length != 0)
			{
				SimplifiedStrKey = _1.SimplifiedStrKey;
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
				ComplexStrKey = string.Intern(_1.ReadString());
				break;
			case 34u:
				SimplifiedStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
