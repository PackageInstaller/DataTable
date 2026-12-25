using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataColorWeakInfo : IMessage<ConfigDataColorWeakInfo>, IMessage, IEquatable<ConfigDataColorWeakInfo>, IDeepCloneable<ConfigDataColorWeakInfo>
{
	private static readonly MessageParser<ConfigDataColorWeakInfo> _parser = new MessageParser<ConfigDataColorWeakInfo>(() => new ConfigDataColorWeakInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IconNameFieldNumber = 3;

	private string IconName_ = "";

	public const int SuperPathFieldNumber = 4;

	private string SuperPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataColorWeakInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataColorWeakInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string IconName
	{
		get
		{
			return IconName_;
		}
		set
		{
			IconName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SuperPath
	{
		get
		{
			return SuperPath_;
		}
		set
		{
			SuperPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataColorWeakInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataColorWeakInfo(ConfigDataColorWeakInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		IconName_ = p1.IconName_;
		SuperPath_ = p1.SuperPath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataColorWeakInfo Clone()
	{
		return new ConfigDataColorWeakInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataColorWeakInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataColorWeakInfo p1)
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
		if (IconName != p1.IconName)
		{
			return false;
		}
		if (SuperPath != p1.SuperPath)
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
		if (IconName.Length != 0)
		{
			num ^= IconName.GetHashCode();
		}
		if (SuperPath.Length != 0)
		{
			num ^= SuperPath.GetHashCode();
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
		if (IconName.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(IconName);
		}
		if (SuperPath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(SuperPath);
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
		if (IconName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IconName);
		}
		if (SuperPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SuperPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataColorWeakInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.IconName.Length != 0)
			{
				IconName = p1.IconName;
			}
			if (p1.SuperPath.Length != 0)
			{
				SuperPath = p1.SuperPath;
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
				IconName = string.Intern(p1.ReadString());
				break;
			case 34u:
				SuperPath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
