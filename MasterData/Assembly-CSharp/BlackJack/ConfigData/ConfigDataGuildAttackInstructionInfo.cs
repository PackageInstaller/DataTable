using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildAttackInstructionInfo : IMessage<ConfigDataGuildAttackInstructionInfo>, IMessage, IEquatable<ConfigDataGuildAttackInstructionInfo>, IDeepCloneable<ConfigDataGuildAttackInstructionInfo>
{
	private static readonly MessageParser<ConfigDataGuildAttackInstructionInfo> _parser = new MessageParser<ConfigDataGuildAttackInstructionInfo>(() => new ConfigDataGuildAttackInstructionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ResourceFieldNumber = 3;

	private string Resource_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildAttackInstructionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildAttackInstructionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Resource
	{
		get
		{
			return Resource_;
		}
		set
		{
			Resource_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildAttackInstructionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildAttackInstructionInfo(ConfigDataGuildAttackInstructionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Resource_ = p1.Resource_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildAttackInstructionInfo Clone()
	{
		return new ConfigDataGuildAttackInstructionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildAttackInstructionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildAttackInstructionInfo p1)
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
		if (Resource != p1.Resource)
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
		if (Resource.Length != 0)
		{
			num ^= Resource.GetHashCode();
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
		if (Resource.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Resource);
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
		if (Resource.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Resource);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildAttackInstructionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Resource.Length != 0)
			{
				Resource = p1.Resource;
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
				Resource = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
