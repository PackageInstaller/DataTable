using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenCardInfo : IMessage<ConfigDataSouShenCardInfo>, IMessage, IEquatable<ConfigDataSouShenCardInfo>, IDeepCloneable<ConfigDataSouShenCardInfo>
{
	private static readonly MessageParser<ConfigDataSouShenCardInfo> _parser = new MessageParser<ConfigDataSouShenCardInfo>(() => new ConfigDataSouShenCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardTypeFieldNumber = 3;

	private SouShenCardType CardType_;

	public const int DetailTypeFieldNumber = 4;

	private int DetailType_;

	public const int RarityFieldNumber = 5;

	private Rarity Rarity_;

	public const int InitCostFieldNumber = 6;

	private int InitCost_;

	public const int TagsFieldNumber = 7;

	private static readonly FieldCodec<SouShenTag> _repeated_Tags_codec = FieldCodec.ForEnum(58u, (SouShenTag p1) => (int)p1, (int p1) => (SouShenTag)p1);

	private RepeatedField<SouShenTag> Tags_ = CommonFields.DefaultSouShenTags;

	public const int IconFieldNumber = 8;

	private string Icon_ = "";

	public const int GetPathListFieldNumber = 9;

	private static readonly FieldCodec<GetPathData> _repeated_GetPathList_codec = FieldCodec.ForMessage(74u, GetPathData.Parser);

	private RepeatedField<GetPathData> GetPathList_ = CommonFields.DefaultGetPathDatas;

	public const int IsNPCOnlyFieldNumber = 10;

	private bool IsNPCOnly_;

	public const int IsDisabledFieldNumber = 11;

	private bool IsDisabled_;

	public const int IsSupportSouShenFieldNumber = 12;

	private bool IsSupportSouShen_;

	public const int IsSupportXiyouFieldNumber = 13;

	private bool IsSupportXiyou_;

	public const int CanComposedFieldNumber = 14;

	private bool CanComposed_;

	public const int ComposeNeedItemNumFieldNumber = 15;

	private static readonly FieldCodec<ComposeItemInfo> _repeated_ComposeNeedItemNum_codec = FieldCodec.ForMessage(122u, ComposeItemInfo.Parser);

	private RepeatedField<ComposeItemInfo> ComposeNeedItemNum_ = CommonFields.DefaultComposeItemInfos;

	public const int DecomposeGetItemNumFieldNumber = 16;

	private int DecomposeGetItemNum_;

	public const int NameStrKeyFieldNumber = 17;

	private string NameStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 18;

	private string DescriptionStrKey_ = "";

	public const int CardPoolNameStrKeyFieldNumber = 19;

	private string CardPoolNameStrKey_ = "";

	public string RealIcon
	{
		get
		{
			if (CardType != SouShenCardType.SouShenCardType_Spell)
			{
				return Icon;
			}
			int p = 0;
			if (!BattleCardGameHelper.IsNormalSkillSpellCard(ID, out p))
			{
				return Icon;
			}
			return ConfigDataLoader.Instance.GetConfigDataSkillInfo(p).Icon;
		}
	}

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenCardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SouShenCardType CardType
	{
		get
		{
			return CardType_;
		}
		set
		{
			CardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DetailType
	{
		get
		{
			return DetailType_;
		}
		set
		{
			DetailType_ = value;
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
	public int InitCost
	{
		get
		{
			return InitCost_;
		}
		set
		{
			InitCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SouShenTag> Tags => Tags_;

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
	public RepeatedField<GetPathData> GetPathList => GetPathList_;

	[DebuggerNonUserCode]
	public bool IsNPCOnly
	{
		get
		{
			return IsNPCOnly_;
		}
		set
		{
			IsNPCOnly_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsDisabled
	{
		get
		{
			return IsDisabled_;
		}
		set
		{
			IsDisabled_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSupportSouShen
	{
		get
		{
			return IsSupportSouShen_;
		}
		set
		{
			IsSupportSouShen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSupportXiyou
	{
		get
		{
			return IsSupportXiyou_;
		}
		set
		{
			IsSupportXiyou_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanComposed
	{
		get
		{
			return CanComposed_;
		}
		set
		{
			CanComposed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ComposeItemInfo> ComposeNeedItemNum => ComposeNeedItemNum_;

	[DebuggerNonUserCode]
	public int DecomposeGetItemNum
	{
		get
		{
			return DecomposeGetItemNum_;
		}
		set
		{
			DecomposeGetItemNum_ = value;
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

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public string CardPoolNameStrKey
	{
		get
		{
			return CardPoolNameStrKey_;
		}
		set
		{
			CardPoolNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CardPoolName => ConfigDataUtils._0024Shb(CardPoolNameStrKey);

	public static bool IsOriginalCard(SouShenCardType p1)
	{
		if (p1 == SouShenCardType.SouShenCardType_Monster || p1 == SouShenCardType.SouShenCardType_Spell)
		{
			return true;
		}
		return false;
	}

	public bool IsOriginalCard()
	{
		return IsOriginalCard(CardType);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardInfo(ConfigDataSouShenCardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardType_ = p1.CardType_;
		DetailType_ = p1.DetailType_;
		Rarity_ = p1.Rarity_;
		InitCost_ = p1.InitCost_;
		Tags_ = p1.Tags_.Clone();
		Icon_ = p1.Icon_;
		GetPathList_ = p1.GetPathList_.Clone();
		IsNPCOnly_ = p1.IsNPCOnly_;
		IsDisabled_ = p1.IsDisabled_;
		IsSupportSouShen_ = p1.IsSupportSouShen_;
		IsSupportXiyou_ = p1.IsSupportXiyou_;
		CanComposed_ = p1.CanComposed_;
		ComposeNeedItemNum_ = p1.ComposeNeedItemNum_.Clone();
		DecomposeGetItemNum_ = p1.DecomposeGetItemNum_;
		NameStrKey_ = p1.NameStrKey_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		CardPoolNameStrKey_ = p1.CardPoolNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardInfo Clone()
	{
		return new ConfigDataSouShenCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCardInfo p1)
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
		if (CardType != p1.CardType)
		{
			return false;
		}
		if (DetailType != p1.DetailType)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (InitCost != p1.InitCost)
		{
			return false;
		}
		if (!Tags_.Equals(p1.Tags_))
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (!GetPathList_.Equals(p1.GetPathList_))
		{
			return false;
		}
		if (IsNPCOnly != p1.IsNPCOnly)
		{
			return false;
		}
		if (IsDisabled != p1.IsDisabled)
		{
			return false;
		}
		if (IsSupportSouShen != p1.IsSupportSouShen)
		{
			return false;
		}
		if (IsSupportXiyou != p1.IsSupportXiyou)
		{
			return false;
		}
		if (CanComposed != p1.CanComposed)
		{
			return false;
		}
		if (!ComposeNeedItemNum_.Equals(p1.ComposeNeedItemNum_))
		{
			return false;
		}
		if (DecomposeGetItemNum != p1.DecomposeGetItemNum)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
		{
			return false;
		}
		if (CardPoolNameStrKey != p1.CardPoolNameStrKey)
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
		if (CardType != SouShenCardType.SouShenCardType_None)
		{
			num ^= CardType.GetHashCode();
		}
		if (DetailType != 0)
		{
			num ^= DetailType.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (InitCost != 0)
		{
			num ^= InitCost.GetHashCode();
		}
		num ^= Tags_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		num ^= GetPathList_.GetHashCode();
		if (IsNPCOnly)
		{
			num ^= IsNPCOnly.GetHashCode();
		}
		if (IsDisabled)
		{
			num ^= IsDisabled.GetHashCode();
		}
		if (IsSupportSouShen)
		{
			num ^= IsSupportSouShen.GetHashCode();
		}
		if (IsSupportXiyou)
		{
			num ^= IsSupportXiyou.GetHashCode();
		}
		if (CanComposed)
		{
			num ^= CanComposed.GetHashCode();
		}
		num ^= ComposeNeedItemNum_.GetHashCode();
		if (DecomposeGetItemNum != 0)
		{
			num ^= DecomposeGetItemNum.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
		}
		if (CardPoolNameStrKey.Length != 0)
		{
			num ^= CardPoolNameStrKey.GetHashCode();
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
		if (CardType != SouShenCardType.SouShenCardType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)CardType);
		}
		if (DetailType != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DetailType);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)Rarity);
		}
		if (InitCost != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(InitCost);
		}
		Tags_.WriteTo(p1, _repeated_Tags_codec);
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Icon);
		}
		GetPathList_.WriteTo(p1, _repeated_GetPathList_codec);
		if (IsNPCOnly)
		{
			p1.WriteRawTag(80);
			p1.WriteBool(IsNPCOnly);
		}
		if (IsDisabled)
		{
			p1.WriteRawTag(88);
			p1.WriteBool(IsDisabled);
		}
		if (IsSupportSouShen)
		{
			p1.WriteRawTag(96);
			p1.WriteBool(IsSupportSouShen);
		}
		if (IsSupportXiyou)
		{
			p1.WriteRawTag(104);
			p1.WriteBool(IsSupportXiyou);
		}
		if (CanComposed)
		{
			p1.WriteRawTag(112);
			p1.WriteBool(CanComposed);
		}
		ComposeNeedItemNum_.WriteTo(p1, _repeated_ComposeNeedItemNum_codec);
		if (DecomposeGetItemNum != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(DecomposeGetItemNum);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(DescriptionStrKey);
		}
		if (CardPoolNameStrKey.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(CardPoolNameStrKey);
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
		if (CardType != SouShenCardType.SouShenCardType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CardType);
		}
		if (DetailType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DetailType);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (InitCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitCost);
		}
		num += Tags_.CalculateSize(_repeated_Tags_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		num += GetPathList_.CalculateSize(_repeated_GetPathList_codec);
		if (IsNPCOnly)
		{
			num += 2;
		}
		if (IsDisabled)
		{
			num += 2;
		}
		if (IsSupportSouShen)
		{
			num += 2;
		}
		if (IsSupportXiyou)
		{
			num += 2;
		}
		if (CanComposed)
		{
			num += 2;
		}
		num += ComposeNeedItemNum_.CalculateSize(_repeated_ComposeNeedItemNum_codec);
		if (DecomposeGetItemNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DecomposeGetItemNum);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (CardPoolNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CardPoolNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenCardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CardType != SouShenCardType.SouShenCardType_None)
		{
			CardType = p1.CardType;
		}
		if (p1.DetailType != 0)
		{
			DetailType = p1.DetailType;
		}
		if (p1.Rarity != Rarity.Rarity_None)
		{
			Rarity = p1.Rarity;
		}
		if (p1.InitCost != 0)
		{
			InitCost = p1.InitCost;
		}
		if (Tags_ == CommonFields.DefaultSouShenTags)
		{
			Tags_ = CommonFields.TempSouShenTags;
			Tags_.Add(p1.Tags_);
			if (Tags_.Count != 0)
			{
				CommonFields.TempSouShenTags = new RepeatedField<SouShenTag>();
			}
			else
			{
				Tags_ = CommonFields.DefaultSouShenTags;
			}
		}
		else
		{
			Tags_.Add(p1.Tags_);
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (GetPathList_ == CommonFields.DefaultGetPathDatas)
		{
			GetPathList_ = CommonFields.TempGetPathDatas;
			GetPathList_.Add(p1.GetPathList_);
			if (GetPathList_.Count != 0)
			{
				CommonFields.TempGetPathDatas = new RepeatedField<GetPathData>();
			}
			else
			{
				GetPathList_ = CommonFields.DefaultGetPathDatas;
			}
		}
		else
		{
			GetPathList_.Add(p1.GetPathList_);
		}
		if (p1.IsNPCOnly)
		{
			IsNPCOnly = p1.IsNPCOnly;
		}
		if (p1.IsDisabled)
		{
			IsDisabled = p1.IsDisabled;
		}
		if (p1.IsSupportSouShen)
		{
			IsSupportSouShen = p1.IsSupportSouShen;
		}
		if (p1.IsSupportXiyou)
		{
			IsSupportXiyou = p1.IsSupportXiyou;
		}
		if (p1.CanComposed)
		{
			CanComposed = p1.CanComposed;
		}
		if (ComposeNeedItemNum_ == CommonFields.DefaultComposeItemInfos)
		{
			ComposeNeedItemNum_ = CommonFields.TempComposeItemInfos;
			ComposeNeedItemNum_.Add(p1.ComposeNeedItemNum_);
			if (ComposeNeedItemNum_.Count != 0)
			{
				CommonFields.TempComposeItemInfos = new RepeatedField<ComposeItemInfo>();
			}
			else
			{
				ComposeNeedItemNum_ = CommonFields.DefaultComposeItemInfos;
			}
		}
		else
		{
			ComposeNeedItemNum_.Add(p1.ComposeNeedItemNum_);
		}
		if (p1.DecomposeGetItemNum != 0)
		{
			DecomposeGetItemNum = p1.DecomposeGetItemNum;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = p1.DescriptionStrKey;
		}
		if (p1.CardPoolNameStrKey.Length != 0)
		{
			CardPoolNameStrKey = p1.CardPoolNameStrKey;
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
				CardType_ = (SouShenCardType)p1.ReadEnum();
				break;
			case 32u:
				DetailType = p1.ReadInt32();
				break;
			case 40u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 48u:
				InitCost = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (Tags_ == CommonFields.DefaultSouShenTags)
				{
					Tags_ = CommonFields.TempSouShenTags;
					Tags_.AddEntriesFrom(p1, _repeated_Tags_codec);
					if (Tags_.Count != 0)
					{
						CommonFields.TempSouShenTags = new RepeatedField<SouShenTag>();
					}
					else
					{
						Tags_ = CommonFields.DefaultSouShenTags;
					}
				}
				else
				{
					Tags_.AddEntriesFrom(p1, _repeated_Tags_codec);
				}
				break;
			case 66u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 74u:
				if (GetPathList_ == CommonFields.DefaultGetPathDatas)
				{
					GetPathList_ = CommonFields.TempGetPathDatas;
					GetPathList_.AddEntriesFrom(p1, _repeated_GetPathList_codec);
					if (GetPathList_.Count != 0)
					{
						CommonFields.TempGetPathDatas = new RepeatedField<GetPathData>();
					}
					else
					{
						GetPathList_ = CommonFields.DefaultGetPathDatas;
					}
				}
				else
				{
					GetPathList_.AddEntriesFrom(p1, _repeated_GetPathList_codec);
				}
				break;
			case 80u:
				IsNPCOnly = p1.ReadBool();
				break;
			case 88u:
				IsDisabled = p1.ReadBool();
				break;
			case 96u:
				IsSupportSouShen = p1.ReadBool();
				break;
			case 104u:
				IsSupportXiyou = p1.ReadBool();
				break;
			case 112u:
				CanComposed = p1.ReadBool();
				break;
			case 122u:
				if (ComposeNeedItemNum_ == CommonFields.DefaultComposeItemInfos)
				{
					ComposeNeedItemNum_ = CommonFields.TempComposeItemInfos;
					ComposeNeedItemNum_.AddEntriesFrom(p1, _repeated_ComposeNeedItemNum_codec);
					if (ComposeNeedItemNum_.Count != 0)
					{
						CommonFields.TempComposeItemInfos = new RepeatedField<ComposeItemInfo>();
					}
					else
					{
						ComposeNeedItemNum_ = CommonFields.DefaultComposeItemInfos;
					}
				}
				else
				{
					ComposeNeedItemNum_.AddEntriesFrom(p1, _repeated_ComposeNeedItemNum_codec);
				}
				break;
			case 128u:
				DecomposeGetItemNum = p1.ReadInt32();
				break;
			case 138u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 146u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			case 154u:
				CardPoolNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
