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
	public ConfigDataExclusiveMaterialReplaceInfo(ConfigDataExclusiveMaterialReplaceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InnerPowerMaterialId_ = p1.InnerPowerMaterialId_;
		DivineWeaponMaterialId_ = p1.DivineWeaponMaterialId_;
		InnerForceMaterialId_ = p1.InnerForceMaterialId_;
		ArcaneSkillMaterialId_ = p1.ArcaneSkillMaterialId_;
		InnerPowerRecycleMailId_ = p1.InnerPowerRecycleMailId_;
		DivineWeaponRecycleMailId_ = p1.DivineWeaponRecycleMailId_;
		InnerForceRecycleMailId_ = p1.InnerForceRecycleMailId_;
		ArcaneSkillRecycleMailId_ = p1.ArcaneSkillRecycleMailId_;
		StarCrystalAttackSSR_ = p1.StarCrystalAttackSSR_;
		StarCrystalDefendSSR_ = p1.StarCrystalDefendSSR_;
		StarCrystalHpSSR_ = p1.StarCrystalHpSSR_;
		StarCrystalAttackRecycleMailId_ = p1.StarCrystalAttackRecycleMailId_;
		StarCrystalDefendRecycleMailId_ = p1.StarCrystalDefendRecycleMailId_;
		StarCrystalHpRecycleMailId_ = p1.StarCrystalHpRecycleMailId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExclusiveMaterialReplaceInfo Clone()
	{
		return new ConfigDataExclusiveMaterialReplaceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataExclusiveMaterialReplaceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExclusiveMaterialReplaceInfo p1)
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
		if (InnerPowerMaterialId != p1.InnerPowerMaterialId)
		{
			return false;
		}
		if (DivineWeaponMaterialId != p1.DivineWeaponMaterialId)
		{
			return false;
		}
		if (InnerForceMaterialId != p1.InnerForceMaterialId)
		{
			return false;
		}
		if (ArcaneSkillMaterialId != p1.ArcaneSkillMaterialId)
		{
			return false;
		}
		if (InnerPowerRecycleMailId != p1.InnerPowerRecycleMailId)
		{
			return false;
		}
		if (DivineWeaponRecycleMailId != p1.DivineWeaponRecycleMailId)
		{
			return false;
		}
		if (InnerForceRecycleMailId != p1.InnerForceRecycleMailId)
		{
			return false;
		}
		if (ArcaneSkillRecycleMailId != p1.ArcaneSkillRecycleMailId)
		{
			return false;
		}
		if (StarCrystalAttackSSR != p1.StarCrystalAttackSSR)
		{
			return false;
		}
		if (StarCrystalDefendSSR != p1.StarCrystalDefendSSR)
		{
			return false;
		}
		if (StarCrystalHpSSR != p1.StarCrystalHpSSR)
		{
			return false;
		}
		if (StarCrystalAttackRecycleMailId != p1.StarCrystalAttackRecycleMailId)
		{
			return false;
		}
		if (StarCrystalDefendRecycleMailId != p1.StarCrystalDefendRecycleMailId)
		{
			return false;
		}
		if (StarCrystalHpRecycleMailId != p1.StarCrystalHpRecycleMailId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (InnerPowerMaterialId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InnerPowerMaterialId);
		}
		if (DivineWeaponMaterialId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DivineWeaponMaterialId);
		}
		if (InnerForceMaterialId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(InnerForceMaterialId);
		}
		if (ArcaneSkillMaterialId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ArcaneSkillMaterialId);
		}
		if (InnerPowerRecycleMailId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(InnerPowerRecycleMailId);
		}
		if (DivineWeaponRecycleMailId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DivineWeaponRecycleMailId);
		}
		if (InnerForceRecycleMailId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(InnerForceRecycleMailId);
		}
		if (ArcaneSkillRecycleMailId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(ArcaneSkillRecycleMailId);
		}
		if (StarCrystalAttackSSR != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(StarCrystalAttackSSR);
		}
		if (StarCrystalDefendSSR != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(StarCrystalDefendSSR);
		}
		if (StarCrystalHpSSR != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(StarCrystalHpSSR);
		}
		if (StarCrystalAttackRecycleMailId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(StarCrystalAttackRecycleMailId);
		}
		if (StarCrystalDefendRecycleMailId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(StarCrystalDefendRecycleMailId);
		}
		if (StarCrystalHpRecycleMailId != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(StarCrystalHpRecycleMailId);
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
	public void MergeFrom(ConfigDataExclusiveMaterialReplaceInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.InnerPowerMaterialId != 0)
			{
				InnerPowerMaterialId = p1.InnerPowerMaterialId;
			}
			if (p1.DivineWeaponMaterialId != 0)
			{
				DivineWeaponMaterialId = p1.DivineWeaponMaterialId;
			}
			if (p1.InnerForceMaterialId != 0)
			{
				InnerForceMaterialId = p1.InnerForceMaterialId;
			}
			if (p1.ArcaneSkillMaterialId != 0)
			{
				ArcaneSkillMaterialId = p1.ArcaneSkillMaterialId;
			}
			if (p1.InnerPowerRecycleMailId != 0)
			{
				InnerPowerRecycleMailId = p1.InnerPowerRecycleMailId;
			}
			if (p1.DivineWeaponRecycleMailId != 0)
			{
				DivineWeaponRecycleMailId = p1.DivineWeaponRecycleMailId;
			}
			if (p1.InnerForceRecycleMailId != 0)
			{
				InnerForceRecycleMailId = p1.InnerForceRecycleMailId;
			}
			if (p1.ArcaneSkillRecycleMailId != 0)
			{
				ArcaneSkillRecycleMailId = p1.ArcaneSkillRecycleMailId;
			}
			if (p1.StarCrystalAttackSSR != 0)
			{
				StarCrystalAttackSSR = p1.StarCrystalAttackSSR;
			}
			if (p1.StarCrystalDefendSSR != 0)
			{
				StarCrystalDefendSSR = p1.StarCrystalDefendSSR;
			}
			if (p1.StarCrystalHpSSR != 0)
			{
				StarCrystalHpSSR = p1.StarCrystalHpSSR;
			}
			if (p1.StarCrystalAttackRecycleMailId != 0)
			{
				StarCrystalAttackRecycleMailId = p1.StarCrystalAttackRecycleMailId;
			}
			if (p1.StarCrystalDefendRecycleMailId != 0)
			{
				StarCrystalDefendRecycleMailId = p1.StarCrystalDefendRecycleMailId;
			}
			if (p1.StarCrystalHpRecycleMailId != 0)
			{
				StarCrystalHpRecycleMailId = p1.StarCrystalHpRecycleMailId;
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
				InnerPowerMaterialId = p1.ReadInt32();
				break;
			case 32u:
				DivineWeaponMaterialId = p1.ReadInt32();
				break;
			case 40u:
				InnerForceMaterialId = p1.ReadInt32();
				break;
			case 48u:
				ArcaneSkillMaterialId = p1.ReadInt32();
				break;
			case 56u:
				InnerPowerRecycleMailId = p1.ReadInt32();
				break;
			case 64u:
				DivineWeaponRecycleMailId = p1.ReadInt32();
				break;
			case 72u:
				InnerForceRecycleMailId = p1.ReadInt32();
				break;
			case 80u:
				ArcaneSkillRecycleMailId = p1.ReadInt32();
				break;
			case 88u:
				StarCrystalAttackSSR = p1.ReadInt32();
				break;
			case 96u:
				StarCrystalDefendSSR = p1.ReadInt32();
				break;
			case 104u:
				StarCrystalHpSSR = p1.ReadInt32();
				break;
			case 112u:
				StarCrystalAttackRecycleMailId = p1.ReadInt32();
				break;
			case 120u:
				StarCrystalDefendRecycleMailId = p1.ReadInt32();
				break;
			case 128u:
				StarCrystalHpRecycleMailId = p1.ReadInt32();
				break;
			}
		}
	}
}
