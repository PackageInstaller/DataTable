using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildMessage : IMessage<ConfigDataGuildMessage>, IMessage, IEquatable<ConfigDataGuildMessage>, IDeepCloneable<ConfigDataGuildMessage>
{
	private static readonly MessageParser<ConfigDataGuildMessage> _parser = new MessageParser<ConfigDataGuildMessage>(() => new ConfigDataGuildMessage());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GuildMessageIdFieldNumber = 3;

	private GuildMessageId GuildMessageId_;

	public const int IsPushMomentFieldNumber = 4;

	private bool IsPushMoment_;

	public const int ContentStrKeyFieldNumber = 5;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildMessage> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildMessageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GuildMessageId GuildMessageId
	{
		get
		{
			return GuildMessageId_;
		}
		set
		{
			GuildMessageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsPushMoment
	{
		get
		{
			return IsPushMoment_;
		}
		set
		{
			IsPushMoment_ = value;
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
	public ConfigDataGuildMessage()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildMessage(ConfigDataGuildMessage p1)
		: this()
	{
		ID_ = p1.ID_;
		GuildMessageId_ = p1.GuildMessageId_;
		IsPushMoment_ = p1.IsPushMoment_;
		ContentStrKey_ = p1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildMessage Clone()
	{
		return new ConfigDataGuildMessage(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildMessage);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildMessage p1)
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
		if (GuildMessageId != p1.GuildMessageId)
		{
			return false;
		}
		if (IsPushMoment != p1.IsPushMoment)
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
		if (GuildMessageId != GuildMessageId.GuildMessageId_Unknow)
		{
			num ^= GuildMessageId.GetHashCode();
		}
		if (IsPushMoment)
		{
			num ^= IsPushMoment.GetHashCode();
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
		if (GuildMessageId != GuildMessageId.GuildMessageId_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)GuildMessageId);
		}
		if (IsPushMoment)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsPushMoment);
		}
		if (ContentStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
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
		if (GuildMessageId != GuildMessageId.GuildMessageId_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GuildMessageId);
		}
		if (IsPushMoment)
		{
			num += 2;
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
	public void MergeFrom(ConfigDataGuildMessage p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.GuildMessageId != GuildMessageId.GuildMessageId_Unknow)
			{
				GuildMessageId = p1.GuildMessageId;
			}
			if (p1.IsPushMoment)
			{
				IsPushMoment = p1.IsPushMoment;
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
				GuildMessageId_ = (GuildMessageId)p1.ReadEnum();
				break;
			case 32u:
				IsPushMoment = p1.ReadBool();
				break;
			case 42u:
				ContentStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
