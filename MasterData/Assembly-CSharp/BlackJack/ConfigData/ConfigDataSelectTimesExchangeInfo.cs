using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelectTimesExchangeInfo : IMessage<ConfigDataSelectTimesExchangeInfo>, IMessage, IEquatable<ConfigDataSelectTimesExchangeInfo>, IDeepCloneable<ConfigDataSelectTimesExchangeInfo>
{
	private static readonly MessageParser<ConfigDataSelectTimesExchangeInfo> _parser = new MessageParser<ConfigDataSelectTimesExchangeInfo>(() => new ConfigDataSelectTimesExchangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardPoolIdFieldNumber = 3;

	private int CardPoolId_;

	public const int NeedSelectTimesFieldNumber = 4;

	private int NeedSelectTimes_;

	public const int ExchangeTimesFieldNumber = 5;

	private int ExchangeTimes_;

	public const int RewardFieldNumber = 6;

	private int Reward_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelectTimesExchangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelectTimesExchangeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CardPoolId
	{
		get
		{
			return CardPoolId_;
		}
		set
		{
			CardPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedSelectTimes
	{
		get
		{
			return NeedSelectTimes_;
		}
		set
		{
			NeedSelectTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExchangeTimes
	{
		get
		{
			return ExchangeTimes_;
		}
		set
		{
			ExchangeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelectTimesExchangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelectTimesExchangeInfo(ConfigDataSelectTimesExchangeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardPoolId_ = _1.CardPoolId_;
		NeedSelectTimes_ = _1.NeedSelectTimes_;
		ExchangeTimes_ = _1.ExchangeTimes_;
		Reward_ = _1.Reward_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelectTimesExchangeInfo Clone()
	{
		return new ConfigDataSelectTimesExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelectTimesExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelectTimesExchangeInfo _1)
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
		if (CardPoolId != _1.CardPoolId)
		{
			return false;
		}
		if (NeedSelectTimes != _1.NeedSelectTimes)
		{
			return false;
		}
		if (ExchangeTimes != _1.ExchangeTimes)
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (CardPoolId != 0)
		{
			num ^= CardPoolId.GetHashCode();
		}
		if (NeedSelectTimes != 0)
		{
			num ^= NeedSelectTimes.GetHashCode();
		}
		if (ExchangeTimes != 0)
		{
			num ^= ExchangeTimes.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (CardPoolId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CardPoolId);
		}
		if (NeedSelectTimes != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NeedSelectTimes);
		}
		if (ExchangeTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ExchangeTimes);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Reward);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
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
		if (CardPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardPoolId);
		}
		if (NeedSelectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedSelectTimes);
		}
		if (ExchangeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExchangeTimes);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelectTimesExchangeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CardPoolId != 0)
			{
				CardPoolId = _1.CardPoolId;
			}
			if (_1.NeedSelectTimes != 0)
			{
				NeedSelectTimes = _1.NeedSelectTimes;
			}
			if (_1.ExchangeTimes != 0)
			{
				ExchangeTimes = _1.ExchangeTimes;
			}
			if (_1.Reward != 0)
			{
				Reward = _1.Reward;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
				CardPoolId = _1.ReadInt32();
				break;
			case 32u:
				NeedSelectTimes = _1.ReadInt32();
				break;
			case 40u:
				ExchangeTimes = _1.ReadInt32();
				break;
			case 48u:
				Reward = _1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
