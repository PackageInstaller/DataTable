using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDivineWeaponSkillLevelInfo : IMessage<ConfigDataDivineWeaponSkillLevelInfo>, IMessage, IEquatable<ConfigDataDivineWeaponSkillLevelInfo>, IDeepCloneable<ConfigDataDivineWeaponSkillLevelInfo>
{
	private static readonly MessageParser<ConfigDataDivineWeaponSkillLevelInfo> _parser = new MessageParser<ConfigDataDivineWeaponSkillLevelInfo>(() => new ConfigDataDivineWeaponSkillLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NeedStarCrystalLevelSumFieldNumber = 3;

	private int NeedStarCrystalLevelSum_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDivineWeaponSkillLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDivineWeaponSkillLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NeedStarCrystalLevelSum
	{
		get
		{
			return NeedStarCrystalLevelSum_;
		}
		set
		{
			NeedStarCrystalLevelSum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponSkillLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponSkillLevelInfo(ConfigDataDivineWeaponSkillLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NeedStarCrystalLevelSum_ = p1.NeedStarCrystalLevelSum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponSkillLevelInfo Clone()
	{
		return new ConfigDataDivineWeaponSkillLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDivineWeaponSkillLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDivineWeaponSkillLevelInfo p1)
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
		if (NeedStarCrystalLevelSum != p1.NeedStarCrystalLevelSum)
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
		if (NeedStarCrystalLevelSum != 0)
		{
			num ^= NeedStarCrystalLevelSum.GetHashCode();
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
		if (NeedStarCrystalLevelSum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NeedStarCrystalLevelSum);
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
		if (NeedStarCrystalLevelSum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedStarCrystalLevelSum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDivineWeaponSkillLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.NeedStarCrystalLevelSum != 0)
			{
				NeedStarCrystalLevelSum = p1.NeedStarCrystalLevelSum;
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
				NeedStarCrystalLevelSum = p1.ReadInt32();
				break;
			}
		}
	}
}
