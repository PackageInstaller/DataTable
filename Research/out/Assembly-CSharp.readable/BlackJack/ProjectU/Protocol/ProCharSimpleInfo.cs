using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharSimpleInfo : IMessage<ProCharSimpleInfo>, IMessage, IEquatable<ProCharSimpleInfo>, IDeepCloneable<ProCharSimpleInfo>
{
	private static readonly MessageParser<ProCharSimpleInfo> _parser = new MessageParser<ProCharSimpleInfo>(() => new ProCharSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int CharLevelFieldNumber = 2;

	private int CharLevel_;

	public const int StarFieldNumber = 3;

	private int Star_;

	public const int BattlePowerFieldNumber = 4;

	private int BattlePower_;

	public const int SelectedActiveSkillIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_SelectedActiveSkillIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> SelectedActiveSkillIds_ = new RepeatedField<int>();

	public const int SelectedPassiveSkillIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_SelectedPassiveSkillIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> SelectedPassiveSkillIds_ = new RepeatedField<int>();

	public const int TalentSkillIdFieldNumber = 7;

	private int TalentSkillId_;

	public const int PropertyFieldNumber = 8;

	private ProProperty Property_;

	public const int WeaponInstanceInfoFieldNumber = 9;

	private ProWeaponInstanceInfo WeaponInstanceInfo_;

	public const int EquipInfosFieldNumber = 10;

	private static readonly FieldCodec<ProCharacterEquipInfo> _repeated_EquipInfos_codec = FieldCodec.ForMessage(82u, ProCharacterEquipInfo.Parser);

	private readonly RepeatedField<ProCharacterEquipInfo> EquipInfos_ = new RepeatedField<ProCharacterEquipInfo>();

	public const int SkinIdFieldNumber = 11;

	private int SkinId_;

	public const int StarCrystalInfoFieldNumber = 12;

	private ProCharInstanceStarCrystalInfo StarCrystalInfo_;

	public const int DivineWeaponSimpleInfoFieldNumber = 13;

	private ProDivineWeaponSimpleInfo DivineWeaponSimpleInfo_;

	public const int HaveInnerForceArcaneSkillFieldNumber = 14;

	private bool HaveInnerForceArcaneSkill_;

	public const int GodDemonInfoFieldNumber = 15;

	private ProCharInstanceGodDemonRefInfo GodDemonInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(23);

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
	public int CharLevel
	{
		get
		{
			return CharLevel_;
		}
		set
		{
			CharLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePower
	{
		get
		{
			return BattlePower_;
		}
		set
		{
			BattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedActiveSkillIds => SelectedActiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedPassiveSkillIds => SelectedPassiveSkillIds_;

	[DebuggerNonUserCode]
	public int TalentSkillId
	{
		get
		{
			return TalentSkillId_;
		}
		set
		{
			TalentSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProProperty Property
	{
		get
		{
			return Property_;
		}
		set
		{
			Property_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWeaponInstanceInfo WeaponInstanceInfo
	{
		get
		{
			return WeaponInstanceInfo_;
		}
		set
		{
			WeaponInstanceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharacterEquipInfo> EquipInfos => EquipInfos_;

	[DebuggerNonUserCode]
	public int SkinId
	{
		get
		{
			return SkinId_;
		}
		set
		{
			SkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharInstanceStarCrystalInfo StarCrystalInfo
	{
		get
		{
			return StarCrystalInfo_;
		}
		set
		{
			StarCrystalInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDivineWeaponSimpleInfo DivineWeaponSimpleInfo
	{
		get
		{
			return DivineWeaponSimpleInfo_;
		}
		set
		{
			DivineWeaponSimpleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HaveInnerForceArcaneSkill
	{
		get
		{
			return HaveInnerForceArcaneSkill_;
		}
		set
		{
			HaveInnerForceArcaneSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharInstanceGodDemonRefInfo GodDemonInfo
	{
		get
		{
			return GodDemonInfo_;
		}
		set
		{
			GodDemonInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharSimpleInfo(ProCharSimpleInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		CharLevel_ = p1.CharLevel_;
		Star_ = p1.Star_;
		BattlePower_ = p1.BattlePower_;
		SelectedActiveSkillIds_ = p1.SelectedActiveSkillIds_.Clone();
		SelectedPassiveSkillIds_ = p1.SelectedPassiveSkillIds_.Clone();
		TalentSkillId_ = p1.TalentSkillId_;
		Property_ = ((p1.Property_ != null) ? p1.Property_.Clone() : null);
		WeaponInstanceInfo_ = ((p1.WeaponInstanceInfo_ != null) ? p1.WeaponInstanceInfo_.Clone() : null);
		EquipInfos_ = p1.EquipInfos_.Clone();
		SkinId_ = p1.SkinId_;
		StarCrystalInfo_ = ((p1.StarCrystalInfo_ != null) ? p1.StarCrystalInfo_.Clone() : null);
		DivineWeaponSimpleInfo_ = ((p1.DivineWeaponSimpleInfo_ != null) ? p1.DivineWeaponSimpleInfo_.Clone() : null);
		HaveInnerForceArcaneSkill_ = p1.HaveInnerForceArcaneSkill_;
		GodDemonInfo_ = ((p1.GodDemonInfo_ != null) ? p1.GodDemonInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharSimpleInfo Clone()
	{
		return new ProCharSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharSimpleInfo p1)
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
		if (CharLevel != p1.CharLevel)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		if (!SelectedActiveSkillIds_.Equals(p1.SelectedActiveSkillIds_))
		{
			return false;
		}
		if (!SelectedPassiveSkillIds_.Equals(p1.SelectedPassiveSkillIds_))
		{
			return false;
		}
		if (TalentSkillId != p1.TalentSkillId)
		{
			return false;
		}
		if (!object.Equals(Property, p1.Property))
		{
			return false;
		}
		if (!object.Equals(WeaponInstanceInfo, p1.WeaponInstanceInfo))
		{
			return false;
		}
		if (!EquipInfos_.Equals(p1.EquipInfos_))
		{
			return false;
		}
		if (SkinId != p1.SkinId)
		{
			return false;
		}
		if (!object.Equals(StarCrystalInfo, p1.StarCrystalInfo))
		{
			return false;
		}
		if (!object.Equals(DivineWeaponSimpleInfo, p1.DivineWeaponSimpleInfo))
		{
			return false;
		}
		if (HaveInnerForceArcaneSkill != p1.HaveInnerForceArcaneSkill)
		{
			return false;
		}
		if (!object.Equals(GodDemonInfo, p1.GodDemonInfo))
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
		if (CharLevel != 0)
		{
			num ^= CharLevel.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		num ^= SelectedActiveSkillIds_.GetHashCode();
		num ^= SelectedPassiveSkillIds_.GetHashCode();
		if (TalentSkillId != 0)
		{
			num ^= TalentSkillId.GetHashCode();
		}
		if (Property_ != null)
		{
			num ^= Property.GetHashCode();
		}
		if (WeaponInstanceInfo_ != null)
		{
			num ^= WeaponInstanceInfo.GetHashCode();
		}
		num ^= EquipInfos_.GetHashCode();
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (StarCrystalInfo_ != null)
		{
			num ^= StarCrystalInfo.GetHashCode();
		}
		if (DivineWeaponSimpleInfo_ != null)
		{
			num ^= DivineWeaponSimpleInfo.GetHashCode();
		}
		if (HaveInnerForceArcaneSkill)
		{
			num ^= HaveInnerForceArcaneSkill.GetHashCode();
		}
		if (GodDemonInfo_ != null)
		{
			num ^= GodDemonInfo.GetHashCode();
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
		if (CharLevel != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharLevel);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Star);
		}
		if (BattlePower != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BattlePower);
		}
		SelectedActiveSkillIds_.WriteTo(p1, _repeated_SelectedActiveSkillIds_codec);
		SelectedPassiveSkillIds_.WriteTo(p1, _repeated_SelectedPassiveSkillIds_codec);
		if (TalentSkillId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(TalentSkillId);
		}
		if (Property_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(Property);
		}
		if (WeaponInstanceInfo_ != null)
		{
			p1.WriteRawTag(74);
			p1.WriteMessage(WeaponInstanceInfo);
		}
		EquipInfos_.WriteTo(p1, _repeated_EquipInfos_codec);
		if (SkinId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SkinId);
		}
		if (StarCrystalInfo_ != null)
		{
			p1.WriteRawTag(98);
			p1.WriteMessage(StarCrystalInfo);
		}
		if (DivineWeaponSimpleInfo_ != null)
		{
			p1.WriteRawTag(106);
			p1.WriteMessage(DivineWeaponSimpleInfo);
		}
		if (HaveInnerForceArcaneSkill)
		{
			p1.WriteRawTag(112);
			p1.WriteBool(HaveInnerForceArcaneSkill);
		}
		if (GodDemonInfo_ != null)
		{
			p1.WriteRawTag(122);
			p1.WriteMessage(GodDemonInfo);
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
		if (CharLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharLevel);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		num += SelectedActiveSkillIds_.CalculateSize(_repeated_SelectedActiveSkillIds_codec);
		num += SelectedPassiveSkillIds_.CalculateSize(_repeated_SelectedPassiveSkillIds_codec);
		if (TalentSkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalentSkillId);
		}
		if (Property_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Property);
		}
		if (WeaponInstanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(WeaponInstanceInfo);
		}
		num += EquipInfos_.CalculateSize(_repeated_EquipInfos_codec);
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (StarCrystalInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StarCrystalInfo);
		}
		if (DivineWeaponSimpleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DivineWeaponSimpleInfo);
		}
		if (HaveInnerForceArcaneSkill)
		{
			num += 2;
		}
		if (GodDemonInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GodDemonInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharSimpleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.CharLevel != 0)
		{
			CharLevel = p1.CharLevel;
		}
		if (p1.Star != 0)
		{
			Star = p1.Star;
		}
		if (p1.BattlePower != 0)
		{
			BattlePower = p1.BattlePower;
		}
		SelectedActiveSkillIds_.Add(p1.SelectedActiveSkillIds_);
		SelectedPassiveSkillIds_.Add(p1.SelectedPassiveSkillIds_);
		if (p1.TalentSkillId != 0)
		{
			TalentSkillId = p1.TalentSkillId;
		}
		if (p1.Property_ != null)
		{
			if (Property_ == null)
			{
				Property_ = new ProProperty();
			}
			Property.MergeFrom(p1.Property);
		}
		if (p1.WeaponInstanceInfo_ != null)
		{
			if (WeaponInstanceInfo_ == null)
			{
				WeaponInstanceInfo_ = new ProWeaponInstanceInfo();
			}
			WeaponInstanceInfo.MergeFrom(p1.WeaponInstanceInfo);
		}
		EquipInfos_.Add(p1.EquipInfos_);
		if (p1.SkinId != 0)
		{
			SkinId = p1.SkinId;
		}
		if (p1.StarCrystalInfo_ != null)
		{
			if (StarCrystalInfo_ == null)
			{
				StarCrystalInfo_ = new ProCharInstanceStarCrystalInfo();
			}
			StarCrystalInfo.MergeFrom(p1.StarCrystalInfo);
		}
		if (p1.DivineWeaponSimpleInfo_ != null)
		{
			if (DivineWeaponSimpleInfo_ == null)
			{
				DivineWeaponSimpleInfo_ = new ProDivineWeaponSimpleInfo();
			}
			DivineWeaponSimpleInfo.MergeFrom(p1.DivineWeaponSimpleInfo);
		}
		if (p1.HaveInnerForceArcaneSkill)
		{
			HaveInnerForceArcaneSkill = p1.HaveInnerForceArcaneSkill;
		}
		if (p1.GodDemonInfo_ != null)
		{
			if (GodDemonInfo_ == null)
			{
				GodDemonInfo_ = new ProCharInstanceGodDemonRefInfo();
			}
			GodDemonInfo.MergeFrom(p1.GodDemonInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				CharLevel = p1.ReadInt32();
				break;
			case 24u:
				Star = p1.ReadInt32();
				break;
			case 32u:
				BattlePower = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				SelectedActiveSkillIds_.AddEntriesFrom(p1, _repeated_SelectedActiveSkillIds_codec);
				break;
			case 48u:
			case 50u:
				SelectedPassiveSkillIds_.AddEntriesFrom(p1, _repeated_SelectedPassiveSkillIds_codec);
				break;
			case 56u:
				TalentSkillId = p1.ReadInt32();
				break;
			case 66u:
				if (Property_ == null)
				{
					Property_ = new ProProperty();
				}
				p1.ReadMessage(Property_);
				break;
			case 74u:
				if (WeaponInstanceInfo_ == null)
				{
					WeaponInstanceInfo_ = new ProWeaponInstanceInfo();
				}
				p1.ReadMessage(WeaponInstanceInfo_);
				break;
			case 82u:
				EquipInfos_.AddEntriesFrom(p1, _repeated_EquipInfos_codec);
				break;
			case 88u:
				SkinId = p1.ReadInt32();
				break;
			case 98u:
				if (StarCrystalInfo_ == null)
				{
					StarCrystalInfo_ = new ProCharInstanceStarCrystalInfo();
				}
				p1.ReadMessage(StarCrystalInfo_);
				break;
			case 106u:
				if (DivineWeaponSimpleInfo_ == null)
				{
					DivineWeaponSimpleInfo_ = new ProDivineWeaponSimpleInfo();
				}
				p1.ReadMessage(DivineWeaponSimpleInfo_);
				break;
			case 112u:
				HaveInnerForceArcaneSkill = p1.ReadBool();
				break;
			case 122u:
				if (GodDemonInfo_ == null)
				{
					GodDemonInfo_ = new ProCharInstanceGodDemonRefInfo();
				}
				p1.ReadMessage(GodDemonInfo_);
				break;
			}
		}
	}
}
