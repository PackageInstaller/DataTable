using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterExclusiveMaterialExchangeInfo : IMessage<ProCharacterExclusiveMaterialExchangeInfo>, IMessage, IEquatable<ProCharacterExclusiveMaterialExchangeInfo>, IDeepCloneable<ProCharacterExclusiveMaterialExchangeInfo>
{
	private static readonly MessageParser<ProCharacterExclusiveMaterialExchangeInfo> _parser = new MessageParser<ProCharacterExclusiveMaterialExchangeInfo>(() => new ProCharacterExclusiveMaterialExchangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int InnerPowerMaterialExchangeCountFieldNumber = 2;

	private int InnerPowerMaterialExchangeCount_;

	public const int DivineWeaponMaterialExchangeCountFieldNumber = 3;

	private int DivineWeaponMaterialExchangeCount_;

	public const int InnerForceMaterialExchangeCountFieldNumber = 4;

	private int InnerForceMaterialExchangeCount_;

	public const int ArcaneSkillMaterialExchangeCountFieldNumber = 5;

	private int ArcaneSkillMaterialExchangeCount_;

	public const int StarCrystalAttackExchangeCountFieldNumber = 6;

	private int StarCrystalAttackExchangeCount_;

	public const int StarCrystalDefendExchangeCountFieldNumber = 7;

	private int StarCrystalDefendExchangeCount_;

	public const int StarCrystalHpExchangeCountFieldNumber = 8;

	private int StarCrystalHpExchangeCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterExclusiveMaterialExchangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(377);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerPowerMaterialExchangeCount
	{
		get
		{
			return InnerPowerMaterialExchangeCount_;
		}
		set
		{
			InnerPowerMaterialExchangeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DivineWeaponMaterialExchangeCount
	{
		get
		{
			return DivineWeaponMaterialExchangeCount_;
		}
		set
		{
			DivineWeaponMaterialExchangeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerForceMaterialExchangeCount
	{
		get
		{
			return InnerForceMaterialExchangeCount_;
		}
		set
		{
			InnerForceMaterialExchangeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArcaneSkillMaterialExchangeCount
	{
		get
		{
			return ArcaneSkillMaterialExchangeCount_;
		}
		set
		{
			ArcaneSkillMaterialExchangeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarCrystalAttackExchangeCount
	{
		get
		{
			return StarCrystalAttackExchangeCount_;
		}
		set
		{
			StarCrystalAttackExchangeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarCrystalDefendExchangeCount
	{
		get
		{
			return StarCrystalDefendExchangeCount_;
		}
		set
		{
			StarCrystalDefendExchangeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarCrystalHpExchangeCount
	{
		get
		{
			return StarCrystalHpExchangeCount_;
		}
		set
		{
			StarCrystalHpExchangeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterExclusiveMaterialExchangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterExclusiveMaterialExchangeInfo(ProCharacterExclusiveMaterialExchangeInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		InnerPowerMaterialExchangeCount_ = p1.InnerPowerMaterialExchangeCount_;
		DivineWeaponMaterialExchangeCount_ = p1.DivineWeaponMaterialExchangeCount_;
		InnerForceMaterialExchangeCount_ = p1.InnerForceMaterialExchangeCount_;
		ArcaneSkillMaterialExchangeCount_ = p1.ArcaneSkillMaterialExchangeCount_;
		StarCrystalAttackExchangeCount_ = p1.StarCrystalAttackExchangeCount_;
		StarCrystalDefendExchangeCount_ = p1.StarCrystalDefendExchangeCount_;
		StarCrystalHpExchangeCount_ = p1.StarCrystalHpExchangeCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterExclusiveMaterialExchangeInfo Clone()
	{
		return new ProCharacterExclusiveMaterialExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterExclusiveMaterialExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterExclusiveMaterialExchangeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (InnerPowerMaterialExchangeCount != p1.InnerPowerMaterialExchangeCount)
		{
			return false;
		}
		if (DivineWeaponMaterialExchangeCount != p1.DivineWeaponMaterialExchangeCount)
		{
			return false;
		}
		if (InnerForceMaterialExchangeCount != p1.InnerForceMaterialExchangeCount)
		{
			return false;
		}
		if (ArcaneSkillMaterialExchangeCount != p1.ArcaneSkillMaterialExchangeCount)
		{
			return false;
		}
		if (StarCrystalAttackExchangeCount != p1.StarCrystalAttackExchangeCount)
		{
			return false;
		}
		if (StarCrystalDefendExchangeCount != p1.StarCrystalDefendExchangeCount)
		{
			return false;
		}
		if (StarCrystalHpExchangeCount != p1.StarCrystalHpExchangeCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (InnerPowerMaterialExchangeCount != 0)
		{
			num ^= InnerPowerMaterialExchangeCount.GetHashCode();
		}
		if (DivineWeaponMaterialExchangeCount != 0)
		{
			num ^= DivineWeaponMaterialExchangeCount.GetHashCode();
		}
		if (InnerForceMaterialExchangeCount != 0)
		{
			num ^= InnerForceMaterialExchangeCount.GetHashCode();
		}
		if (ArcaneSkillMaterialExchangeCount != 0)
		{
			num ^= ArcaneSkillMaterialExchangeCount.GetHashCode();
		}
		if (StarCrystalAttackExchangeCount != 0)
		{
			num ^= StarCrystalAttackExchangeCount.GetHashCode();
		}
		if (StarCrystalDefendExchangeCount != 0)
		{
			num ^= StarCrystalDefendExchangeCount.GetHashCode();
		}
		if (StarCrystalHpExchangeCount != 0)
		{
			num ^= StarCrystalHpExchangeCount.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (InnerPowerMaterialExchangeCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(InnerPowerMaterialExchangeCount);
		}
		if (DivineWeaponMaterialExchangeCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DivineWeaponMaterialExchangeCount);
		}
		if (InnerForceMaterialExchangeCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(InnerForceMaterialExchangeCount);
		}
		if (ArcaneSkillMaterialExchangeCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ArcaneSkillMaterialExchangeCount);
		}
		if (StarCrystalAttackExchangeCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(StarCrystalAttackExchangeCount);
		}
		if (StarCrystalDefendExchangeCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(StarCrystalDefendExchangeCount);
		}
		if (StarCrystalHpExchangeCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(StarCrystalHpExchangeCount);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (InnerPowerMaterialExchangeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerPowerMaterialExchangeCount);
		}
		if (DivineWeaponMaterialExchangeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DivineWeaponMaterialExchangeCount);
		}
		if (InnerForceMaterialExchangeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerForceMaterialExchangeCount);
		}
		if (ArcaneSkillMaterialExchangeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArcaneSkillMaterialExchangeCount);
		}
		if (StarCrystalAttackExchangeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCrystalAttackExchangeCount);
		}
		if (StarCrystalDefendExchangeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCrystalDefendExchangeCount);
		}
		if (StarCrystalHpExchangeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCrystalHpExchangeCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterExclusiveMaterialExchangeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.InnerPowerMaterialExchangeCount != 0)
			{
				InnerPowerMaterialExchangeCount = p1.InnerPowerMaterialExchangeCount;
			}
			if (p1.DivineWeaponMaterialExchangeCount != 0)
			{
				DivineWeaponMaterialExchangeCount = p1.DivineWeaponMaterialExchangeCount;
			}
			if (p1.InnerForceMaterialExchangeCount != 0)
			{
				InnerForceMaterialExchangeCount = p1.InnerForceMaterialExchangeCount;
			}
			if (p1.ArcaneSkillMaterialExchangeCount != 0)
			{
				ArcaneSkillMaterialExchangeCount = p1.ArcaneSkillMaterialExchangeCount;
			}
			if (p1.StarCrystalAttackExchangeCount != 0)
			{
				StarCrystalAttackExchangeCount = p1.StarCrystalAttackExchangeCount;
			}
			if (p1.StarCrystalDefendExchangeCount != 0)
			{
				StarCrystalDefendExchangeCount = p1.StarCrystalDefendExchangeCount;
			}
			if (p1.StarCrystalHpExchangeCount != 0)
			{
				StarCrystalHpExchangeCount = p1.StarCrystalHpExchangeCount;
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
			case 8u:
				CharId = p1.ReadInt32();
				break;
			case 16u:
				InnerPowerMaterialExchangeCount = p1.ReadInt32();
				break;
			case 24u:
				DivineWeaponMaterialExchangeCount = p1.ReadInt32();
				break;
			case 32u:
				InnerForceMaterialExchangeCount = p1.ReadInt32();
				break;
			case 40u:
				ArcaneSkillMaterialExchangeCount = p1.ReadInt32();
				break;
			case 48u:
				StarCrystalAttackExchangeCount = p1.ReadInt32();
				break;
			case 56u:
				StarCrystalDefendExchangeCount = p1.ReadInt32();
				break;
			case 64u:
				StarCrystalHpExchangeCount = p1.ReadInt32();
				break;
			}
		}
	}
}
