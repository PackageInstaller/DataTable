using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterShowInfo : IMessage<ConfigDataCharacterShowInfo>, IMessage, IEquatable<ConfigDataCharacterShowInfo>, IDeepCloneable<ConfigDataCharacterShowInfo>
{
	private static readonly MessageParser<ConfigDataCharacterShowInfo> _parser = new MessageParser<ConfigDataCharacterShowInfo>(() => new ConfigDataCharacterShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WorldMapAngleFieldNumber = 3;

	private int WorldMapAngle_;

	public const int WorldMapSclaeFieldNumber = 4;

	private int WorldMapSclae_;

	public const int OwnerCharIdFieldNumber = 5;

	private int OwnerCharId_;

	public const int SkinIdFieldNumber = 6;

	private int SkinId_;

	public const int HeadFieldNumber = 7;

	private string Head_ = "";

	public const int CircleHeadFieldNumber = 8;

	private string CircleHead_ = "";

	public const int SpineFieldNumber = 9;

	private string Spine_ = "";

	public const int SpineNHXFieldNumber = 10;

	private string SpineNHX_ = "";

	public const int SpineInvertedFieldNumber = 11;

	private int SpineInverted_;

	public const int EyesImageFieldNumber = 12;

	private string EyesImage_ = "";

	public const int NameImgPrefabFieldNumber = 13;

	private string NameImgPrefab_ = "";

	public const int ResPathFieldNumber = 14;

	private string ResPath_ = "";

	public const int MotionSettingPathFieldNumber = 15;

	private string MotionSettingPath_ = "";

	public const int QuickFightAttkEffectFieldNumber = 16;

	private int QuickFightAttkEffect_;

	public const int WeaponShowTypeFieldNumber = 17;

	private int WeaponShowType_;

	public const int StaticWeaponOverrideGradeFieldNumber = 18;

	private int StaticWeaponOverrideGrade_;

	public const int WeaponResFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_WeaponRes_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> WeaponRes_ = CommonFields.DefaultInts;

	public const int TargetRadiusFieldNumber = 20;

	private float TargetRadius_;

	public const int MoveSpeedRatioFieldNumber = 21;

	private float MoveSpeedRatio_;

	public const int EfxScaleFieldNumber = 22;

	private float EfxScale_;

	public const int BodyTypeFieldNumber = 23;

	private CharBodyType BodyType_;

	public const int FootTypeFieldNumber = 24;

	private CharFootType FootType_;

	public const int ExtraTargetDistanceFieldNumber = 25;

	private int ExtraTargetDistance_;

	public const int StoryIdleFieldNumber = 26;

	private string StoryIdle_ = "";

	public const int PerfermanceIdFieldNumber = 27;

	private int PerfermanceId_;

	public const int BreakPerfermanceIdFieldNumber = 28;

	private int BreakPerfermanceId_;

	public const int ResultPerfermanceIdFieldNumber = 29;

	private int ResultPerfermanceId_;

	public const int GachaPerfermanceIdFieldNumber = 30;

	private int GachaPerfermanceId_;

	public const int VoicePerfermanceIdFieldNumber = 31;

	private int VoicePerfermanceId_;

	public const int HeroPaintingFieldNumber = 32;

	private string HeroPainting_ = "";

	public const int SelectAnnounceVoiceFieldNumber = 33;

	private string SelectAnnounceVoice_ = "";

	public const int DefaultSkillVoiceFieldNumber = 34;

	private string DefaultSkillVoice_ = "";

	public const int SpecifySkillVoiceListFieldNumber = 35;

	private static readonly FieldCodec<SpecifySkillVoiceInfo> _repeated_SpecifySkillVoiceList_codec = FieldCodec.ForMessage(282u, SpecifySkillVoiceInfo.Parser);

	private RepeatedField<SpecifySkillVoiceInfo> SpecifySkillVoiceList_ = CommonFields.DefaultSpecifySkillVoiceInfos;

	public const int DodgeVoiceFieldNumber = 36;

	private string DodgeVoice_ = "";

	public const int ChaseAttackVoiceFieldNumber = 37;

	private string ChaseAttackVoice_ = "";

	public const int DoubleAttackVoiceFieldNumber = 38;

	private string DoubleAttackVoice_ = "";

	public const int FastAttackVoiceFieldNumber = 39;

	private string FastAttackVoice_ = "";

	public const int DefaultFormationVoiceFieldNumber = 40;

	private string DefaultFormationVoice_ = "";

	public const int SpecifyFormationVoiceListFieldNumber = 41;

	private static readonly FieldCodec<SpecifyFormationVoiceInfo> _repeated_SpecifyFormationVoiceList_codec = FieldCodec.ForMessage(330u, SpecifyFormationVoiceInfo.Parser);

	private RepeatedField<SpecifyFormationVoiceInfo> SpecifyFormationVoiceList_ = CommonFields.DefaultSpecifyFormationVoiceInfos;

	public const int DeadVoiceFieldNumber = 42;

	private string DeadVoice_ = "";

	public const int DivineWeaponEffectListFieldNumber = 43;

	private static readonly FieldCodec<int> _repeated_DivineWeaponEffectList_codec = FieldCodec.ForInt32(346u);

	private RepeatedField<int> DivineWeaponEffectList_ = CommonFields.DefaultInts;

	public const int DivineWeaponEffectEnableFieldNumber = 44;

	private bool DivineWeaponEffectEnable_;

	public const int WishCardSpineScaleFieldNumber = 45;

	private int WishCardSpineScale_;

	public const int WishCardSpineBiasXFieldNumber = 46;

	private float WishCardSpineBiasX_;

	public const int WishCardSpineBiasYFieldNumber = 47;

	private float WishCardSpineBiasY_;

	public const int SkillPredictGridEffectFriendFieldNumber = 48;

	private int SkillPredictGridEffectFriend_;

	public const int SkillPredictGridEffectEnemyFieldNumber = 49;

	private int SkillPredictGridEffectEnemy_;

	public const int VideoIdFieldNumber = 50;

	private int VideoId_;

	public const int CharacterIDInDoorFieldNumber = 51;

	private int CharacterIDInDoor_;

	public const int NamePingYingStrKeyFieldNumber = 52;

	private string NamePingYingStrKey_ = "";

	public const int CVNameStrKeyFieldNumber = 53;

	private string CVNameStrKey_ = "";

	public const int HeroPoetryStrKeyFieldNumber = 54;

	private string HeroPoetryStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterShowInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int WorldMapAngle
	{
		get
		{
			return WorldMapAngle_;
		}
		set
		{
			WorldMapAngle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WorldMapSclae
	{
		get
		{
			return WorldMapSclae_;
		}
		set
		{
			WorldMapSclae_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OwnerCharId
	{
		get
		{
			return OwnerCharId_;
		}
		set
		{
			OwnerCharId_ = value;
		}
	}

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
	public string Head
	{
		get
		{
			return Head_;
		}
		set
		{
			Head_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CircleHead
	{
		get
		{
			return CircleHead_;
		}
		set
		{
			CircleHead_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Spine
	{
		get
		{
			return Spine_;
		}
		set
		{
			Spine_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SpineNHX
	{
		get
		{
			return SpineNHX_;
		}
		set
		{
			SpineNHX_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SpineInverted
	{
		get
		{
			return SpineInverted_;
		}
		set
		{
			SpineInverted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EyesImage
	{
		get
		{
			return EyesImage_;
		}
		set
		{
			EyesImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameImgPrefab
	{
		get
		{
			return NameImgPrefab_;
		}
		set
		{
			NameImgPrefab_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ResPath
	{
		get
		{
			return ResPath_;
		}
		set
		{
			ResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MotionSettingPath
	{
		get
		{
			return MotionSettingPath_;
		}
		set
		{
			MotionSettingPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int QuickFightAttkEffect
	{
		get
		{
			return QuickFightAttkEffect_;
		}
		set
		{
			QuickFightAttkEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponShowType
	{
		get
		{
			return WeaponShowType_;
		}
		set
		{
			WeaponShowType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StaticWeaponOverrideGrade
	{
		get
		{
			return StaticWeaponOverrideGrade_;
		}
		set
		{
			StaticWeaponOverrideGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> WeaponRes => WeaponRes_;

	[DebuggerNonUserCode]
	public float TargetRadius
	{
		get
		{
			return TargetRadius_;
		}
		set
		{
			TargetRadius_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float MoveSpeedRatio
	{
		get
		{
			return MoveSpeedRatio_;
		}
		set
		{
			MoveSpeedRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float EfxScale
	{
		get
		{
			return EfxScale_;
		}
		set
		{
			EfxScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharBodyType BodyType
	{
		get
		{
			return BodyType_;
		}
		set
		{
			BodyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharFootType FootType
	{
		get
		{
			return FootType_;
		}
		set
		{
			FootType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraTargetDistance
	{
		get
		{
			return ExtraTargetDistance_;
		}
		set
		{
			ExtraTargetDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StoryIdle
	{
		get
		{
			return StoryIdle_;
		}
		set
		{
			StoryIdle_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int PerfermanceId
	{
		get
		{
			return PerfermanceId_;
		}
		set
		{
			PerfermanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BreakPerfermanceId
	{
		get
		{
			return BreakPerfermanceId_;
		}
		set
		{
			BreakPerfermanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ResultPerfermanceId
	{
		get
		{
			return ResultPerfermanceId_;
		}
		set
		{
			ResultPerfermanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GachaPerfermanceId
	{
		get
		{
			return GachaPerfermanceId_;
		}
		set
		{
			GachaPerfermanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VoicePerfermanceId
	{
		get
		{
			return VoicePerfermanceId_;
		}
		set
		{
			VoicePerfermanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HeroPainting
	{
		get
		{
			return HeroPainting_;
		}
		set
		{
			HeroPainting_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SelectAnnounceVoice
	{
		get
		{
			return SelectAnnounceVoice_;
		}
		set
		{
			SelectAnnounceVoice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DefaultSkillVoice
	{
		get
		{
			return DefaultSkillVoice_;
		}
		set
		{
			DefaultSkillVoice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SpecifySkillVoiceInfo> SpecifySkillVoiceList => SpecifySkillVoiceList_;

	[DebuggerNonUserCode]
	public string DodgeVoice
	{
		get
		{
			return DodgeVoice_;
		}
		set
		{
			DodgeVoice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ChaseAttackVoice
	{
		get
		{
			return ChaseAttackVoice_;
		}
		set
		{
			ChaseAttackVoice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DoubleAttackVoice
	{
		get
		{
			return DoubleAttackVoice_;
		}
		set
		{
			DoubleAttackVoice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FastAttackVoice
	{
		get
		{
			return FastAttackVoice_;
		}
		set
		{
			FastAttackVoice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DefaultFormationVoice
	{
		get
		{
			return DefaultFormationVoice_;
		}
		set
		{
			DefaultFormationVoice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SpecifyFormationVoiceInfo> SpecifyFormationVoiceList => SpecifyFormationVoiceList_;

	[DebuggerNonUserCode]
	public string DeadVoice
	{
		get
		{
			return DeadVoice_;
		}
		set
		{
			DeadVoice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DivineWeaponEffectList => DivineWeaponEffectList_;

	[DebuggerNonUserCode]
	public bool DivineWeaponEffectEnable
	{
		get
		{
			return DivineWeaponEffectEnable_;
		}
		set
		{
			DivineWeaponEffectEnable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WishCardSpineScale
	{
		get
		{
			return WishCardSpineScale_;
		}
		set
		{
			WishCardSpineScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float WishCardSpineBiasX
	{
		get
		{
			return WishCardSpineBiasX_;
		}
		set
		{
			WishCardSpineBiasX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float WishCardSpineBiasY
	{
		get
		{
			return WishCardSpineBiasY_;
		}
		set
		{
			WishCardSpineBiasY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillPredictGridEffectFriend
	{
		get
		{
			return SkillPredictGridEffectFriend_;
		}
		set
		{
			SkillPredictGridEffectFriend_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillPredictGridEffectEnemy
	{
		get
		{
			return SkillPredictGridEffectEnemy_;
		}
		set
		{
			SkillPredictGridEffectEnemy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VideoId
	{
		get
		{
			return VideoId_;
		}
		set
		{
			VideoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterIDInDoor
	{
		get
		{
			return CharacterIDInDoor_;
		}
		set
		{
			CharacterIDInDoor_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NamePingYingStrKey
	{
		get
		{
			return NamePingYingStrKey_;
		}
		set
		{
			NamePingYingStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string NamePingYing => ConfigDataUtils._0024Shb(NamePingYingStrKey);

	[DebuggerNonUserCode]
	public string CVNameStrKey
	{
		get
		{
			return CVNameStrKey_;
		}
		set
		{
			CVNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CVName => ConfigDataUtils._0024Shb(CVNameStrKey);

	[DebuggerNonUserCode]
	public string HeroPoetryStrKey
	{
		get
		{
			return HeroPoetryStrKey_;
		}
		set
		{
			HeroPoetryStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string HeroPoetry => ConfigDataUtils._0024Shb(HeroPoetryStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterShowInfo(ConfigDataCharacterShowInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		WorldMapAngle_ = p1.WorldMapAngle_;
		WorldMapSclae_ = p1.WorldMapSclae_;
		OwnerCharId_ = p1.OwnerCharId_;
		SkinId_ = p1.SkinId_;
		Head_ = p1.Head_;
		CircleHead_ = p1.CircleHead_;
		Spine_ = p1.Spine_;
		SpineNHX_ = p1.SpineNHX_;
		SpineInverted_ = p1.SpineInverted_;
		EyesImage_ = p1.EyesImage_;
		NameImgPrefab_ = p1.NameImgPrefab_;
		ResPath_ = p1.ResPath_;
		MotionSettingPath_ = p1.MotionSettingPath_;
		QuickFightAttkEffect_ = p1.QuickFightAttkEffect_;
		WeaponShowType_ = p1.WeaponShowType_;
		StaticWeaponOverrideGrade_ = p1.StaticWeaponOverrideGrade_;
		WeaponRes_ = p1.WeaponRes_.Clone();
		TargetRadius_ = p1.TargetRadius_;
		MoveSpeedRatio_ = p1.MoveSpeedRatio_;
		EfxScale_ = p1.EfxScale_;
		BodyType_ = p1.BodyType_;
		FootType_ = p1.FootType_;
		ExtraTargetDistance_ = p1.ExtraTargetDistance_;
		StoryIdle_ = p1.StoryIdle_;
		PerfermanceId_ = p1.PerfermanceId_;
		BreakPerfermanceId_ = p1.BreakPerfermanceId_;
		ResultPerfermanceId_ = p1.ResultPerfermanceId_;
		GachaPerfermanceId_ = p1.GachaPerfermanceId_;
		VoicePerfermanceId_ = p1.VoicePerfermanceId_;
		HeroPainting_ = p1.HeroPainting_;
		SelectAnnounceVoice_ = p1.SelectAnnounceVoice_;
		DefaultSkillVoice_ = p1.DefaultSkillVoice_;
		SpecifySkillVoiceList_ = p1.SpecifySkillVoiceList_.Clone();
		DodgeVoice_ = p1.DodgeVoice_;
		ChaseAttackVoice_ = p1.ChaseAttackVoice_;
		DoubleAttackVoice_ = p1.DoubleAttackVoice_;
		FastAttackVoice_ = p1.FastAttackVoice_;
		DefaultFormationVoice_ = p1.DefaultFormationVoice_;
		SpecifyFormationVoiceList_ = p1.SpecifyFormationVoiceList_.Clone();
		DeadVoice_ = p1.DeadVoice_;
		DivineWeaponEffectList_ = p1.DivineWeaponEffectList_.Clone();
		DivineWeaponEffectEnable_ = p1.DivineWeaponEffectEnable_;
		WishCardSpineScale_ = p1.WishCardSpineScale_;
		WishCardSpineBiasX_ = p1.WishCardSpineBiasX_;
		WishCardSpineBiasY_ = p1.WishCardSpineBiasY_;
		SkillPredictGridEffectFriend_ = p1.SkillPredictGridEffectFriend_;
		SkillPredictGridEffectEnemy_ = p1.SkillPredictGridEffectEnemy_;
		VideoId_ = p1.VideoId_;
		CharacterIDInDoor_ = p1.CharacterIDInDoor_;
		NamePingYingStrKey_ = p1.NamePingYingStrKey_;
		CVNameStrKey_ = p1.CVNameStrKey_;
		HeroPoetryStrKey_ = p1.HeroPoetryStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterShowInfo Clone()
	{
		return new ConfigDataCharacterShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterShowInfo p1)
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
		if (WorldMapAngle != p1.WorldMapAngle)
		{
			return false;
		}
		if (WorldMapSclae != p1.WorldMapSclae)
		{
			return false;
		}
		if (OwnerCharId != p1.OwnerCharId)
		{
			return false;
		}
		if (SkinId != p1.SkinId)
		{
			return false;
		}
		if (Head != p1.Head)
		{
			return false;
		}
		if (CircleHead != p1.CircleHead)
		{
			return false;
		}
		if (Spine != p1.Spine)
		{
			return false;
		}
		if (SpineNHX != p1.SpineNHX)
		{
			return false;
		}
		if (SpineInverted != p1.SpineInverted)
		{
			return false;
		}
		if (EyesImage != p1.EyesImage)
		{
			return false;
		}
		if (NameImgPrefab != p1.NameImgPrefab)
		{
			return false;
		}
		if (ResPath != p1.ResPath)
		{
			return false;
		}
		if (MotionSettingPath != p1.MotionSettingPath)
		{
			return false;
		}
		if (QuickFightAttkEffect != p1.QuickFightAttkEffect)
		{
			return false;
		}
		if (WeaponShowType != p1.WeaponShowType)
		{
			return false;
		}
		if (StaticWeaponOverrideGrade != p1.StaticWeaponOverrideGrade)
		{
			return false;
		}
		if (!WeaponRes_.Equals(p1.WeaponRes_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TargetRadius, p1.TargetRadius))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MoveSpeedRatio, p1.MoveSpeedRatio))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(EfxScale, p1.EfxScale))
		{
			return false;
		}
		if (BodyType != p1.BodyType)
		{
			return false;
		}
		if (FootType != p1.FootType)
		{
			return false;
		}
		if (ExtraTargetDistance != p1.ExtraTargetDistance)
		{
			return false;
		}
		if (StoryIdle != p1.StoryIdle)
		{
			return false;
		}
		if (PerfermanceId != p1.PerfermanceId)
		{
			return false;
		}
		if (BreakPerfermanceId != p1.BreakPerfermanceId)
		{
			return false;
		}
		if (ResultPerfermanceId != p1.ResultPerfermanceId)
		{
			return false;
		}
		if (GachaPerfermanceId != p1.GachaPerfermanceId)
		{
			return false;
		}
		if (VoicePerfermanceId != p1.VoicePerfermanceId)
		{
			return false;
		}
		if (HeroPainting != p1.HeroPainting)
		{
			return false;
		}
		if (SelectAnnounceVoice != p1.SelectAnnounceVoice)
		{
			return false;
		}
		if (DefaultSkillVoice != p1.DefaultSkillVoice)
		{
			return false;
		}
		if (!SpecifySkillVoiceList_.Equals(p1.SpecifySkillVoiceList_))
		{
			return false;
		}
		if (DodgeVoice != p1.DodgeVoice)
		{
			return false;
		}
		if (ChaseAttackVoice != p1.ChaseAttackVoice)
		{
			return false;
		}
		if (DoubleAttackVoice != p1.DoubleAttackVoice)
		{
			return false;
		}
		if (FastAttackVoice != p1.FastAttackVoice)
		{
			return false;
		}
		if (DefaultFormationVoice != p1.DefaultFormationVoice)
		{
			return false;
		}
		if (!SpecifyFormationVoiceList_.Equals(p1.SpecifyFormationVoiceList_))
		{
			return false;
		}
		if (DeadVoice != p1.DeadVoice)
		{
			return false;
		}
		if (!DivineWeaponEffectList_.Equals(p1.DivineWeaponEffectList_))
		{
			return false;
		}
		if (DivineWeaponEffectEnable != p1.DivineWeaponEffectEnable)
		{
			return false;
		}
		if (WishCardSpineScale != p1.WishCardSpineScale)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(WishCardSpineBiasX, p1.WishCardSpineBiasX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(WishCardSpineBiasY, p1.WishCardSpineBiasY))
		{
			return false;
		}
		if (SkillPredictGridEffectFriend != p1.SkillPredictGridEffectFriend)
		{
			return false;
		}
		if (SkillPredictGridEffectEnemy != p1.SkillPredictGridEffectEnemy)
		{
			return false;
		}
		if (VideoId != p1.VideoId)
		{
			return false;
		}
		if (CharacterIDInDoor != p1.CharacterIDInDoor)
		{
			return false;
		}
		if (NamePingYingStrKey != p1.NamePingYingStrKey)
		{
			return false;
		}
		if (CVNameStrKey != p1.CVNameStrKey)
		{
			return false;
		}
		if (HeroPoetryStrKey != p1.HeroPoetryStrKey)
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
		if (WorldMapAngle != 0)
		{
			num ^= WorldMapAngle.GetHashCode();
		}
		if (WorldMapSclae != 0)
		{
			num ^= WorldMapSclae.GetHashCode();
		}
		if (OwnerCharId != 0)
		{
			num ^= OwnerCharId.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (Head.Length != 0)
		{
			num ^= Head.GetHashCode();
		}
		if (CircleHead.Length != 0)
		{
			num ^= CircleHead.GetHashCode();
		}
		if (Spine.Length != 0)
		{
			num ^= Spine.GetHashCode();
		}
		if (SpineNHX.Length != 0)
		{
			num ^= SpineNHX.GetHashCode();
		}
		if (SpineInverted != 0)
		{
			num ^= SpineInverted.GetHashCode();
		}
		if (EyesImage.Length != 0)
		{
			num ^= EyesImage.GetHashCode();
		}
		if (NameImgPrefab.Length != 0)
		{
			num ^= NameImgPrefab.GetHashCode();
		}
		if (ResPath.Length != 0)
		{
			num ^= ResPath.GetHashCode();
		}
		if (MotionSettingPath.Length != 0)
		{
			num ^= MotionSettingPath.GetHashCode();
		}
		if (QuickFightAttkEffect != 0)
		{
			num ^= QuickFightAttkEffect.GetHashCode();
		}
		if (WeaponShowType != 0)
		{
			num ^= WeaponShowType.GetHashCode();
		}
		if (StaticWeaponOverrideGrade != 0)
		{
			num ^= StaticWeaponOverrideGrade.GetHashCode();
		}
		num ^= WeaponRes_.GetHashCode();
		if (TargetRadius != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TargetRadius);
		}
		if (MoveSpeedRatio != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MoveSpeedRatio);
		}
		if (EfxScale != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(EfxScale);
		}
		if (BodyType != CharBodyType.CharBodyType_Light)
		{
			num ^= BodyType.GetHashCode();
		}
		if (FootType != CharFootType.CharFootType_Fabric)
		{
			num ^= FootType.GetHashCode();
		}
		if (ExtraTargetDistance != 0)
		{
			num ^= ExtraTargetDistance.GetHashCode();
		}
		if (StoryIdle.Length != 0)
		{
			num ^= StoryIdle.GetHashCode();
		}
		if (PerfermanceId != 0)
		{
			num ^= PerfermanceId.GetHashCode();
		}
		if (BreakPerfermanceId != 0)
		{
			num ^= BreakPerfermanceId.GetHashCode();
		}
		if (ResultPerfermanceId != 0)
		{
			num ^= ResultPerfermanceId.GetHashCode();
		}
		if (GachaPerfermanceId != 0)
		{
			num ^= GachaPerfermanceId.GetHashCode();
		}
		if (VoicePerfermanceId != 0)
		{
			num ^= VoicePerfermanceId.GetHashCode();
		}
		if (HeroPainting.Length != 0)
		{
			num ^= HeroPainting.GetHashCode();
		}
		if (SelectAnnounceVoice.Length != 0)
		{
			num ^= SelectAnnounceVoice.GetHashCode();
		}
		if (DefaultSkillVoice.Length != 0)
		{
			num ^= DefaultSkillVoice.GetHashCode();
		}
		num ^= SpecifySkillVoiceList_.GetHashCode();
		if (DodgeVoice.Length != 0)
		{
			num ^= DodgeVoice.GetHashCode();
		}
		if (ChaseAttackVoice.Length != 0)
		{
			num ^= ChaseAttackVoice.GetHashCode();
		}
		if (DoubleAttackVoice.Length != 0)
		{
			num ^= DoubleAttackVoice.GetHashCode();
		}
		if (FastAttackVoice.Length != 0)
		{
			num ^= FastAttackVoice.GetHashCode();
		}
		if (DefaultFormationVoice.Length != 0)
		{
			num ^= DefaultFormationVoice.GetHashCode();
		}
		num ^= SpecifyFormationVoiceList_.GetHashCode();
		if (DeadVoice.Length != 0)
		{
			num ^= DeadVoice.GetHashCode();
		}
		num ^= DivineWeaponEffectList_.GetHashCode();
		if (DivineWeaponEffectEnable)
		{
			num ^= DivineWeaponEffectEnable.GetHashCode();
		}
		if (WishCardSpineScale != 0)
		{
			num ^= WishCardSpineScale.GetHashCode();
		}
		if (WishCardSpineBiasX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(WishCardSpineBiasX);
		}
		if (WishCardSpineBiasY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(WishCardSpineBiasY);
		}
		if (SkillPredictGridEffectFriend != 0)
		{
			num ^= SkillPredictGridEffectFriend.GetHashCode();
		}
		if (SkillPredictGridEffectEnemy != 0)
		{
			num ^= SkillPredictGridEffectEnemy.GetHashCode();
		}
		if (VideoId != 0)
		{
			num ^= VideoId.GetHashCode();
		}
		if (CharacterIDInDoor != 0)
		{
			num ^= CharacterIDInDoor.GetHashCode();
		}
		if (NamePingYingStrKey.Length != 0)
		{
			num ^= NamePingYingStrKey.GetHashCode();
		}
		if (CVNameStrKey.Length != 0)
		{
			num ^= CVNameStrKey.GetHashCode();
		}
		if (HeroPoetryStrKey.Length != 0)
		{
			num ^= HeroPoetryStrKey.GetHashCode();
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
		if (WorldMapAngle != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(WorldMapAngle);
		}
		if (WorldMapSclae != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(WorldMapSclae);
		}
		if (OwnerCharId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(OwnerCharId);
		}
		if (SkinId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SkinId);
		}
		if (Head.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(Head);
		}
		if (CircleHead.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(CircleHead);
		}
		if (Spine.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(Spine);
		}
		if (SpineNHX.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(SpineNHX);
		}
		if (SpineInverted != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SpineInverted);
		}
		if (EyesImage.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(EyesImage);
		}
		if (NameImgPrefab.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameImgPrefab);
		}
		if (ResPath.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(ResPath);
		}
		if (MotionSettingPath.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(MotionSettingPath);
		}
		if (QuickFightAttkEffect != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(QuickFightAttkEffect);
		}
		if (WeaponShowType != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(WeaponShowType);
		}
		if (StaticWeaponOverrideGrade != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(StaticWeaponOverrideGrade);
		}
		WeaponRes_.WriteTo(p1, _repeated_WeaponRes_codec);
		if (TargetRadius != 0f)
		{
			p1.WriteRawTag(165, 1);
			p1.WriteFloat(TargetRadius);
		}
		if (MoveSpeedRatio != 0f)
		{
			p1.WriteRawTag(173, 1);
			p1.WriteFloat(MoveSpeedRatio);
		}
		if (EfxScale != 0f)
		{
			p1.WriteRawTag(181, 1);
			p1.WriteFloat(EfxScale);
		}
		if (BodyType != CharBodyType.CharBodyType_Light)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteEnum((int)BodyType);
		}
		if (FootType != CharFootType.CharFootType_Fabric)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteEnum((int)FootType);
		}
		if (ExtraTargetDistance != 0)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteInt32(ExtraTargetDistance);
		}
		if (StoryIdle.Length != 0)
		{
			p1.WriteRawTag(210, 1);
			p1.WriteString(StoryIdle);
		}
		if (PerfermanceId != 0)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteInt32(PerfermanceId);
		}
		if (BreakPerfermanceId != 0)
		{
			p1.WriteRawTag(224, 1);
			p1.WriteInt32(BreakPerfermanceId);
		}
		if (ResultPerfermanceId != 0)
		{
			p1.WriteRawTag(232, 1);
			p1.WriteInt32(ResultPerfermanceId);
		}
		if (GachaPerfermanceId != 0)
		{
			p1.WriteRawTag(240, 1);
			p1.WriteInt32(GachaPerfermanceId);
		}
		if (VoicePerfermanceId != 0)
		{
			p1.WriteRawTag(248, 1);
			p1.WriteInt32(VoicePerfermanceId);
		}
		if (HeroPainting.Length != 0)
		{
			p1.WriteRawTag(130, 2);
			p1.WriteString(HeroPainting);
		}
		if (SelectAnnounceVoice.Length != 0)
		{
			p1.WriteRawTag(138, 2);
			p1.WriteString(SelectAnnounceVoice);
		}
		if (DefaultSkillVoice.Length != 0)
		{
			p1.WriteRawTag(146, 2);
			p1.WriteString(DefaultSkillVoice);
		}
		SpecifySkillVoiceList_.WriteTo(p1, _repeated_SpecifySkillVoiceList_codec);
		if (DodgeVoice.Length != 0)
		{
			p1.WriteRawTag(162, 2);
			p1.WriteString(DodgeVoice);
		}
		if (ChaseAttackVoice.Length != 0)
		{
			p1.WriteRawTag(170, 2);
			p1.WriteString(ChaseAttackVoice);
		}
		if (DoubleAttackVoice.Length != 0)
		{
			p1.WriteRawTag(178, 2);
			p1.WriteString(DoubleAttackVoice);
		}
		if (FastAttackVoice.Length != 0)
		{
			p1.WriteRawTag(186, 2);
			p1.WriteString(FastAttackVoice);
		}
		if (DefaultFormationVoice.Length != 0)
		{
			p1.WriteRawTag(194, 2);
			p1.WriteString(DefaultFormationVoice);
		}
		SpecifyFormationVoiceList_.WriteTo(p1, _repeated_SpecifyFormationVoiceList_codec);
		if (DeadVoice.Length != 0)
		{
			p1.WriteRawTag(210, 2);
			p1.WriteString(DeadVoice);
		}
		DivineWeaponEffectList_.WriteTo(p1, _repeated_DivineWeaponEffectList_codec);
		if (DivineWeaponEffectEnable)
		{
			p1.WriteRawTag(224, 2);
			p1.WriteBool(DivineWeaponEffectEnable);
		}
		if (WishCardSpineScale != 0)
		{
			p1.WriteRawTag(232, 2);
			p1.WriteInt32(WishCardSpineScale);
		}
		if (WishCardSpineBiasX != 0f)
		{
			p1.WriteRawTag(245, 2);
			p1.WriteFloat(WishCardSpineBiasX);
		}
		if (WishCardSpineBiasY != 0f)
		{
			p1.WriteRawTag(253, 2);
			p1.WriteFloat(WishCardSpineBiasY);
		}
		if (SkillPredictGridEffectFriend != 0)
		{
			p1.WriteRawTag(128, 3);
			p1.WriteInt32(SkillPredictGridEffectFriend);
		}
		if (SkillPredictGridEffectEnemy != 0)
		{
			p1.WriteRawTag(136, 3);
			p1.WriteInt32(SkillPredictGridEffectEnemy);
		}
		if (VideoId != 0)
		{
			p1.WriteRawTag(144, 3);
			p1.WriteInt32(VideoId);
		}
		if (CharacterIDInDoor != 0)
		{
			p1.WriteRawTag(152, 3);
			p1.WriteInt32(CharacterIDInDoor);
		}
		if (NamePingYingStrKey.Length != 0)
		{
			p1.WriteRawTag(162, 3);
			p1.WriteString(NamePingYingStrKey);
		}
		if (CVNameStrKey.Length != 0)
		{
			p1.WriteRawTag(170, 3);
			p1.WriteString(CVNameStrKey);
		}
		if (HeroPoetryStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 3);
			p1.WriteString(HeroPoetryStrKey);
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
		if (WorldMapAngle != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldMapAngle);
		}
		if (WorldMapSclae != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldMapSclae);
		}
		if (OwnerCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnerCharId);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (Head.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Head);
		}
		if (CircleHead.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CircleHead);
		}
		if (Spine.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Spine);
		}
		if (SpineNHX.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SpineNHX);
		}
		if (SpineInverted != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpineInverted);
		}
		if (EyesImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EyesImage);
		}
		if (NameImgPrefab.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameImgPrefab);
		}
		if (ResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResPath);
		}
		if (MotionSettingPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MotionSettingPath);
		}
		if (QuickFightAttkEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(QuickFightAttkEffect);
		}
		if (WeaponShowType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(WeaponShowType);
		}
		if (StaticWeaponOverrideGrade != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(StaticWeaponOverrideGrade);
		}
		num += WeaponRes_.CalculateSize(_repeated_WeaponRes_codec);
		if (TargetRadius != 0f)
		{
			num += 6;
		}
		if (MoveSpeedRatio != 0f)
		{
			num += 6;
		}
		if (EfxScale != 0f)
		{
			num += 6;
		}
		if (BodyType != CharBodyType.CharBodyType_Light)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)BodyType);
		}
		if (FootType != CharFootType.CharFootType_Fabric)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)FootType);
		}
		if (ExtraTargetDistance != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ExtraTargetDistance);
		}
		if (StoryIdle.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(StoryIdle);
		}
		if (PerfermanceId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PerfermanceId);
		}
		if (BreakPerfermanceId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BreakPerfermanceId);
		}
		if (ResultPerfermanceId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ResultPerfermanceId);
		}
		if (GachaPerfermanceId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GachaPerfermanceId);
		}
		if (VoicePerfermanceId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(VoicePerfermanceId);
		}
		if (HeroPainting.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HeroPainting);
		}
		if (SelectAnnounceVoice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SelectAnnounceVoice);
		}
		if (DefaultSkillVoice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DefaultSkillVoice);
		}
		num += SpecifySkillVoiceList_.CalculateSize(_repeated_SpecifySkillVoiceList_codec);
		if (DodgeVoice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DodgeVoice);
		}
		if (ChaseAttackVoice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ChaseAttackVoice);
		}
		if (DoubleAttackVoice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DoubleAttackVoice);
		}
		if (FastAttackVoice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FastAttackVoice);
		}
		if (DefaultFormationVoice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DefaultFormationVoice);
		}
		num += SpecifyFormationVoiceList_.CalculateSize(_repeated_SpecifyFormationVoiceList_codec);
		if (DeadVoice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DeadVoice);
		}
		num += DivineWeaponEffectList_.CalculateSize(_repeated_DivineWeaponEffectList_codec);
		if (DivineWeaponEffectEnable)
		{
			num += 3;
		}
		if (WishCardSpineScale != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(WishCardSpineScale);
		}
		if (WishCardSpineBiasX != 0f)
		{
			num += 6;
		}
		if (WishCardSpineBiasY != 0f)
		{
			num += 6;
		}
		if (SkillPredictGridEffectFriend != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkillPredictGridEffectFriend);
		}
		if (SkillPredictGridEffectEnemy != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkillPredictGridEffectEnemy);
		}
		if (VideoId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(VideoId);
		}
		if (CharacterIDInDoor != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharacterIDInDoor);
		}
		if (NamePingYingStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NamePingYingStrKey);
		}
		if (CVNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CVNameStrKey);
		}
		if (HeroPoetryStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HeroPoetryStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterShowInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.WorldMapAngle != 0)
		{
			WorldMapAngle = p1.WorldMapAngle;
		}
		if (p1.WorldMapSclae != 0)
		{
			WorldMapSclae = p1.WorldMapSclae;
		}
		if (p1.OwnerCharId != 0)
		{
			OwnerCharId = p1.OwnerCharId;
		}
		if (p1.SkinId != 0)
		{
			SkinId = p1.SkinId;
		}
		if (p1.Head.Length != 0)
		{
			Head = p1.Head;
		}
		if (p1.CircleHead.Length != 0)
		{
			CircleHead = p1.CircleHead;
		}
		if (p1.Spine.Length != 0)
		{
			Spine = p1.Spine;
		}
		if (p1.SpineNHX.Length != 0)
		{
			SpineNHX = p1.SpineNHX;
		}
		if (p1.SpineInverted != 0)
		{
			SpineInverted = p1.SpineInverted;
		}
		if (p1.EyesImage.Length != 0)
		{
			EyesImage = p1.EyesImage;
		}
		if (p1.NameImgPrefab.Length != 0)
		{
			NameImgPrefab = p1.NameImgPrefab;
		}
		if (p1.ResPath.Length != 0)
		{
			ResPath = p1.ResPath;
		}
		if (p1.MotionSettingPath.Length != 0)
		{
			MotionSettingPath = p1.MotionSettingPath;
		}
		if (p1.QuickFightAttkEffect != 0)
		{
			QuickFightAttkEffect = p1.QuickFightAttkEffect;
		}
		if (p1.WeaponShowType != 0)
		{
			WeaponShowType = p1.WeaponShowType;
		}
		if (p1.StaticWeaponOverrideGrade != 0)
		{
			StaticWeaponOverrideGrade = p1.StaticWeaponOverrideGrade;
		}
		if (WeaponRes_ == CommonFields.DefaultInts)
		{
			WeaponRes_ = CommonFields.TempInts;
			WeaponRes_.Add(p1.WeaponRes_);
			if (WeaponRes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WeaponRes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WeaponRes_.Add(p1.WeaponRes_);
		}
		if (p1.TargetRadius != 0f)
		{
			TargetRadius = p1.TargetRadius;
		}
		if (p1.MoveSpeedRatio != 0f)
		{
			MoveSpeedRatio = p1.MoveSpeedRatio;
		}
		if (p1.EfxScale != 0f)
		{
			EfxScale = p1.EfxScale;
		}
		if (p1.BodyType != CharBodyType.CharBodyType_Light)
		{
			BodyType = p1.BodyType;
		}
		if (p1.FootType != CharFootType.CharFootType_Fabric)
		{
			FootType = p1.FootType;
		}
		if (p1.ExtraTargetDistance != 0)
		{
			ExtraTargetDistance = p1.ExtraTargetDistance;
		}
		if (p1.StoryIdle.Length != 0)
		{
			StoryIdle = p1.StoryIdle;
		}
		if (p1.PerfermanceId != 0)
		{
			PerfermanceId = p1.PerfermanceId;
		}
		if (p1.BreakPerfermanceId != 0)
		{
			BreakPerfermanceId = p1.BreakPerfermanceId;
		}
		if (p1.ResultPerfermanceId != 0)
		{
			ResultPerfermanceId = p1.ResultPerfermanceId;
		}
		if (p1.GachaPerfermanceId != 0)
		{
			GachaPerfermanceId = p1.GachaPerfermanceId;
		}
		if (p1.VoicePerfermanceId != 0)
		{
			VoicePerfermanceId = p1.VoicePerfermanceId;
		}
		if (p1.HeroPainting.Length != 0)
		{
			HeroPainting = p1.HeroPainting;
		}
		if (p1.SelectAnnounceVoice.Length != 0)
		{
			SelectAnnounceVoice = p1.SelectAnnounceVoice;
		}
		if (p1.DefaultSkillVoice.Length != 0)
		{
			DefaultSkillVoice = p1.DefaultSkillVoice;
		}
		if (SpecifySkillVoiceList_ == CommonFields.DefaultSpecifySkillVoiceInfos)
		{
			SpecifySkillVoiceList_ = CommonFields.TempSpecifySkillVoiceInfos;
			SpecifySkillVoiceList_.Add(p1.SpecifySkillVoiceList_);
			if (SpecifySkillVoiceList_.Count != 0)
			{
				CommonFields.TempSpecifySkillVoiceInfos = new RepeatedField<SpecifySkillVoiceInfo>();
			}
			else
			{
				SpecifySkillVoiceList_ = CommonFields.DefaultSpecifySkillVoiceInfos;
			}
		}
		else
		{
			SpecifySkillVoiceList_.Add(p1.SpecifySkillVoiceList_);
		}
		if (p1.DodgeVoice.Length != 0)
		{
			DodgeVoice = p1.DodgeVoice;
		}
		if (p1.ChaseAttackVoice.Length != 0)
		{
			ChaseAttackVoice = p1.ChaseAttackVoice;
		}
		if (p1.DoubleAttackVoice.Length != 0)
		{
			DoubleAttackVoice = p1.DoubleAttackVoice;
		}
		if (p1.FastAttackVoice.Length != 0)
		{
			FastAttackVoice = p1.FastAttackVoice;
		}
		if (p1.DefaultFormationVoice.Length != 0)
		{
			DefaultFormationVoice = p1.DefaultFormationVoice;
		}
		if (SpecifyFormationVoiceList_ == CommonFields.DefaultSpecifyFormationVoiceInfos)
		{
			SpecifyFormationVoiceList_ = CommonFields.TempSpecifyFormationVoiceInfos;
			SpecifyFormationVoiceList_.Add(p1.SpecifyFormationVoiceList_);
			if (SpecifyFormationVoiceList_.Count != 0)
			{
				CommonFields.TempSpecifyFormationVoiceInfos = new RepeatedField<SpecifyFormationVoiceInfo>();
			}
			else
			{
				SpecifyFormationVoiceList_ = CommonFields.DefaultSpecifyFormationVoiceInfos;
			}
		}
		else
		{
			SpecifyFormationVoiceList_.Add(p1.SpecifyFormationVoiceList_);
		}
		if (p1.DeadVoice.Length != 0)
		{
			DeadVoice = p1.DeadVoice;
		}
		if (DivineWeaponEffectList_ == CommonFields.DefaultInts)
		{
			DivineWeaponEffectList_ = CommonFields.TempInts;
			DivineWeaponEffectList_.Add(p1.DivineWeaponEffectList_);
			if (DivineWeaponEffectList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DivineWeaponEffectList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DivineWeaponEffectList_.Add(p1.DivineWeaponEffectList_);
		}
		if (p1.DivineWeaponEffectEnable)
		{
			DivineWeaponEffectEnable = p1.DivineWeaponEffectEnable;
		}
		if (p1.WishCardSpineScale != 0)
		{
			WishCardSpineScale = p1.WishCardSpineScale;
		}
		if (p1.WishCardSpineBiasX != 0f)
		{
			WishCardSpineBiasX = p1.WishCardSpineBiasX;
		}
		if (p1.WishCardSpineBiasY != 0f)
		{
			WishCardSpineBiasY = p1.WishCardSpineBiasY;
		}
		if (p1.SkillPredictGridEffectFriend != 0)
		{
			SkillPredictGridEffectFriend = p1.SkillPredictGridEffectFriend;
		}
		if (p1.SkillPredictGridEffectEnemy != 0)
		{
			SkillPredictGridEffectEnemy = p1.SkillPredictGridEffectEnemy;
		}
		if (p1.VideoId != 0)
		{
			VideoId = p1.VideoId;
		}
		if (p1.CharacterIDInDoor != 0)
		{
			CharacterIDInDoor = p1.CharacterIDInDoor;
		}
		if (p1.NamePingYingStrKey.Length != 0)
		{
			NamePingYingStrKey = p1.NamePingYingStrKey;
		}
		if (p1.CVNameStrKey.Length != 0)
		{
			CVNameStrKey = p1.CVNameStrKey;
		}
		if (p1.HeroPoetryStrKey.Length != 0)
		{
			HeroPoetryStrKey = p1.HeroPoetryStrKey;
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
				WorldMapAngle = p1.ReadInt32();
				break;
			case 32u:
				WorldMapSclae = p1.ReadInt32();
				break;
			case 40u:
				OwnerCharId = p1.ReadInt32();
				break;
			case 48u:
				SkinId = p1.ReadInt32();
				break;
			case 58u:
				Head = string.Intern(p1.ReadString());
				break;
			case 66u:
				CircleHead = string.Intern(p1.ReadString());
				break;
			case 74u:
				Spine = string.Intern(p1.ReadString());
				break;
			case 82u:
				SpineNHX = string.Intern(p1.ReadString());
				break;
			case 88u:
				SpineInverted = p1.ReadInt32();
				break;
			case 98u:
				EyesImage = string.Intern(p1.ReadString());
				break;
			case 106u:
				NameImgPrefab = string.Intern(p1.ReadString());
				break;
			case 114u:
				ResPath = string.Intern(p1.ReadString());
				break;
			case 122u:
				MotionSettingPath = string.Intern(p1.ReadString());
				break;
			case 128u:
				QuickFightAttkEffect = p1.ReadInt32();
				break;
			case 136u:
				WeaponShowType = p1.ReadInt32();
				break;
			case 144u:
				StaticWeaponOverrideGrade = p1.ReadInt32();
				break;
			case 152u:
			case 154u:
				if (WeaponRes_ == CommonFields.DefaultInts)
				{
					WeaponRes_ = CommonFields.TempInts;
					WeaponRes_.AddEntriesFrom(p1, _repeated_WeaponRes_codec);
					if (WeaponRes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WeaponRes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WeaponRes_.AddEntriesFrom(p1, _repeated_WeaponRes_codec);
				}
				break;
			case 165u:
				TargetRadius = p1.ReadFloat();
				break;
			case 173u:
				MoveSpeedRatio = p1.ReadFloat();
				break;
			case 181u:
				EfxScale = p1.ReadFloat();
				break;
			case 184u:
				BodyType_ = (CharBodyType)p1.ReadEnum();
				break;
			case 192u:
				FootType_ = (CharFootType)p1.ReadEnum();
				break;
			case 200u:
				ExtraTargetDistance = p1.ReadInt32();
				break;
			case 210u:
				StoryIdle = string.Intern(p1.ReadString());
				break;
			case 216u:
				PerfermanceId = p1.ReadInt32();
				break;
			case 224u:
				BreakPerfermanceId = p1.ReadInt32();
				break;
			case 232u:
				ResultPerfermanceId = p1.ReadInt32();
				break;
			case 240u:
				GachaPerfermanceId = p1.ReadInt32();
				break;
			case 248u:
				VoicePerfermanceId = p1.ReadInt32();
				break;
			case 258u:
				HeroPainting = string.Intern(p1.ReadString());
				break;
			case 266u:
				SelectAnnounceVoice = string.Intern(p1.ReadString());
				break;
			case 274u:
				DefaultSkillVoice = string.Intern(p1.ReadString());
				break;
			case 282u:
				if (SpecifySkillVoiceList_ == CommonFields.DefaultSpecifySkillVoiceInfos)
				{
					SpecifySkillVoiceList_ = CommonFields.TempSpecifySkillVoiceInfos;
					SpecifySkillVoiceList_.AddEntriesFrom(p1, _repeated_SpecifySkillVoiceList_codec);
					if (SpecifySkillVoiceList_.Count != 0)
					{
						CommonFields.TempSpecifySkillVoiceInfos = new RepeatedField<SpecifySkillVoiceInfo>();
					}
					else
					{
						SpecifySkillVoiceList_ = CommonFields.DefaultSpecifySkillVoiceInfos;
					}
				}
				else
				{
					SpecifySkillVoiceList_.AddEntriesFrom(p1, _repeated_SpecifySkillVoiceList_codec);
				}
				break;
			case 290u:
				DodgeVoice = string.Intern(p1.ReadString());
				break;
			case 298u:
				ChaseAttackVoice = string.Intern(p1.ReadString());
				break;
			case 306u:
				DoubleAttackVoice = string.Intern(p1.ReadString());
				break;
			case 314u:
				FastAttackVoice = string.Intern(p1.ReadString());
				break;
			case 322u:
				DefaultFormationVoice = string.Intern(p1.ReadString());
				break;
			case 330u:
				if (SpecifyFormationVoiceList_ == CommonFields.DefaultSpecifyFormationVoiceInfos)
				{
					SpecifyFormationVoiceList_ = CommonFields.TempSpecifyFormationVoiceInfos;
					SpecifyFormationVoiceList_.AddEntriesFrom(p1, _repeated_SpecifyFormationVoiceList_codec);
					if (SpecifyFormationVoiceList_.Count != 0)
					{
						CommonFields.TempSpecifyFormationVoiceInfos = new RepeatedField<SpecifyFormationVoiceInfo>();
					}
					else
					{
						SpecifyFormationVoiceList_ = CommonFields.DefaultSpecifyFormationVoiceInfos;
					}
				}
				else
				{
					SpecifyFormationVoiceList_.AddEntriesFrom(p1, _repeated_SpecifyFormationVoiceList_codec);
				}
				break;
			case 338u:
				DeadVoice = string.Intern(p1.ReadString());
				break;
			case 344u:
			case 346u:
				if (DivineWeaponEffectList_ == CommonFields.DefaultInts)
				{
					DivineWeaponEffectList_ = CommonFields.TempInts;
					DivineWeaponEffectList_.AddEntriesFrom(p1, _repeated_DivineWeaponEffectList_codec);
					if (DivineWeaponEffectList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DivineWeaponEffectList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DivineWeaponEffectList_.AddEntriesFrom(p1, _repeated_DivineWeaponEffectList_codec);
				}
				break;
			case 352u:
				DivineWeaponEffectEnable = p1.ReadBool();
				break;
			case 360u:
				WishCardSpineScale = p1.ReadInt32();
				break;
			case 373u:
				WishCardSpineBiasX = p1.ReadFloat();
				break;
			case 381u:
				WishCardSpineBiasY = p1.ReadFloat();
				break;
			case 384u:
				SkillPredictGridEffectFriend = p1.ReadInt32();
				break;
			case 392u:
				SkillPredictGridEffectEnemy = p1.ReadInt32();
				break;
			case 400u:
				VideoId = p1.ReadInt32();
				break;
			case 408u:
				CharacterIDInDoor = p1.ReadInt32();
				break;
			case 418u:
				NamePingYingStrKey = string.Intern(p1.ReadString());
				break;
			case 426u:
				CVNameStrKey = string.Intern(p1.ReadString());
				break;
			case 434u:
				HeroPoetryStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}

	public int GetCharWeaponInfoId(int p1)
	{
		int result = 0;
		if (WeaponRes.Count > p1)
		{
			result = WeaponRes.get_Item(p1);
		}
		else if (WeaponRes.Count > 0)
		{
			result = WeaponRes.get_Item(0);
		}
		return result;
	}

	public string GetCharSimpleResourcePath()
	{
		return ResPath.Split('.')[0] + "_S.prefab";
	}
}
