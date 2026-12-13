using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaPublicHeroPoolInfo : IMessage<ConfigDataPeakArenaPublicHeroPoolInfo>, IMessage, IEquatable<ConfigDataPeakArenaPublicHeroPoolInfo>, IDeepCloneable<ConfigDataPeakArenaPublicHeroPoolInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaPublicHeroPoolInfo> _parser = new MessageParser<ConfigDataPeakArenaPublicHeroPoolInfo>(() => new ConfigDataPeakArenaPublicHeroPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InclusiveMinRankFieldNumber = 3;

	private int InclusiveMinRank_;

	public const int ExclusiveMaxRankFieldNumber = 4;

	private int ExclusiveMaxRank_;

	public const int InclusiveMinRangeFieldNumber = 5;

	private int InclusiveMinRange_;

	public const int ExclusiveMaxRangeFieldNumber = 6;

	private int ExclusiveMaxRange_;

	public const int InclusiveMinPowerFieldNumber = 7;

	private int InclusiveMinPower_;

	public const int MinSoulLevelFieldNumber = 8;

	private int MinSoulLevel_;

	public const int MinWeaponLevelFieldNumber = 9;

	private int MinWeaponLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaPublicHeroPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaPublicHeroPoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int InclusiveMinRank
	{
		get
		{
			return InclusiveMinRank_;
		}
		set
		{
			InclusiveMinRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExclusiveMaxRank
	{
		get
		{
			return ExclusiveMaxRank_;
		}
		set
		{
			ExclusiveMaxRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InclusiveMinRange
	{
		get
		{
			return InclusiveMinRange_;
		}
		set
		{
			InclusiveMinRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExclusiveMaxRange
	{
		get
		{
			return ExclusiveMaxRange_;
		}
		set
		{
			ExclusiveMaxRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InclusiveMinPower
	{
		get
		{
			return InclusiveMinPower_;
		}
		set
		{
			InclusiveMinPower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinSoulLevel
	{
		get
		{
			return MinSoulLevel_;
		}
		set
		{
			MinSoulLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinWeaponLevel
	{
		get
		{
			return MinWeaponLevel_;
		}
		set
		{
			MinWeaponLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPublicHeroPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPublicHeroPoolInfo(ConfigDataPeakArenaPublicHeroPoolInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		InclusiveMinRank_ = _1.InclusiveMinRank_;
		ExclusiveMaxRank_ = _1.ExclusiveMaxRank_;
		InclusiveMinRange_ = _1.InclusiveMinRange_;
		ExclusiveMaxRange_ = _1.ExclusiveMaxRange_;
		InclusiveMinPower_ = _1.InclusiveMinPower_;
		MinSoulLevel_ = _1.MinSoulLevel_;
		MinWeaponLevel_ = _1.MinWeaponLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPublicHeroPoolInfo Clone()
	{
		return new ConfigDataPeakArenaPublicHeroPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaPublicHeroPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaPublicHeroPoolInfo _1)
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
		if (InclusiveMinRank != _1.InclusiveMinRank)
		{
			return false;
		}
		if (ExclusiveMaxRank != _1.ExclusiveMaxRank)
		{
			return false;
		}
		if (InclusiveMinRange != _1.InclusiveMinRange)
		{
			return false;
		}
		if (ExclusiveMaxRange != _1.ExclusiveMaxRange)
		{
			return false;
		}
		if (InclusiveMinPower != _1.InclusiveMinPower)
		{
			return false;
		}
		if (MinSoulLevel != _1.MinSoulLevel)
		{
			return false;
		}
		if (MinWeaponLevel != _1.MinWeaponLevel)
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
		if (InclusiveMinRank != 0)
		{
			num ^= InclusiveMinRank.GetHashCode();
		}
		if (ExclusiveMaxRank != 0)
		{
			num ^= ExclusiveMaxRank.GetHashCode();
		}
		if (InclusiveMinRange != 0)
		{
			num ^= InclusiveMinRange.GetHashCode();
		}
		if (ExclusiveMaxRange != 0)
		{
			num ^= ExclusiveMaxRange.GetHashCode();
		}
		if (InclusiveMinPower != 0)
		{
			num ^= InclusiveMinPower.GetHashCode();
		}
		if (MinSoulLevel != 0)
		{
			num ^= MinSoulLevel.GetHashCode();
		}
		if (MinWeaponLevel != 0)
		{
			num ^= MinWeaponLevel.GetHashCode();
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
		if (InclusiveMinRank != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(InclusiveMinRank);
		}
		if (ExclusiveMaxRank != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ExclusiveMaxRank);
		}
		if (InclusiveMinRange != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(InclusiveMinRange);
		}
		if (ExclusiveMaxRange != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ExclusiveMaxRange);
		}
		if (InclusiveMinPower != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(InclusiveMinPower);
		}
		if (MinSoulLevel != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(MinSoulLevel);
		}
		if (MinWeaponLevel != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(MinWeaponLevel);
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
		if (InclusiveMinRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InclusiveMinRank);
		}
		if (ExclusiveMaxRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExclusiveMaxRank);
		}
		if (InclusiveMinRange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InclusiveMinRange);
		}
		if (ExclusiveMaxRange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExclusiveMaxRange);
		}
		if (InclusiveMinPower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InclusiveMinPower);
		}
		if (MinSoulLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinSoulLevel);
		}
		if (MinWeaponLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinWeaponLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaPublicHeroPoolInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.InclusiveMinRank != 0)
			{
				InclusiveMinRank = _1.InclusiveMinRank;
			}
			if (_1.ExclusiveMaxRank != 0)
			{
				ExclusiveMaxRank = _1.ExclusiveMaxRank;
			}
			if (_1.InclusiveMinRange != 0)
			{
				InclusiveMinRange = _1.InclusiveMinRange;
			}
			if (_1.ExclusiveMaxRange != 0)
			{
				ExclusiveMaxRange = _1.ExclusiveMaxRange;
			}
			if (_1.InclusiveMinPower != 0)
			{
				InclusiveMinPower = _1.InclusiveMinPower;
			}
			if (_1.MinSoulLevel != 0)
			{
				MinSoulLevel = _1.MinSoulLevel;
			}
			if (_1.MinWeaponLevel != 0)
			{
				MinWeaponLevel = _1.MinWeaponLevel;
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
				InclusiveMinRank = _1.ReadInt32();
				break;
			case 32u:
				ExclusiveMaxRank = _1.ReadInt32();
				break;
			case 40u:
				InclusiveMinRange = _1.ReadInt32();
				break;
			case 48u:
				ExclusiveMaxRange = _1.ReadInt32();
				break;
			case 56u:
				InclusiveMinPower = _1.ReadInt32();
				break;
			case 64u:
				MinSoulLevel = _1.ReadInt32();
				break;
			case 72u:
				MinWeaponLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
