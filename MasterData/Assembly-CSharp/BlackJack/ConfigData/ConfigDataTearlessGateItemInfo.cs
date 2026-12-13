using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateItemInfo : IMessage<ConfigDataTearlessGateItemInfo>, IMessage, IEquatable<ConfigDataTearlessGateItemInfo>, IDeepCloneable<ConfigDataTearlessGateItemInfo>
{
	public List<ConfigDataTearlessGateEffectInfo> EffectConfs = new List<ConfigDataTearlessGateEffectInfo>();

	private static readonly MessageParser<ConfigDataTearlessGateItemInfo> _parser = new MessageParser<ConfigDataTearlessGateItemInfo>(() => new ConfigDataTearlessGateItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemTypeFieldNumber = 3;

	private TearlessGateItemType ItemType_;

	public const int SignFieldNumber = 4;

	private ActorSign Sign_;

	public const int IsRepeatFieldNumber = 5;

	private bool IsRepeat_;

	public const int EffectsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_Effects_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> Effects_ = CommonFields.DefaultInts;

	public const int RewardFieldNumber = 7;

	private int Reward_;

	public const int IsMustHitFieldNumber = 8;

	private bool IsMustHit_;

	public const int EfxldFieldNumber = 9;

	private int Efxld_;

	public const int MaxCountFieldNumber = 10;

	private int MaxCount_;

	public const int RecycleExchangeItemsFieldNumber = 11;

	private static readonly FieldCodec<ItemInfo> _repeated_RecycleExchangeItems_codec = FieldCodec.ForMessage(90u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> RecycleExchangeItems_ = CommonFields.DefaultItemInfos;

	public const int ShowEffectBufsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_ShowEffectBufs_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> ShowEffectBufs_ = CommonFields.DefaultInts;

	public const int IsMultipleFieldNumber = 13;

	private bool IsMultiple_;

	public const int FunctioniconFieldNumber = 14;

	private string Functionicon_ = "";

	public const int TypeiconFieldNumber = 15;

	private string Typeicon_ = "";

	public const int ShowPropertiesListFieldNumber = 16;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_ShowPropertiesList_codec = FieldCodec.ForMessage(130u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> ShowPropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int ScoreFieldNumber = 17;

	private int Score_;

	public const int SoundFieldNumber = 18;

	private string Sound_ = "";

	public const int DescStrKeyFieldNumber = 19;

	private string DescStrKey_ = "";

	public const int FieldStrKeyFieldNumber = 20;

	private string FieldStrKey_ = "";

	public const int FieldTipStrKeyFieldNumber = 21;

	private string FieldTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TearlessGateItemType ItemType
	{
		get
		{
			return ItemType_;
		}
		set
		{
			ItemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActorSign Sign
	{
		get
		{
			return Sign_;
		}
		set
		{
			Sign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRepeat
	{
		get
		{
			return IsRepeat_;
		}
		set
		{
			IsRepeat_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Effects => Effects_;

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsMustHit
	{
		get
		{
			return IsMustHit_;
		}
		set
		{
			IsMustHit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Efxld
	{
		get
		{
			return Efxld_;
		}
		set
		{
			Efxld_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxCount
	{
		get
		{
			return MaxCount_;
		}
		set
		{
			MaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> RecycleExchangeItems => RecycleExchangeItems_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowEffectBufs => ShowEffectBufs_;

	[DebuggerNonUserCode]
	public bool IsMultiple
	{
		get
		{
			return IsMultiple_;
		}
		set
		{
			IsMultiple_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Functionicon
	{
		get
		{
			return Functionicon_;
		}
		set
		{
			Functionicon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Typeicon
	{
		get
		{
			return Typeicon_;
		}
		set
		{
			Typeicon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> ShowPropertiesList => ShowPropertiesList_;

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Sound
	{
		get
		{
			return Sound_;
		}
		set
		{
			Sound_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public string FieldStrKey
	{
		get
		{
			return FieldStrKey_;
		}
		set
		{
			FieldStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Field => ConfigDataUtils._0024MGb(FieldStrKey);

	[DebuggerNonUserCode]
	public string FieldTipStrKey
	{
		get
		{
			return FieldTipStrKey_;
		}
		set
		{
			FieldTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FieldTip => ConfigDataUtils._0024MGb(FieldTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateItemInfo(ConfigDataTearlessGateItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ItemType_ = _1.ItemType_;
		Sign_ = _1.Sign_;
		IsRepeat_ = _1.IsRepeat_;
		Effects_ = _1.Effects_.Clone();
		Reward_ = _1.Reward_;
		IsMustHit_ = _1.IsMustHit_;
		Efxld_ = _1.Efxld_;
		MaxCount_ = _1.MaxCount_;
		RecycleExchangeItems_ = _1.RecycleExchangeItems_.Clone();
		ShowEffectBufs_ = _1.ShowEffectBufs_.Clone();
		IsMultiple_ = _1.IsMultiple_;
		Functionicon_ = _1.Functionicon_;
		Typeicon_ = _1.Typeicon_;
		ShowPropertiesList_ = _1.ShowPropertiesList_.Clone();
		Score_ = _1.Score_;
		Sound_ = _1.Sound_;
		DescStrKey_ = _1.DescStrKey_;
		FieldStrKey_ = _1.FieldStrKey_;
		FieldTipStrKey_ = _1.FieldTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateItemInfo Clone()
	{
		return new ConfigDataTearlessGateItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateItemInfo _1)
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
		if (ItemType != _1.ItemType)
		{
			return false;
		}
		if (Sign != _1.Sign)
		{
			return false;
		}
		if (IsRepeat != _1.IsRepeat)
		{
			return false;
		}
		if (!Effects_.Equals(_1.Effects_))
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (IsMustHit != _1.IsMustHit)
		{
			return false;
		}
		if (Efxld != _1.Efxld)
		{
			return false;
		}
		if (MaxCount != _1.MaxCount)
		{
			return false;
		}
		if (!RecycleExchangeItems_.Equals(_1.RecycleExchangeItems_))
		{
			return false;
		}
		if (!ShowEffectBufs_.Equals(_1.ShowEffectBufs_))
		{
			return false;
		}
		if (IsMultiple != _1.IsMultiple)
		{
			return false;
		}
		if (Functionicon != _1.Functionicon)
		{
			return false;
		}
		if (Typeicon != _1.Typeicon)
		{
			return false;
		}
		if (!ShowPropertiesList_.Equals(_1.ShowPropertiesList_))
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (Sound != _1.Sound)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (FieldStrKey != _1.FieldStrKey)
		{
			return false;
		}
		if (FieldTipStrKey != _1.FieldTipStrKey)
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
		if (ItemType != TearlessGateItemType.TearlessGateItemType_None)
		{
			num ^= ItemType.GetHashCode();
		}
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num ^= Sign.GetHashCode();
		}
		if (IsRepeat)
		{
			num ^= IsRepeat.GetHashCode();
		}
		num ^= Effects_.GetHashCode();
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (IsMustHit)
		{
			num ^= IsMustHit.GetHashCode();
		}
		if (Efxld != 0)
		{
			num ^= Efxld.GetHashCode();
		}
		if (MaxCount != 0)
		{
			num ^= MaxCount.GetHashCode();
		}
		num ^= RecycleExchangeItems_.GetHashCode();
		num ^= ShowEffectBufs_.GetHashCode();
		if (IsMultiple)
		{
			num ^= IsMultiple.GetHashCode();
		}
		if (Functionicon.Length != 0)
		{
			num ^= Functionicon.GetHashCode();
		}
		if (Typeicon.Length != 0)
		{
			num ^= Typeicon.GetHashCode();
		}
		num ^= ShowPropertiesList_.GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Sound.Length != 0)
		{
			num ^= Sound.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (FieldStrKey.Length != 0)
		{
			num ^= FieldStrKey.GetHashCode();
		}
		if (FieldTipStrKey.Length != 0)
		{
			num ^= FieldTipStrKey.GetHashCode();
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
		if (ItemType != TearlessGateItemType.TearlessGateItemType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ItemType);
		}
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Sign);
		}
		if (IsRepeat)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsRepeat);
		}
		Effects_.WriteTo(_1, _repeated_Effects_codec);
		if (Reward != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Reward);
		}
		if (IsMustHit)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsMustHit);
		}
		if (Efxld != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Efxld);
		}
		if (MaxCount != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(MaxCount);
		}
		RecycleExchangeItems_.WriteTo(_1, _repeated_RecycleExchangeItems_codec);
		ShowEffectBufs_.WriteTo(_1, _repeated_ShowEffectBufs_codec);
		if (IsMultiple)
		{
			_1.WriteRawTag(104);
			_1.WriteBool(IsMultiple);
		}
		if (Functionicon.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(Functionicon);
		}
		if (Typeicon.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(Typeicon);
		}
		ShowPropertiesList_.WriteTo(_1, _repeated_ShowPropertiesList_codec);
		if (Score != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(Score);
		}
		if (Sound.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(Sound);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(DescStrKey);
		}
		if (FieldStrKey.Length != 0)
		{
			_1.WriteRawTag(162, 1);
			_1.WriteString(FieldStrKey);
		}
		if (FieldTipStrKey.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(FieldTipStrKey);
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
		if (ItemType != TearlessGateItemType.TearlessGateItemType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ItemType);
		}
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Sign);
		}
		if (IsRepeat)
		{
			num += 2;
		}
		num += Effects_.CalculateSize(_repeated_Effects_codec);
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (IsMustHit)
		{
			num += 2;
		}
		if (Efxld != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Efxld);
		}
		if (MaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCount);
		}
		num += RecycleExchangeItems_.CalculateSize(_repeated_RecycleExchangeItems_codec);
		num += ShowEffectBufs_.CalculateSize(_repeated_ShowEffectBufs_codec);
		if (IsMultiple)
		{
			num += 2;
		}
		if (Functionicon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Functionicon);
		}
		if (Typeicon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Typeicon);
		}
		num += ShowPropertiesList_.CalculateSize(_repeated_ShowPropertiesList_codec);
		if (Score != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Sound.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Sound);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (FieldStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FieldStrKey);
		}
		if (FieldTipStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FieldTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ItemType != TearlessGateItemType.TearlessGateItemType_None)
		{
			ItemType = _1.ItemType;
		}
		if (_1.Sign != ActorSign.ActorSign_Unknow)
		{
			Sign = _1.Sign;
		}
		if (_1.IsRepeat)
		{
			IsRepeat = _1.IsRepeat;
		}
		if (Effects_ == CommonFields.DefaultInts)
		{
			Effects_ = CommonFields.TempInts;
			Effects_.Add(_1.Effects_);
			if (Effects_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Effects_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Effects_.Add(_1.Effects_);
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (_1.IsMustHit)
		{
			IsMustHit = _1.IsMustHit;
		}
		if (_1.Efxld != 0)
		{
			Efxld = _1.Efxld;
		}
		if (_1.MaxCount != 0)
		{
			MaxCount = _1.MaxCount;
		}
		if (RecycleExchangeItems_ == CommonFields.DefaultItemInfos)
		{
			RecycleExchangeItems_ = CommonFields.TempItemInfos;
			RecycleExchangeItems_.Add(_1.RecycleExchangeItems_);
			if (RecycleExchangeItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				RecycleExchangeItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			RecycleExchangeItems_.Add(_1.RecycleExchangeItems_);
		}
		if (ShowEffectBufs_ == CommonFields.DefaultInts)
		{
			ShowEffectBufs_ = CommonFields.TempInts;
			ShowEffectBufs_.Add(_1.ShowEffectBufs_);
			if (ShowEffectBufs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ShowEffectBufs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ShowEffectBufs_.Add(_1.ShowEffectBufs_);
		}
		if (_1.IsMultiple)
		{
			IsMultiple = _1.IsMultiple;
		}
		if (_1.Functionicon.Length != 0)
		{
			Functionicon = _1.Functionicon;
		}
		if (_1.Typeicon.Length != 0)
		{
			Typeicon = _1.Typeicon;
		}
		if (ShowPropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			ShowPropertiesList_ = CommonFields.TempCommonPropertyInfos;
			ShowPropertiesList_.Add(_1.ShowPropertiesList_);
			if (ShowPropertiesList_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				ShowPropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			ShowPropertiesList_.Add(_1.ShowPropertiesList_);
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		if (_1.Sound.Length != 0)
		{
			Sound = _1.Sound;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.FieldStrKey.Length != 0)
		{
			FieldStrKey = _1.FieldStrKey;
		}
		if (_1.FieldTipStrKey.Length != 0)
		{
			FieldTipStrKey = _1.FieldTipStrKey;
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
				ItemType_ = (TearlessGateItemType)_1.ReadEnum();
				break;
			case 32u:
				Sign_ = (ActorSign)_1.ReadEnum();
				break;
			case 40u:
				IsRepeat = _1.ReadBool();
				break;
			case 48u:
			case 50u:
				if (Effects_ == CommonFields.DefaultInts)
				{
					Effects_ = CommonFields.TempInts;
					Effects_.AddEntriesFrom(_1, _repeated_Effects_codec);
					if (Effects_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Effects_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Effects_.AddEntriesFrom(_1, _repeated_Effects_codec);
				}
				break;
			case 56u:
				Reward = _1.ReadInt32();
				break;
			case 64u:
				IsMustHit = _1.ReadBool();
				break;
			case 72u:
				Efxld = _1.ReadInt32();
				break;
			case 80u:
				MaxCount = _1.ReadInt32();
				break;
			case 90u:
				if (RecycleExchangeItems_ == CommonFields.DefaultItemInfos)
				{
					RecycleExchangeItems_ = CommonFields.TempItemInfos;
					RecycleExchangeItems_.AddEntriesFrom(_1, _repeated_RecycleExchangeItems_codec);
					if (RecycleExchangeItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						RecycleExchangeItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					RecycleExchangeItems_.AddEntriesFrom(_1, _repeated_RecycleExchangeItems_codec);
				}
				break;
			case 96u:
			case 98u:
				if (ShowEffectBufs_ == CommonFields.DefaultInts)
				{
					ShowEffectBufs_ = CommonFields.TempInts;
					ShowEffectBufs_.AddEntriesFrom(_1, _repeated_ShowEffectBufs_codec);
					if (ShowEffectBufs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ShowEffectBufs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ShowEffectBufs_.AddEntriesFrom(_1, _repeated_ShowEffectBufs_codec);
				}
				break;
			case 104u:
				IsMultiple = _1.ReadBool();
				break;
			case 114u:
				Functionicon = string.Intern(_1.ReadString());
				break;
			case 122u:
				Typeicon = string.Intern(_1.ReadString());
				break;
			case 130u:
				if (ShowPropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					ShowPropertiesList_ = CommonFields.TempCommonPropertyInfos;
					ShowPropertiesList_.AddEntriesFrom(_1, _repeated_ShowPropertiesList_codec);
					if (ShowPropertiesList_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						ShowPropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					ShowPropertiesList_.AddEntriesFrom(_1, _repeated_ShowPropertiesList_codec);
				}
				break;
			case 136u:
				Score = _1.ReadInt32();
				break;
			case 146u:
				Sound = string.Intern(_1.ReadString());
				break;
			case 154u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 162u:
				FieldStrKey = string.Intern(_1.ReadString());
				break;
			case 170u:
				FieldTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
