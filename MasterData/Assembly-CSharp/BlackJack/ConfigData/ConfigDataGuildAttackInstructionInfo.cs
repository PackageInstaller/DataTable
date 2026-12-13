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
	public ConfigDataGuildAttackInstructionInfo(ConfigDataGuildAttackInstructionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Resource_ = _1.Resource_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildAttackInstructionInfo Clone()
	{
		return new ConfigDataGuildAttackInstructionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildAttackInstructionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildAttackInstructionInfo _1)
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
		if (Resource != _1.Resource)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Resource.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Resource);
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
	public void MergeFrom(ConfigDataGuildAttackInstructionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Resource.Length != 0)
			{
				Resource = _1.Resource;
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
				Resource = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
