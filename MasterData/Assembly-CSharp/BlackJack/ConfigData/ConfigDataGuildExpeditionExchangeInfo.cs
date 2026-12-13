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
	public ConfigDataGuildExpeditionExchangeInfo(ConfigDataGuildExpeditionExchangeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ConditionType_ = _1.ConditionType_;
		ExchangFight_ = _1.ExchangFight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionExchangeInfo Clone()
	{
		return new ConfigDataGuildExpeditionExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildExpeditionExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildExpeditionExchangeInfo _1)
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
		if (ConditionType != _1.ConditionType)
		{
			return false;
		}
		if (ExchangFight != _1.ExchangFight)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ConditionType != GuildExpeditionConditionType.GuildExpeditionConditionType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ConditionType);
		}
		if (ExchangFight != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ExchangFight);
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
	public void MergeFrom(ConfigDataGuildExpeditionExchangeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ConditionType != GuildExpeditionConditionType.GuildExpeditionConditionType_Unknow)
			{
				ConditionType = _1.ConditionType;
			}
			if (_1.ExchangFight != 0)
			{
				ExchangFight = _1.ExchangFight;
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
				ConditionType_ = (GuildExpeditionConditionType)_1.ReadEnum();
				break;
			case 32u:
				ExchangFight = _1.ReadInt32();
				break;
			}
		}
	}
}
