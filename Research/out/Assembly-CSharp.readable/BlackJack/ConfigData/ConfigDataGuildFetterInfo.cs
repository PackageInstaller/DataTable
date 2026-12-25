using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildFetterInfo : IMessage<ConfigDataGuildFetterInfo>, IMessage, IEquatable<ConfigDataGuildFetterInfo>, IDeepCloneable<ConfigDataGuildFetterInfo>
{
	private static readonly MessageParser<ConfigDataGuildFetterInfo> _parser = new MessageParser<ConfigDataGuildFetterInfo>(() => new ConfigDataGuildFetterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FetterIconFieldNumber = 3;

	private string FetterIcon_ = "";

	public const int FetterPropertyIconFieldNumber = 4;

	private string FetterPropertyIcon_ = "";

	public const int FetterNameStrKeyFieldNumber = 5;

	private string FetterNameStrKey_ = "";

	public const int FetterPropertyNameStrKeyFieldNumber = 6;

	private string FetterPropertyNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildFetterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildFetterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string FetterIcon
	{
		get
		{
			return FetterIcon_;
		}
		set
		{
			FetterIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FetterPropertyIcon
	{
		get
		{
			return FetterPropertyIcon_;
		}
		set
		{
			FetterPropertyIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FetterNameStrKey
	{
		get
		{
			return FetterNameStrKey_;
		}
		set
		{
			FetterNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FetterName => ConfigDataUtils._0024Shb(FetterNameStrKey);

	[DebuggerNonUserCode]
	public string FetterPropertyNameStrKey
	{
		get
		{
			return FetterPropertyNameStrKey_;
		}
		set
		{
			FetterPropertyNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FetterPropertyName => ConfigDataUtils._0024Shb(FetterPropertyNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGuildFetterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildFetterInfo(ConfigDataGuildFetterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FetterIcon_ = p1.FetterIcon_;
		FetterPropertyIcon_ = p1.FetterPropertyIcon_;
		FetterNameStrKey_ = p1.FetterNameStrKey_;
		FetterPropertyNameStrKey_ = p1.FetterPropertyNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildFetterInfo Clone()
	{
		return new ConfigDataGuildFetterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildFetterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildFetterInfo p1)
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
		if (FetterIcon != p1.FetterIcon)
		{
			return false;
		}
		if (FetterPropertyIcon != p1.FetterPropertyIcon)
		{
			return false;
		}
		if (FetterNameStrKey != p1.FetterNameStrKey)
		{
			return false;
		}
		if (FetterPropertyNameStrKey != p1.FetterPropertyNameStrKey)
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
		if (FetterIcon.Length != 0)
		{
			num ^= FetterIcon.GetHashCode();
		}
		if (FetterPropertyIcon.Length != 0)
		{
			num ^= FetterPropertyIcon.GetHashCode();
		}
		if (FetterNameStrKey.Length != 0)
		{
			num ^= FetterNameStrKey.GetHashCode();
		}
		if (FetterPropertyNameStrKey.Length != 0)
		{
			num ^= FetterPropertyNameStrKey.GetHashCode();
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
		if (FetterIcon.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(FetterIcon);
		}
		if (FetterPropertyIcon.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(FetterPropertyIcon);
		}
		if (FetterNameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(FetterNameStrKey);
		}
		if (FetterPropertyNameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(FetterPropertyNameStrKey);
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
		if (FetterIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FetterIcon);
		}
		if (FetterPropertyIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FetterPropertyIcon);
		}
		if (FetterNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FetterNameStrKey);
		}
		if (FetterPropertyNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FetterPropertyNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildFetterInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.FetterIcon.Length != 0)
			{
				FetterIcon = p1.FetterIcon;
			}
			if (p1.FetterPropertyIcon.Length != 0)
			{
				FetterPropertyIcon = p1.FetterPropertyIcon;
			}
			if (p1.FetterNameStrKey.Length != 0)
			{
				FetterNameStrKey = p1.FetterNameStrKey;
			}
			if (p1.FetterPropertyNameStrKey.Length != 0)
			{
				FetterPropertyNameStrKey = p1.FetterPropertyNameStrKey;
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
				FetterIcon = string.Intern(p1.ReadString());
				break;
			case 34u:
				FetterPropertyIcon = string.Intern(p1.ReadString());
				break;
			case 42u:
				FetterNameStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				FetterPropertyNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
