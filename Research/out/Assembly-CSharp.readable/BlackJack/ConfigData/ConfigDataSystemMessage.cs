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

	public string Content => ConfigDataUtils._0024Shb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSystemMessage()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSystemMessage(ConfigDataSystemMessage p1)
		: this()
	{
		ID_ = p1.ID_;
		SystemMessageId_ = p1.SystemMessageId_;
		ContentStrKey_ = p1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSystemMessage Clone()
	{
		return new ConfigDataSystemMessage(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSystemMessage);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSystemMessage p1)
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
		if (SystemMessageId != p1.SystemMessageId)
		{
			return false;
		}
		if (ContentStrKey != p1.ContentStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (SystemMessageId != SystemMessageId.SystemMessageId_Invalid)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)SystemMessageId);
		}
		if (ContentStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(ContentStrKey);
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
	public void MergeFrom(ConfigDataSystemMessage p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SystemMessageId != SystemMessageId.SystemMessageId_Invalid)
			{
				SystemMessageId = p1.SystemMessageId;
			}
			if (p1.ContentStrKey.Length != 0)
			{
				ContentStrKey = p1.ContentStrKey;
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
			case 24u:
				SystemMessageId_ = (SystemMessageId)p1.ReadEnum();
				break;
			case 34u:
				ContentStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
