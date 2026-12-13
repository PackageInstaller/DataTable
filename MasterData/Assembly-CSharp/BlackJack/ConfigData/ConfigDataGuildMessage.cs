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

	public string Content => ConfigDataUtils._0024kGb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGuildMessage()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildMessage(ConfigDataGuildMessage _1)
		: this()
	{
		ID_ = _1.ID_;
		GuildMessageId_ = _1.GuildMessageId_;
		IsPushMoment_ = _1.IsPushMoment_;
		ContentStrKey_ = _1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildMessage Clone()
	{
		return new ConfigDataGuildMessage(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildMessage);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildMessage _1)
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
		if (GuildMessageId != _1.GuildMessageId)
		{
			return false;
		}
		if (IsPushMoment != _1.IsPushMoment)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (GuildMessageId != GuildMessageId.GuildMessageId_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)GuildMessageId);
		}
		if (IsPushMoment)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsPushMoment);
		}
		if (ContentStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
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
	public void MergeFrom(ConfigDataGuildMessage _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.GuildMessageId != GuildMessageId.GuildMessageId_Unknow)
			{
				GuildMessageId = _1.GuildMessageId;
			}
			if (_1.IsPushMoment)
			{
				IsPushMoment = _1.IsPushMoment;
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
				GuildMessageId_ = (GuildMessageId)_1.ReadEnum();
				break;
			case 32u:
				IsPushMoment = _1.ReadBool();
				break;
			case 42u:
				ContentStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
