using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSystemMessage : IMessage<ConfigDataSystemMessage>, IMessage, IEquatable<ConfigDataSystemMessage>, IDeepCloneable<ConfigDataSystemMessage>
{
	private static readonly MessageParser<ConfigDataSystemMessage> _parser = new MessageParser<ConfigDataSystemMessage>(() => new ConfigDataSystemMessage());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SystemMessageIdFieldNumber = 3;

	private SystemMessageId SystemMessageId_;

	public const int ContentStrKeyFieldNumber = 4;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSystemMessage> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSystemMessageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SystemMessageId SystemMessageId
	{
		get
		{
			return SystemMessageId_;
		}
		set
		{
			SystemMessageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ContentStrKey
	{
		get
		{
			return ContentStrKey_;
		}
		set
		{
			ContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Content => ConfigDataUtils._0024MGb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSystemMessage()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSystemMessage(ConfigDataSystemMessage _1)
		: this()
	{
		ID_ = _1.ID_;
		SystemMessageId_ = _1.SystemMessageId_;
		ContentStrKey_ = _1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSystemMessage Clone()
	{
		return new ConfigDataSystemMessage(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSystemMessage);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSystemMessage _1)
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
		if (SystemMessageId != _1.SystemMessageId)
		{
			return false;
		}
		if (ContentStrKey != _1.ContentStrKey)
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
		if (SystemMessageId != SystemMessageId.SystemMessageId_Invalid)
		{
			num ^= SystemMessageId.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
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
		if (SystemMessageId != SystemMessageId.SystemMessageId_Invalid)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)SystemMessageId);
		}
		if (ContentStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ContentStrKey);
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
		if (SystemMessageId != SystemMessageId.SystemMessageId_Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SystemMessageId);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSystemMessage _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SystemMessageId != SystemMessageId.SystemMessageId_Invalid)
			{
				SystemMessageId = _1.SystemMessageId;
			}
			if (_1.ContentStrKey.Length != 0)
			{
				ContentStrKey = _1.ContentStrKey;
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
			case 24u:
				SystemMessageId_ = (SystemMessageId)_1.ReadEnum();
				break;
			case 34u:
				ContentStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
