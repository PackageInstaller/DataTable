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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelectTimesExchangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelectTimesExchangeInfo(ConfigDataSelectTimesExchangeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardPoolId_ = p1.CardPoolId_;
		NeedSelectTimes_ = p1.NeedSelectTimes_;
		ExchangeTimes_ = p1.ExchangeTimes_;
		Reward_ = p1.Reward_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelectTimesExchangeInfo Clone()
	{
		return new ConfigDataSelectTimesExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelectTimesExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelectTimesExchangeInfo p1)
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
		if (CardPoolId != p1.CardPoolId)
		{
			return false;
		}
		if (NeedSelectTimes != p1.NeedSelectTimes)
		{
			return false;
		}
		if (ExchangeTimes != p1.ExchangeTimes)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CardPoolId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CardPoolId);
		}
		if (NeedSelectTimes != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NeedSelectTimes);
		}
		if (ExchangeTimes != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ExchangeTimes);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Reward);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataSelectTimesExchangeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CardPoolId != 0)
			{
				CardPoolId = p1.CardPoolId;
			}
			if (p1.NeedSelectTimes != 0)
			{
				NeedSelectTimes = p1.NeedSelectTimes;
			}
			if (p1.ExchangeTimes != 0)
			{
				ExchangeTimes = p1.ExchangeTimes;
			}
			if (p1.Reward != 0)
			{
				Reward = p1.Reward;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				CardPoolId = p1.ReadInt32();
				break;
			case 32u:
				NeedSelectTimes = p1.ReadInt32();
				break;
			case 40u:
				ExchangeTimes = p1.ReadInt32();
				break;
			case 48u:
				Reward = p1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
