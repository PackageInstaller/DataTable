using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoInfo : IMessage<ConfigDataFaBaoInfo>, IMessage, IEquatable<ConfigDataFaBaoInfo>, IDeepCloneable<ConfigDataFaBaoInfo>
{
	public List<ConfigDataFaBaoSoulSlotInfo> SoulSlotInfos = new List<ConfigDataFaBaoSoulSlotInfo>();

	public List<ConfigDataFaBaoLevelInfo> LevelInfos = new List<ConfigDataFaBaoLevelInfo>();

	public List<ConfigDataFaBaoEnchantSlotInfo> EnchantSlotInfos = new List<ConfigDataFaBaoEnchantSlotInfo>();

	public Dictionary<int, ConfigDataFaBaoSkillInfo> SkillGroupInfo = new Dictionary<int, ConfigDataFaBaoSkillInfo>();

	private static readonly MessageParser<ConfigDataFaBaoInfo> _parser = new MessageParser<ConfigDataFaBaoInfo>(() => new ConfigDataFaBaoInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private FaBaoType Type_;

	public const int SelIconFieldNumber = 4;

	private string SelIcon_ = "";

	public const int IconFieldNumber = 5;

	private string Icon_ = "";

	public const int BattleIconFieldNumber = 6;

	private string BattleIcon_ = "";

	public const int SmallIconFieldNumber = 7;

	private string SmallIcon_ = "";

	public const int SpineFieldNumber = 8;

	private string Spine_ = "";

	public const int ActorSignFieldNumber = 9;

	private ActorSign ActorSign_;

	public const int CareerTypesFieldNumber = 10;

	private static readonly FieldCodec<CareerType> _repeated_CareerTypes_codec = FieldCodec.ForEnum(82u, (CareerType result) => (int)result, (int result) => (CareerType)result);

	private RepeatedField<CareerType> CareerTypes_ = CommonFields.DefaultCareerTypes;

	public const int DefaultBtNameFieldNumber = 11;

	private string DefaultBtName_ = "";

	public const int SoulSlotsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_SoulSlots_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> SoulSlots_ = CommonFields.DefaultInts;

	public const int EnchantSlotsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_EnchantSlots_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> EnchantSlots_ = CommonFields.DefaultInts;

	public const int UnlockCondInfoListFieldNumber = 14;

	private static readonly FieldCodec<FaBaoCondInfo> _repeated_UnlockCondInfoList_codec = FieldCodec.ForMessage(114u, FaBaoCondInfo.Parser);

	private RepeatedField<FaBaoCondInfo> UnlockCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;

	public const int UnlockNeedItemsFieldNumber = 15;

	private static readonly FieldCodec<ItemInfo> _repeated_UnlockNeedItems_codec = FieldCodec.ForMessage(122u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> UnlockNeedItems_ = CommonFields.DefaultItemInfos;

	public const int CharacterIDFieldNumber = 16;

	private int CharacterID_;

	public const int GroupDummyFieldNumber = 17;

	private string GroupDummy_ = "";

	public const int LineDummyFieldNumber = 18;

	private string LineDummy_ = "";

	public const int SpneAniNameFieldNumber = 19;

	private string SpneAniName_ = "";

	public const int SortFieldNumber = 20;

	private int Sort_;

	public const int NameStrKeyFieldNumber = 21;

	private string NameStrKey_ = "";

	public const int RichNameStrKeyFieldNumber = 22;

	private string RichNameStrKey_ = "";

	public const int FaBaoDescStrKeyFieldNumber = 23;

	private string FaBaoDescStrKey_ = "";

	public const int UnLockTipStrKeyFieldNumber = 24;

	private string UnLockTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public FaBaoType Type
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
	public string SelIcon
	{
		get
		{
			return SelIcon_;
		}
		set
		{
			SelIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BattleIcon
	{
		get
		{
			return BattleIcon_;
		}
		set
		{
			BattleIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SmallIcon
	{
		get
		{
			return SmallIcon_;
		}
		set
		{
			SmallIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public RepeatedField<CareerType> CareerTypes => CareerTypes_;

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
	public RepeatedField<int> SoulSlots => SoulSlots_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EnchantSlots => EnchantSlots_;

	[DebuggerNonUserCode]
	public RepeatedField<FaBaoCondInfo> UnlockCondInfoList => UnlockCondInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> UnlockNeedItems => UnlockNeedItems_;

	[DebuggerNonUserCode]
	public int CharacterID
	{
		get
		{
			return CharacterID_;
		}
		set
		{
			CharacterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string GroupDummy
	{
		get
		{
			return GroupDummy_;
		}
		set
		{
			GroupDummy_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LineDummy
	{
		get
		{
			return LineDummy_;
		}
		set
		{
			LineDummy_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SpneAniName
	{
		get
		{
			return SpneAniName_;
		}
		set
		{
			SpneAniName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Sort
	{
		get
		{
			return Sort_;
		}
		set
		{
			Sort_ = value;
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
	public string RichNameStrKey
	{
		get
		{
			return RichNameStrKey_;
		}
		set
		{
			RichNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string NameRichName => ConfigDataUtils._0024kGb(RichNameStrKey);

	[DebuggerNonUserCode]
	public string FaBaoDescStrKey
	{
		get
		{
			return FaBaoDescStrKey_;
		}
		set
		{
			FaBaoDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FaBaoDesc => ConfigDataUtils._0024kGb(FaBaoDescStrKey);

	[DebuggerNonUserCode]
	public string UnLockTipStrKey
	{
		get
		{
			return UnLockTipStrKey_;
		}
		set
		{
			UnLockTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnLockTipStr => ConfigDataUtils._0024kGb(UnLockTipStrKey);

	public bool IsDevType()
	{
		return Type == FaBaoType.FaBaoType_Development;
	}

	public int GetLevelMax()
	{
		return LevelInfos.Count;
	}

	public ConfigDataFaBaoLevelInfo GetLevelInfo(int _1)
	{
		_1--;
		if (_1 < 0 || _1 >= LevelInfos.Count)
		{
			return null;
		}
		return LevelInfos.get_Item(_1);
	}

	public ConfigDataFaBaoSoulSlotInfo GetSoulSlotInfo(int _1)
	{
		if (_1 < 0 || _1 >= SoulSlotInfos.Count)
		{
			return null;
		}
		return SoulSlotInfos.get_Item(_1);
	}

	public ConfigDataFaBaoSoulSlotInfo GetSoulSlotInfoById(int _1)
	{
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in SoulSlotInfos)
		{
			if (soulSlotInfo.ID == _1)
			{
				return soulSlotInfo;
			}
		}
		return null;
	}

	public int GetSoulSlotNum()
	{
		return SoulSlotInfos.Count;
	}

	public ConfigDataFaBaoEnchantSlotInfo GetEnchantSlotInfoById(int _1)
	{
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in EnchantSlotInfos)
		{
			if (enchantSlotInfo.ID == _1)
			{
				return enchantSlotInfo;
			}
		}
		return null;
	}

	public int GetEnchantSlotNum()
	{
		return EnchantSlotInfos.Count;
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoInfo(ConfigDataFaBaoInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		SelIcon_ = _1.SelIcon_;
		Icon_ = _1.Icon_;
		BattleIcon_ = _1.BattleIcon_;
		SmallIcon_ = _1.SmallIcon_;
		Spine_ = _1.Spine_;
		ActorSign_ = _1.ActorSign_;
		CareerTypes_ = _1.CareerTypes_.Clone();
		DefaultBtName_ = _1.DefaultBtName_;
		SoulSlots_ = _1.SoulSlots_.Clone();
		EnchantSlots_ = _1.EnchantSlots_.Clone();
		UnlockCondInfoList_ = _1.UnlockCondInfoList_.Clone();
		UnlockNeedItems_ = _1.UnlockNeedItems_.Clone();
		CharacterID_ = _1.CharacterID_;
		GroupDummy_ = _1.GroupDummy_;
		LineDummy_ = _1.LineDummy_;
		SpneAniName_ = _1.SpneAniName_;
		Sort_ = _1.Sort_;
		NameStrKey_ = _1.NameStrKey_;
		RichNameStrKey_ = _1.RichNameStrKey_;
		FaBaoDescStrKey_ = _1.FaBaoDescStrKey_;
		UnLockTipStrKey_ = _1.UnLockTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoInfo Clone()
	{
		return new ConfigDataFaBaoInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (SelIcon != _1.SelIcon)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (BattleIcon != _1.BattleIcon)
		{
			return false;
		}
		if (SmallIcon != _1.SmallIcon)
		{
			return false;
		}
		if (Spine != _1.Spine)
		{
			return false;
		}
		if (ActorSign != _1.ActorSign)
		{
			return false;
		}
		if (!CareerTypes_.Equals(_1.CareerTypes_))
		{
			return false;
		}
		if (DefaultBtName != _1.DefaultBtName)
		{
			return false;
		}
		if (!SoulSlots_.Equals(_1.SoulSlots_))
		{
			return false;
		}
		if (!EnchantSlots_.Equals(_1.EnchantSlots_))
		{
			return false;
		}
		if (!UnlockCondInfoList_.Equals(_1.UnlockCondInfoList_))
		{
			return false;
		}
		if (!UnlockNeedItems_.Equals(_1.UnlockNeedItems_))
		{
			return false;
		}
		if (CharacterID != _1.CharacterID)
		{
			return false;
		}
		if (GroupDummy != _1.GroupDummy)
		{
			return false;
		}
		if (LineDummy != _1.LineDummy)
		{
			return false;
		}
		if (SpneAniName != _1.SpneAniName)
		{
			return false;
		}
		if (Sort != _1.Sort)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (RichNameStrKey != _1.RichNameStrKey)
		{
			return false;
		}
		if (FaBaoDescStrKey != _1.FaBaoDescStrKey)
		{
			return false;
		}
		if (UnLockTipStrKey != _1.UnLockTipStrKey)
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
		if (Type != FaBaoType.FaBaoType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (SelIcon.Length != 0)
		{
			num ^= SelIcon.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (BattleIcon.Length != 0)
		{
			num ^= BattleIcon.GetHashCode();
		}
		if (SmallIcon.Length != 0)
		{
			num ^= SmallIcon.GetHashCode();
		}
		if (Spine.Length != 0)
		{
			num ^= Spine.GetHashCode();
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num ^= ActorSign.GetHashCode();
		}
		num ^= CareerTypes_.GetHashCode();
		if (DefaultBtName.Length != 0)
		{
			num ^= DefaultBtName.GetHashCode();
		}
		num ^= SoulSlots_.GetHashCode();
		num ^= EnchantSlots_.GetHashCode();
		num ^= UnlockCondInfoList_.GetHashCode();
		num ^= UnlockNeedItems_.GetHashCode();
		if (CharacterID != 0)
		{
			num ^= CharacterID.GetHashCode();
		}
		if (GroupDummy.Length != 0)
		{
			num ^= GroupDummy.GetHashCode();
		}
		if (LineDummy.Length != 0)
		{
			num ^= LineDummy.GetHashCode();
		}
		if (SpneAniName.Length != 0)
		{
			num ^= SpneAniName.GetHashCode();
		}
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (RichNameStrKey.Length != 0)
		{
			num ^= RichNameStrKey.GetHashCode();
		}
		if (FaBaoDescStrKey.Length != 0)
		{
			num ^= FaBaoDescStrKey.GetHashCode();
		}
		if (UnLockTipStrKey.Length != 0)
		{
			num ^= UnLockTipStrKey.GetHashCode();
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
		if (Type != FaBaoType.FaBaoType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (SelIcon.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(SelIcon);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Icon);
		}
		if (BattleIcon.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(BattleIcon);
		}
		if (SmallIcon.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(SmallIcon);
		}
		if (Spine.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(Spine);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(72);
			_1.WriteEnum((int)ActorSign);
		}
		CareerTypes_.WriteTo(_1, _repeated_CareerTypes_codec);
		if (DefaultBtName.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(DefaultBtName);
		}
		SoulSlots_.WriteTo(_1, _repeated_SoulSlots_codec);
		EnchantSlots_.WriteTo(_1, _repeated_EnchantSlots_codec);
		UnlockCondInfoList_.WriteTo(_1, _repeated_UnlockCondInfoList_codec);
		UnlockNeedItems_.WriteTo(_1, _repeated_UnlockNeedItems_codec);
		if (CharacterID != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(CharacterID);
		}
		if (GroupDummy.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(GroupDummy);
		}
		if (LineDummy.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(LineDummy);
		}
		if (SpneAniName.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(SpneAniName);
		}
		if (Sort != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(Sort);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(NameStrKey);
		}
		if (RichNameStrKey.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(RichNameStrKey);
		}
		if (FaBaoDescStrKey.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(FaBaoDescStrKey);
		}
		if (UnLockTipStrKey.Length != 0)
		{
			_1.WriteRawTag(194, 1);
			_1.WriteString(UnLockTipStrKey);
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
		if (Type != FaBaoType.FaBaoType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (SelIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SelIcon);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (BattleIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BattleIcon);
		}
		if (SmallIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SmallIcon);
		}
		if (Spine.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Spine);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActorSign);
		}
		num += CareerTypes_.CalculateSize(_repeated_CareerTypes_codec);
		if (DefaultBtName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefaultBtName);
		}
		num += SoulSlots_.CalculateSize(_repeated_SoulSlots_codec);
		num += EnchantSlots_.CalculateSize(_repeated_EnchantSlots_codec);
		num += UnlockCondInfoList_.CalculateSize(_repeated_UnlockCondInfoList_codec);
		num += UnlockNeedItems_.CalculateSize(_repeated_UnlockNeedItems_codec);
		if (CharacterID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharacterID);
		}
		if (GroupDummy.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GroupDummy);
		}
		if (LineDummy.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(LineDummy);
		}
		if (SpneAniName.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SpneAniName);
		}
		if (Sort != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (RichNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(RichNameStrKey);
		}
		if (FaBaoDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FaBaoDescStrKey);
		}
		if (UnLockTipStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(UnLockTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != FaBaoType.FaBaoType_None)
		{
			Type = _1.Type;
		}
		if (_1.SelIcon.Length != 0)
		{
			SelIcon = _1.SelIcon;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.BattleIcon.Length != 0)
		{
			BattleIcon = _1.BattleIcon;
		}
		if (_1.SmallIcon.Length != 0)
		{
			SmallIcon = _1.SmallIcon;
		}
		if (_1.Spine.Length != 0)
		{
			Spine = _1.Spine;
		}
		if (_1.ActorSign != ActorSign.ActorSign_Unknow)
		{
			ActorSign = _1.ActorSign;
		}
		if (CareerTypes_ == CommonFields.DefaultCareerTypes)
		{
			CareerTypes_ = CommonFields.TempCareerTypes;
			CareerTypes_.Add(_1.CareerTypes_);
			if (CareerTypes_.Count != 0)
			{
				CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
			}
			else
			{
				CareerTypes_ = CommonFields.DefaultCareerTypes;
			}
		}
		else
		{
			CareerTypes_.Add(_1.CareerTypes_);
		}
		if (_1.DefaultBtName.Length != 0)
		{
			DefaultBtName = _1.DefaultBtName;
		}
		if (SoulSlots_ == CommonFields.DefaultInts)
		{
			SoulSlots_ = CommonFields.TempInts;
			SoulSlots_.Add(_1.SoulSlots_);
			if (SoulSlots_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SoulSlots_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SoulSlots_.Add(_1.SoulSlots_);
		}
		if (EnchantSlots_ == CommonFields.DefaultInts)
		{
			EnchantSlots_ = CommonFields.TempInts;
			EnchantSlots_.Add(_1.EnchantSlots_);
			if (EnchantSlots_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EnchantSlots_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EnchantSlots_.Add(_1.EnchantSlots_);
		}
		if (UnlockCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
		{
			UnlockCondInfoList_ = CommonFields.TempFaBaoCondInfos;
			UnlockCondInfoList_.Add(_1.UnlockCondInfoList_);
			if (UnlockCondInfoList_.Count != 0)
			{
				CommonFields.TempFaBaoCondInfos = new RepeatedField<FaBaoCondInfo>();
			}
			else
			{
				UnlockCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;
			}
		}
		else
		{
			UnlockCondInfoList_.Add(_1.UnlockCondInfoList_);
		}
		if (UnlockNeedItems_ == CommonFields.DefaultItemInfos)
		{
			UnlockNeedItems_ = CommonFields.TempItemInfos;
			UnlockNeedItems_.Add(_1.UnlockNeedItems_);
			if (UnlockNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				UnlockNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			UnlockNeedItems_.Add(_1.UnlockNeedItems_);
		}
		if (_1.CharacterID != 0)
		{
			CharacterID = _1.CharacterID;
		}
		if (_1.GroupDummy.Length != 0)
		{
			GroupDummy = _1.GroupDummy;
		}
		if (_1.LineDummy.Length != 0)
		{
			LineDummy = _1.LineDummy;
		}
		if (_1.SpneAniName.Length != 0)
		{
			SpneAniName = _1.SpneAniName;
		}
		if (_1.Sort != 0)
		{
			Sort = _1.Sort;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.RichNameStrKey.Length != 0)
		{
			RichNameStrKey = _1.RichNameStrKey;
		}
		if (_1.FaBaoDescStrKey.Length != 0)
		{
			FaBaoDescStrKey = _1.FaBaoDescStrKey;
		}
		if (_1.UnLockTipStrKey.Length != 0)
		{
			UnLockTipStrKey = _1.UnLockTipStrKey;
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
				Type_ = (FaBaoType)_1.ReadEnum();
				break;
			case 34u:
				SelIcon = string.Intern(_1.ReadString());
				break;
			case 42u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 50u:
				BattleIcon = string.Intern(_1.ReadString());
				break;
			case 58u:
				SmallIcon = string.Intern(_1.ReadString());
				break;
			case 66u:
				Spine = string.Intern(_1.ReadString());
				break;
			case 72u:
				ActorSign_ = (ActorSign)_1.ReadEnum();
				break;
			case 80u:
			case 82u:
				if (CareerTypes_ == CommonFields.DefaultCareerTypes)
				{
					CareerTypes_ = CommonFields.TempCareerTypes;
					CareerTypes_.AddEntriesFrom(_1, _repeated_CareerTypes_codec);
					if (CareerTypes_.Count != 0)
					{
						CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
					}
					else
					{
						CareerTypes_ = CommonFields.DefaultCareerTypes;
					}
				}
				else
				{
					CareerTypes_.AddEntriesFrom(_1, _repeated_CareerTypes_codec);
				}
				break;
			case 90u:
				DefaultBtName = string.Intern(_1.ReadString());
				break;
			case 96u:
			case 98u:
				if (SoulSlots_ == CommonFields.DefaultInts)
				{
					SoulSlots_ = CommonFields.TempInts;
					SoulSlots_.AddEntriesFrom(_1, _repeated_SoulSlots_codec);
					if (SoulSlots_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SoulSlots_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SoulSlots_.AddEntriesFrom(_1, _repeated_SoulSlots_codec);
				}
				break;
			case 104u:
			case 106u:
				if (EnchantSlots_ == CommonFields.DefaultInts)
				{
					EnchantSlots_ = CommonFields.TempInts;
					EnchantSlots_.AddEntriesFrom(_1, _repeated_EnchantSlots_codec);
					if (EnchantSlots_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EnchantSlots_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EnchantSlots_.AddEntriesFrom(_1, _repeated_EnchantSlots_codec);
				}
				break;
			case 114u:
				if (UnlockCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
				{
					UnlockCondInfoList_ = CommonFields.TempFaBaoCondInfos;
					UnlockCondInfoList_.AddEntriesFrom(_1, _repeated_UnlockCondInfoList_codec);
					if (UnlockCondInfoList_.Count != 0)
					{
						CommonFields.TempFaBaoCondInfos = new RepeatedField<FaBaoCondInfo>();
					}
					else
					{
						UnlockCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;
					}
				}
				else
				{
					UnlockCondInfoList_.AddEntriesFrom(_1, _repeated_UnlockCondInfoList_codec);
				}
				break;
			case 122u:
				if (UnlockNeedItems_ == CommonFields.DefaultItemInfos)
				{
					UnlockNeedItems_ = CommonFields.TempItemInfos;
					UnlockNeedItems_.AddEntriesFrom(_1, _repeated_UnlockNeedItems_codec);
					if (UnlockNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						UnlockNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					UnlockNeedItems_.AddEntriesFrom(_1, _repeated_UnlockNeedItems_codec);
				}
				break;
			case 128u:
				CharacterID = _1.ReadInt32();
				break;
			case 138u:
				GroupDummy = string.Intern(_1.ReadString());
				break;
			case 146u:
				LineDummy = string.Intern(_1.ReadString());
				break;
			case 154u:
				SpneAniName = string.Intern(_1.ReadString());
				break;
			case 160u:
				Sort = _1.ReadInt32();
				break;
			case 170u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 178u:
				RichNameStrKey = string.Intern(_1.ReadString());
				break;
			case 186u:
				FaBaoDescStrKey = string.Intern(_1.ReadString());
				break;
			case 194u:
				UnLockTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
