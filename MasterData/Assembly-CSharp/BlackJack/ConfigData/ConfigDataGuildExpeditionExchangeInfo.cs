using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildExpeditionExchangeInfo : IMessage<ConfigDataGuildExpeditionExchangeInfo>, IMessage, IEquatable<ConfigDataGuildExpeditionExchangeInfo>, IDeepCloneable<ConfigDataGuildExpeditionExchangeInfo>
{
	private static readonly MessageParser<ConfigDataGuildExpeditionExchangeInfo> _parser = new MessageParser<ConfigDataGuildExpeditionExchangeInfo>(() => new ConfigDataGuildExpeditionExchangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ConditionTypeFieldNumber = 3;

	private GuildExpeditionConditionType ConditionType_;

	public const int ExchangFightFieldNumber = 4;

	private int ExchangFight_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildExpeditionExchangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildExpeditionExchangeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GuildExpeditionConditionType ConditionType
	{
		get
		{
			return ConditionType_;
		}
		set
		{
			ConditionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExchangFight
	{
		get
		{
			return ExchangFight_;
		}
		set
		{
			ExchangFight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionExchangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionExchangeInfo(ConfigDataGuildExpeditionExchangeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ConditionType_ = p1.ConditionType_;
		ExchangFight_ = p1.ExchangFight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionExchangeInfo Clone()
	{
		return new ConfigDataGuildExpeditionExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildExpeditionExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildExpeditionExchangeInfo p1)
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
		if (ConditionType != p1.ConditionType)
		{
			return false;
		}
		if (ExchangFight != p1.ExchangFight)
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
		if (ConditionType != GuildExpeditionConditionType.GuildExpeditionConditionType_Unknow)
		{
			num ^= ConditionType.GetHashCode();
		}
		if (ExchangFight != 0)
		{
			num ^= ExchangFight.GetHashCode();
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
		if (ConditionType != GuildExpeditionConditionType.GuildExpeditionConditionType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ConditionType);
		}
		if (ExchangFight != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ExchangFight);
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
		if (ConditionType != GuildExpeditionConditionType.GuildExpeditionConditionType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ConditionType);
		}
		if (ExchangFight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExchangFight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildExpeditionExchangeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ConditionType != GuildExpeditionConditionType.GuildExpeditionConditionType_Unknow)
			{
				ConditionType = p1.ConditionType;
			}
			if (p1.ExchangFight != 0)
			{
				ExchangFight = p1.ExchangFight;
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
				ConditionType_ = (GuildExpeditionConditionType)p1.ReadEnum();
				break;
			case 32u:
				ExchangFight = p1.ReadInt32();
				break;
			}
		}
	}
}
