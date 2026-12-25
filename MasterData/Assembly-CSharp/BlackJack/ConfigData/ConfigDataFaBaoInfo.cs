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

	private static readonly FieldCodec<CareerType> _repeated_CareerTypes_codec = FieldCodec.ForEnum(82u, (CareerType p1) => (int)p1, (int p1) => (CareerType)p1);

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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string NameRichName => ConfigDataUtils._0024Shb(RichNameStrKey);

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

	public string FaBaoDesc => ConfigDataUtils._0024Shb(FaBaoDescStrKey);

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

	public string UnLockTipStr => ConfigDataUtils._0024Shb(UnLockTipStrKey);

	public bool IsDevType()
	{
		return Type == FaBaoType.FaBaoType_Development;
	}

	public int GetLevelMax()
	{
		return LevelInfos.Count;
	}

	public ConfigDataFaBaoLevelInfo GetLevelInfo(int p1)
	{
		p1--;
		if (p1 < 0 || p1 >= LevelInfos.Count)
		{
			return null;
		}
		return LevelInfos.get_Item(p1);
	}

	public ConfigDataFaBaoSoulSlotInfo GetSoulSlotInfo(int p1)
	{
		if (p1 < 0 || p1 >= SoulSlotInfos.Count)
		{
			return null;
		}
		return SoulSlotInfos.get_Item(p1);
	}

	public ConfigDataFaBaoSoulSlotInfo GetSoulSlotInfoById(int p1)
	{
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in SoulSlotInfos)
		{
			if (soulSlotInfo.ID == p1)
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

	public ConfigDataFaBaoEnchantSlotInfo GetEnchantSlotInfoById(int p1)
	{
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in EnchantSlotInfos)
		{
			if (enchantSlotInfo.ID == p1)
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
	public ConfigDataFaBaoInfo(ConfigDataFaBaoInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		SelIcon_ = p1.SelIcon_;
		Icon_ = p1.Icon_;
		BattleIcon_ = p1.BattleIcon_;
		SmallIcon_ = p1.SmallIcon_;
		Spine_ = p1.Spine_;
		ActorSign_ = p1.ActorSign_;
		CareerTypes_ = p1.CareerTypes_.Clone();
		DefaultBtName_ = p1.DefaultBtName_;
		SoulSlots_ = p1.SoulSlots_.Clone();
		EnchantSlots_ = p1.EnchantSlots_.Clone();
		UnlockCondInfoList_ = p1.UnlockCondInfoList_.Clone();
		UnlockNeedItems_ = p1.UnlockNeedItems_.Clone();
		CharacterID_ = p1.CharacterID_;
		GroupDummy_ = p1.GroupDummy_;
		LineDummy_ = p1.LineDummy_;
		SpneAniName_ = p1.SpneAniName_;
		Sort_ = p1.Sort_;
		NameStrKey_ = p1.NameStrKey_;
		RichNameStrKey_ = p1.RichNameStrKey_;
		FaBaoDescStrKey_ = p1.FaBaoDescStrKey_;
		UnLockTipStrKey_ = p1.UnLockTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoInfo Clone()
	{
		return new ConfigDataFaBaoInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (SelIcon != p1.SelIcon)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (BattleIcon != p1.BattleIcon)
		{
			return false;
		}
		if (SmallIcon != p1.SmallIcon)
		{
			return false;
		}
		if (Spine != p1.Spine)
		{
			return false;
		}
		if (ActorSign != p1.ActorSign)
		{
			return false;
		}
		if (!CareerTypes_.Equals(p1.CareerTypes_))
		{
			return false;
		}
		if (DefaultBtName != p1.DefaultBtName)
		{
			return false;
		}
		if (!SoulSlots_.Equals(p1.SoulSlots_))
		{
			return false;
		}
		if (!EnchantSlots_.Equals(p1.EnchantSlots_))
		{
			return false;
		}
		if (!UnlockCondInfoList_.Equals(p1.UnlockCondInfoList_))
		{
			return false;
		}
		if (!UnlockNeedItems_.Equals(p1.UnlockNeedItems_))
		{
			return false;
		}
		if (CharacterID != p1.CharacterID)
		{
			return false;
		}
		if (GroupDummy != p1.GroupDummy)
		{
			return false;
		}
		if (LineDummy != p1.LineDummy)
		{
			return false;
		}
		if (SpneAniName != p1.SpneAniName)
		{
			return false;
		}
		if (Sort != p1.Sort)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (RichNameStrKey != p1.RichNameStrKey)
		{
			return false;
		}
		if (FaBaoDescStrKey != p1.FaBaoDescStrKey)
		{
			return false;
		}
		if (UnLockTipStrKey != p1.UnLockTipStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Type != FaBaoType.FaBaoType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (SelIcon.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(SelIcon);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Icon);
		}
		if (BattleIcon.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(BattleIcon);
		}
		if (SmallIcon.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(SmallIcon);
		}
		if (Spine.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Spine);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)ActorSign);
		}
		CareerTypes_.WriteTo(p1, _repeated_CareerTypes_codec);
		if (DefaultBtName.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(DefaultBtName);
		}
		SoulSlots_.WriteTo(p1, _repeated_SoulSlots_codec);
		EnchantSlots_.WriteTo(p1, _repeated_EnchantSlots_codec);
		UnlockCondInfoList_.WriteTo(p1, _repeated_UnlockCondInfoList_codec);
		UnlockNeedItems_.WriteTo(p1, _repeated_UnlockNeedItems_codec);
		if (CharacterID != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(CharacterID);
		}
		if (GroupDummy.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(GroupDummy);
		}
		if (LineDummy.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(LineDummy);
		}
		if (SpneAniName.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(SpneAniName);
		}
		if (Sort != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(Sort);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteString(NameStrKey);
		}
		if (RichNameStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(RichNameStrKey);
		}
		if (FaBaoDescStrKey.Length != 0)
		{
			p1.WriteRawTag(186, 1);
			p1.WriteString(FaBaoDescStrKey);
		}
		if (UnLockTipStrKey.Length != 0)
		{
			p1.WriteRawTag(194, 1);
			p1.WriteString(UnLockTipStrKey);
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
	public void MergeFrom(ConfigDataFaBaoInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != FaBaoType.FaBaoType_None)
		{
			Type = p1.Type;
		}
		if (p1.SelIcon.Length != 0)
		{
			SelIcon = p1.SelIcon;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.BattleIcon.Length != 0)
		{
			BattleIcon = p1.BattleIcon;
		}
		if (p1.SmallIcon.Length != 0)
		{
			SmallIcon = p1.SmallIcon;
		}
		if (p1.Spine.Length != 0)
		{
			Spine = p1.Spine;
		}
		if (p1.ActorSign != ActorSign.ActorSign_Unknow)
		{
			ActorSign = p1.ActorSign;
		}
		if (CareerTypes_ == CommonFields.DefaultCareerTypes)
		{
			CareerTypes_ = CommonFields.TempCareerTypes;
			CareerTypes_.Add(p1.CareerTypes_);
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
			CareerTypes_.Add(p1.CareerTypes_);
		}
		if (p1.DefaultBtName.Length != 0)
		{
			DefaultBtName = p1.DefaultBtName;
		}
		if (SoulSlots_ == CommonFields.DefaultInts)
		{
			SoulSlots_ = CommonFields.TempInts;
			SoulSlots_.Add(p1.SoulSlots_);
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
			SoulSlots_.Add(p1.SoulSlots_);
		}
		if (EnchantSlots_ == CommonFields.DefaultInts)
		{
			EnchantSlots_ = CommonFields.TempInts;
			EnchantSlots_.Add(p1.EnchantSlots_);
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
			EnchantSlots_.Add(p1.EnchantSlots_);
		}
		if (UnlockCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
		{
			UnlockCondInfoList_ = CommonFields.TempFaBaoCondInfos;
			UnlockCondInfoList_.Add(p1.UnlockCondInfoList_);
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
			UnlockCondInfoList_.Add(p1.UnlockCondInfoList_);
		}
		if (UnlockNeedItems_ == CommonFields.DefaultItemInfos)
		{
			UnlockNeedItems_ = CommonFields.TempItemInfos;
			UnlockNeedItems_.Add(p1.UnlockNeedItems_);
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
			UnlockNeedItems_.Add(p1.UnlockNeedItems_);
		}
		if (p1.CharacterID != 0)
		{
			CharacterID = p1.CharacterID;
		}
		if (p1.GroupDummy.Length != 0)
		{
			GroupDummy = p1.GroupDummy;
		}
		if (p1.LineDummy.Length != 0)
		{
			LineDummy = p1.LineDummy;
		}
		if (p1.SpneAniName.Length != 0)
		{
			SpneAniName = p1.SpneAniName;
		}
		if (p1.Sort != 0)
		{
			Sort = p1.Sort;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.RichNameStrKey.Length != 0)
		{
			RichNameStrKey = p1.RichNameStrKey;
		}
		if (p1.FaBaoDescStrKey.Length != 0)
		{
			FaBaoDescStrKey = p1.FaBaoDescStrKey;
		}
		if (p1.UnLockTipStrKey.Length != 0)
		{
			UnLockTipStrKey = p1.UnLockTipStrKey;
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
				Type_ = (FaBaoType)p1.ReadEnum();
				break;
			case 34u:
				SelIcon = string.Intern(p1.ReadString());
				break;
			case 42u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 50u:
				BattleIcon = string.Intern(p1.ReadString());
				break;
			case 58u:
				SmallIcon = string.Intern(p1.ReadString());
				break;
			case 66u:
				Spine = string.Intern(p1.ReadString());
				break;
			case 72u:
				ActorSign_ = (ActorSign)p1.ReadEnum();
				break;
			case 80u:
			case 82u:
				if (CareerTypes_ == CommonFields.DefaultCareerTypes)
				{
					CareerTypes_ = CommonFields.TempCareerTypes;
					CareerTypes_.AddEntriesFrom(p1, _repeated_CareerTypes_codec);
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
					CareerTypes_.AddEntriesFrom(p1, _repeated_CareerTypes_codec);
				}
				break;
			case 90u:
				DefaultBtName = string.Intern(p1.ReadString());
				break;
			case 96u:
			case 98u:
				if (SoulSlots_ == CommonFields.DefaultInts)
				{
					SoulSlots_ = CommonFields.TempInts;
					SoulSlots_.AddEntriesFrom(p1, _repeated_SoulSlots_codec);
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
					SoulSlots_.AddEntriesFrom(p1, _repeated_SoulSlots_codec);
				}
				break;
			case 104u:
			case 106u:
				if (EnchantSlots_ == CommonFields.DefaultInts)
				{
					EnchantSlots_ = CommonFields.TempInts;
					EnchantSlots_.AddEntriesFrom(p1, _repeated_EnchantSlots_codec);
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
					EnchantSlots_.AddEntriesFrom(p1, _repeated_EnchantSlots_codec);
				}
				break;
			case 114u:
				if (UnlockCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
				{
					UnlockCondInfoList_ = CommonFields.TempFaBaoCondInfos;
					UnlockCondInfoList_.AddEntriesFrom(p1, _repeated_UnlockCondInfoList_codec);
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
					UnlockCondInfoList_.AddEntriesFrom(p1, _repeated_UnlockCondInfoList_codec);
				}
				break;
			case 122u:
				if (UnlockNeedItems_ == CommonFields.DefaultItemInfos)
				{
					UnlockNeedItems_ = CommonFields.TempItemInfos;
					UnlockNeedItems_.AddEntriesFrom(p1, _repeated_UnlockNeedItems_codec);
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
					UnlockNeedItems_.AddEntriesFrom(p1, _repeated_UnlockNeedItems_codec);
				}
				break;
			case 128u:
				CharacterID = p1.ReadInt32();
				break;
			case 138u:
				GroupDummy = string.Intern(p1.ReadString());
				break;
			case 146u:
				LineDummy = string.Intern(p1.ReadString());
				break;
			case 154u:
				SpneAniName = string.Intern(p1.ReadString());
				break;
			case 160u:
				Sort = p1.ReadInt32();
				break;
			case 170u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 178u:
				RichNameStrKey = string.Intern(p1.ReadString());
				break;
			case 186u:
				FaBaoDescStrKey = string.Intern(p1.ReadString());
				break;
			case 194u:
				UnLockTipStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
