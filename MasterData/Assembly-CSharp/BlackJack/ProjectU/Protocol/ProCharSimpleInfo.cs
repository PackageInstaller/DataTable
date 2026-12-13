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
	public ProCharSimpleInfo(ProCharSimpleInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		CharLevel_ = _1.CharLevel_;
		Star_ = _1.Star_;
		BattlePower_ = _1.BattlePower_;
		SelectedActiveSkillIds_ = _1.SelectedActiveSkillIds_.Clone();
		SelectedPassiveSkillIds_ = _1.SelectedPassiveSkillIds_.Clone();
		TalentSkillId_ = _1.TalentSkillId_;
		Property_ = ((_1.Property_ != null) ? _1.Property_.Clone() : null);
		WeaponInstanceInfo_ = ((_1.WeaponInstanceInfo_ != null) ? _1.WeaponInstanceInfo_.Clone() : null);
		EquipInfos_ = _1.EquipInfos_.Clone();
		SkinId_ = _1.SkinId_;
		StarCrystalInfo_ = ((_1.StarCrystalInfo_ != null) ? _1.StarCrystalInfo_.Clone() : null);
		DivineWeaponSimpleInfo_ = ((_1.DivineWeaponSimpleInfo_ != null) ? _1.DivineWeaponSimpleInfo_.Clone() : null);
		HaveInnerForceArcaneSkill_ = _1.HaveInnerForceArcaneSkill_;
		GodDemonInfo_ = ((_1.GodDemonInfo_ != null) ? _1.GodDemonInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharSimpleInfo Clone()
	{
		return new ProCharSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharSimpleInfo _1)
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
		if (CharLevel != _1.CharLevel)
		{
			return false;
		}
		if (Star != _1.Star)
		{
			return false;
		}
		if (BattlePower != _1.BattlePower)
		{
			return false;
		}
		if (!SelectedActiveSkillIds_.Equals(_1.SelectedActiveSkillIds_))
		{
			return false;
		}
		if (!SelectedPassiveSkillIds_.Equals(_1.SelectedPassiveSkillIds_))
		{
			return false;
		}
		if (TalentSkillId != _1.TalentSkillId)
		{
			return false;
		}
		if (!object.Equals(Property, _1.Property))
		{
			return false;
		}
		if (!object.Equals(WeaponInstanceInfo, _1.WeaponInstanceInfo))
		{
			return false;
		}
		if (!EquipInfos_.Equals(_1.EquipInfos_))
		{
			return false;
		}
		if (SkinId != _1.SkinId)
		{
			return false;
		}
		if (!object.Equals(StarCrystalInfo, _1.StarCrystalInfo))
		{
			return false;
		}
		if (!object.Equals(DivineWeaponSimpleInfo, _1.DivineWeaponSimpleInfo))
		{
			return false;
		}
		if (HaveInnerForceArcaneSkill != _1.HaveInnerForceArcaneSkill)
		{
			return false;
		}
		if (!object.Equals(GodDemonInfo, _1.GodDemonInfo))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (CharLevel != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharLevel);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Star);
		}
		if (BattlePower != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BattlePower);
		}
		SelectedActiveSkillIds_.WriteTo(_1, _repeated_SelectedActiveSkillIds_codec);
		SelectedPassiveSkillIds_.WriteTo(_1, _repeated_SelectedPassiveSkillIds_codec);
		if (TalentSkillId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(TalentSkillId);
		}
		if (Property_ != null)
		{
			_1.WriteRawTag(66);
			_1.WriteMessage(Property);
		}
		if (WeaponInstanceInfo_ != null)
		{
			_1.WriteRawTag(74);
			_1.WriteMessage(WeaponInstanceInfo);
		}
		EquipInfos_.WriteTo(_1, _repeated_EquipInfos_codec);
		if (SkinId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(SkinId);
		}
		if (StarCrystalInfo_ != null)
		{
			_1.WriteRawTag(98);
			_1.WriteMessage(StarCrystalInfo);
		}
		if (DivineWeaponSimpleInfo_ != null)
		{
			_1.WriteRawTag(106);
			_1.WriteMessage(DivineWeaponSimpleInfo);
		}
		if (HaveInnerForceArcaneSkill)
		{
			_1.WriteRawTag(112);
			_1.WriteBool(HaveInnerForceArcaneSkill);
		}
		if (GodDemonInfo_ != null)
		{
			_1.WriteRawTag(122);
			_1.WriteMessage(GodDemonInfo);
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
	public void MergeFrom(ProCharSimpleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.CharLevel != 0)
		{
			CharLevel = _1.CharLevel;
		}
		if (_1.Star != 0)
		{
			Star = _1.Star;
		}
		if (_1.BattlePower != 0)
		{
			BattlePower = _1.BattlePower;
		}
		SelectedActiveSkillIds_.Add(_1.SelectedActiveSkillIds_);
		SelectedPassiveSkillIds_.Add(_1.SelectedPassiveSkillIds_);
		if (_1.TalentSkillId != 0)
		{
			TalentSkillId = _1.TalentSkillId;
		}
		if (_1.Property_ != null)
		{
			if (Property_ == null)
			{
				Property_ = new ProProperty();
			}
			Property.MergeFrom(_1.Property);
		}
		if (_1.WeaponInstanceInfo_ != null)
		{
			if (WeaponInstanceInfo_ == null)
			{
				WeaponInstanceInfo_ = new ProWeaponInstanceInfo();
			}
			WeaponInstanceInfo.MergeFrom(_1.WeaponInstanceInfo);
		}
		EquipInfos_.Add(_1.EquipInfos_);
		if (_1.SkinId != 0)
		{
			SkinId = _1.SkinId;
		}
		if (_1.StarCrystalInfo_ != null)
		{
			if (StarCrystalInfo_ == null)
			{
				StarCrystalInfo_ = new ProCharInstanceStarCrystalInfo();
			}
			StarCrystalInfo.MergeFrom(_1.StarCrystalInfo);
		}
		if (_1.DivineWeaponSimpleInfo_ != null)
		{
			if (DivineWeaponSimpleInfo_ == null)
			{
				DivineWeaponSimpleInfo_ = new ProDivineWeaponSimpleInfo();
			}
			DivineWeaponSimpleInfo.MergeFrom(_1.DivineWeaponSimpleInfo);
		}
		if (_1.HaveInnerForceArcaneSkill)
		{
			HaveInnerForceArcaneSkill = _1.HaveInnerForceArcaneSkill;
		}
		if (_1.GodDemonInfo_ != null)
		{
			if (GodDemonInfo_ == null)
			{
				GodDemonInfo_ = new ProCharInstanceGodDemonRefInfo();
			}
			GodDemonInfo.MergeFrom(_1.GodDemonInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				CharLevel = _1.ReadInt32();
				break;
			case 24u:
				Star = _1.ReadInt32();
				break;
			case 32u:
				BattlePower = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				SelectedActiveSkillIds_.AddEntriesFrom(_1, _repeated_SelectedActiveSkillIds_codec);
				break;
			case 48u:
			case 50u:
				SelectedPassiveSkillIds_.AddEntriesFrom(_1, _repeated_SelectedPassiveSkillIds_codec);
				break;
			case 56u:
				TalentSkillId = _1.ReadInt32();
				break;
			case 66u:
				if (Property_ == null)
				{
					Property_ = new ProProperty();
				}
				_1.ReadMessage(Property_);
				break;
			case 74u:
				if (WeaponInstanceInfo_ == null)
				{
					WeaponInstanceInfo_ = new ProWeaponInstanceInfo();
				}
				_1.ReadMessage(WeaponInstanceInfo_);
				break;
			case 82u:
				EquipInfos_.AddEntriesFrom(_1, _repeated_EquipInfos_codec);
				break;
			case 88u:
				SkinId = _1.ReadInt32();
				break;
			case 98u:
				if (StarCrystalInfo_ == null)
				{
					StarCrystalInfo_ = new ProCharInstanceStarCrystalInfo();
				}
				_1.ReadMessage(StarCrystalInfo_);
				break;
			case 106u:
				if (DivineWeaponSimpleInfo_ == null)
				{
					DivineWeaponSimpleInfo_ = new ProDivineWeaponSimpleInfo();
				}
				_1.ReadMessage(DivineWeaponSimpleInfo_);
				break;
			case 112u:
				HaveInnerForceArcaneSkill = _1.ReadBool();
				break;
			case 122u:
				if (GodDemonInfo_ == null)
				{
					GodDemonInfo_ = new ProCharInstanceGodDemonRefInfo();
				}
				_1.ReadMessage(GodDemonInfo_);
				break;
			}
		}
	}
}
