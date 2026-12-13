using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSecretsDailyInfo : IMessage<ConfigDataSecretsDailyInfo>, IMessage, IEquatable<ConfigDataSecretsDailyInfo>, IDeepCloneable<ConfigDataSecretsDailyInfo>
{
	private static readonly MessageParser<ConfigDataSecretsDailyInfo> _parser = new MessageParser<ConfigDataSecretsDailyInfo>(() => new ConfigDataSecretsDailyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private SecretsCopyType Type_;

	public const int DailyLimitFieldNumber = 4;

	private int DailyLimit_;

	public const int DailyRewardsTimesFieldNumber = 5;

	private int DailyRewardsTimes_;

	public const int ActivityDailyRewardsIdFieldNumber = 6;

	private int ActivityDailyRewardsId_;

	public const int ActivityDailyRewardsTimesFieldNumber = 7;

	private int ActivityDailyRewardsTimes_;

	public const int TicketItemIdFieldNumber = 8;

	private int TicketItemId_;

	public const int SweepItemIdFieldNumber = 9;

	private int SweepItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSecretsDailyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSecretsDailyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SecretsCopyType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyLimit
	{
		get
		{
			return DailyLimit_;
		}
		set
		{
			DailyLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyRewardsTimes
	{
		get
		{
			return DailyRewardsTimes_;
		}
		set
		{
			DailyRewardsTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityDailyRewardsId
	{
		get
		{
			return ActivityDailyRewardsId_;
		}
		set
		{
			ActivityDailyRewardsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityDailyRewardsTimes
	{
		get
		{
			return ActivityDailyRewardsTimes_;
		}
		set
		{
			ActivityDailyRewardsTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TicketItemId
	{
		get
		{
			return TicketItemId_;
		}
		set
		{
			TicketItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepItemId
	{
		get
		{
			return SweepItemId_;
		}
		set
		{
			SweepItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSecretsDailyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSecretsDailyInfo(ConfigDataSecretsDailyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		DailyLimit_ = _1.DailyLimit_;
		DailyRewardsTimes_ = _1.DailyRewardsTimes_;
		ActivityDailyRewardsId_ = _1.ActivityDailyRewardsId_;
		ActivityDailyRewardsTimes_ = _1.ActivityDailyRewardsTimes_;
		TicketItemId_ = _1.TicketItemId_;
		SweepItemId_ = _1.SweepItemId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSecretsDailyInfo Clone()
	{
		return new ConfigDataSecretsDailyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSecretsDailyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSecretsDailyInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (DailyLimit != _1.DailyLimit)
		{
			return false;
		}
		if (DailyRewardsTimes != _1.DailyRewardsTimes)
		{
			return false;
		}
		if (ActivityDailyRewardsId != _1.ActivityDailyRewardsId)
		{
			return false;
		}
		if (ActivityDailyRewardsTimes != _1.ActivityDailyRewardsTimes)
		{
			return false;
		}
		if (TicketItemId != _1.TicketItemId)
		{
			return false;
		}
		if (SweepItemId != _1.SweepItemId)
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
		if (Type != SecretsCopyType.SecretsCopyType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (DailyLimit != 0)
		{
			num ^= DailyLimit.GetHashCode();
		}
		if (DailyRewardsTimes != 0)
		{
			num ^= DailyRewardsTimes.GetHashCode();
		}
		if (ActivityDailyRewardsId != 0)
		{
			num ^= ActivityDailyRewardsId.GetHashCode();
		}
		if (ActivityDailyRewardsTimes != 0)
		{
			num ^= ActivityDailyRewardsTimes.GetHashCode();
		}
		if (TicketItemId != 0)
		{
			num ^= TicketItemId.GetHashCode();
		}
		if (SweepItemId != 0)
		{
			num ^= SweepItemId.GetHashCode();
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
		if (Type != SecretsCopyType.SecretsCopyType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (DailyLimit != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DailyLimit);
		}
		if (DailyRewardsTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DailyRewardsTimes);
		}
		if (ActivityDailyRewardsId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ActivityDailyRewardsId);
		}
		if (ActivityDailyRewardsTimes != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ActivityDailyRewardsTimes);
		}
		if (TicketItemId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(TicketItemId);
		}
		if (SweepItemId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SweepItemId);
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
		if (Type != SecretsCopyType.SecretsCopyType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (DailyLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyLimit);
		}
		if (DailyRewardsTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyRewardsTimes);
		}
		if (ActivityDailyRewardsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityDailyRewardsId);
		}
		if (ActivityDailyRewardsTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityDailyRewardsTimes);
		}
		if (TicketItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TicketItemId);
		}
		if (SweepItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSecretsDailyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Type != SecretsCopyType.SecretsCopyType_None)
			{
				Type = _1.Type;
			}
			if (_1.DailyLimit != 0)
			{
				DailyLimit = _1.DailyLimit;
			}
			if (_1.DailyRewardsTimes != 0)
			{
				DailyRewardsTimes = _1.DailyRewardsTimes;
			}
			if (_1.ActivityDailyRewardsId != 0)
			{
				ActivityDailyRewardsId = _1.ActivityDailyRewardsId;
			}
			if (_1.ActivityDailyRewardsTimes != 0)
			{
				ActivityDailyRewardsTimes = _1.ActivityDailyRewardsTimes;
			}
			if (_1.TicketItemId != 0)
			{
				TicketItemId = _1.TicketItemId;
			}
			if (_1.SweepItemId != 0)
			{
				SweepItemId = _1.SweepItemId;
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
				Type_ = (SecretsCopyType)_1.ReadEnum();
				break;
			case 32u:
				DailyLimit = _1.ReadInt32();
				break;
			case 40u:
				DailyRewardsTimes = _1.ReadInt32();
				break;
			case 48u:
				ActivityDailyRewardsId = _1.ReadInt32();
				break;
			case 56u:
				ActivityDailyRewardsTimes = _1.ReadInt32();
				break;
			case 64u:
				TicketItemId = _1.ReadInt32();
				break;
			case 72u:
				SweepItemId = _1.ReadInt32();
				break;
			}
		}
	}
}
