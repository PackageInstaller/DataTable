using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterInfo : IMessage<ConfigDataCharacterInfo>, IMessage, IEquatable<ConfigDataCharacterInfo>, IDeepCloneable<ConfigDataCharacterInfo>
{
	public List<ConfigDataStarUpExtInfo> StarUpExtInfo;

	public int RelationalBasicCharacterId;

	public List<int> ReInforceIds = new List<int>();

	private static readonly MessageParser<ConfigDataCharacterInfo> _parser = new MessageParser<ConfigDataCharacterInfo>(() => new ConfigDataCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int RarityFieldNumber = 4;

	private Rarity Rarity_;

	public const int ActorSignFieldNumber = 5;

	private ActorSign ActorSign_;

	public const int CareerFieldNumber = 6;

	private CareerType Career_;

	public const int BloodFrameTypeFieldNumber = 7;

	private BloodFrameType BloodFrameType_;

	public const int GenderFieldNumber = 8;

	private ActorGender Gender_;

	public const int EthnicFieldNumber = 9;

	private EthnicType Ethnic_;

	public const int CliqueFieldNumber = 10;

	private static readonly FieldCodec<CliqueType> _repeated_Clique_codec = FieldCodec.ForEnum(82u, (CliqueType p1) => (int)p1, (int p1) => (CliqueType)p1);

	private RepeatedField<CliqueType> Clique_ = CommonFields.DefaultCliqueTypes;

	public const int MoveTypeFieldNumber = 11;

	private MoveType MoveType_;

	public const int InitActionValueFieldNumber = 12;

	private int InitActionValue_;

	public const int IsGiantismFieldNumber = 13;

	private bool IsGiantism_;

	public const int DefaultBtNameFieldNumber = 14;

	private string DefaultBtName_ = "";

	public const int DefaultFeatFieldNumber = 15;

	private int DefaultFeat_;

	public const int DefaultOugiSkillIdFieldNumber = 16;

	private int DefaultOugiSkillId_;

	public const int StarSkillIdListFieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_StarSkillIdList_codec = FieldCodec.ForInt32(138u);

	private RepeatedField<int> StarSkillIdList_ = CommonFields.DefaultInts;

	public const int InherentBufIdsFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_InherentBufIds_codec = FieldCodec.ForInt32(146u);

	private RepeatedField<int> InherentBufIds_ = CommonFields.DefaultInts;

	public const int InitNormalSkillIdFieldNumber = 19;

	private int InitNormalSkillId_;

	public const int InitSkillIdListFieldNumber = 20;

	private static readonly FieldCodec<int> _repeated_InitSkillIdList_codec = FieldCodec.ForInt32(162u);

	private RepeatedField<int> InitSkillIdList_ = CommonFields.DefaultInts;

	public const int InitPassiveSkillIdListFieldNumber = 21;

	private static readonly FieldCodec<int> _repeated_InitPassiveSkillIdList_codec = FieldCodec.ForInt32(170u);

	private RepeatedField<int> InitPassiveSkillIdList_ = CommonFields.DefaultInts;

	public const int PropertiesTemplateGroupIdsFieldNumber = 22;

	private static readonly FieldCodec<int> _repeated_PropertiesTemplateGroupIds_codec = FieldCodec.ForInt32(178u);

	private RepeatedField<int> PropertiesTemplateGroupIds_ = CommonFields.DefaultInts;

	public const int InitStarFieldNumber = 23;

	private int InitStar_;

	public const int DefaultWeaponGradeFieldNumber = 24;

	private int DefaultWeaponGrade_;

	public const int ShieldIdFieldNumber = 25;

	private int ShieldId_;

	public const int CharacterShowIdFieldNumber = 26;

	private int CharacterShowId_;

	public const int SummonOverrideShowIdsFieldNumber = 27;

	private static readonly FieldCodec<SummonOverrideShowInfo> _repeated_SummonOverrideShowIds_codec = FieldCodec.ForMessage(218u, SummonOverrideShowInfo.Parser);

	private RepeatedField<SummonOverrideShowInfo> SummonOverrideShowIds_ = CommonFields.DefaultSummonOverrideShowInfos;

	public const int CannotHitBackFieldNumber = 28;

	private bool CannotHitBack_;

	public const int CannotRotateFieldNumber = 29;

	private bool CannotRotate_;

	public const int GodDemonSlotInfoIDFieldNumber = 30;

	private int GodDemonSlotInfoID_;

	public const int NameStrKeyFieldNumber = 31;

	private string NameStrKey_ = "";

	public const int CharacterDescStrKeyFieldNumber = 32;

	private string CharacterDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActorSign ActorSign
	{
		get
		{
			return ActorSign_;
		}
		set
		{
			ActorSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CareerType Career
	{
		get
		{
			return Career_;
		}
		set
		{
			Career_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BloodFrameType BloodFrameType
	{
		get
		{
			return BloodFrameType_;
		}
		set
		{
			BloodFrameType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActorGender Gender
	{
		get
		{
			return Gender_;
		}
		set
		{
			Gender_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EthnicType Ethnic
	{
		get
		{
			return Ethnic_;
		}
		set
		{
			Ethnic_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CliqueType> Clique => Clique_;

	[DebuggerNonUserCode]
	public MoveType MoveType
	{
		get
		{
			return MoveType_;
		}
		set
		{
			MoveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitActionValue
	{
		get
		{
			return InitActionValue_;
		}
		set
		{
			InitActionValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsGiantism
	{
		get
		{
			return IsGiantism_;
		}
		set
		{
			IsGiantism_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DefaultBtName
	{
		get
		{
			return DefaultBtName_;
		}
		set
		{
			DefaultBtName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DefaultFeat
	{
		get
		{
			return DefaultFeat_;
		}
		set
		{
			DefaultFeat_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefaultOugiSkillId
	{
		get
		{
			return DefaultOugiSkillId_;
		}
		set
		{
			DefaultOugiSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> StarSkillIdList => StarSkillIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InherentBufIds => InherentBufIds_;

	[DebuggerNonUserCode]
	public int InitNormalSkillId
	{
		get
		{
			return InitNormalSkillId_;
		}
		set
		{
			InitNormalSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> InitSkillIdList => InitSkillIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InitPassiveSkillIdList => InitPassiveSkillIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PropertiesTemplateGroupIds => PropertiesTemplateGroupIds_;

	[DebuggerNonUserCode]
	public int InitStar
	{
		get
		{
			return InitStar_;
		}
		set
		{
			InitStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefaultWeaponGrade
	{
		get
		{
			return DefaultWeaponGrade_;
		}
		set
		{
			DefaultWeaponGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShieldId
	{
		get
		{
			return ShieldId_;
		}
		set
		{
			ShieldId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterShowId
	{
		get
		{
			return CharacterShowId_;
		}
		set
		{
			CharacterShowId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SummonOverrideShowInfo> SummonOverrideShowIds => SummonOverrideShowIds_;

	[DebuggerNonUserCode]
	public bool CannotHitBack
	{
		get
		{
			return CannotHitBack_;
		}
		set
		{
			CannotHitBack_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CannotRotate
	{
		get
		{
			return CannotRotate_;
		}
		set
		{
			CannotRotate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GodDemonSlotInfoID
	{
		get
		{
			return GodDemonSlotInfoID_;
		}
		set
		{
			GodDemonSlotInfoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string CharacterDescStrKey
	{
		get
		{
			return CharacterDescStrKey_;
		}
		set
		{
			CharacterDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CharacterDesc => ConfigDataUtils._0024Shb(CharacterDescStrKey);

	public bool IsYongCharacter()
	{
		if (RelationalBasicCharacterId > 0)
		{
			return RelationalBasicCharacterId != ID;
		}
		return false;
	}

	public Rarity GetRarity(int p1)
	{
		if (StarUpExtInfo != null)
		{
			int num = StarUpExtInfo.Count - 1;
			while (num >= 0 && p1 < StarUpExtInfo.get_Item(num).Star)
			{
				num--;
			}
			if (num >= 0)
			{
				return StarUpExtInfo.get_Item(num).Rarity;
			}
		}
		return Rarity;
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterInfo(ConfigDataCharacterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		Rarity_ = p1.Rarity_;
		ActorSign_ = p1.ActorSign_;
		Career_ = p1.Career_;
		BloodFrameType_ = p1.BloodFrameType_;
		Gender_ = p1.Gender_;
		Ethnic_ = p1.Ethnic_;
		Clique_ = p1.Clique_.Clone();
		MoveType_ = p1.MoveType_;
		InitActionValue_ = p1.InitActionValue_;
		IsGiantism_ = p1.IsGiantism_;
		DefaultBtName_ = p1.DefaultBtName_;
		DefaultFeat_ = p1.DefaultFeat_;
		DefaultOugiSkillId_ = p1.DefaultOugiSkillId_;
		StarSkillIdList_ = p1.StarSkillIdList_.Clone();
		InherentBufIds_ = p1.InherentBufIds_.Clone();
		InitNormalSkillId_ = p1.InitNormalSkillId_;
		InitSkillIdList_ = p1.InitSkillIdList_.Clone();
		InitPassiveSkillIdList_ = p1.InitPassiveSkillIdList_.Clone();
		PropertiesTemplateGroupIds_ = p1.PropertiesTemplateGroupIds_.Clone();
		InitStar_ = p1.InitStar_;
		DefaultWeaponGrade_ = p1.DefaultWeaponGrade_;
		ShieldId_ = p1.ShieldId_;
		CharacterShowId_ = p1.CharacterShowId_;
		SummonOverrideShowIds_ = p1.SummonOverrideShowIds_.Clone();
		CannotHitBack_ = p1.CannotHitBack_;
		CannotRotate_ = p1.CannotRotate_;
		GodDemonSlotInfoID_ = p1.GodDemonSlotInfoID_;
		NameStrKey_ = p1.NameStrKey_;
		CharacterDescStrKey_ = p1.CharacterDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterInfo Clone()
	{
		return new ConfigDataCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (ActorSign != p1.ActorSign)
		{
			return false;
		}
		if (Career != p1.Career)
		{
			return false;
		}
		if (BloodFrameType != p1.BloodFrameType)
		{
			return false;
		}
		if (Gender != p1.Gender)
		{
			return false;
		}
		if (Ethnic != p1.Ethnic)
		{
			return false;
		}
		if (!Clique_.Equals(p1.Clique_))
		{
			return false;
		}
		if (MoveType != p1.MoveType)
		{
			return false;
		}
		if (InitActionValue != p1.InitActionValue)
		{
			return false;
		}
		if (IsGiantism != p1.IsGiantism)
		{
			return false;
		}
		if (DefaultBtName != p1.DefaultBtName)
		{
			return false;
		}
		if (DefaultFeat != p1.DefaultFeat)
		{
			return false;
		}
		if (DefaultOugiSkillId != p1.DefaultOugiSkillId)
		{
			return false;
		}
		if (!StarSkillIdList_.Equals(p1.StarSkillIdList_))
		{
			return false;
		}
		if (!InherentBufIds_.Equals(p1.InherentBufIds_))
		{
			return false;
		}
		if (InitNormalSkillId != p1.InitNormalSkillId)
		{
			return false;
		}
		if (!InitSkillIdList_.Equals(p1.InitSkillIdList_))
		{
			return false;
		}
		if (!InitPassiveSkillIdList_.Equals(p1.InitPassiveSkillIdList_))
		{
			return false;
		}
		if (!PropertiesTemplateGroupIds_.Equals(p1.PropertiesTemplateGroupIds_))
		{
			return false;
		}
		if (InitStar != p1.InitStar)
		{
			return false;
		}
		if (DefaultWeaponGrade != p1.DefaultWeaponGrade)
		{
			return false;
		}
		if (ShieldId != p1.ShieldId)
		{
			return false;
		}
		if (CharacterShowId != p1.CharacterShowId)
		{
			return false;
		}
		if (!SummonOverrideShowIds_.Equals(p1.SummonOverrideShowIds_))
		{
			return false;
		}
		if (CannotHitBack != p1.CannotHitBack)
		{
			return false;
		}
		if (CannotRotate != p1.CannotRotate)
		{
			return false;
		}
		if (GodDemonSlotInfoID != p1.GodDemonSlotInfoID)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (CharacterDescStrKey != p1.CharacterDescStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num ^= ActorSign.GetHashCode();
		}
		if (Career != CareerType.CareerType_Swordsman)
		{
			num ^= Career.GetHashCode();
		}
		if (BloodFrameType != BloodFrameType.BloodFrameType_Normal)
		{
			num ^= BloodFrameType.GetHashCode();
		}
		if (Gender != ActorGender.ActorGender_unknow)
		{
			num ^= Gender.GetHashCode();
		}
		if (Ethnic != EthnicType.EthnicType_Human)
		{
			num ^= Ethnic.GetHashCode();
		}
		num ^= Clique_.GetHashCode();
		if (MoveType != MoveType.MoveType_Fly)
		{
			num ^= MoveType.GetHashCode();
		}
		if (InitActionValue != 0)
		{
			num ^= InitActionValue.GetHashCode();
		}
		if (IsGiantism)
		{
			num ^= IsGiantism.GetHashCode();
		}
		if (DefaultBtName.Length != 0)
		{
			num ^= DefaultBtName.GetHashCode();
		}
		if (DefaultFeat != 0)
		{
			num ^= DefaultFeat.GetHashCode();
		}
		if (DefaultOugiSkillId != 0)
		{
			num ^= DefaultOugiSkillId.GetHashCode();
		}
		num ^= StarSkillIdList_.GetHashCode();
		num ^= InherentBufIds_.GetHashCode();
		if (InitNormalSkillId != 0)
		{
			num ^= InitNormalSkillId.GetHashCode();
		}
		num ^= InitSkillIdList_.GetHashCode();
		num ^= InitPassiveSkillIdList_.GetHashCode();
		num ^= PropertiesTemplateGroupIds_.GetHashCode();
		if (InitStar != 0)
		{
			num ^= InitStar.GetHashCode();
		}
		if (DefaultWeaponGrade != 0)
		{
			num ^= DefaultWeaponGrade.GetHashCode();
		}
		if (ShieldId != 0)
		{
			num ^= ShieldId.GetHashCode();
		}
		if (CharacterShowId != 0)
		{
			num ^= CharacterShowId.GetHashCode();
		}
		num ^= SummonOverrideShowIds_.GetHashCode();
		if (CannotHitBack)
		{
			num ^= CannotHitBack.GetHashCode();
		}
		if (CannotRotate)
		{
			num ^= CannotRotate.GetHashCode();
		}
		if (GodDemonSlotInfoID != 0)
		{
			num ^= GodDemonSlotInfoID.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (CharacterDescStrKey.Length != 0)
		{
			num ^= CharacterDescStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Rarity);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)ActorSign);
		}
		if (Career != CareerType.CareerType_Swordsman)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)Career);
		}
		if (BloodFrameType != BloodFrameType.BloodFrameType_Normal)
		{
			p1.WriteRawTag(56);
			p1.WriteEnum((int)BloodFrameType);
		}
		if (Gender != ActorGender.ActorGender_unknow)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)Gender);
		}
		if (Ethnic != EthnicType.EthnicType_Human)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)Ethnic);
		}
		Clique_.WriteTo(p1, _repeated_Clique_codec);
		if (MoveType != MoveType.MoveType_Fly)
		{
			p1.WriteRawTag(88);
			p1.WriteEnum((int)MoveType);
		}
		if (InitActionValue != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(InitActionValue);
		}
		if (IsGiantism)
		{
			p1.WriteRawTag(104);
			p1.WriteBool(IsGiantism);
		}
		if (DefaultBtName.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(DefaultBtName);
		}
		if (DefaultFeat != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(DefaultFeat);
		}
		if (DefaultOugiSkillId != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(DefaultOugiSkillId);
		}
		StarSkillIdList_.WriteTo(p1, _repeated_StarSkillIdList_codec);
		InherentBufIds_.WriteTo(p1, _repeated_InherentBufIds_codec);
		if (InitNormalSkillId != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(InitNormalSkillId);
		}
		InitSkillIdList_.WriteTo(p1, _repeated_InitSkillIdList_codec);
		InitPassiveSkillIdList_.WriteTo(p1, _repeated_InitPassiveSkillIdList_codec);
		PropertiesTemplateGroupIds_.WriteTo(p1, _repeated_PropertiesTemplateGroupIds_codec);
		if (InitStar != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(InitStar);
		}
		if (DefaultWeaponGrade != 0)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteInt32(DefaultWeaponGrade);
		}
		if (ShieldId != 0)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteInt32(ShieldId);
		}
		if (CharacterShowId != 0)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteInt32(CharacterShowId);
		}
		SummonOverrideShowIds_.WriteTo(p1, _repeated_SummonOverrideShowIds_codec);
		if (CannotHitBack)
		{
			p1.WriteRawTag(224, 1);
			p1.WriteBool(CannotHitBack);
		}
		if (CannotRotate)
		{
			p1.WriteRawTag(232, 1);
			p1.WriteBool(CannotRotate);
		}
		if (GodDemonSlotInfoID != 0)
		{
			p1.WriteRawTag(240, 1);
			p1.WriteInt32(GodDemonSlotInfoID);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(250, 1);
			p1.WriteString(NameStrKey);
		}
		if (CharacterDescStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 2);
			p1.WriteString(CharacterDescStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActorSign);
		}
		if (Career != CareerType.CareerType_Swordsman)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Career);
		}
		if (BloodFrameType != BloodFrameType.BloodFrameType_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BloodFrameType);
		}
		if (Gender != ActorGender.ActorGender_unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Gender);
		}
		if (Ethnic != EthnicType.EthnicType_Human)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Ethnic);
		}
		num += Clique_.CalculateSize(_repeated_Clique_codec);
		if (MoveType != MoveType.MoveType_Fly)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MoveType);
		}
		if (InitActionValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitActionValue);
		}
		if (IsGiantism)
		{
			num += 2;
		}
		if (DefaultBtName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefaultBtName);
		}
		if (DefaultFeat != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefaultFeat);
		}
		if (DefaultOugiSkillId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DefaultOugiSkillId);
		}
		num += StarSkillIdList_.CalculateSize(_repeated_StarSkillIdList_codec);
		num += InherentBufIds_.CalculateSize(_repeated_InherentBufIds_codec);
		if (InitNormalSkillId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InitNormalSkillId);
		}
		num += InitSkillIdList_.CalculateSize(_repeated_InitSkillIdList_codec);
		num += InitPassiveSkillIdList_.CalculateSize(_repeated_InitPassiveSkillIdList_codec);
		num += PropertiesTemplateGroupIds_.CalculateSize(_repeated_PropertiesTemplateGroupIds_codec);
		if (InitStar != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(InitStar);
		}
		if (DefaultWeaponGrade != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DefaultWeaponGrade);
		}
		if (ShieldId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShieldId);
		}
		if (CharacterShowId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharacterShowId);
		}
		num += SummonOverrideShowIds_.CalculateSize(_repeated_SummonOverrideShowIds_codec);
		if (CannotHitBack)
		{
			num += 3;
		}
		if (CannotRotate)
		{
			num += 3;
		}
		if (GodDemonSlotInfoID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GodDemonSlotInfoID);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (CharacterDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CharacterDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.Rarity != Rarity.Rarity_None)
		{
			Rarity = p1.Rarity;
		}
		if (p1.ActorSign != ActorSign.ActorSign_Unknow)
		{
			ActorSign = p1.ActorSign;
		}
		if (p1.Career != CareerType.CareerType_Swordsman)
		{
			Career = p1.Career;
		}
		if (p1.BloodFrameType != BloodFrameType.BloodFrameType_Normal)
		{
			BloodFrameType = p1.BloodFrameType;
		}
		if (p1.Gender != ActorGender.ActorGender_unknow)
		{
			Gender = p1.Gender;
		}
		if (p1.Ethnic != EthnicType.EthnicType_Human)
		{
			Ethnic = p1.Ethnic;
		}
		if (Clique_ == CommonFields.DefaultCliqueTypes)
		{
			Clique_ = CommonFields.TempCliqueTypes;
			Clique_.Add(p1.Clique_);
			if (Clique_.Count != 0)
			{
				CommonFields.TempCliqueTypes = new RepeatedField<CliqueType>();
			}
			else
			{
				Clique_ = CommonFields.DefaultCliqueTypes;
			}
		}
		else
		{
			Clique_.Add(p1.Clique_);
		}
		if (p1.MoveType != MoveType.MoveType_Fly)
		{
			MoveType = p1.MoveType;
		}
		if (p1.InitActionValue != 0)
		{
			InitActionValue = p1.InitActionValue;
		}
		if (p1.IsGiantism)
		{
			IsGiantism = p1.IsGiantism;
		}
		if (p1.DefaultBtName.Length != 0)
		{
			DefaultBtName = p1.DefaultBtName;
		}
		if (p1.DefaultFeat != 0)
		{
			DefaultFeat = p1.DefaultFeat;
		}
		if (p1.DefaultOugiSkillId != 0)
		{
			DefaultOugiSkillId = p1.DefaultOugiSkillId;
		}
		if (StarSkillIdList_ == CommonFields.DefaultInts)
		{
			StarSkillIdList_ = CommonFields.TempInts;
			StarSkillIdList_.Add(p1.StarSkillIdList_);
			if (StarSkillIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StarSkillIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StarSkillIdList_.Add(p1.StarSkillIdList_);
		}
		if (InherentBufIds_ == CommonFields.DefaultInts)
		{
			InherentBufIds_ = CommonFields.TempInts;
			InherentBufIds_.Add(p1.InherentBufIds_);
			if (InherentBufIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InherentBufIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InherentBufIds_.Add(p1.InherentBufIds_);
		}
		if (p1.InitNormalSkillId != 0)
		{
			InitNormalSkillId = p1.InitNormalSkillId;
		}
		if (InitSkillIdList_ == CommonFields.DefaultInts)
		{
			InitSkillIdList_ = CommonFields.TempInts;
			InitSkillIdList_.Add(p1.InitSkillIdList_);
			if (InitSkillIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InitSkillIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InitSkillIdList_.Add(p1.InitSkillIdList_);
		}
		if (InitPassiveSkillIdList_ == CommonFields.DefaultInts)
		{
			InitPassiveSkillIdList_ = CommonFields.TempInts;
			InitPassiveSkillIdList_.Add(p1.InitPassiveSkillIdList_);
			if (InitPassiveSkillIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InitPassiveSkillIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InitPassiveSkillIdList_.Add(p1.InitPassiveSkillIdList_);
		}
		if (PropertiesTemplateGroupIds_ == CommonFields.DefaultInts)
		{
			PropertiesTemplateGroupIds_ = CommonFields.TempInts;
			PropertiesTemplateGroupIds_.Add(p1.PropertiesTemplateGroupIds_);
			if (PropertiesTemplateGroupIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PropertiesTemplateGroupIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PropertiesTemplateGroupIds_.Add(p1.PropertiesTemplateGroupIds_);
		}
		if (p1.InitStar != 0)
		{
			InitStar = p1.InitStar;
		}
		if (p1.DefaultWeaponGrade != 0)
		{
			DefaultWeaponGrade = p1.DefaultWeaponGrade;
		}
		if (p1.ShieldId != 0)
		{
			ShieldId = p1.ShieldId;
		}
		if (p1.CharacterShowId != 0)
		{
			CharacterShowId = p1.CharacterShowId;
		}
		if (SummonOverrideShowIds_ == CommonFields.DefaultSummonOverrideShowInfos)
		{
			SummonOverrideShowIds_ = CommonFields.TempSummonOverrideShowInfos;
			SummonOverrideShowIds_.Add(p1.SummonOverrideShowIds_);
			if (SummonOverrideShowIds_.Count != 0)
			{
				CommonFields.TempSummonOverrideShowInfos = new RepeatedField<SummonOverrideShowInfo>();
			}
			else
			{
				SummonOverrideShowIds_ = CommonFields.DefaultSummonOverrideShowInfos;
			}
		}
		else
		{
			SummonOverrideShowIds_.Add(p1.SummonOverrideShowIds_);
		}
		if (p1.CannotHitBack)
		{
			CannotHitBack = p1.CannotHitBack;
		}
		if (p1.CannotRotate)
		{
			CannotRotate = p1.CannotRotate;
		}
		if (p1.GodDemonSlotInfoID != 0)
		{
			GodDemonSlotInfoID = p1.GodDemonSlotInfoID;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.CharacterDescStrKey.Length != 0)
		{
			CharacterDescStrKey = p1.CharacterDescStrKey;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 40u:
				ActorSign_ = (ActorSign)p1.ReadEnum();
				break;
			case 48u:
				Career_ = (CareerType)p1.ReadEnum();
				break;
			case 56u:
				BloodFrameType_ = (BloodFrameType)p1.ReadEnum();
				break;
			case 64u:
				Gender_ = (ActorGender)p1.ReadEnum();
				break;
			case 72u:
				Ethnic_ = (EthnicType)p1.ReadEnum();
				break;
			case 80u:
			case 82u:
				if (Clique_ == CommonFields.DefaultCliqueTypes)
				{
					Clique_ = CommonFields.TempCliqueTypes;
					Clique_.AddEntriesFrom(p1, _repeated_Clique_codec);
					if (Clique_.Count != 0)
					{
						CommonFields.TempCliqueTypes = new RepeatedField<CliqueType>();
					}
					else
					{
						Clique_ = CommonFields.DefaultCliqueTypes;
					}
				}
				else
				{
					Clique_.AddEntriesFrom(p1, _repeated_Clique_codec);
				}
				break;
			case 88u:
				MoveType_ = (MoveType)p1.ReadEnum();
				break;
			case 96u:
				InitActionValue = p1.ReadInt32();
				break;
			case 104u:
				IsGiantism = p1.ReadBool();
				break;
			case 114u:
				DefaultBtName = string.Intern(p1.ReadString());
				break;
			case 120u:
				DefaultFeat = p1.ReadInt32();
				break;
			case 128u:
				DefaultOugiSkillId = p1.ReadInt32();
				break;
			case 136u:
			case 138u:
				if (StarSkillIdList_ == CommonFields.DefaultInts)
				{
					StarSkillIdList_ = CommonFields.TempInts;
					StarSkillIdList_.AddEntriesFrom(p1, _repeated_StarSkillIdList_codec);
					if (StarSkillIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StarSkillIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StarSkillIdList_.AddEntriesFrom(p1, _repeated_StarSkillIdList_codec);
				}
				break;
			case 144u:
			case 146u:
				if (InherentBufIds_ == CommonFields.DefaultInts)
				{
					InherentBufIds_ = CommonFields.TempInts;
					InherentBufIds_.AddEntriesFrom(p1, _repeated_InherentBufIds_codec);
					if (InherentBufIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InherentBufIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InherentBufIds_.AddEntriesFrom(p1, _repeated_InherentBufIds_codec);
				}
				break;
			case 152u:
				InitNormalSkillId = p1.ReadInt32();
				break;
			case 160u:
			case 162u:
				if (InitSkillIdList_ == CommonFields.DefaultInts)
				{
					InitSkillIdList_ = CommonFields.TempInts;
					InitSkillIdList_.AddEntriesFrom(p1, _repeated_InitSkillIdList_codec);
					if (InitSkillIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InitSkillIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InitSkillIdList_.AddEntriesFrom(p1, _repeated_InitSkillIdList_codec);
				}
				break;
			case 168u:
			case 170u:
				if (InitPassiveSkillIdList_ == CommonFields.DefaultInts)
				{
					InitPassiveSkillIdList_ = CommonFields.TempInts;
					InitPassiveSkillIdList_.AddEntriesFrom(p1, _repeated_InitPassiveSkillIdList_codec);
					if (InitPassiveSkillIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InitPassiveSkillIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InitPassiveSkillIdList_.AddEntriesFrom(p1, _repeated_InitPassiveSkillIdList_codec);
				}
				break;
			case 176u:
			case 178u:
				if (PropertiesTemplateGroupIds_ == CommonFields.DefaultInts)
				{
					PropertiesTemplateGroupIds_ = CommonFields.TempInts;
					PropertiesTemplateGroupIds_.AddEntriesFrom(p1, _repeated_PropertiesTemplateGroupIds_codec);
					if (PropertiesTemplateGroupIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PropertiesTemplateGroupIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PropertiesTemplateGroupIds_.AddEntriesFrom(p1, _repeated_PropertiesTemplateGroupIds_codec);
				}
				break;
			case 184u:
				InitStar = p1.ReadInt32();
				break;
			case 192u:
				DefaultWeaponGrade = p1.ReadInt32();
				break;
			case 200u:
				ShieldId = p1.ReadInt32();
				break;
			case 208u:
				CharacterShowId = p1.ReadInt32();
				break;
			case 218u:
				if (SummonOverrideShowIds_ == CommonFields.DefaultSummonOverrideShowInfos)
				{
					SummonOverrideShowIds_ = CommonFields.TempSummonOverrideShowInfos;
					SummonOverrideShowIds_.AddEntriesFrom(p1, _repeated_SummonOverrideShowIds_codec);
					if (SummonOverrideShowIds_.Count != 0)
					{
						CommonFields.TempSummonOverrideShowInfos = new RepeatedField<SummonOverrideShowInfo>();
					}
					else
					{
						SummonOverrideShowIds_ = CommonFields.DefaultSummonOverrideShowInfos;
					}
				}
				else
				{
					SummonOverrideShowIds_.AddEntriesFrom(p1, _repeated_SummonOverrideShowIds_codec);
				}
				break;
			case 224u:
				CannotHitBack = p1.ReadBool();
				break;
			case 232u:
				CannotRotate = p1.ReadBool();
				break;
			case 240u:
				GodDemonSlotInfoID = p1.ReadInt32();
				break;
			case 250u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 258u:
				CharacterDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}

	public ConfigDataCharacterShowInfo GetCharacterShowInfo(int p1 = 0)
	{
		if (p1 == 0)
		{
			p1 = CharacterShowId;
		}
		return ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p1);
	}

	public string GetCharacterHeadIconPath(int p1 = 0)
	{
		ConfigDataCharacterShowInfo characterShowInfo = GetCharacterShowInfo(p1);
		if (characterShowInfo == null)
		{
			return string.Empty;
		}
		return characterShowInfo.Head;
	}

	public string GetCharacterCircleHeadIconPath(int p1 = 0)
	{
		ConfigDataCharacterShowInfo characterShowInfo = GetCharacterShowInfo(p1);
		if (characterShowInfo == null)
		{
			return string.Empty;
		}
		return characterShowInfo.CircleHead;
	}

	public string GetCharacterNameImgPath(int p1 = 0)
	{
		ConfigDataCharacterShowInfo characterShowInfo = GetCharacterShowInfo(p1);
		if (characterShowInfo == null)
		{
			return string.Empty;
		}
		return characterShowInfo.NameImgPrefab;
	}

	public string GetSmallHeadRarityPath(int p1 = 0)
	{
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)Rarity);
		if (configDataRarityInfo == null)
		{
			return string.Empty;
		}
		return configDataRarityInfo.HeroCircleBg;
	}
}
