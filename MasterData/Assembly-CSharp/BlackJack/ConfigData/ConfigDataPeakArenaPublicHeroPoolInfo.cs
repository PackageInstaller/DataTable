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
	public ConfigDataPeakArenaPublicHeroPoolInfo(ConfigDataPeakArenaPublicHeroPoolInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InclusiveMinRank_ = p1.InclusiveMinRank_;
		ExclusiveMaxRank_ = p1.ExclusiveMaxRank_;
		InclusiveMinRange_ = p1.InclusiveMinRange_;
		ExclusiveMaxRange_ = p1.ExclusiveMaxRange_;
		InclusiveMinPower_ = p1.InclusiveMinPower_;
		MinSoulLevel_ = p1.MinSoulLevel_;
		MinWeaponLevel_ = p1.MinWeaponLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPublicHeroPoolInfo Clone()
	{
		return new ConfigDataPeakArenaPublicHeroPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaPublicHeroPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaPublicHeroPoolInfo p1)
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
		if (InclusiveMinRank != p1.InclusiveMinRank)
		{
			return false;
		}
		if (ExclusiveMaxRank != p1.ExclusiveMaxRank)
		{
			return false;
		}
		if (InclusiveMinRange != p1.InclusiveMinRange)
		{
			return false;
		}
		if (ExclusiveMaxRange != p1.ExclusiveMaxRange)
		{
			return false;
		}
		if (InclusiveMinPower != p1.InclusiveMinPower)
		{
			return false;
		}
		if (MinSoulLevel != p1.MinSoulLevel)
		{
			return false;
		}
		if (MinWeaponLevel != p1.MinWeaponLevel)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (InclusiveMinRank != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InclusiveMinRank);
		}
		if (ExclusiveMaxRank != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ExclusiveMaxRank);
		}
		if (InclusiveMinRange != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(InclusiveMinRange);
		}
		if (ExclusiveMaxRange != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ExclusiveMaxRange);
		}
		if (InclusiveMinPower != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(InclusiveMinPower);
		}
		if (MinSoulLevel != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(MinSoulLevel);
		}
		if (MinWeaponLevel != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(MinWeaponLevel);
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
	public void MergeFrom(ConfigDataPeakArenaPublicHeroPoolInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.InclusiveMinRank != 0)
			{
				InclusiveMinRank = p1.InclusiveMinRank;
			}
			if (p1.ExclusiveMaxRank != 0)
			{
				ExclusiveMaxRank = p1.ExclusiveMaxRank;
			}
			if (p1.InclusiveMinRange != 0)
			{
				InclusiveMinRange = p1.InclusiveMinRange;
			}
			if (p1.ExclusiveMaxRange != 0)
			{
				ExclusiveMaxRange = p1.ExclusiveMaxRange;
			}
			if (p1.InclusiveMinPower != 0)
			{
				InclusiveMinPower = p1.InclusiveMinPower;
			}
			if (p1.MinSoulLevel != 0)
			{
				MinSoulLevel = p1.MinSoulLevel;
			}
			if (p1.MinWeaponLevel != 0)
			{
				MinWeaponLevel = p1.MinWeaponLevel;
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
				InclusiveMinRank = p1.ReadInt32();
				break;
			case 32u:
				ExclusiveMaxRank = p1.ReadInt32();
				break;
			case 40u:
				InclusiveMinRange = p1.ReadInt32();
				break;
			case 48u:
				ExclusiveMaxRange = p1.ReadInt32();
				break;
			case 56u:
				InclusiveMinPower = p1.ReadInt32();
				break;
			case 64u:
				MinSoulLevel = p1.ReadInt32();
				break;
			case 72u:
				MinWeaponLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
