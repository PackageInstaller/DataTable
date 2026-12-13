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
	public ProCharacterExclusiveMaterialExchangeInfo(ProCharacterExclusiveMaterialExchangeInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		InnerPowerMaterialExchangeCount_ = _1.InnerPowerMaterialExchangeCount_;
		DivineWeaponMaterialExchangeCount_ = _1.DivineWeaponMaterialExchangeCount_;
		InnerForceMaterialExchangeCount_ = _1.InnerForceMaterialExchangeCount_;
		ArcaneSkillMaterialExchangeCount_ = _1.ArcaneSkillMaterialExchangeCount_;
		StarCrystalAttackExchangeCount_ = _1.StarCrystalAttackExchangeCount_;
		StarCrystalDefendExchangeCount_ = _1.StarCrystalDefendExchangeCount_;
		StarCrystalHpExchangeCount_ = _1.StarCrystalHpExchangeCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterExclusiveMaterialExchangeInfo Clone()
	{
		return new ProCharacterExclusiveMaterialExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharacterExclusiveMaterialExchangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterExclusiveMaterialExchangeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (InnerPowerMaterialExchangeCount != _1.InnerPowerMaterialExchangeCount)
		{
			return false;
		}
		if (DivineWeaponMaterialExchangeCount != _1.DivineWeaponMaterialExchangeCount)
		{
			return false;
		}
		if (InnerForceMaterialExchangeCount != _1.InnerForceMaterialExchangeCount)
		{
			return false;
		}
		if (ArcaneSkillMaterialExchangeCount != _1.ArcaneSkillMaterialExchangeCount)
		{
			return false;
		}
		if (StarCrystalAttackExchangeCount != _1.StarCrystalAttackExchangeCount)
		{
			return false;
		}
		if (StarCrystalDefendExchangeCount != _1.StarCrystalDefendExchangeCount)
		{
			return false;
		}
		if (StarCrystalHpExchangeCount != _1.StarCrystalHpExchangeCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (InnerPowerMaterialExchangeCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(InnerPowerMaterialExchangeCount);
		}
		if (DivineWeaponMaterialExchangeCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DivineWeaponMaterialExchangeCount);
		}
		if (InnerForceMaterialExchangeCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(InnerForceMaterialExchangeCount);
		}
		if (ArcaneSkillMaterialExchangeCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ArcaneSkillMaterialExchangeCount);
		}
		if (StarCrystalAttackExchangeCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(StarCrystalAttackExchangeCount);
		}
		if (StarCrystalDefendExchangeCount != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(StarCrystalDefendExchangeCount);
		}
		if (StarCrystalHpExchangeCount != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(StarCrystalHpExchangeCount);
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
	public void MergeFrom(ProCharacterExclusiveMaterialExchangeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.InnerPowerMaterialExchangeCount != 0)
			{
				InnerPowerMaterialExchangeCount = _1.InnerPowerMaterialExchangeCount;
			}
			if (_1.DivineWeaponMaterialExchangeCount != 0)
			{
				DivineWeaponMaterialExchangeCount = _1.DivineWeaponMaterialExchangeCount;
			}
			if (_1.InnerForceMaterialExchangeCount != 0)
			{
				InnerForceMaterialExchangeCount = _1.InnerForceMaterialExchangeCount;
			}
			if (_1.ArcaneSkillMaterialExchangeCount != 0)
			{
				ArcaneSkillMaterialExchangeCount = _1.ArcaneSkillMaterialExchangeCount;
			}
			if (_1.StarCrystalAttackExchangeCount != 0)
			{
				StarCrystalAttackExchangeCount = _1.StarCrystalAttackExchangeCount;
			}
			if (_1.StarCrystalDefendExchangeCount != 0)
			{
				StarCrystalDefendExchangeCount = _1.StarCrystalDefendExchangeCount;
			}
			if (_1.StarCrystalHpExchangeCount != 0)
			{
				StarCrystalHpExchangeCount = _1.StarCrystalHpExchangeCount;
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
			case 8u:
				CharId = _1.ReadInt32();
				break;
			case 16u:
				InnerPowerMaterialExchangeCount = _1.ReadInt32();
				break;
			case 24u:
				DivineWeaponMaterialExchangeCount = _1.ReadInt32();
				break;
			case 32u:
				InnerForceMaterialExchangeCount = _1.ReadInt32();
				break;
			case 40u:
				ArcaneSkillMaterialExchangeCount = _1.ReadInt32();
				break;
			case 48u:
				StarCrystalAttackExchangeCount = _1.ReadInt32();
				break;
			case 56u:
				StarCrystalDefendExchangeCount = _1.ReadInt32();
				break;
			case 64u:
				StarCrystalHpExchangeCount = _1.ReadInt32();
				break;
			}
		}
	}
}
