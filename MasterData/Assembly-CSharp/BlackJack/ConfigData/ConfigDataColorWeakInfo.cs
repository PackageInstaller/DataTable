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
	public ConfigDataColorWeakInfo(ConfigDataColorWeakInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		IconName_ = _1.IconName_;
		SuperPath_ = _1.SuperPath_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataColorWeakInfo Clone()
	{
		return new ConfigDataColorWeakInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataColorWeakInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataColorWeakInfo _1)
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
		if (IconName != _1.IconName)
		{
			return false;
		}
		if (SuperPath != _1.SuperPath)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (IconName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(IconName);
		}
		if (SuperPath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(SuperPath);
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
	public void MergeFrom(ConfigDataColorWeakInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.IconName.Length != 0)
			{
				IconName = _1.IconName;
			}
			if (_1.SuperPath.Length != 0)
			{
				SuperPath = _1.SuperPath;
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
				IconName = string.Intern(_1.ReadString());
				break;
			case 34u:
				SuperPath = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
