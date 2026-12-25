using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGenericIconInfo : IMessage<ConfigDataGenericIconInfo>, IMessage, IEquatable<ConfigDataGenericIconInfo>, IDeepCloneable<ConfigDataGenericIconInfo>
{
	private static readonly MessageParser<ConfigDataGenericIconInfo> _parser = new MessageParser<ConfigDataGenericIconInfo>(() => new ConfigDataGenericIconInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int ResFieldNumber = 4;

	private string Res_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGenericIconInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGenericIconInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Res
	{
		get
		{
			return Res_;
		}
		set
		{
			Res_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGenericIconInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGenericIconInfo(ConfigDataGenericIconInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		Res_ = p1.Res_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGenericIconInfo Clone()
	{
		return new ConfigDataGenericIconInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGenericIconInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGenericIconInfo p1)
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
		if (Res != p1.Res)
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
		if (Res.Length != 0)
		{
			num ^= Res.GetHashCode();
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
		if (Res.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Res);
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
		if (Res.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Res);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGenericIconInfo p1)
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
			if (p1.Res.Length != 0)
			{
				Res = p1.Res;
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
				Res = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
