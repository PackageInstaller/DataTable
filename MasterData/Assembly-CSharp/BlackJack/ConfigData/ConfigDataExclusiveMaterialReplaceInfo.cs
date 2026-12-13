using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataExclusiveMaterialReplaceInfo : IMessage<ConfigDataExclusiveMaterialReplaceInfo>, IMessage, IEquatable<ConfigDataExclusiveMaterialReplaceInfo>, IDeepCloneable<ConfigDataExclusiveMaterialReplaceInfo>
{
	private static readonly MessageParser<ConfigDataExclusiveMaterialReplaceInfo> _parser = new MessageParser<ConfigDataExclusiveMaterialReplaceInfo>(() => new ConfigDataExclusiveMaterialReplaceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InnerPowerMaterialIdFieldNumber = 3;

	private int InnerPowerMaterialId_;

	public const int DivineWeaponMaterialIdFieldNumber = 4;

	private int DivineWeaponMaterialId_;

	public const int InnerForceMaterialIdFieldNumber = 5;

	private int InnerForceMaterialId_;

	public const int ArcaneSkillMaterialIdFieldNumber = 6;

	private int ArcaneSkillMaterialId_;

	public const int InnerPowerRecycleMailIdFieldNumber = 7;

	private int InnerPowerRecycleMailId_;

	public const int DivineWeaponRecycleMailIdFieldNumber = 8;

	private int DivineWeaponRecycleMailId_;

	public const int InnerForceRecycleMailIdFieldNumber = 9;

	private int InnerForceRecycleMailId_;

	public const int ArcaneSkillRecycleMailIdFieldNumber = 10;

	private int ArcaneSkillRecycleMailId_;

	public const int StarCrystalAttackSSRFieldNumber = 11;

	private int StarCrystalAttackSSR_;

	public const int StarCrystalDefendSSRFieldNumber = 12;

	private int StarCrystalDefendSSR_;

	public const int StarCrystalHpSSRFieldNumber = 13;

	private int StarCrystalHpSSR_;

	public const int StarCrystalAttackRecycleMailIdFieldNumber = 14;

	private int StarCrystalAttackRecycleMailId_;

	public const int StarCrystalDefendRecycleMailIdFieldNumber = 15;

	private int StarCrystalDefendRecycleMailId_;

	public const int StarCrystalHpRecycleMailIdFieldNumber = 16;

	private int StarCrystalHpRecycleMailId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataExclusiveMaterialReplaceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataExclusiveMaterialReplaceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int InnerPowerMaterialId
	{
		get
		{
			return InnerPowerMaterialId_;
		}
		set
		{
			InnerPowerMaterialId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DivineWeaponMaterialId
	{
		get
		{
			return DivineWeaponMaterialId_;
		}
		set
		{
			DivineWeaponMaterialId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerForceMaterialId
	{
		get
		{
			return InnerForceMaterialId_;
		}
		set
		{
			InnerForceMaterialId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArcaneSkillMaterialId
	{
		get
		{
			return ArcaneSkillMaterialId_;
		}
		set
		{
			ArcaneSkillMaterialId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerPowerRecycleMailId
	{
		get
		{
			return InnerPowerRecycleMailId_;
		}
		set
		{
			InnerPowerRecycleMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DivineWeaponRecycleMailId
	{
		get
		{
			return DivineWeaponRecycleMailId_;
		}
		set
		{
			DivineWeaponRecycleMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerForceRecycleMailId
	{
		get
		{
			return InnerForceRecycleMailId_;
		}
		set
		{
			InnerForceRecycleMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArcaneSkillRecycleMailId
	{
		get
		{
			return ArcaneSkillRecycleMailId_;
		}
		set
		{
			ArcaneSkillRecycleMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarCrystalAttackSSR
	{
		get
		{
			return StarCrystalAttackSSR_;
		}
		set
		{
			StarCrystalAttackSSR_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarCrystalDefendSSR
	{
		get
		{
			return StarCrystalDefendSSR_;
		}
		set
		{
			StarCrystalDefendSSR_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarCrystalHpSSR
	{
		get
		{
			return StarCrystalHpSSR_;
		}
		set
		{
			StarCrystalHpSSR_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarCrystalAttackRecycleMailId
	{
		get
		{
			return StarCrystalAttackRecycleMailId_;
		}
		set
		{
			StarCrystalAttackRecycleMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarCrystalDefendRecycleMailId
	{
		get
		{
			return StarCrystalDefendRecycleMailId_;
		}
		set
		{
			StarCrystalDefendRecycleMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarCrystalHpRecycleMailId
	{
		get
		{
			return StarCrystalHpRecycleMailId_;
		}
		set
		{
			StarCrystalHpRecycleMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataExclusiveMaterialReplaceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataExclusiveMaterialReplaceInfo(ConfigDataExclusiveMaterialReplaceInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		InnerPowerMaterialId_ = _1.InnerPowerMaterialId_;
		DivineWeaponMaterialId_ = _1.DivineWeaponMaterialId_;
		InnerForceMaterialId_ = _1.InnerForceMaterialId_;
		ArcaneSkillMaterialId_ = _1.ArcaneSkillMaterialId_;
		InnerPowerRecycleMailId_ = _1.InnerPowerRecycleMailId_;
		DivineWeaponRecycleMailId_ = _1.DivineWeaponRecycleMailId_;
		InnerForceRecycleMailId_ = _1.InnerForceRecycleMailId_;
		ArcaneSkillRecycleMailId_ = _1.ArcaneSkillRecycleMailId_;
		StarCrystalAttackSSR_ = _1.StarCrystalAttackSSR_;
		StarCrystalDefendSSR_ = _1.StarCrystalDefendSSR_;
		StarCrystalHpSSR_ = _1.StarCrystalHpSSR_;
		StarCrystalAttackRecycleMailId_ = _1.StarCrystalAttackRecycleMailId_;
		StarCrystalDefendRecycleMailId_ = _1.StarCrystalDefendRecycleMailId_;
		StarCrystalHpRecycleMailId_ = _1.StarCrystalHpRecycleMailId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExclusiveMaterialReplaceInfo Clone()
	{
		return new ConfigDataExclusiveMaterialReplaceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataExclusiveMaterialReplaceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExclusiveMaterialReplaceInfo _1)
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
		if (InnerPowerMaterialId != _1.InnerPowerMaterialId)
		{
			return false;
		}
		if (DivineWeaponMaterialId != _1.DivineWeaponMaterialId)
		{
			return false;
		}
		if (InnerForceMaterialId != _1.InnerForceMaterialId)
		{
			return false;
		}
		if (ArcaneSkillMaterialId != _1.ArcaneSkillMaterialId)
		{
			return false;
		}
		if (InnerPowerRecycleMailId != _1.InnerPowerRecycleMailId)
		{
			return false;
		}
		if (DivineWeaponRecycleMailId != _1.DivineWeaponRecycleMailId)
		{
			return false;
		}
		if (InnerForceRecycleMailId != _1.InnerForceRecycleMailId)
		{
			return false;
		}
		if (ArcaneSkillRecycleMailId != _1.ArcaneSkillRecycleMailId)
		{
			return false;
		}
		if (StarCrystalAttackSSR != _1.StarCrystalAttackSSR)
		{
			return false;
		}
		if (StarCrystalDefendSSR != _1.StarCrystalDefendSSR)
		{
			return false;
		}
		if (StarCrystalHpSSR != _1.StarCrystalHpSSR)
		{
			return false;
		}
		if (StarCrystalAttackRecycleMailId != _1.StarCrystalAttackRecycleMailId)
		{
			return false;
		}
		if (StarCrystalDefendRecycleMailId != _1.StarCrystalDefendRecycleMailId)
		{
			return false;
		}
		if (StarCrystalHpRecycleMailId != _1.StarCrystalHpRecycleMailId)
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
		if (InnerPowerMaterialId != 0)
		{
			num ^= InnerPowerMaterialId.GetHashCode();
		}
		if (DivineWeaponMaterialId != 0)
		{
			num ^= DivineWeaponMaterialId.GetHashCode();
		}
		if (InnerForceMaterialId != 0)
		{
			num ^= InnerForceMaterialId.GetHashCode();
		}
		if (ArcaneSkillMaterialId != 0)
		{
			num ^= ArcaneSkillMaterialId.GetHashCode();
		}
		if (InnerPowerRecycleMailId != 0)
		{
			num ^= InnerPowerRecycleMailId.GetHashCode();
		}
		if (DivineWeaponRecycleMailId != 0)
		{
			num ^= DivineWeaponRecycleMailId.GetHashCode();
		}
		if (InnerForceRecycleMailId != 0)
		{
			num ^= InnerForceRecycleMailId.GetHashCode();
		}
		if (ArcaneSkillRecycleMailId != 0)
		{
			num ^= ArcaneSkillRecycleMailId.GetHashCode();
		}
		if (StarCrystalAttackSSR != 0)
		{
			num ^= StarCrystalAttackSSR.GetHashCode();
		}
		if (StarCrystalDefendSSR != 0)
		{
			num ^= StarCrystalDefendSSR.GetHashCode();
		}
		if (StarCrystalHpSSR != 0)
		{
			num ^= StarCrystalHpSSR.GetHashCode();
		}
		if (StarCrystalAttackRecycleMailId != 0)
		{
			num ^= StarCrystalAttackRecycleMailId.GetHashCode();
		}
		if (StarCrystalDefendRecycleMailId != 0)
		{
			num ^= StarCrystalDefendRecycleMailId.GetHashCode();
		}
		if (StarCrystalHpRecycleMailId != 0)
		{
			num ^= StarCrystalHpRecycleMailId.GetHashCode();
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
		if (InnerPowerMaterialId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(InnerPowerMaterialId);
		}
		if (DivineWeaponMaterialId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DivineWeaponMaterialId);
		}
		if (InnerForceMaterialId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(InnerForceMaterialId);
		}
		if (ArcaneSkillMaterialId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ArcaneSkillMaterialId);
		}
		if (InnerPowerRecycleMailId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(InnerPowerRecycleMailId);
		}
		if (DivineWeaponRecycleMailId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(DivineWeaponRecycleMailId);
		}
		if (InnerForceRecycleMailId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(InnerForceRecycleMailId);
		}
		if (ArcaneSkillRecycleMailId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(ArcaneSkillRecycleMailId);
		}
		if (StarCrystalAttackSSR != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(StarCrystalAttackSSR);
		}
		if (StarCrystalDefendSSR != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(StarCrystalDefendSSR);
		}
		if (StarCrystalHpSSR != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(StarCrystalHpSSR);
		}
		if (StarCrystalAttackRecycleMailId != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(StarCrystalAttackRecycleMailId);
		}
		if (StarCrystalDefendRecycleMailId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(StarCrystalDefendRecycleMailId);
		}
		if (StarCrystalHpRecycleMailId != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(StarCrystalHpRecycleMailId);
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
		if (InnerPowerMaterialId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerPowerMaterialId);
		}
		if (DivineWeaponMaterialId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DivineWeaponMaterialId);
		}
		if (InnerForceMaterialId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerForceMaterialId);
		}
		if (ArcaneSkillMaterialId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArcaneSkillMaterialId);
		}
		if (InnerPowerRecycleMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerPowerRecycleMailId);
		}
		if (DivineWeaponRecycleMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DivineWeaponRecycleMailId);
		}
		if (InnerForceRecycleMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerForceRecycleMailId);
		}
		if (ArcaneSkillRecycleMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArcaneSkillRecycleMailId);
		}
		if (StarCrystalAttackSSR != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCrystalAttackSSR);
		}
		if (StarCrystalDefendSSR != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCrystalDefendSSR);
		}
		if (StarCrystalHpSSR != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCrystalHpSSR);
		}
		if (StarCrystalAttackRecycleMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCrystalAttackRecycleMailId);
		}
		if (StarCrystalDefendRecycleMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCrystalDefendRecycleMailId);
		}
		if (StarCrystalHpRecycleMailId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StarCrystalHpRecycleMailId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataExclusiveMaterialReplaceInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.InnerPowerMaterialId != 0)
			{
				InnerPowerMaterialId = _1.InnerPowerMaterialId;
			}
			if (_1.DivineWeaponMaterialId != 0)
			{
				DivineWeaponMaterialId = _1.DivineWeaponMaterialId;
			}
			if (_1.InnerForceMaterialId != 0)
			{
				InnerForceMaterialId = _1.InnerForceMaterialId;
			}
			if (_1.ArcaneSkillMaterialId != 0)
			{
				ArcaneSkillMaterialId = _1.ArcaneSkillMaterialId;
			}
			if (_1.InnerPowerRecycleMailId != 0)
			{
				InnerPowerRecycleMailId = _1.InnerPowerRecycleMailId;
			}
			if (_1.DivineWeaponRecycleMailId != 0)
			{
				DivineWeaponRecycleMailId = _1.DivineWeaponRecycleMailId;
			}
			if (_1.InnerForceRecycleMailId != 0)
			{
				InnerForceRecycleMailId = _1.InnerForceRecycleMailId;
			}
			if (_1.ArcaneSkillRecycleMailId != 0)
			{
				ArcaneSkillRecycleMailId = _1.ArcaneSkillRecycleMailId;
			}
			if (_1.StarCrystalAttackSSR != 0)
			{
				StarCrystalAttackSSR = _1.StarCrystalAttackSSR;
			}
			if (_1.StarCrystalDefendSSR != 0)
			{
				StarCrystalDefendSSR = _1.StarCrystalDefendSSR;
			}
			if (_1.StarCrystalHpSSR != 0)
			{
				StarCrystalHpSSR = _1.StarCrystalHpSSR;
			}
			if (_1.StarCrystalAttackRecycleMailId != 0)
			{
				StarCrystalAttackRecycleMailId = _1.StarCrystalAttackRecycleMailId;
			}
			if (_1.StarCrystalDefendRecycleMailId != 0)
			{
				StarCrystalDefendRecycleMailId = _1.StarCrystalDefendRecycleMailId;
			}
			if (_1.StarCrystalHpRecycleMailId != 0)
			{
				StarCrystalHpRecycleMailId = _1.StarCrystalHpRecycleMailId;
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
				InnerPowerMaterialId = _1.ReadInt32();
				break;
			case 32u:
				DivineWeaponMaterialId = _1.ReadInt32();
				break;
			case 40u:
				InnerForceMaterialId = _1.ReadInt32();
				break;
			case 48u:
				ArcaneSkillMaterialId = _1.ReadInt32();
				break;
			case 56u:
				InnerPowerRecycleMailId = _1.ReadInt32();
				break;
			case 64u:
				DivineWeaponRecycleMailId = _1.ReadInt32();
				break;
			case 72u:
				InnerForceRecycleMailId = _1.ReadInt32();
				break;
			case 80u:
				ArcaneSkillRecycleMailId = _1.ReadInt32();
				break;
			case 88u:
				StarCrystalAttackSSR = _1.ReadInt32();
				break;
			case 96u:
				StarCrystalDefendSSR = _1.ReadInt32();
				break;
			case 104u:
				StarCrystalHpSSR = _1.ReadInt32();
				break;
			case 112u:
				StarCrystalAttackRecycleMailId = _1.ReadInt32();
				break;
			case 120u:
				StarCrystalDefendRecycleMailId = _1.ReadInt32();
				break;
			case 128u:
				StarCrystalHpRecycleMailId = _1.ReadInt32();
				break;
			}
		}
	}
}
