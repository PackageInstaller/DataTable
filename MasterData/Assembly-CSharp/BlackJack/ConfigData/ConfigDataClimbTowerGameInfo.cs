using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerGameInfo : IMessage<ConfigDataClimbTowerGameInfo>, IMessage, IEquatable<ConfigDataClimbTowerGameInfo>, IDeepCloneable<ConfigDataClimbTowerGameInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerGameInfo> _parser = new MessageParser<ConfigDataClimbTowerGameInfo>(() => new ConfigDataClimbTowerGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int PlayTypeFieldNumber = 4;

	private ClimbTowerPlayType PlayType_;

	public const int DescFieldNumber = 5;

	private string Desc_ = "";

	public const int StartPointFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_StartPoint_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> StartPoint_ = CommonFields.DefaultInts;

	public const int EndPointFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_EndPoint_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> EndPoint_ = CommonFields.DefaultInts;

	public const int ActorPoolFieldNumber = 8;

	private int ActorPool_;

	public const int ActorNumberFieldNumber = 9;

	private int ActorNumber_;

	public const int CurrenciesFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_Currencies_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> Currencies_ = CommonFields.DefaultInts;

	public const int UnlockInterfaceEventIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_UnlockInterfaceEventIds_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> UnlockInterfaceEventIds_ = CommonFields.DefaultInts;

	public const int ReviveCharacterCostFieldNumber = 12;

	private static readonly FieldCodec<CurrencyCost> _repeated_ReviveCharacterCost_codec = FieldCodec.ForMessage(98u, CurrencyCost.Parser);

	private RepeatedField<CurrencyCost> ReviveCharacterCost_ = CommonFields.DefaultCurrencyCosts;

	public const int DailyChallengeCoutFieldNumber = 13;

	private int DailyChallengeCout_;

	public const int FreeCurrencyFieldNumber = 14;

	private static readonly FieldCodec<ClimbTowerInitCurrency> _repeated_FreeCurrency_codec = FieldCodec.ForMessage(114u, ClimbTowerInitCurrency.Parser);

	private RepeatedField<ClimbTowerInitCurrency> FreeCurrency_ = CommonFields.DefaultClimbTowerInitCurrencys;

	public const int LimitatorsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_Limitators_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> Limitators_ = CommonFields.DefaultInts;

	public const int ActorUnlockConditionFieldNumber = 16;

	private static readonly FieldCodec<ClimbTowerActorUnlockCondition> _repeated_ActorUnlockCondition_codec = FieldCodec.ForMessage(130u, ClimbTowerActorUnlockCondition.Parser);

	private RepeatedField<ClimbTowerActorUnlockCondition> ActorUnlockCondition_ = CommonFields.DefaultClimbTowerActorUnlockConditions;

	public const int TreasureCardDropFreeRefreshCountFieldNumber = 17;

	private int TreasureCardDropFreeRefreshCount_;

	public const int TreasureCardDropRefreshCostFieldNumber = 18;

	private static readonly FieldCodec<CurrencyCost> _repeated_TreasureCardDropRefreshCost_codec = FieldCodec.ForMessage(146u, CurrencyCost.Parser);

	private RepeatedField<CurrencyCost> TreasureCardDropRefreshCost_ = CommonFields.DefaultCurrencyCosts;

	public const int DisplayItemsFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_DisplayItems_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> DisplayItems_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerGameInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerPlayType PlayType
	{
		get
		{
			return PlayType_;
		}
		set
		{
			PlayType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> StartPoint => StartPoint_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EndPoint => EndPoint_;

	[DebuggerNonUserCode]
	public int ActorPool
	{
		get
		{
			return ActorPool_;
		}
		set
		{
			ActorPool_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActorNumber
	{
		get
		{
			return ActorNumber_;
		}
		set
		{
			ActorNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Currencies => Currencies_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockInterfaceEventIds => UnlockInterfaceEventIds_;

	[DebuggerNonUserCode]
	public RepeatedField<CurrencyCost> ReviveCharacterCost => ReviveCharacterCost_;

	[DebuggerNonUserCode]
	public int DailyChallengeCout
	{
		get
		{
			return DailyChallengeCout_;
		}
		set
		{
			DailyChallengeCout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ClimbTowerInitCurrency> FreeCurrency => FreeCurrency_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Limitators => Limitators_;

	[DebuggerNonUserCode]
	public RepeatedField<ClimbTowerActorUnlockCondition> ActorUnlockCondition => ActorUnlockCondition_;

	[DebuggerNonUserCode]
	public int TreasureCardDropFreeRefreshCount
	{
		get
		{
			return TreasureCardDropFreeRefreshCount_;
		}
		set
		{
			TreasureCardDropFreeRefreshCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CurrencyCost> TreasureCardDropRefreshCost => TreasureCardDropRefreshCost_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DisplayItems => DisplayItems_;

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerGameInfo(ConfigDataClimbTowerGameInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		PlayType_ = p1.PlayType_;
		Desc_ = p1.Desc_;
		StartPoint_ = p1.StartPoint_.Clone();
		EndPoint_ = p1.EndPoint_.Clone();
		ActorPool_ = p1.ActorPool_;
		ActorNumber_ = p1.ActorNumber_;
		Currencies_ = p1.Currencies_.Clone();
		UnlockInterfaceEventIds_ = p1.UnlockInterfaceEventIds_.Clone();
		ReviveCharacterCost_ = p1.ReviveCharacterCost_.Clone();
		DailyChallengeCout_ = p1.DailyChallengeCout_;
		FreeCurrency_ = p1.FreeCurrency_.Clone();
		Limitators_ = p1.Limitators_.Clone();
		ActorUnlockCondition_ = p1.ActorUnlockCondition_.Clone();
		TreasureCardDropFreeRefreshCount_ = p1.TreasureCardDropFreeRefreshCount_;
		TreasureCardDropRefreshCost_ = p1.TreasureCardDropRefreshCost_.Clone();
		DisplayItems_ = p1.DisplayItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerGameInfo Clone()
	{
		return new ConfigDataClimbTowerGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataClimbTowerGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerGameInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (PlayType != p1.PlayType)
		{
			return false;
		}
		if (Desc != p1.Desc)
		{
			return false;
		}
		if (!StartPoint_.Equals(p1.StartPoint_))
		{
			return false;
		}
		if (!EndPoint_.Equals(p1.EndPoint_))
		{
			return false;
		}
		if (ActorPool != p1.ActorPool)
		{
			return false;
		}
		if (ActorNumber != p1.ActorNumber)
		{
			return false;
		}
		if (!Currencies_.Equals(p1.Currencies_))
		{
			return false;
		}
		if (!UnlockInterfaceEventIds_.Equals(p1.UnlockInterfaceEventIds_))
		{
			return false;
		}
		if (!ReviveCharacterCost_.Equals(p1.ReviveCharacterCost_))
		{
			return false;
		}
		if (DailyChallengeCout != p1.DailyChallengeCout)
		{
			return false;
		}
		if (!FreeCurrency_.Equals(p1.FreeCurrency_))
		{
			return false;
		}
		if (!Limitators_.Equals(p1.Limitators_))
		{
			return false;
		}
		if (!ActorUnlockCondition_.Equals(p1.ActorUnlockCondition_))
		{
			return false;
		}
		if (TreasureCardDropFreeRefreshCount != p1.TreasureCardDropFreeRefreshCount)
		{
			return false;
		}
		if (!TreasureCardDropRefreshCost_.Equals(p1.TreasureCardDropRefreshCost_))
		{
			return false;
		}
		if (!DisplayItems_.Equals(p1.DisplayItems_))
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (PlayType != ClimbTowerPlayType.ClimbTowerPlayType_Unknow)
		{
			num ^= PlayType.GetHashCode();
		}
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		num ^= StartPoint_.GetHashCode();
		num ^= EndPoint_.GetHashCode();
		if (ActorPool != 0)
		{
			num ^= ActorPool.GetHashCode();
		}
		if (ActorNumber != 0)
		{
			num ^= ActorNumber.GetHashCode();
		}
		num ^= Currencies_.GetHashCode();
		num ^= UnlockInterfaceEventIds_.GetHashCode();
		num ^= ReviveCharacterCost_.GetHashCode();
		if (DailyChallengeCout != 0)
		{
			num ^= DailyChallengeCout.GetHashCode();
		}
		num ^= FreeCurrency_.GetHashCode();
		num ^= Limitators_.GetHashCode();
		num ^= ActorUnlockCondition_.GetHashCode();
		if (TreasureCardDropFreeRefreshCount != 0)
		{
			num ^= TreasureCardDropFreeRefreshCount.GetHashCode();
		}
		num ^= TreasureCardDropRefreshCost_.GetHashCode();
		num ^= DisplayItems_.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (PlayType != ClimbTowerPlayType.ClimbTowerPlayType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)PlayType);
		}
		if (Desc.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Desc);
		}
		StartPoint_.WriteTo(p1, _repeated_StartPoint_codec);
		EndPoint_.WriteTo(p1, _repeated_EndPoint_codec);
		if (ActorPool != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ActorPool);
		}
		if (ActorNumber != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ActorNumber);
		}
		Currencies_.WriteTo(p1, _repeated_Currencies_codec);
		UnlockInterfaceEventIds_.WriteTo(p1, _repeated_UnlockInterfaceEventIds_codec);
		ReviveCharacterCost_.WriteTo(p1, _repeated_ReviveCharacterCost_codec);
		if (DailyChallengeCout != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(DailyChallengeCout);
		}
		FreeCurrency_.WriteTo(p1, _repeated_FreeCurrency_codec);
		Limitators_.WriteTo(p1, _repeated_Limitators_codec);
		ActorUnlockCondition_.WriteTo(p1, _repeated_ActorUnlockCondition_codec);
		if (TreasureCardDropFreeRefreshCount != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(TreasureCardDropFreeRefreshCount);
		}
		TreasureCardDropRefreshCost_.WriteTo(p1, _repeated_TreasureCardDropRefreshCost_codec);
		DisplayItems_.WriteTo(p1, _repeated_DisplayItems_codec);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (PlayType != ClimbTowerPlayType.ClimbTowerPlayType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PlayType);
		}
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		num += StartPoint_.CalculateSize(_repeated_StartPoint_codec);
		num += EndPoint_.CalculateSize(_repeated_EndPoint_codec);
		if (ActorPool != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorPool);
		}
		if (ActorNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorNumber);
		}
		num += Currencies_.CalculateSize(_repeated_Currencies_codec);
		num += UnlockInterfaceEventIds_.CalculateSize(_repeated_UnlockInterfaceEventIds_codec);
		num += ReviveCharacterCost_.CalculateSize(_repeated_ReviveCharacterCost_codec);
		if (DailyChallengeCout != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyChallengeCout);
		}
		num += FreeCurrency_.CalculateSize(_repeated_FreeCurrency_codec);
		num += Limitators_.CalculateSize(_repeated_Limitators_codec);
		num += ActorUnlockCondition_.CalculateSize(_repeated_ActorUnlockCondition_codec);
		if (TreasureCardDropFreeRefreshCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TreasureCardDropFreeRefreshCount);
		}
		num += TreasureCardDropRefreshCost_.CalculateSize(_repeated_TreasureCardDropRefreshCost_codec);
		num += DisplayItems_.CalculateSize(_repeated_DisplayItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerGameInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Name.Length != 0)
		{
			Name = p1.Name;
		}
		if (p1.PlayType != ClimbTowerPlayType.ClimbTowerPlayType_Unknow)
		{
			PlayType = p1.PlayType;
		}
		if (p1.Desc.Length != 0)
		{
			Desc = p1.Desc;
		}
		if (StartPoint_ == CommonFields.DefaultInts)
		{
			StartPoint_ = CommonFields.TempInts;
			StartPoint_.Add(p1.StartPoint_);
			if (StartPoint_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StartPoint_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StartPoint_.Add(p1.StartPoint_);
		}
		if (EndPoint_ == CommonFields.DefaultInts)
		{
			EndPoint_ = CommonFields.TempInts;
			EndPoint_.Add(p1.EndPoint_);
			if (EndPoint_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EndPoint_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EndPoint_.Add(p1.EndPoint_);
		}
		if (p1.ActorPool != 0)
		{
			ActorPool = p1.ActorPool;
		}
		if (p1.ActorNumber != 0)
		{
			ActorNumber = p1.ActorNumber;
		}
		if (Currencies_ == CommonFields.DefaultInts)
		{
			Currencies_ = CommonFields.TempInts;
			Currencies_.Add(p1.Currencies_);
			if (Currencies_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Currencies_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Currencies_.Add(p1.Currencies_);
		}
		if (UnlockInterfaceEventIds_ == CommonFields.DefaultInts)
		{
			UnlockInterfaceEventIds_ = CommonFields.TempInts;
			UnlockInterfaceEventIds_.Add(p1.UnlockInterfaceEventIds_);
			if (UnlockInterfaceEventIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockInterfaceEventIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockInterfaceEventIds_.Add(p1.UnlockInterfaceEventIds_);
		}
		if (ReviveCharacterCost_ == CommonFields.DefaultCurrencyCosts)
		{
			ReviveCharacterCost_ = CommonFields.TempCurrencyCosts;
			ReviveCharacterCost_.Add(p1.ReviveCharacterCost_);
			if (ReviveCharacterCost_.Count != 0)
			{
				CommonFields.TempCurrencyCosts = new RepeatedField<CurrencyCost>();
			}
			else
			{
				ReviveCharacterCost_ = CommonFields.DefaultCurrencyCosts;
			}
		}
		else
		{
			ReviveCharacterCost_.Add(p1.ReviveCharacterCost_);
		}
		if (p1.DailyChallengeCout != 0)
		{
			DailyChallengeCout = p1.DailyChallengeCout;
		}
		if (FreeCurrency_ == CommonFields.DefaultClimbTowerInitCurrencys)
		{
			FreeCurrency_ = CommonFields.TempClimbTowerInitCurrencys;
			FreeCurrency_.Add(p1.FreeCurrency_);
			if (FreeCurrency_.Count != 0)
			{
				CommonFields.TempClimbTowerInitCurrencys = new RepeatedField<ClimbTowerInitCurrency>();
			}
			else
			{
				FreeCurrency_ = CommonFields.DefaultClimbTowerInitCurrencys;
			}
		}
		else
		{
			FreeCurrency_.Add(p1.FreeCurrency_);
		}
		if (Limitators_ == CommonFields.DefaultInts)
		{
			Limitators_ = CommonFields.TempInts;
			Limitators_.Add(p1.Limitators_);
			if (Limitators_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Limitators_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Limitators_.Add(p1.Limitators_);
		}
		if (ActorUnlockCondition_ == CommonFields.DefaultClimbTowerActorUnlockConditions)
		{
			ActorUnlockCondition_ = CommonFields.TempClimbTowerActorUnlockConditions;
			ActorUnlockCondition_.Add(p1.ActorUnlockCondition_);
			if (ActorUnlockCondition_.Count != 0)
			{
				CommonFields.TempClimbTowerActorUnlockConditions = new RepeatedField<ClimbTowerActorUnlockCondition>();
			}
			else
			{
				ActorUnlockCondition_ = CommonFields.DefaultClimbTowerActorUnlockConditions;
			}
		}
		else
		{
			ActorUnlockCondition_.Add(p1.ActorUnlockCondition_);
		}
		if (p1.TreasureCardDropFreeRefreshCount != 0)
		{
			TreasureCardDropFreeRefreshCount = p1.TreasureCardDropFreeRefreshCount;
		}
		if (TreasureCardDropRefreshCost_ == CommonFields.DefaultCurrencyCosts)
		{
			TreasureCardDropRefreshCost_ = CommonFields.TempCurrencyCosts;
			TreasureCardDropRefreshCost_.Add(p1.TreasureCardDropRefreshCost_);
			if (TreasureCardDropRefreshCost_.Count != 0)
			{
				CommonFields.TempCurrencyCosts = new RepeatedField<CurrencyCost>();
			}
			else
			{
				TreasureCardDropRefreshCost_ = CommonFields.DefaultCurrencyCosts;
			}
		}
		else
		{
			TreasureCardDropRefreshCost_.Add(p1.TreasureCardDropRefreshCost_);
		}
		if (DisplayItems_ == CommonFields.DefaultInts)
		{
			DisplayItems_ = CommonFields.TempInts;
			DisplayItems_.Add(p1.DisplayItems_);
			if (DisplayItems_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DisplayItems_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DisplayItems_.Add(p1.DisplayItems_);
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
			case 26u:
				Name = string.Intern(p1.ReadString());
				break;
			case 32u:
				PlayType_ = (ClimbTowerPlayType)p1.ReadEnum();
				break;
			case 42u:
				Desc = string.Intern(p1.ReadString());
				break;
			case 48u:
			case 50u:
				if (StartPoint_ == CommonFields.DefaultInts)
				{
					StartPoint_ = CommonFields.TempInts;
					StartPoint_.AddEntriesFrom(p1, _repeated_StartPoint_codec);
					if (StartPoint_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StartPoint_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StartPoint_.AddEntriesFrom(p1, _repeated_StartPoint_codec);
				}
				break;
			case 56u:
			case 58u:
				if (EndPoint_ == CommonFields.DefaultInts)
				{
					EndPoint_ = CommonFields.TempInts;
					EndPoint_.AddEntriesFrom(p1, _repeated_EndPoint_codec);
					if (EndPoint_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EndPoint_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EndPoint_.AddEntriesFrom(p1, _repeated_EndPoint_codec);
				}
				break;
			case 64u:
				ActorPool = p1.ReadInt32();
				break;
			case 72u:
				ActorNumber = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (Currencies_ == CommonFields.DefaultInts)
				{
					Currencies_ = CommonFields.TempInts;
					Currencies_.AddEntriesFrom(p1, _repeated_Currencies_codec);
					if (Currencies_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Currencies_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Currencies_.AddEntriesFrom(p1, _repeated_Currencies_codec);
				}
				break;
			case 88u:
			case 90u:
				if (UnlockInterfaceEventIds_ == CommonFields.DefaultInts)
				{
					UnlockInterfaceEventIds_ = CommonFields.TempInts;
					UnlockInterfaceEventIds_.AddEntriesFrom(p1, _repeated_UnlockInterfaceEventIds_codec);
					if (UnlockInterfaceEventIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockInterfaceEventIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockInterfaceEventIds_.AddEntriesFrom(p1, _repeated_UnlockInterfaceEventIds_codec);
				}
				break;
			case 98u:
				if (ReviveCharacterCost_ == CommonFields.DefaultCurrencyCosts)
				{
					ReviveCharacterCost_ = CommonFields.TempCurrencyCosts;
					ReviveCharacterCost_.AddEntriesFrom(p1, _repeated_ReviveCharacterCost_codec);
					if (ReviveCharacterCost_.Count != 0)
					{
						CommonFields.TempCurrencyCosts = new RepeatedField<CurrencyCost>();
					}
					else
					{
						ReviveCharacterCost_ = CommonFields.DefaultCurrencyCosts;
					}
				}
				else
				{
					ReviveCharacterCost_.AddEntriesFrom(p1, _repeated_ReviveCharacterCost_codec);
				}
				break;
			case 104u:
				DailyChallengeCout = p1.ReadInt32();
				break;
			case 114u:
				if (FreeCurrency_ == CommonFields.DefaultClimbTowerInitCurrencys)
				{
					FreeCurrency_ = CommonFields.TempClimbTowerInitCurrencys;
					FreeCurrency_.AddEntriesFrom(p1, _repeated_FreeCurrency_codec);
					if (FreeCurrency_.Count != 0)
					{
						CommonFields.TempClimbTowerInitCurrencys = new RepeatedField<ClimbTowerInitCurrency>();
					}
					else
					{
						FreeCurrency_ = CommonFields.DefaultClimbTowerInitCurrencys;
					}
				}
				else
				{
					FreeCurrency_.AddEntriesFrom(p1, _repeated_FreeCurrency_codec);
				}
				break;
			case 120u:
			case 122u:
				if (Limitators_ == CommonFields.DefaultInts)
				{
					Limitators_ = CommonFields.TempInts;
					Limitators_.AddEntriesFrom(p1, _repeated_Limitators_codec);
					if (Limitators_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Limitators_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Limitators_.AddEntriesFrom(p1, _repeated_Limitators_codec);
				}
				break;
			case 130u:
				if (ActorUnlockCondition_ == CommonFields.DefaultClimbTowerActorUnlockConditions)
				{
					ActorUnlockCondition_ = CommonFields.TempClimbTowerActorUnlockConditions;
					ActorUnlockCondition_.AddEntriesFrom(p1, _repeated_ActorUnlockCondition_codec);
					if (ActorUnlockCondition_.Count != 0)
					{
						CommonFields.TempClimbTowerActorUnlockConditions = new RepeatedField<ClimbTowerActorUnlockCondition>();
					}
					else
					{
						ActorUnlockCondition_ = CommonFields.DefaultClimbTowerActorUnlockConditions;
					}
				}
				else
				{
					ActorUnlockCondition_.AddEntriesFrom(p1, _repeated_ActorUnlockCondition_codec);
				}
				break;
			case 136u:
				TreasureCardDropFreeRefreshCount = p1.ReadInt32();
				break;
			case 146u:
				if (TreasureCardDropRefreshCost_ == CommonFields.DefaultCurrencyCosts)
				{
					TreasureCardDropRefreshCost_ = CommonFields.TempCurrencyCosts;
					TreasureCardDropRefreshCost_.AddEntriesFrom(p1, _repeated_TreasureCardDropRefreshCost_codec);
					if (TreasureCardDropRefreshCost_.Count != 0)
					{
						CommonFields.TempCurrencyCosts = new RepeatedField<CurrencyCost>();
					}
					else
					{
						TreasureCardDropRefreshCost_ = CommonFields.DefaultCurrencyCosts;
					}
				}
				else
				{
					TreasureCardDropRefreshCost_.AddEntriesFrom(p1, _repeated_TreasureCardDropRefreshCost_codec);
				}
				break;
			case 152u:
			case 154u:
				if (DisplayItems_ == CommonFields.DefaultInts)
				{
					DisplayItems_ = CommonFields.TempInts;
					DisplayItems_.AddEntriesFrom(p1, _repeated_DisplayItems_codec);
					if (DisplayItems_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DisplayItems_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DisplayItems_.AddEntriesFrom(p1, _repeated_DisplayItems_codec);
				}
				break;
			}
		}
	}
}
