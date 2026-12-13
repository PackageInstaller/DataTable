using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenMonsterRefinerInfo : IMessage<ConfigDataSouShenMonsterRefinerInfo>, IMessage, IEquatable<ConfigDataSouShenMonsterRefinerInfo>, IDeepCloneable<ConfigDataSouShenMonsterRefinerInfo>
{
	private static Dictionary<int, ConfigDataSouShenMonsterRefinerInfo> s_characterRefiners = new Dictionary<int, ConfigDataSouShenMonsterRefinerInfo>();

	private static readonly MessageParser<ConfigDataSouShenMonsterRefinerInfo> _parser = new MessageParser<ConfigDataSouShenMonsterRefinerInfo>(() => new ConfigDataSouShenMonsterRefinerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterIdFieldNumber = 3;

	private int CharacterId_;

	public const int NPCCharIdFieldNumber = 4;

	private int NPCCharId_;

	public const int NPCLevelFieldNumber = 5;

	private int NPCLevel_;

	public const int OverridePropertiesTemplateGroupIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_OverridePropertiesTemplateGroupIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> OverridePropertiesTemplateGroupIds_ = CommonFields.DefaultInts;

	public const int MonsterRefinerSpellCostFieldNumber = 7;

	private int MonsterRefinerSpellCost_;

	public const int SpellUseLimitFieldNumber = 8;

	private int SpellUseLimit_;

	public const int SpellCoolDownFieldNumber = 9;

	private int SpellCoolDown_;

	public const int InherentBufIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_InherentBufIds_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> InherentBufIds_ = CommonFields.DefaultInts;

	public const int TalentIdFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_TalentId_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> TalentId_ = CommonFields.DefaultInts;

	public const int InteractActionListFieldNumber = 12;

	private static readonly FieldCodec<string> _repeated_InteractActionList_codec = FieldCodec.ForString(98u);

	private RepeatedField<string> InteractActionList_ = CommonFields.DefaultStrings;

	public const int DefaultActionListFieldNumber = 13;

	private static readonly FieldCodec<string> _repeated_DefaultActionList_codec = FieldCodec.ForString(106u);

	private RepeatedField<string> DefaultActionList_ = CommonFields.DefaultStrings;

	public const int CharacterPlaceTypeFieldNumber = 14;

	private CharacterPlaceType CharacterPlaceType_;

	public const int SpellEffectsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_SpellEffects_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> SpellEffects_ = CommonFields.DefaultInts;

	public const int SepllIconFieldNumber = 16;

	private string SepllIcon_ = "";

	public const int InitTagFieldNumber = 17;

	private SouShenTag InitTag_;

	public const int NameStrKeyFieldNumber = 18;

	private string NameStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 19;

	private string DescriptionStrKey_ = "";

	public const int SpellEffectNameStrKeyFieldNumber = 20;

	private string SpellEffectNameStrKey_ = "";

	public const int SpellEffectDescStrKeyFieldNumber = 21;

	private string SpellEffectDescStrKey_ = "";

	public const int SpellEffectDescOutOfBattleStrKeyFieldNumber = 22;

	private string SpellEffectDescOutOfBattleStrKey_ = "";

	public const int RangeDescStrKeyFieldNumber = 23;

	private string RangeDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenMonsterRefinerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenMonsterRefinerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NPCCharId
	{
		get
		{
			return NPCCharId_;
		}
		set
		{
			NPCCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NPCLevel
	{
		get
		{
			return NPCLevel_;
		}
		set
		{
			NPCLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OverridePropertiesTemplateGroupIds => OverridePropertiesTemplateGroupIds_;

	[DebuggerNonUserCode]
	public int MonsterRefinerSpellCost
	{
		get
		{
			return MonsterRefinerSpellCost_;
		}
		set
		{
			MonsterRefinerSpellCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpellUseLimit
	{
		get
		{
			return SpellUseLimit_;
		}
		set
		{
			SpellUseLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpellCoolDown
	{
		get
		{
			return SpellCoolDown_;
		}
		set
		{
			SpellCoolDown_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> InherentBufIds => InherentBufIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TalentId => TalentId_;

	[DebuggerNonUserCode]
	public RepeatedField<string> InteractActionList => InteractActionList_;

	[DebuggerNonUserCode]
	public RepeatedField<string> DefaultActionList => DefaultActionList_;

	[DebuggerNonUserCode]
	public CharacterPlaceType CharacterPlaceType
	{
		get
		{
			return CharacterPlaceType_;
		}
		set
		{
			CharacterPlaceType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SpellEffects => SpellEffects_;

	[DebuggerNonUserCode]
	public string SepllIcon
	{
		get
		{
			return SepllIcon_;
		}
		set
		{
			SepllIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public SouShenTag InitTag
	{
		get
		{
			return InitTag_;
		}
		set
		{
			InitTag_ = value;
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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024kGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public string SpellEffectNameStrKey
	{
		get
		{
			return SpellEffectNameStrKey_;
		}
		set
		{
			SpellEffectNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SpellEffectName => ConfigDataUtils._0024kGb(SpellEffectNameStrKey);

	[DebuggerNonUserCode]
	public string SpellEffectDescStrKey
	{
		get
		{
			return SpellEffectDescStrKey_;
		}
		set
		{
			SpellEffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SpellEffectDesc => ConfigDataUtils._0024kGb(SpellEffectDescStrKey);

	[DebuggerNonUserCode]
	public string SpellEffectDescOutOfBattleStrKey
	{
		get
		{
			return SpellEffectDescOutOfBattleStrKey_;
		}
		set
		{
			SpellEffectDescOutOfBattleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SpellEffectDescOutOfBattle => ConfigDataUtils._0024kGb(SpellEffectDescOutOfBattleStrKey);

	[DebuggerNonUserCode]
	public string RangeDescStrKey
	{
		get
		{
			return RangeDescStrKey_;
		}
		set
		{
			RangeDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RangeDesc => ConfigDataUtils._0024kGb(RangeDescStrKey);

	public static void RegistCharacterRefiner(ConfigDataSouShenMonsterRefinerInfo _1)
	{
		s_characterRefiners.set_Item(_1.CharacterId, _1);
	}

	public static ConfigDataSouShenMonsterRefinerInfo GetCharRefinerByCharId(int _1)
	{
		ConfigDataSouShenMonsterRefinerInfo value = null;
		if (!s_characterRefiners.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public static IEnumerable<int> GetCharRefinerAll()
	{
		return s_characterRefiners.Keys;
	}

	public static void ClearConfigDataCacheForGM()
	{
		s_characterRefiners.Clear();
	}

	public int GetCharacterId()
	{
		if (CharacterId > 0)
		{
			return CharacterId;
		}
		return NPCCharId;
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterRefinerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterRefinerInfo(ConfigDataSouShenMonsterRefinerInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharacterId_ = _1.CharacterId_;
		NPCCharId_ = _1.NPCCharId_;
		NPCLevel_ = _1.NPCLevel_;
		OverridePropertiesTemplateGroupIds_ = _1.OverridePropertiesTemplateGroupIds_.Clone();
		MonsterRefinerSpellCost_ = _1.MonsterRefinerSpellCost_;
		SpellUseLimit_ = _1.SpellUseLimit_;
		SpellCoolDown_ = _1.SpellCoolDown_;
		InherentBufIds_ = _1.InherentBufIds_.Clone();
		TalentId_ = _1.TalentId_.Clone();
		InteractActionList_ = _1.InteractActionList_.Clone();
		DefaultActionList_ = _1.DefaultActionList_.Clone();
		CharacterPlaceType_ = _1.CharacterPlaceType_;
		SpellEffects_ = _1.SpellEffects_.Clone();
		SepllIcon_ = _1.SepllIcon_;
		InitTag_ = _1.InitTag_;
		NameStrKey_ = _1.NameStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		SpellEffectNameStrKey_ = _1.SpellEffectNameStrKey_;
		SpellEffectDescStrKey_ = _1.SpellEffectDescStrKey_;
		SpellEffectDescOutOfBattleStrKey_ = _1.SpellEffectDescOutOfBattleStrKey_;
		RangeDescStrKey_ = _1.RangeDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMonsterRefinerInfo Clone()
	{
		return new ConfigDataSouShenMonsterRefinerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenMonsterRefinerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenMonsterRefinerInfo _1)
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
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (NPCCharId != _1.NPCCharId)
		{
			return false;
		}
		if (NPCLevel != _1.NPCLevel)
		{
			return false;
		}
		if (!OverridePropertiesTemplateGroupIds_.Equals(_1.OverridePropertiesTemplateGroupIds_))
		{
			return false;
		}
		if (MonsterRefinerSpellCost != _1.MonsterRefinerSpellCost)
		{
			return false;
		}
		if (SpellUseLimit != _1.SpellUseLimit)
		{
			return false;
		}
		if (SpellCoolDown != _1.SpellCoolDown)
		{
			return false;
		}
		if (!InherentBufIds_.Equals(_1.InherentBufIds_))
		{
			return false;
		}
		if (!TalentId_.Equals(_1.TalentId_))
		{
			return false;
		}
		if (!InteractActionList_.Equals(_1.InteractActionList_))
		{
			return false;
		}
		if (!DefaultActionList_.Equals(_1.DefaultActionList_))
		{
			return false;
		}
		if (CharacterPlaceType != _1.CharacterPlaceType)
		{
			return false;
		}
		if (!SpellEffects_.Equals(_1.SpellEffects_))
		{
			return false;
		}
		if (SepllIcon != _1.SepllIcon)
		{
			return false;
		}
		if (InitTag != _1.InitTag)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
		{
			return false;
		}
		if (SpellEffectNameStrKey != _1.SpellEffectNameStrKey)
		{
			return false;
		}
		if (SpellEffectDescStrKey != _1.SpellEffectDescStrKey)
		{
			return false;
		}
		if (SpellEffectDescOutOfBattleStrKey != _1.SpellEffectDescOutOfBattleStrKey)
		{
			return false;
		}
		if (RangeDescStrKey != _1.RangeDescStrKey)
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
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (NPCCharId != 0)
		{
			num ^= NPCCharId.GetHashCode();
		}
		if (NPCLevel != 0)
		{
			num ^= NPCLevel.GetHashCode();
		}
		num ^= OverridePropertiesTemplateGroupIds_.GetHashCode();
		if (MonsterRefinerSpellCost != 0)
		{
			num ^= MonsterRefinerSpellCost.GetHashCode();
		}
		if (SpellUseLimit != 0)
		{
			num ^= SpellUseLimit.GetHashCode();
		}
		if (SpellCoolDown != 0)
		{
			num ^= SpellCoolDown.GetHashCode();
		}
		num ^= InherentBufIds_.GetHashCode();
		num ^= TalentId_.GetHashCode();
		num ^= InteractActionList_.GetHashCode();
		num ^= DefaultActionList_.GetHashCode();
		if (CharacterPlaceType != CharacterPlaceType.CharacterPlaceType_Attack)
		{
			num ^= CharacterPlaceType.GetHashCode();
		}
		num ^= SpellEffects_.GetHashCode();
		if (SepllIcon.Length != 0)
		{
			num ^= SepllIcon.GetHashCode();
		}
		if (InitTag != SouShenTag.SouShenTag_None)
		{
			num ^= InitTag.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
		}
		if (SpellEffectNameStrKey.Length != 0)
		{
			num ^= SpellEffectNameStrKey.GetHashCode();
		}
		if (SpellEffectDescStrKey.Length != 0)
		{
			num ^= SpellEffectDescStrKey.GetHashCode();
		}
		if (SpellEffectDescOutOfBattleStrKey.Length != 0)
		{
			num ^= SpellEffectDescOutOfBattleStrKey.GetHashCode();
		}
		if (RangeDescStrKey.Length != 0)
		{
			num ^= RangeDescStrKey.GetHashCode();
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
		if (CharacterId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharacterId);
		}
		if (NPCCharId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NPCCharId);
		}
		if (NPCLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NPCLevel);
		}
		OverridePropertiesTemplateGroupIds_.WriteTo(_1, _repeated_OverridePropertiesTemplateGroupIds_codec);
		if (MonsterRefinerSpellCost != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MonsterRefinerSpellCost);
		}
		if (SpellUseLimit != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SpellUseLimit);
		}
		if (SpellCoolDown != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SpellCoolDown);
		}
		InherentBufIds_.WriteTo(_1, _repeated_InherentBufIds_codec);
		TalentId_.WriteTo(_1, _repeated_TalentId_codec);
		InteractActionList_.WriteTo(_1, _repeated_InteractActionList_codec);
		DefaultActionList_.WriteTo(_1, _repeated_DefaultActionList_codec);
		if (CharacterPlaceType != CharacterPlaceType.CharacterPlaceType_Attack)
		{
			_1.WriteRawTag(112);
			_1.WriteEnum((int)CharacterPlaceType);
		}
		SpellEffects_.WriteTo(_1, _repeated_SpellEffects_codec);
		if (SepllIcon.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(SepllIcon);
		}
		if (InitTag != SouShenTag.SouShenTag_None)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteEnum((int)InitTag);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(DescriptionStrKey);
		}
		if (SpellEffectNameStrKey.Length != 0)
		{
			_1.WriteRawTag(162, 1);
			_1.WriteString(SpellEffectNameStrKey);
		}
		if (SpellEffectDescStrKey.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(SpellEffectDescStrKey);
		}
		if (SpellEffectDescOutOfBattleStrKey.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(SpellEffectDescOutOfBattleStrKey);
		}
		if (RangeDescStrKey.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(RangeDescStrKey);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (NPCCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NPCCharId);
		}
		if (NPCLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NPCLevel);
		}
		num += OverridePropertiesTemplateGroupIds_.CalculateSize(_repeated_OverridePropertiesTemplateGroupIds_codec);
		if (MonsterRefinerSpellCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterRefinerSpellCost);
		}
		if (SpellUseLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpellUseLimit);
		}
		if (SpellCoolDown != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpellCoolDown);
		}
		num += InherentBufIds_.CalculateSize(_repeated_InherentBufIds_codec);
		num += TalentId_.CalculateSize(_repeated_TalentId_codec);
		num += InteractActionList_.CalculateSize(_repeated_InteractActionList_codec);
		num += DefaultActionList_.CalculateSize(_repeated_DefaultActionList_codec);
		if (CharacterPlaceType != CharacterPlaceType.CharacterPlaceType_Attack)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CharacterPlaceType);
		}
		num += SpellEffects_.CalculateSize(_repeated_SpellEffects_codec);
		if (SepllIcon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SepllIcon);
		}
		if (InitTag != SouShenTag.SouShenTag_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)InitTag);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (SpellEffectNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SpellEffectNameStrKey);
		}
		if (SpellEffectDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SpellEffectDescStrKey);
		}
		if (SpellEffectDescOutOfBattleStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SpellEffectDescOutOfBattleStrKey);
		}
		if (RangeDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(RangeDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenMonsterRefinerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CharacterId != 0)
		{
			CharacterId = _1.CharacterId;
		}
		if (_1.NPCCharId != 0)
		{
			NPCCharId = _1.NPCCharId;
		}
		if (_1.NPCLevel != 0)
		{
			NPCLevel = _1.NPCLevel;
		}
		if (OverridePropertiesTemplateGroupIds_ == CommonFields.DefaultInts)
		{
			OverridePropertiesTemplateGroupIds_ = CommonFields.TempInts;
			OverridePropertiesTemplateGroupIds_.Add(_1.OverridePropertiesTemplateGroupIds_);
			if (OverridePropertiesTemplateGroupIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OverridePropertiesTemplateGroupIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OverridePropertiesTemplateGroupIds_.Add(_1.OverridePropertiesTemplateGroupIds_);
		}
		if (_1.MonsterRefinerSpellCost != 0)
		{
			MonsterRefinerSpellCost = _1.MonsterRefinerSpellCost;
		}
		if (_1.SpellUseLimit != 0)
		{
			SpellUseLimit = _1.SpellUseLimit;
		}
		if (_1.SpellCoolDown != 0)
		{
			SpellCoolDown = _1.SpellCoolDown;
		}
		if (InherentBufIds_ == CommonFields.DefaultInts)
		{
			InherentBufIds_ = CommonFields.TempInts;
			InherentBufIds_.Add(_1.InherentBufIds_);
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
			InherentBufIds_.Add(_1.InherentBufIds_);
		}
		if (TalentId_ == CommonFields.DefaultInts)
		{
			TalentId_ = CommonFields.TempInts;
			TalentId_.Add(_1.TalentId_);
			if (TalentId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TalentId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TalentId_.Add(_1.TalentId_);
		}
		if (InteractActionList_ == CommonFields.DefaultStrings)
		{
			InteractActionList_ = CommonFields.TempStrings;
			InteractActionList_.Add(_1.InteractActionList_);
			if (InteractActionList_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				InteractActionList_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			InteractActionList_.Add(_1.InteractActionList_);
		}
		if (DefaultActionList_ == CommonFields.DefaultStrings)
		{
			DefaultActionList_ = CommonFields.TempStrings;
			DefaultActionList_.Add(_1.DefaultActionList_);
			if (DefaultActionList_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				DefaultActionList_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			DefaultActionList_.Add(_1.DefaultActionList_);
		}
		if (_1.CharacterPlaceType != CharacterPlaceType.CharacterPlaceType_Attack)
		{
			CharacterPlaceType = _1.CharacterPlaceType;
		}
		if (SpellEffects_ == CommonFields.DefaultInts)
		{
			SpellEffects_ = CommonFields.TempInts;
			SpellEffects_.Add(_1.SpellEffects_);
			if (SpellEffects_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SpellEffects_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SpellEffects_.Add(_1.SpellEffects_);
		}
		if (_1.SepllIcon.Length != 0)
		{
			SepllIcon = _1.SepllIcon;
		}
		if (_1.InitTag != SouShenTag.SouShenTag_None)
		{
			InitTag = _1.InitTag;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
		}
		if (_1.SpellEffectNameStrKey.Length != 0)
		{
			SpellEffectNameStrKey = _1.SpellEffectNameStrKey;
		}
		if (_1.SpellEffectDescStrKey.Length != 0)
		{
			SpellEffectDescStrKey = _1.SpellEffectDescStrKey;
		}
		if (_1.SpellEffectDescOutOfBattleStrKey.Length != 0)
		{
			SpellEffectDescOutOfBattleStrKey = _1.SpellEffectDescOutOfBattleStrKey;
		}
		if (_1.RangeDescStrKey.Length != 0)
		{
			RangeDescStrKey = _1.RangeDescStrKey;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				CharacterId = _1.ReadInt32();
				break;
			case 32u:
				NPCCharId = _1.ReadInt32();
				break;
			case 40u:
				NPCLevel = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (OverridePropertiesTemplateGroupIds_ == CommonFields.DefaultInts)
				{
					OverridePropertiesTemplateGroupIds_ = CommonFields.TempInts;
					OverridePropertiesTemplateGroupIds_.AddEntriesFrom(_1, _repeated_OverridePropertiesTemplateGroupIds_codec);
					if (OverridePropertiesTemplateGroupIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OverridePropertiesTemplateGroupIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OverridePropertiesTemplateGroupIds_.AddEntriesFrom(_1, _repeated_OverridePropertiesTemplateGroupIds_codec);
				}
				break;
			case 56u:
				MonsterRefinerSpellCost = _1.ReadInt32();
				break;
			case 64u:
				SpellUseLimit = _1.ReadInt32();
				break;
			case 72u:
				SpellCoolDown = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (InherentBufIds_ == CommonFields.DefaultInts)
				{
					InherentBufIds_ = CommonFields.TempInts;
					InherentBufIds_.AddEntriesFrom(_1, _repeated_InherentBufIds_codec);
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
					InherentBufIds_.AddEntriesFrom(_1, _repeated_InherentBufIds_codec);
				}
				break;
			case 88u:
			case 90u:
				if (TalentId_ == CommonFields.DefaultInts)
				{
					TalentId_ = CommonFields.TempInts;
					TalentId_.AddEntriesFrom(_1, _repeated_TalentId_codec);
					if (TalentId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TalentId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TalentId_.AddEntriesFrom(_1, _repeated_TalentId_codec);
				}
				break;
			case 98u:
				if (InteractActionList_ == CommonFields.DefaultStrings)
				{
					InteractActionList_ = CommonFields.TempStrings;
					InteractActionList_.AddEntriesFrom(_1, _repeated_InteractActionList_codec);
					if (InteractActionList_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						InteractActionList_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					InteractActionList_.AddEntriesFrom(_1, _repeated_InteractActionList_codec);
				}
				break;
			case 106u:
				if (DefaultActionList_ == CommonFields.DefaultStrings)
				{
					DefaultActionList_ = CommonFields.TempStrings;
					DefaultActionList_.AddEntriesFrom(_1, _repeated_DefaultActionList_codec);
					if (DefaultActionList_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						DefaultActionList_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					DefaultActionList_.AddEntriesFrom(_1, _repeated_DefaultActionList_codec);
				}
				break;
			case 112u:
				CharacterPlaceType_ = (CharacterPlaceType)_1.ReadEnum();
				break;
			case 120u:
			case 122u:
				if (SpellEffects_ == CommonFields.DefaultInts)
				{
					SpellEffects_ = CommonFields.TempInts;
					SpellEffects_.AddEntriesFrom(_1, _repeated_SpellEffects_codec);
					if (SpellEffects_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SpellEffects_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SpellEffects_.AddEntriesFrom(_1, _repeated_SpellEffects_codec);
				}
				break;
			case 130u:
				SepllIcon = string.Intern(_1.ReadString());
				break;
			case 136u:
				InitTag_ = (SouShenTag)_1.ReadEnum();
				break;
			case 146u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 154u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			case 162u:
				SpellEffectNameStrKey = string.Intern(_1.ReadString());
				break;
			case 170u:
				SpellEffectDescStrKey = string.Intern(_1.ReadString());
				break;
			case 178u:
				SpellEffectDescOutOfBattleStrKey = string.Intern(_1.ReadString());
				break;
			case 186u:
				RangeDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
