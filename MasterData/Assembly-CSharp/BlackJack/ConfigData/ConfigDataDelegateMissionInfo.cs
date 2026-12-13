using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDelegateMissionInfo : IMessage<ConfigDataDelegateMissionInfo>, IMessage, IEquatable<ConfigDataDelegateMissionInfo>, IDeepCloneable<ConfigDataDelegateMissionInfo>
{
	private static readonly MessageParser<ConfigDataDelegateMissionInfo> _parser = new MessageParser<ConfigDataDelegateMissionInfo>(() => new ConfigDataDelegateMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DistrictFieldNumber = 3;

	private DistrictType District_;

	public const int SortIDFieldNumber = 4;

	private int SortID_;

	public const int TypeFieldNumber = 5;

	private DelegateType Type_;

	public const int IsDisposableFieldNumber = 6;

	private bool IsDisposable_;

	public const int QualityFieldNumber = 7;

	private DelegateQualityType Quality_;

	public const int IsActivateFieldNumber = 8;

	private int IsActivate_;

	public const int UnlockConditionsFieldNumber = 9;

	private static readonly FieldCodec<DelegateUnlockCondInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(74u, DelegateUnlockCondInfo.Parser);

	private RepeatedField<DelegateUnlockCondInfo> UnlockConditions_ = CommonFields.DefaultDelegateUnlockCondInfos;

	public const int OperationalConnectIDFieldNumber = 10;

	private int OperationalConnectID_;

	public const int MissionShowTypeFieldNumber = 11;

	private MissionShowType MissionShowType_;

	public const int MissionShowParam1FieldNumber = 12;

	private int MissionShowParam1_;

	public const int MissionShowParam2FieldNumber = 13;

	private int MissionShowParam2_;

	public const int DailyLimitFieldNumber = 14;

	private int DailyLimit_;

	public const int CompleteTimeFieldNumber = 15;

	private int CompleteTime_;

	public const int CharacterRarityLimitFieldNumber = 16;

	private Rarity CharacterRarityLimit_;

	public const int CharacterCountLimitFieldNumber = 17;

	private int CharacterCountLimit_;

	public const int AcceptCondListFieldNumber = 18;

	private static readonly FieldCodec<DelegateAcceptCondInfo> _repeated_AcceptCondList_codec = FieldCodec.ForMessage(146u, DelegateAcceptCondInfo.Parser);

	private RepeatedField<DelegateAcceptCondInfo> AcceptCondList_ = CommonFields.DefaultDelegateAcceptCondInfos;

	public const int AssistCondListFieldNumber = 19;

	private static readonly FieldCodec<DelegateAcceptCondInfo> _repeated_AssistCondList_codec = FieldCodec.ForMessage(154u, DelegateAcceptCondInfo.Parser);

	private RepeatedField<DelegateAcceptCondInfo> AssistCondList_ = CommonFields.DefaultDelegateAcceptCondInfos;

	public const int CharacterExpFieldNumber = 20;

	private int CharacterExp_;

	public const int GoldFieldNumber = 21;

	private int Gold_;

	public const int PrestigeFieldNumber = 22;

	private int Prestige_;

	public const int DropIconFieldNumber = 23;

	private string DropIcon_ = "";

	public const int FirstDropFieldNumber = 24;

	private int FirstDrop_;

	public const int CompletedDropFieldNumber = 25;

	private int CompletedDrop_;

	public const int CharacterFregmentFieldNumber = 26;

	private int CharacterFregment_;

	public const int BonusCond1FieldNumber = 27;

	private static readonly FieldCodec<DelegateAcceptCondInfo> _repeated_BonusCond1_codec = FieldCodec.ForMessage(218u, DelegateAcceptCondInfo.Parser);

	private RepeatedField<DelegateAcceptCondInfo> BonusCond1_ = CommonFields.DefaultDelegateAcceptCondInfos;

	public const int BonusDropReward1FieldNumber = 28;

	private int BonusDropReward1_;

	public const int BonusCharacterFregment1FieldNumber = 29;

	private int BonusCharacterFregment1_;

	public const int BonusCond2FieldNumber = 30;

	private static readonly FieldCodec<DelegateAcceptCondInfo> _repeated_BonusCond2_codec = FieldCodec.ForMessage(242u, DelegateAcceptCondInfo.Parser);

	private RepeatedField<DelegateAcceptCondInfo> BonusCond2_ = CommonFields.DefaultDelegateAcceptCondInfos;

	public const int BonusDropReward2FieldNumber = 31;

	private int BonusDropReward2_;

	public const int BonusCharacterFregment2FieldNumber = 32;

	private int BonusCharacterFregment2_;

	public const int BonusCond3FieldNumber = 33;

	private static readonly FieldCodec<DelegateAcceptCondInfo> _repeated_BonusCond3_codec = FieldCodec.ForMessage(266u, DelegateAcceptCondInfo.Parser);

	private RepeatedField<DelegateAcceptCondInfo> BonusCond3_ = CommonFields.DefaultDelegateAcceptCondInfos;

	public const int BonusDropReward3FieldNumber = 34;

	private int BonusDropReward3_;

	public const int BonusCharacterFregment3FieldNumber = 35;

	private int BonusCharacterFregment3_;

	public const int NameStrKeyFieldNumber = 36;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 37;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDelegateMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDelegateMissionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public DistrictType District
	{
		get
		{
			return District_;
		}
		set
		{
			District_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SortID
	{
		get
		{
			return SortID_;
		}
		set
		{
			SortID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DelegateType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsDisposable
	{
		get
		{
			return IsDisposable_;
		}
		set
		{
			IsDisposable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DelegateQualityType Quality
	{
		get
		{
			return Quality_;
		}
		set
		{
			Quality_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IsActivate
	{
		get
		{
			return IsActivate_;
		}
		set
		{
			IsActivate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DelegateUnlockCondInfo> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public int OperationalConnectID
	{
		get
		{
			return OperationalConnectID_;
		}
		set
		{
			OperationalConnectID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MissionShowType MissionShowType
	{
		get
		{
			return MissionShowType_;
		}
		set
		{
			MissionShowType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MissionShowParam1
	{
		get
		{
			return MissionShowParam1_;
		}
		set
		{
			MissionShowParam1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MissionShowParam2
	{
		get
		{
			return MissionShowParam2_;
		}
		set
		{
			MissionShowParam2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyLimit
	{
		get
		{
			return DailyLimit_;
		}
		set
		{
			DailyLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompleteTime
	{
		get
		{
			return CompleteTime_;
		}
		set
		{
			CompleteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity CharacterRarityLimit
	{
		get
		{
			return CharacterRarityLimit_;
		}
		set
		{
			CharacterRarityLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterCountLimit
	{
		get
		{
			return CharacterCountLimit_;
		}
		set
		{
			CharacterCountLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DelegateAcceptCondInfo> AcceptCondList => AcceptCondList_;

	[DebuggerNonUserCode]
	public RepeatedField<DelegateAcceptCondInfo> AssistCondList => AssistCondList_;

	[DebuggerNonUserCode]
	public int CharacterExp
	{
		get
		{
			return CharacterExp_;
		}
		set
		{
			CharacterExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Gold
	{
		get
		{
			return Gold_;
		}
		set
		{
			Gold_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Prestige
	{
		get
		{
			return Prestige_;
		}
		set
		{
			Prestige_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DropIcon
	{
		get
		{
			return DropIcon_;
		}
		set
		{
			DropIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int FirstDrop
	{
		get
		{
			return FirstDrop_;
		}
		set
		{
			FirstDrop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompletedDrop
	{
		get
		{
			return CompletedDrop_;
		}
		set
		{
			CompletedDrop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterFregment
	{
		get
		{
			return CharacterFregment_;
		}
		set
		{
			CharacterFregment_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DelegateAcceptCondInfo> BonusCond1 => BonusCond1_;

	[DebuggerNonUserCode]
	public int BonusDropReward1
	{
		get
		{
			return BonusDropReward1_;
		}
		set
		{
			BonusDropReward1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BonusCharacterFregment1
	{
		get
		{
			return BonusCharacterFregment1_;
		}
		set
		{
			BonusCharacterFregment1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DelegateAcceptCondInfo> BonusCond2 => BonusCond2_;

	[DebuggerNonUserCode]
	public int BonusDropReward2
	{
		get
		{
			return BonusDropReward2_;
		}
		set
		{
			BonusDropReward2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BonusCharacterFregment2
	{
		get
		{
			return BonusCharacterFregment2_;
		}
		set
		{
			BonusCharacterFregment2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DelegateAcceptCondInfo> BonusCond3 => BonusCond3_;

	[DebuggerNonUserCode]
	public int BonusDropReward3
	{
		get
		{
			return BonusDropReward3_;
		}
		set
		{
			BonusDropReward3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BonusCharacterFregment3
	{
		get
		{
			return BonusCharacterFregment3_;
		}
		set
		{
			BonusCharacterFregment3_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataDelegateMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDelegateMissionInfo(ConfigDataDelegateMissionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		District_ = _1.District_;
		SortID_ = _1.SortID_;
		Type_ = _1.Type_;
		IsDisposable_ = _1.IsDisposable_;
		Quality_ = _1.Quality_;
		IsActivate_ = _1.IsActivate_;
		UnlockConditions_ = _1.UnlockConditions_.Clone();
		OperationalConnectID_ = _1.OperationalConnectID_;
		MissionShowType_ = _1.MissionShowType_;
		MissionShowParam1_ = _1.MissionShowParam1_;
		MissionShowParam2_ = _1.MissionShowParam2_;
		DailyLimit_ = _1.DailyLimit_;
		CompleteTime_ = _1.CompleteTime_;
		CharacterRarityLimit_ = _1.CharacterRarityLimit_;
		CharacterCountLimit_ = _1.CharacterCountLimit_;
		AcceptCondList_ = _1.AcceptCondList_.Clone();
		AssistCondList_ = _1.AssistCondList_.Clone();
		CharacterExp_ = _1.CharacterExp_;
		Gold_ = _1.Gold_;
		Prestige_ = _1.Prestige_;
		DropIcon_ = _1.DropIcon_;
		FirstDrop_ = _1.FirstDrop_;
		CompletedDrop_ = _1.CompletedDrop_;
		CharacterFregment_ = _1.CharacterFregment_;
		BonusCond1_ = _1.BonusCond1_.Clone();
		BonusDropReward1_ = _1.BonusDropReward1_;
		BonusCharacterFregment1_ = _1.BonusCharacterFregment1_;
		BonusCond2_ = _1.BonusCond2_.Clone();
		BonusDropReward2_ = _1.BonusDropReward2_;
		BonusCharacterFregment2_ = _1.BonusCharacterFregment2_;
		BonusCond3_ = _1.BonusCond3_.Clone();
		BonusDropReward3_ = _1.BonusDropReward3_;
		BonusCharacterFregment3_ = _1.BonusCharacterFregment3_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDelegateMissionInfo Clone()
	{
		return new ConfigDataDelegateMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDelegateMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDelegateMissionInfo _1)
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
		if (District != _1.District)
		{
			return false;
		}
		if (SortID != _1.SortID)
		{
			return false;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (IsDisposable != _1.IsDisposable)
		{
			return false;
		}
		if (Quality != _1.Quality)
		{
			return false;
		}
		if (IsActivate != _1.IsActivate)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(_1.UnlockConditions_))
		{
			return false;
		}
		if (OperationalConnectID != _1.OperationalConnectID)
		{
			return false;
		}
		if (MissionShowType != _1.MissionShowType)
		{
			return false;
		}
		if (MissionShowParam1 != _1.MissionShowParam1)
		{
			return false;
		}
		if (MissionShowParam2 != _1.MissionShowParam2)
		{
			return false;
		}
		if (DailyLimit != _1.DailyLimit)
		{
			return false;
		}
		if (CompleteTime != _1.CompleteTime)
		{
			return false;
		}
		if (CharacterRarityLimit != _1.CharacterRarityLimit)
		{
			return false;
		}
		if (CharacterCountLimit != _1.CharacterCountLimit)
		{
			return false;
		}
		if (!AcceptCondList_.Equals(_1.AcceptCondList_))
		{
			return false;
		}
		if (!AssistCondList_.Equals(_1.AssistCondList_))
		{
			return false;
		}
		if (CharacterExp != _1.CharacterExp)
		{
			return false;
		}
		if (Gold != _1.Gold)
		{
			return false;
		}
		if (Prestige != _1.Prestige)
		{
			return false;
		}
		if (DropIcon != _1.DropIcon)
		{
			return false;
		}
		if (FirstDrop != _1.FirstDrop)
		{
			return false;
		}
		if (CompletedDrop != _1.CompletedDrop)
		{
			return false;
		}
		if (CharacterFregment != _1.CharacterFregment)
		{
			return false;
		}
		if (!BonusCond1_.Equals(_1.BonusCond1_))
		{
			return false;
		}
		if (BonusDropReward1 != _1.BonusDropReward1)
		{
			return false;
		}
		if (BonusCharacterFregment1 != _1.BonusCharacterFregment1)
		{
			return false;
		}
		if (!BonusCond2_.Equals(_1.BonusCond2_))
		{
			return false;
		}
		if (BonusDropReward2 != _1.BonusDropReward2)
		{
			return false;
		}
		if (BonusCharacterFregment2 != _1.BonusCharacterFregment2)
		{
			return false;
		}
		if (!BonusCond3_.Equals(_1.BonusCond3_))
		{
			return false;
		}
		if (BonusDropReward3 != _1.BonusDropReward3)
		{
			return false;
		}
		if (BonusCharacterFregment3 != _1.BonusCharacterFregment3)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (District != DistrictType.DistrictType_None)
		{
			num ^= District.GetHashCode();
		}
		if (SortID != 0)
		{
			num ^= SortID.GetHashCode();
		}
		if (Type != DelegateType.DelegateType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (IsDisposable)
		{
			num ^= IsDisposable.GetHashCode();
		}
		if (Quality != DelegateQualityType.DelegateQualityType_None)
		{
			num ^= Quality.GetHashCode();
		}
		if (IsActivate != 0)
		{
			num ^= IsActivate.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		if (OperationalConnectID != 0)
		{
			num ^= OperationalConnectID.GetHashCode();
		}
		if (MissionShowType != MissionShowType.MissionShowType_None)
		{
			num ^= MissionShowType.GetHashCode();
		}
		if (MissionShowParam1 != 0)
		{
			num ^= MissionShowParam1.GetHashCode();
		}
		if (MissionShowParam2 != 0)
		{
			num ^= MissionShowParam2.GetHashCode();
		}
		if (DailyLimit != 0)
		{
			num ^= DailyLimit.GetHashCode();
		}
		if (CompleteTime != 0)
		{
			num ^= CompleteTime.GetHashCode();
		}
		if (CharacterRarityLimit != Rarity.Rarity_None)
		{
			num ^= CharacterRarityLimit.GetHashCode();
		}
		if (CharacterCountLimit != 0)
		{
			num ^= CharacterCountLimit.GetHashCode();
		}
		num ^= AcceptCondList_.GetHashCode();
		num ^= AssistCondList_.GetHashCode();
		if (CharacterExp != 0)
		{
			num ^= CharacterExp.GetHashCode();
		}
		if (Gold != 0)
		{
			num ^= Gold.GetHashCode();
		}
		if (Prestige != 0)
		{
			num ^= Prestige.GetHashCode();
		}
		if (DropIcon.Length != 0)
		{
			num ^= DropIcon.GetHashCode();
		}
		if (FirstDrop != 0)
		{
			num ^= FirstDrop.GetHashCode();
		}
		if (CompletedDrop != 0)
		{
			num ^= CompletedDrop.GetHashCode();
		}
		if (CharacterFregment != 0)
		{
			num ^= CharacterFregment.GetHashCode();
		}
		num ^= BonusCond1_.GetHashCode();
		if (BonusDropReward1 != 0)
		{
			num ^= BonusDropReward1.GetHashCode();
		}
		if (BonusCharacterFregment1 != 0)
		{
			num ^= BonusCharacterFregment1.GetHashCode();
		}
		num ^= BonusCond2_.GetHashCode();
		if (BonusDropReward2 != 0)
		{
			num ^= BonusDropReward2.GetHashCode();
		}
		if (BonusCharacterFregment2 != 0)
		{
			num ^= BonusCharacterFregment2.GetHashCode();
		}
		num ^= BonusCond3_.GetHashCode();
		if (BonusDropReward3 != 0)
		{
			num ^= BonusDropReward3.GetHashCode();
		}
		if (BonusCharacterFregment3 != 0)
		{
			num ^= BonusCharacterFregment3.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (District != DistrictType.DistrictType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)District);
		}
		if (SortID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SortID);
		}
		if (Type != DelegateType.DelegateType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)Type);
		}
		if (IsDisposable)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsDisposable);
		}
		if (Quality != DelegateQualityType.DelegateQualityType_None)
		{
			_1.WriteRawTag(56);
			_1.WriteEnum((int)Quality);
		}
		if (IsActivate != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(IsActivate);
		}
		UnlockConditions_.WriteTo(_1, _repeated_UnlockConditions_codec);
		if (OperationalConnectID != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(OperationalConnectID);
		}
		if (MissionShowType != MissionShowType.MissionShowType_None)
		{
			_1.WriteRawTag(88);
			_1.WriteEnum((int)MissionShowType);
		}
		if (MissionShowParam1 != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(MissionShowParam1);
		}
		if (MissionShowParam2 != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(MissionShowParam2);
		}
		if (DailyLimit != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(DailyLimit);
		}
		if (CompleteTime != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(CompleteTime);
		}
		if (CharacterRarityLimit != Rarity.Rarity_None)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteEnum((int)CharacterRarityLimit);
		}
		if (CharacterCountLimit != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(CharacterCountLimit);
		}
		AcceptCondList_.WriteTo(_1, _repeated_AcceptCondList_codec);
		AssistCondList_.WriteTo(_1, _repeated_AssistCondList_codec);
		if (CharacterExp != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(CharacterExp);
		}
		if (Gold != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(Gold);
		}
		if (Prestige != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(Prestige);
		}
		if (DropIcon.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(DropIcon);
		}
		if (FirstDrop != 0)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteInt32(FirstDrop);
		}
		if (CompletedDrop != 0)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteInt32(CompletedDrop);
		}
		if (CharacterFregment != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(CharacterFregment);
		}
		BonusCond1_.WriteTo(_1, _repeated_BonusCond1_codec);
		if (BonusDropReward1 != 0)
		{
			_1.WriteRawTag(224, 1);
			_1.WriteInt32(BonusDropReward1);
		}
		if (BonusCharacterFregment1 != 0)
		{
			_1.WriteRawTag(232, 1);
			_1.WriteInt32(BonusCharacterFregment1);
		}
		BonusCond2_.WriteTo(_1, _repeated_BonusCond2_codec);
		if (BonusDropReward2 != 0)
		{
			_1.WriteRawTag(248, 1);
			_1.WriteInt32(BonusDropReward2);
		}
		if (BonusCharacterFregment2 != 0)
		{
			_1.WriteRawTag(128, 2);
			_1.WriteInt32(BonusCharacterFregment2);
		}
		BonusCond3_.WriteTo(_1, _repeated_BonusCond3_codec);
		if (BonusDropReward3 != 0)
		{
			_1.WriteRawTag(144, 2);
			_1.WriteInt32(BonusDropReward3);
		}
		if (BonusCharacterFregment3 != 0)
		{
			_1.WriteRawTag(152, 2);
			_1.WriteInt32(BonusCharacterFregment3);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(162, 2);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(170, 2);
			_1.WriteString(DescStrKey);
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
		if (District != DistrictType.DistrictType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)District);
		}
		if (SortID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortID);
		}
		if (Type != DelegateType.DelegateType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (IsDisposable)
		{
			num += 2;
		}
		if (Quality != DelegateQualityType.DelegateQualityType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Quality);
		}
		if (IsActivate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IsActivate);
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		if (OperationalConnectID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OperationalConnectID);
		}
		if (MissionShowType != MissionShowType.MissionShowType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MissionShowType);
		}
		if (MissionShowParam1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionShowParam1);
		}
		if (MissionShowParam2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionShowParam2);
		}
		if (DailyLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyLimit);
		}
		if (CompleteTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteTime);
		}
		if (CharacterRarityLimit != Rarity.Rarity_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)CharacterRarityLimit);
		}
		if (CharacterCountLimit != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharacterCountLimit);
		}
		num += AcceptCondList_.CalculateSize(_repeated_AcceptCondList_codec);
		num += AssistCondList_.CalculateSize(_repeated_AssistCondList_codec);
		if (CharacterExp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharacterExp);
		}
		if (Gold != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Gold);
		}
		if (Prestige != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Prestige);
		}
		if (DropIcon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DropIcon);
		}
		if (FirstDrop != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstDrop);
		}
		if (CompletedDrop != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CompletedDrop);
		}
		if (CharacterFregment != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharacterFregment);
		}
		num += BonusCond1_.CalculateSize(_repeated_BonusCond1_codec);
		if (BonusDropReward1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BonusDropReward1);
		}
		if (BonusCharacterFregment1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BonusCharacterFregment1);
		}
		num += BonusCond2_.CalculateSize(_repeated_BonusCond2_codec);
		if (BonusDropReward2 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BonusDropReward2);
		}
		if (BonusCharacterFregment2 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BonusCharacterFregment2);
		}
		num += BonusCond3_.CalculateSize(_repeated_BonusCond3_codec);
		if (BonusDropReward3 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BonusDropReward3);
		}
		if (BonusCharacterFregment3 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BonusCharacterFregment3);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDelegateMissionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.District != DistrictType.DistrictType_None)
		{
			District = _1.District;
		}
		if (_1.SortID != 0)
		{
			SortID = _1.SortID;
		}
		if (_1.Type != DelegateType.DelegateType_None)
		{
			Type = _1.Type;
		}
		if (_1.IsDisposable)
		{
			IsDisposable = _1.IsDisposable;
		}
		if (_1.Quality != DelegateQualityType.DelegateQualityType_None)
		{
			Quality = _1.Quality;
		}
		if (_1.IsActivate != 0)
		{
			IsActivate = _1.IsActivate;
		}
		if (UnlockConditions_ == CommonFields.DefaultDelegateUnlockCondInfos)
		{
			UnlockConditions_ = CommonFields.TempDelegateUnlockCondInfos;
			UnlockConditions_.Add(_1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempDelegateUnlockCondInfos = new RepeatedField<DelegateUnlockCondInfo>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultDelegateUnlockCondInfos;
			}
		}
		else
		{
			UnlockConditions_.Add(_1.UnlockConditions_);
		}
		if (_1.OperationalConnectID != 0)
		{
			OperationalConnectID = _1.OperationalConnectID;
		}
		if (_1.MissionShowType != MissionShowType.MissionShowType_None)
		{
			MissionShowType = _1.MissionShowType;
		}
		if (_1.MissionShowParam1 != 0)
		{
			MissionShowParam1 = _1.MissionShowParam1;
		}
		if (_1.MissionShowParam2 != 0)
		{
			MissionShowParam2 = _1.MissionShowParam2;
		}
		if (_1.DailyLimit != 0)
		{
			DailyLimit = _1.DailyLimit;
		}
		if (_1.CompleteTime != 0)
		{
			CompleteTime = _1.CompleteTime;
		}
		if (_1.CharacterRarityLimit != Rarity.Rarity_None)
		{
			CharacterRarityLimit = _1.CharacterRarityLimit;
		}
		if (_1.CharacterCountLimit != 0)
		{
			CharacterCountLimit = _1.CharacterCountLimit;
		}
		if (AcceptCondList_ == CommonFields.DefaultDelegateAcceptCondInfos)
		{
			AcceptCondList_ = CommonFields.TempDelegateAcceptCondInfos;
			AcceptCondList_.Add(_1.AcceptCondList_);
			if (AcceptCondList_.Count != 0)
			{
				CommonFields.TempDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();
			}
			else
			{
				AcceptCondList_ = CommonFields.DefaultDelegateAcceptCondInfos;
			}
		}
		else
		{
			AcceptCondList_.Add(_1.AcceptCondList_);
		}
		if (AssistCondList_ == CommonFields.DefaultDelegateAcceptCondInfos)
		{
			AssistCondList_ = CommonFields.TempDelegateAcceptCondInfos;
			AssistCondList_.Add(_1.AssistCondList_);
			if (AssistCondList_.Count != 0)
			{
				CommonFields.TempDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();
			}
			else
			{
				AssistCondList_ = CommonFields.DefaultDelegateAcceptCondInfos;
			}
		}
		else
		{
			AssistCondList_.Add(_1.AssistCondList_);
		}
		if (_1.CharacterExp != 0)
		{
			CharacterExp = _1.CharacterExp;
		}
		if (_1.Gold != 0)
		{
			Gold = _1.Gold;
		}
		if (_1.Prestige != 0)
		{
			Prestige = _1.Prestige;
		}
		if (_1.DropIcon.Length != 0)
		{
			DropIcon = _1.DropIcon;
		}
		if (_1.FirstDrop != 0)
		{
			FirstDrop = _1.FirstDrop;
		}
		if (_1.CompletedDrop != 0)
		{
			CompletedDrop = _1.CompletedDrop;
		}
		if (_1.CharacterFregment != 0)
		{
			CharacterFregment = _1.CharacterFregment;
		}
		if (BonusCond1_ == CommonFields.DefaultDelegateAcceptCondInfos)
		{
			BonusCond1_ = CommonFields.TempDelegateAcceptCondInfos;
			BonusCond1_.Add(_1.BonusCond1_);
			if (BonusCond1_.Count != 0)
			{
				CommonFields.TempDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();
			}
			else
			{
				BonusCond1_ = CommonFields.DefaultDelegateAcceptCondInfos;
			}
		}
		else
		{
			BonusCond1_.Add(_1.BonusCond1_);
		}
		if (_1.BonusDropReward1 != 0)
		{
			BonusDropReward1 = _1.BonusDropReward1;
		}
		if (_1.BonusCharacterFregment1 != 0)
		{
			BonusCharacterFregment1 = _1.BonusCharacterFregment1;
		}
		if (BonusCond2_ == CommonFields.DefaultDelegateAcceptCondInfos)
		{
			BonusCond2_ = CommonFields.TempDelegateAcceptCondInfos;
			BonusCond2_.Add(_1.BonusCond2_);
			if (BonusCond2_.Count != 0)
			{
				CommonFields.TempDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();
			}
			else
			{
				BonusCond2_ = CommonFields.DefaultDelegateAcceptCondInfos;
			}
		}
		else
		{
			BonusCond2_.Add(_1.BonusCond2_);
		}
		if (_1.BonusDropReward2 != 0)
		{
			BonusDropReward2 = _1.BonusDropReward2;
		}
		if (_1.BonusCharacterFregment2 != 0)
		{
			BonusCharacterFregment2 = _1.BonusCharacterFregment2;
		}
		if (BonusCond3_ == CommonFields.DefaultDelegateAcceptCondInfos)
		{
			BonusCond3_ = CommonFields.TempDelegateAcceptCondInfos;
			BonusCond3_.Add(_1.BonusCond3_);
			if (BonusCond3_.Count != 0)
			{
				CommonFields.TempDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();
			}
			else
			{
				BonusCond3_ = CommonFields.DefaultDelegateAcceptCondInfos;
			}
		}
		else
		{
			BonusCond3_.Add(_1.BonusCond3_);
		}
		if (_1.BonusDropReward3 != 0)
		{
			BonusDropReward3 = _1.BonusDropReward3;
		}
		if (_1.BonusCharacterFregment3 != 0)
		{
			BonusCharacterFregment3 = _1.BonusCharacterFregment3;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				District_ = (DistrictType)_1.ReadEnum();
				break;
			case 32u:
				SortID = _1.ReadInt32();
				break;
			case 40u:
				Type_ = (DelegateType)_1.ReadEnum();
				break;
			case 48u:
				IsDisposable = _1.ReadBool();
				break;
			case 56u:
				Quality_ = (DelegateQualityType)_1.ReadEnum();
				break;
			case 64u:
				IsActivate = _1.ReadInt32();
				break;
			case 74u:
				if (UnlockConditions_ == CommonFields.DefaultDelegateUnlockCondInfos)
				{
					UnlockConditions_ = CommonFields.TempDelegateUnlockCondInfos;
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempDelegateUnlockCondInfos = new RepeatedField<DelegateUnlockCondInfo>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultDelegateUnlockCondInfos;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
				}
				break;
			case 80u:
				OperationalConnectID = _1.ReadInt32();
				break;
			case 88u:
				MissionShowType_ = (MissionShowType)_1.ReadEnum();
				break;
			case 96u:
				MissionShowParam1 = _1.ReadInt32();
				break;
			case 104u:
				MissionShowParam2 = _1.ReadInt32();
				break;
			case 112u:
				DailyLimit = _1.ReadInt32();
				break;
			case 120u:
				CompleteTime = _1.ReadInt32();
				break;
			case 128u:
				CharacterRarityLimit_ = (Rarity)_1.ReadEnum();
				break;
			case 136u:
				CharacterCountLimit = _1.ReadInt32();
				break;
			case 146u:
				if (AcceptCondList_ == CommonFields.DefaultDelegateAcceptCondInfos)
				{
					AcceptCondList_ = CommonFields.TempDelegateAcceptCondInfos;
					AcceptCondList_.AddEntriesFrom(_1, _repeated_AcceptCondList_codec);
					if (AcceptCondList_.Count != 0)
					{
						CommonFields.TempDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();
					}
					else
					{
						AcceptCondList_ = CommonFields.DefaultDelegateAcceptCondInfos;
					}
				}
				else
				{
					AcceptCondList_.AddEntriesFrom(_1, _repeated_AcceptCondList_codec);
				}
				break;
			case 154u:
				if (AssistCondList_ == CommonFields.DefaultDelegateAcceptCondInfos)
				{
					AssistCondList_ = CommonFields.TempDelegateAcceptCondInfos;
					AssistCondList_.AddEntriesFrom(_1, _repeated_AssistCondList_codec);
					if (AssistCondList_.Count != 0)
					{
						CommonFields.TempDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();
					}
					else
					{
						AssistCondList_ = CommonFields.DefaultDelegateAcceptCondInfos;
					}
				}
				else
				{
					AssistCondList_.AddEntriesFrom(_1, _repeated_AssistCondList_codec);
				}
				break;
			case 160u:
				CharacterExp = _1.ReadInt32();
				break;
			case 168u:
				Gold = _1.ReadInt32();
				break;
			case 176u:
				Prestige = _1.ReadInt32();
				break;
			case 186u:
				DropIcon = string.Intern(_1.ReadString());
				break;
			case 192u:
				FirstDrop = _1.ReadInt32();
				break;
			case 200u:
				CompletedDrop = _1.ReadInt32();
				break;
			case 208u:
				CharacterFregment = _1.ReadInt32();
				break;
			case 218u:
				if (BonusCond1_ == CommonFields.DefaultDelegateAcceptCondInfos)
				{
					BonusCond1_ = CommonFields.TempDelegateAcceptCondInfos;
					BonusCond1_.AddEntriesFrom(_1, _repeated_BonusCond1_codec);
					if (BonusCond1_.Count != 0)
					{
						CommonFields.TempDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();
					}
					else
					{
						BonusCond1_ = CommonFields.DefaultDelegateAcceptCondInfos;
					}
				}
				else
				{
					BonusCond1_.AddEntriesFrom(_1, _repeated_BonusCond1_codec);
				}
				break;
			case 224u:
				BonusDropReward1 = _1.ReadInt32();
				break;
			case 232u:
				BonusCharacterFregment1 = _1.ReadInt32();
				break;
			case 242u:
				if (BonusCond2_ == CommonFields.DefaultDelegateAcceptCondInfos)
				{
					BonusCond2_ = CommonFields.TempDelegateAcceptCondInfos;
					BonusCond2_.AddEntriesFrom(_1, _repeated_BonusCond2_codec);
					if (BonusCond2_.Count != 0)
					{
						CommonFields.TempDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();
					}
					else
					{
						BonusCond2_ = CommonFields.DefaultDelegateAcceptCondInfos;
					}
				}
				else
				{
					BonusCond2_.AddEntriesFrom(_1, _repeated_BonusCond2_codec);
				}
				break;
			case 248u:
				BonusDropReward2 = _1.ReadInt32();
				break;
			case 256u:
				BonusCharacterFregment2 = _1.ReadInt32();
				break;
			case 266u:
				if (BonusCond3_ == CommonFields.DefaultDelegateAcceptCondInfos)
				{
					BonusCond3_ = CommonFields.TempDelegateAcceptCondInfos;
					BonusCond3_.AddEntriesFrom(_1, _repeated_BonusCond3_codec);
					if (BonusCond3_.Count != 0)
					{
						CommonFields.TempDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();
					}
					else
					{
						BonusCond3_ = CommonFields.DefaultDelegateAcceptCondInfos;
					}
				}
				else
				{
					BonusCond3_.AddEntriesFrom(_1, _repeated_BonusCond3_codec);
				}
				break;
			case 272u:
				BonusDropReward3 = _1.ReadInt32();
				break;
			case 280u:
				BonusCharacterFregment3 = _1.ReadInt32();
				break;
			case 290u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 298u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
