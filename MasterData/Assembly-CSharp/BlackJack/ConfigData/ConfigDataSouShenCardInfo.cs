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

	private static readonly FieldCodec<SouShenTag> _repeated_Tags_codec = FieldCodec.ForEnum(58u, (SouShenTag result) => (int)result, (int result) => (SouShenTag)result);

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
			int  = 0;
			if (!BattleCardGameHelper.IsNormalSkillSpellCard(ID, out ))
			{
				return Icon;
			}
			return ConfigDataLoader.Instance.GetConfigDataSkillInfo().Icon;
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

	public string CardPoolName => ConfigDataUtils._0024kGb(CardPoolNameStrKey);

	public static bool IsOriginalCard(SouShenCardType _1)
	{
		if (_1 == SouShenCardType.SouShenCardType_Monster || _1 == SouShenCardType.SouShenCardType_Spell)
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
	public ConfigDataSouShenCardInfo(ConfigDataSouShenCardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardType_ = _1.CardType_;
		DetailType_ = _1.DetailType_;
		Rarity_ = _1.Rarity_;
		InitCost_ = _1.InitCost_;
		Tags_ = _1.Tags_.Clone();
		Icon_ = _1.Icon_;
		GetPathList_ = _1.GetPathList_.Clone();
		IsNPCOnly_ = _1.IsNPCOnly_;
		IsDisabled_ = _1.IsDisabled_;
		IsSupportSouShen_ = _1.IsSupportSouShen_;
		IsSupportXiyou_ = _1.IsSupportXiyou_;
		CanComposed_ = _1.CanComposed_;
		ComposeNeedItemNum_ = _1.ComposeNeedItemNum_.Clone();
		DecomposeGetItemNum_ = _1.DecomposeGetItemNum_;
		NameStrKey_ = _1.NameStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		CardPoolNameStrKey_ = _1.CardPoolNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardInfo Clone()
	{
		return new ConfigDataSouShenCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCardInfo _1)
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
		if (CardType != _1.CardType)
		{
			return false;
		}
		if (DetailType != _1.DetailType)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (InitCost != _1.InitCost)
		{
			return false;
		}
		if (!Tags_.Equals(_1.Tags_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (!GetPathList_.Equals(_1.GetPathList_))
		{
			return false;
		}
		if (IsNPCOnly != _1.IsNPCOnly)
		{
			return false;
		}
		if (IsDisabled != _1.IsDisabled)
		{
			return false;
		}
		if (IsSupportSouShen != _1.IsSupportSouShen)
		{
			return false;
		}
		if (IsSupportXiyou != _1.IsSupportXiyou)
		{
			return false;
		}
		if (CanComposed != _1.CanComposed)
		{
			return false;
		}
		if (!ComposeNeedItemNum_.Equals(_1.ComposeNeedItemNum_))
		{
			return false;
		}
		if (DecomposeGetItemNum != _1.DecomposeGetItemNum)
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
		if (CardPoolNameStrKey != _1.CardPoolNameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CardType != SouShenCardType.SouShenCardType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)CardType);
		}
		if (DetailType != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DetailType);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)Rarity);
		}
		if (InitCost != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(InitCost);
		}
		Tags_.WriteTo(_1, _repeated_Tags_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(Icon);
		}
		GetPathList_.WriteTo(_1, _repeated_GetPathList_codec);
		if (IsNPCOnly)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(IsNPCOnly);
		}
		if (IsDisabled)
		{
			_1.WriteRawTag(88);
			_1.WriteBool(IsDisabled);
		}
		if (IsSupportSouShen)
		{
			_1.WriteRawTag(96);
			_1.WriteBool(IsSupportSouShen);
		}
		if (IsSupportXiyou)
		{
			_1.WriteRawTag(104);
			_1.WriteBool(IsSupportXiyou);
		}
		if (CanComposed)
		{
			_1.WriteRawTag(112);
			_1.WriteBool(CanComposed);
		}
		ComposeNeedItemNum_.WriteTo(_1, _repeated_ComposeNeedItemNum_codec);
		if (DecomposeGetItemNum != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(DecomposeGetItemNum);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(DescriptionStrKey);
		}
		if (CardPoolNameStrKey.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(CardPoolNameStrKey);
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
	public void MergeFrom(ConfigDataSouShenCardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CardType != SouShenCardType.SouShenCardType_None)
		{
			CardType = _1.CardType;
		}
		if (_1.DetailType != 0)
		{
			DetailType = _1.DetailType;
		}
		if (_1.Rarity != Rarity.Rarity_None)
		{
			Rarity = _1.Rarity;
		}
		if (_1.InitCost != 0)
		{
			InitCost = _1.InitCost;
		}
		if (Tags_ == CommonFields.DefaultSouShenTags)
		{
			Tags_ = CommonFields.TempSouShenTags;
			Tags_.Add(_1.Tags_);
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
			Tags_.Add(_1.Tags_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (GetPathList_ == CommonFields.DefaultGetPathDatas)
		{
			GetPathList_ = CommonFields.TempGetPathDatas;
			GetPathList_.Add(_1.GetPathList_);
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
			GetPathList_.Add(_1.GetPathList_);
		}
		if (_1.IsNPCOnly)
		{
			IsNPCOnly = _1.IsNPCOnly;
		}
		if (_1.IsDisabled)
		{
			IsDisabled = _1.IsDisabled;
		}
		if (_1.IsSupportSouShen)
		{
			IsSupportSouShen = _1.IsSupportSouShen;
		}
		if (_1.IsSupportXiyou)
		{
			IsSupportXiyou = _1.IsSupportXiyou;
		}
		if (_1.CanComposed)
		{
			CanComposed = _1.CanComposed;
		}
		if (ComposeNeedItemNum_ == CommonFields.DefaultComposeItemInfos)
		{
			ComposeNeedItemNum_ = CommonFields.TempComposeItemInfos;
			ComposeNeedItemNum_.Add(_1.ComposeNeedItemNum_);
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
			ComposeNeedItemNum_.Add(_1.ComposeNeedItemNum_);
		}
		if (_1.DecomposeGetItemNum != 0)
		{
			DecomposeGetItemNum = _1.DecomposeGetItemNum;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
		}
		if (_1.CardPoolNameStrKey.Length != 0)
		{
			CardPoolNameStrKey = _1.CardPoolNameStrKey;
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
				CardType_ = (SouShenCardType)_1.ReadEnum();
				break;
			case 32u:
				DetailType = _1.ReadInt32();
				break;
			case 40u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 48u:
				InitCost = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (Tags_ == CommonFields.DefaultSouShenTags)
				{
					Tags_ = CommonFields.TempSouShenTags;
					Tags_.AddEntriesFrom(_1, _repeated_Tags_codec);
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
					Tags_.AddEntriesFrom(_1, _repeated_Tags_codec);
				}
				break;
			case 66u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 74u:
				if (GetPathList_ == CommonFields.DefaultGetPathDatas)
				{
					GetPathList_ = CommonFields.TempGetPathDatas;
					GetPathList_.AddEntriesFrom(_1, _repeated_GetPathList_codec);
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
					GetPathList_.AddEntriesFrom(_1, _repeated_GetPathList_codec);
				}
				break;
			case 80u:
				IsNPCOnly = _1.ReadBool();
				break;
			case 88u:
				IsDisabled = _1.ReadBool();
				break;
			case 96u:
				IsSupportSouShen = _1.ReadBool();
				break;
			case 104u:
				IsSupportXiyou = _1.ReadBool();
				break;
			case 112u:
				CanComposed = _1.ReadBool();
				break;
			case 122u:
				if (ComposeNeedItemNum_ == CommonFields.DefaultComposeItemInfos)
				{
					ComposeNeedItemNum_ = CommonFields.TempComposeItemInfos;
					ComposeNeedItemNum_.AddEntriesFrom(_1, _repeated_ComposeNeedItemNum_codec);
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
					ComposeNeedItemNum_.AddEntriesFrom(_1, _repeated_ComposeNeedItemNum_codec);
				}
				break;
			case 128u:
				DecomposeGetItemNum = _1.ReadInt32();
				break;
			case 138u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 146u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			case 154u:
				CardPoolNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
