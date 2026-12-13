using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiEntryInfo : IMessage<ConfigDataTaiWuXiShuaiEntryInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiEntryInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiEntryInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiEntryInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiEntryInfo>(() => new ConfigDataTaiWuXiShuaiEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int OpenConditionFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_OpenCondition_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> OpenCondition_ = CommonFields.DefaultConditionInfos;

	public const int MapIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_MapIdList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> MapIdList_ = CommonFields.DefaultInts;

	public const int HandbookRewardsFieldNumber = 6;

	private static readonly FieldCodec<TaiWuXSHandBookInfo> _repeated_HandbookRewards_codec = FieldCodec.ForMessage(50u, TaiWuXSHandBookInfo.Parser);

	private RepeatedField<TaiWuXSHandBookInfo> HandbookRewards_ = CommonFields.DefaultTaiWuXSHandBookInfos;

	public const int InitItemsFieldNumber = 7;

	private static readonly FieldCodec<TaiWuXSInitIteminfo> _repeated_InitItems_codec = FieldCodec.ForMessage(58u, TaiWuXSInitIteminfo.Parser);

	private RepeatedField<TaiWuXSInitIteminfo> InitItems_ = CommonFields.DefaultTaiWuXSInitIteminfos;

	public const int CricketLuckMinFieldNumber = 8;

	private int CricketLuckMin_;

	public const int CricketLuckMaxFieldNumber = 9;

	private int CricketLuckMax_;

	public const int KingGridLuckStepListFieldNumber = 10;

	private static readonly FieldCodec<TaiWuXSKingGridInfo> _repeated_KingGridLuckStepList_codec = FieldCodec.ForMessage(82u, TaiWuXSKingGridInfo.Parser);

	private RepeatedField<TaiWuXSKingGridInfo> KingGridLuckStepList_ = CommonFields.DefaultTaiWuXSKingGridInfos;

	public const int KingGridMaxFieldNumber = 11;

	private int KingGridMax_;

	public const int KingPromoteMaxNumeratorFieldNumber = 12;

	private int KingPromoteMaxNumerator_;

	public const int KingPromoteLuckFactorFieldNumber = 13;

	private int KingPromoteLuckFactor_;

	public const int ProbabilityDenominatorFieldNumber = 14;

	private int ProbabilityDenominator_;

	public const int KingWeightIncFieldNumber = 15;

	private int KingWeightInc_;

	public const int NormalWeightIncFieldNumber = 16;

	private int NormalWeightInc_;

	public const int CatchDurationSecFieldNumber = 17;

	private int CatchDurationSec_;

	public const int AutoSellMaxGradeFieldNumber = 18;

	private int AutoSellMaxGrade_;

	public const int CricketJarCapacityFieldNumber = 19;

	private int CricketJarCapacity_;

	public const int CurrencyItemIdFieldNumber = 20;

	private int CurrencyItemId_;

	public const int InitCricketsFieldNumber = 21;

	private static readonly FieldCodec<TaiWuXSInitCricketInfo> _repeated_InitCrickets_codec = FieldCodec.ForMessage(170u, TaiWuXSInitCricketInfo.Parser);

	private RepeatedField<TaiWuXSInitCricketInfo> InitCrickets_ = CommonFields.DefaultTaiWuXSInitCricketInfos;

	public const int CaptureSingConfigIdFieldNumber = 22;

	private int CaptureSingConfigId_;

	public const int IndentifySuccDialogIdsFieldNumber = 23;

	private static readonly FieldCodec<int> _repeated_IndentifySuccDialogIds_codec = FieldCodec.ForInt32(186u);

	private RepeatedField<int> IndentifySuccDialogIds_ = CommonFields.DefaultInts;

	public const int IndentifyFailDialogIdsFieldNumber = 24;

	private static readonly FieldCodec<int> _repeated_IndentifyFailDialogIds_codec = FieldCodec.ForInt32(194u);

	private RepeatedField<int> IndentifyFailDialogIds_ = CommonFields.DefaultInts;

	public const int HandbookButtonUnlockConditionListFieldNumber = 25;

	private static readonly FieldCodec<ConditionInfo> _repeated_HandbookButtonUnlockConditionList_codec = FieldCodec.ForMessage(202u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> HandbookButtonUnlockConditionList_ = CommonFields.DefaultConditionInfos;

	public const int CricketJarButtonUnlockConditionListFieldNumber = 26;

	private static readonly FieldCodec<ConditionInfo> _repeated_CricketJarButtonUnlockConditionList_codec = FieldCodec.ForMessage(210u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> CricketJarButtonUnlockConditionList_ = CommonFields.DefaultConditionInfos;

	public const int OpenConditionDescStrKeyFieldNumber = 27;

	private string OpenConditionDescStrKey_ = "";

	public const int HandbookButtonUnlockConditionDescStrKeyFieldNumber = 28;

	private string HandbookButtonUnlockConditionDescStrKey_ = "";

	public const int CricketJarButtonUnlockConditionDescStrKeyFieldNumber = 29;

	private string CricketJarButtonUnlockConditionDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> OpenCondition => OpenCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MapIdList => MapIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<TaiWuXSHandBookInfo> HandbookRewards => HandbookRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<TaiWuXSInitIteminfo> InitItems => InitItems_;

	[DebuggerNonUserCode]
	public int CricketLuckMin
	{
		get
		{
			return CricketLuckMin_;
		}
		set
		{
			CricketLuckMin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CricketLuckMax
	{
		get
		{
			return CricketLuckMax_;
		}
		set
		{
			CricketLuckMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<TaiWuXSKingGridInfo> KingGridLuckStepList => KingGridLuckStepList_;

	[DebuggerNonUserCode]
	public int KingGridMax
	{
		get
		{
			return KingGridMax_;
		}
		set
		{
			KingGridMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KingPromoteMaxNumerator
	{
		get
		{
			return KingPromoteMaxNumerator_;
		}
		set
		{
			KingPromoteMaxNumerator_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KingPromoteLuckFactor
	{
		get
		{
			return KingPromoteLuckFactor_;
		}
		set
		{
			KingPromoteLuckFactor_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ProbabilityDenominator
	{
		get
		{
			return ProbabilityDenominator_;
		}
		set
		{
			ProbabilityDenominator_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KingWeightInc
	{
		get
		{
			return KingWeightInc_;
		}
		set
		{
			KingWeightInc_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalWeightInc
	{
		get
		{
			return NormalWeightInc_;
		}
		set
		{
			NormalWeightInc_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CatchDurationSec
	{
		get
		{
			return CatchDurationSec_;
		}
		set
		{
			CatchDurationSec_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AutoSellMaxGrade
	{
		get
		{
			return AutoSellMaxGrade_;
		}
		set
		{
			AutoSellMaxGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CricketJarCapacity
	{
		get
		{
			return CricketJarCapacity_;
		}
		set
		{
			CricketJarCapacity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrencyItemId
	{
		get
		{
			return CurrencyItemId_;
		}
		set
		{
			CurrencyItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<TaiWuXSInitCricketInfo> InitCrickets => InitCrickets_;

	[DebuggerNonUserCode]
	public int CaptureSingConfigId
	{
		get
		{
			return CaptureSingConfigId_;
		}
		set
		{
			CaptureSingConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> IndentifySuccDialogIds => IndentifySuccDialogIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> IndentifyFailDialogIds => IndentifyFailDialogIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> HandbookButtonUnlockConditionList => HandbookButtonUnlockConditionList_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> CricketJarButtonUnlockConditionList => CricketJarButtonUnlockConditionList_;

	[DebuggerNonUserCode]
	public string OpenConditionDescStrKey
	{
		get
		{
			return OpenConditionDescStrKey_;
		}
		set
		{
			OpenConditionDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string OpenConditionDesc => ConfigDataUtils._0024MGb(OpenConditionDescStrKey);

	[DebuggerNonUserCode]
	public string HandbookButtonUnlockConditionDescStrKey
	{
		get
		{
			return HandbookButtonUnlockConditionDescStrKey_;
		}
		set
		{
			HandbookButtonUnlockConditionDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string HandbookButtonUnlockConditionDesc => ConfigDataUtils._0024MGb(HandbookButtonUnlockConditionDescStrKey);

	[DebuggerNonUserCode]
	public string CricketJarButtonUnlockConditionDescStrKey
	{
		get
		{
			return CricketJarButtonUnlockConditionDescStrKey_;
		}
		set
		{
			CricketJarButtonUnlockConditionDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CricketJarButtonUnlockConditionDesc => ConfigDataUtils._0024MGb(CricketJarButtonUnlockConditionDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiEntryInfo(ConfigDataTaiWuXiShuaiEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityId_ = _1.ActivityId_;
		OpenCondition_ = _1.OpenCondition_.Clone();
		MapIdList_ = _1.MapIdList_.Clone();
		HandbookRewards_ = _1.HandbookRewards_.Clone();
		InitItems_ = _1.InitItems_.Clone();
		CricketLuckMin_ = _1.CricketLuckMin_;
		CricketLuckMax_ = _1.CricketLuckMax_;
		KingGridLuckStepList_ = _1.KingGridLuckStepList_.Clone();
		KingGridMax_ = _1.KingGridMax_;
		KingPromoteMaxNumerator_ = _1.KingPromoteMaxNumerator_;
		KingPromoteLuckFactor_ = _1.KingPromoteLuckFactor_;
		ProbabilityDenominator_ = _1.ProbabilityDenominator_;
		KingWeightInc_ = _1.KingWeightInc_;
		NormalWeightInc_ = _1.NormalWeightInc_;
		CatchDurationSec_ = _1.CatchDurationSec_;
		AutoSellMaxGrade_ = _1.AutoSellMaxGrade_;
		CricketJarCapacity_ = _1.CricketJarCapacity_;
		CurrencyItemId_ = _1.CurrencyItemId_;
		InitCrickets_ = _1.InitCrickets_.Clone();
		CaptureSingConfigId_ = _1.CaptureSingConfigId_;
		IndentifySuccDialogIds_ = _1.IndentifySuccDialogIds_.Clone();
		IndentifyFailDialogIds_ = _1.IndentifyFailDialogIds_.Clone();
		HandbookButtonUnlockConditionList_ = _1.HandbookButtonUnlockConditionList_.Clone();
		CricketJarButtonUnlockConditionList_ = _1.CricketJarButtonUnlockConditionList_.Clone();
		OpenConditionDescStrKey_ = _1.OpenConditionDescStrKey_;
		HandbookButtonUnlockConditionDescStrKey_ = _1.HandbookButtonUnlockConditionDescStrKey_;
		CricketJarButtonUnlockConditionDescStrKey_ = _1.CricketJarButtonUnlockConditionDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiEntryInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiEntryInfo _1)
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
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (!OpenCondition_.Equals(_1.OpenCondition_))
		{
			return false;
		}
		if (!MapIdList_.Equals(_1.MapIdList_))
		{
			return false;
		}
		if (!HandbookRewards_.Equals(_1.HandbookRewards_))
		{
			return false;
		}
		if (!InitItems_.Equals(_1.InitItems_))
		{
			return false;
		}
		if (CricketLuckMin != _1.CricketLuckMin)
		{
			return false;
		}
		if (CricketLuckMax != _1.CricketLuckMax)
		{
			return false;
		}
		if (!KingGridLuckStepList_.Equals(_1.KingGridLuckStepList_))
		{
			return false;
		}
		if (KingGridMax != _1.KingGridMax)
		{
			return false;
		}
		if (KingPromoteMaxNumerator != _1.KingPromoteMaxNumerator)
		{
			return false;
		}
		if (KingPromoteLuckFactor != _1.KingPromoteLuckFactor)
		{
			return false;
		}
		if (ProbabilityDenominator != _1.ProbabilityDenominator)
		{
			return false;
		}
		if (KingWeightInc != _1.KingWeightInc)
		{
			return false;
		}
		if (NormalWeightInc != _1.NormalWeightInc)
		{
			return false;
		}
		if (CatchDurationSec != _1.CatchDurationSec)
		{
			return false;
		}
		if (AutoSellMaxGrade != _1.AutoSellMaxGrade)
		{
			return false;
		}
		if (CricketJarCapacity != _1.CricketJarCapacity)
		{
			return false;
		}
		if (CurrencyItemId != _1.CurrencyItemId)
		{
			return false;
		}
		if (!InitCrickets_.Equals(_1.InitCrickets_))
		{
			return false;
		}
		if (CaptureSingConfigId != _1.CaptureSingConfigId)
		{
			return false;
		}
		if (!IndentifySuccDialogIds_.Equals(_1.IndentifySuccDialogIds_))
		{
			return false;
		}
		if (!IndentifyFailDialogIds_.Equals(_1.IndentifyFailDialogIds_))
		{
			return false;
		}
		if (!HandbookButtonUnlockConditionList_.Equals(_1.HandbookButtonUnlockConditionList_))
		{
			return false;
		}
		if (!CricketJarButtonUnlockConditionList_.Equals(_1.CricketJarButtonUnlockConditionList_))
		{
			return false;
		}
		if (OpenConditionDescStrKey != _1.OpenConditionDescStrKey)
		{
			return false;
		}
		if (HandbookButtonUnlockConditionDescStrKey != _1.HandbookButtonUnlockConditionDescStrKey)
		{
			return false;
		}
		if (CricketJarButtonUnlockConditionDescStrKey != _1.CricketJarButtonUnlockConditionDescStrKey)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= OpenCondition_.GetHashCode();
		num ^= MapIdList_.GetHashCode();
		num ^= HandbookRewards_.GetHashCode();
		num ^= InitItems_.GetHashCode();
		if (CricketLuckMin != 0)
		{
			num ^= CricketLuckMin.GetHashCode();
		}
		if (CricketLuckMax != 0)
		{
			num ^= CricketLuckMax.GetHashCode();
		}
		num ^= KingGridLuckStepList_.GetHashCode();
		if (KingGridMax != 0)
		{
			num ^= KingGridMax.GetHashCode();
		}
		if (KingPromoteMaxNumerator != 0)
		{
			num ^= KingPromoteMaxNumerator.GetHashCode();
		}
		if (KingPromoteLuckFactor != 0)
		{
			num ^= KingPromoteLuckFactor.GetHashCode();
		}
		if (ProbabilityDenominator != 0)
		{
			num ^= ProbabilityDenominator.GetHashCode();
		}
		if (KingWeightInc != 0)
		{
			num ^= KingWeightInc.GetHashCode();
		}
		if (NormalWeightInc != 0)
		{
			num ^= NormalWeightInc.GetHashCode();
		}
		if (CatchDurationSec != 0)
		{
			num ^= CatchDurationSec.GetHashCode();
		}
		if (AutoSellMaxGrade != 0)
		{
			num ^= AutoSellMaxGrade.GetHashCode();
		}
		if (CricketJarCapacity != 0)
		{
			num ^= CricketJarCapacity.GetHashCode();
		}
		if (CurrencyItemId != 0)
		{
			num ^= CurrencyItemId.GetHashCode();
		}
		num ^= InitCrickets_.GetHashCode();
		if (CaptureSingConfigId != 0)
		{
			num ^= CaptureSingConfigId.GetHashCode();
		}
		num ^= IndentifySuccDialogIds_.GetHashCode();
		num ^= IndentifyFailDialogIds_.GetHashCode();
		num ^= HandbookButtonUnlockConditionList_.GetHashCode();
		num ^= CricketJarButtonUnlockConditionList_.GetHashCode();
		if (OpenConditionDescStrKey.Length != 0)
		{
			num ^= OpenConditionDescStrKey.GetHashCode();
		}
		if (HandbookButtonUnlockConditionDescStrKey.Length != 0)
		{
			num ^= HandbookButtonUnlockConditionDescStrKey.GetHashCode();
		}
		if (CricketJarButtonUnlockConditionDescStrKey.Length != 0)
		{
			num ^= CricketJarButtonUnlockConditionDescStrKey.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityId);
		}
		OpenCondition_.WriteTo(_1, _repeated_OpenCondition_codec);
		MapIdList_.WriteTo(_1, _repeated_MapIdList_codec);
		HandbookRewards_.WriteTo(_1, _repeated_HandbookRewards_codec);
		InitItems_.WriteTo(_1, _repeated_InitItems_codec);
		if (CricketLuckMin != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CricketLuckMin);
		}
		if (CricketLuckMax != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(CricketLuckMax);
		}
		KingGridLuckStepList_.WriteTo(_1, _repeated_KingGridLuckStepList_codec);
		if (KingGridMax != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(KingGridMax);
		}
		if (KingPromoteMaxNumerator != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(KingPromoteMaxNumerator);
		}
		if (KingPromoteLuckFactor != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(KingPromoteLuckFactor);
		}
		if (ProbabilityDenominator != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(ProbabilityDenominator);
		}
		if (KingWeightInc != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(KingWeightInc);
		}
		if (NormalWeightInc != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(NormalWeightInc);
		}
		if (CatchDurationSec != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(CatchDurationSec);
		}
		if (AutoSellMaxGrade != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(AutoSellMaxGrade);
		}
		if (CricketJarCapacity != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(CricketJarCapacity);
		}
		if (CurrencyItemId != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(CurrencyItemId);
		}
		InitCrickets_.WriteTo(_1, _repeated_InitCrickets_codec);
		if (CaptureSingConfigId != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(CaptureSingConfigId);
		}
		IndentifySuccDialogIds_.WriteTo(_1, _repeated_IndentifySuccDialogIds_codec);
		IndentifyFailDialogIds_.WriteTo(_1, _repeated_IndentifyFailDialogIds_codec);
		HandbookButtonUnlockConditionList_.WriteTo(_1, _repeated_HandbookButtonUnlockConditionList_codec);
		CricketJarButtonUnlockConditionList_.WriteTo(_1, _repeated_CricketJarButtonUnlockConditionList_codec);
		if (OpenConditionDescStrKey.Length != 0)
		{
			_1.WriteRawTag(218, 1);
			_1.WriteString(OpenConditionDescStrKey);
		}
		if (HandbookButtonUnlockConditionDescStrKey.Length != 0)
		{
			_1.WriteRawTag(226, 1);
			_1.WriteString(HandbookButtonUnlockConditionDescStrKey);
		}
		if (CricketJarButtonUnlockConditionDescStrKey.Length != 0)
		{
			_1.WriteRawTag(234, 1);
			_1.WriteString(CricketJarButtonUnlockConditionDescStrKey);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += OpenCondition_.CalculateSize(_repeated_OpenCondition_codec);
		num += MapIdList_.CalculateSize(_repeated_MapIdList_codec);
		num += HandbookRewards_.CalculateSize(_repeated_HandbookRewards_codec);
		num += InitItems_.CalculateSize(_repeated_InitItems_codec);
		if (CricketLuckMin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CricketLuckMin);
		}
		if (CricketLuckMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CricketLuckMax);
		}
		num += KingGridLuckStepList_.CalculateSize(_repeated_KingGridLuckStepList_codec);
		if (KingGridMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KingGridMax);
		}
		if (KingPromoteMaxNumerator != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KingPromoteMaxNumerator);
		}
		if (KingPromoteLuckFactor != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KingPromoteLuckFactor);
		}
		if (ProbabilityDenominator != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProbabilityDenominator);
		}
		if (KingWeightInc != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KingWeightInc);
		}
		if (NormalWeightInc != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NormalWeightInc);
		}
		if (CatchDurationSec != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CatchDurationSec);
		}
		if (AutoSellMaxGrade != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AutoSellMaxGrade);
		}
		if (CricketJarCapacity != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CricketJarCapacity);
		}
		if (CurrencyItemId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CurrencyItemId);
		}
		num += InitCrickets_.CalculateSize(_repeated_InitCrickets_codec);
		if (CaptureSingConfigId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CaptureSingConfigId);
		}
		num += IndentifySuccDialogIds_.CalculateSize(_repeated_IndentifySuccDialogIds_codec);
		num += IndentifyFailDialogIds_.CalculateSize(_repeated_IndentifyFailDialogIds_codec);
		num += HandbookButtonUnlockConditionList_.CalculateSize(_repeated_HandbookButtonUnlockConditionList_codec);
		num += CricketJarButtonUnlockConditionList_.CalculateSize(_repeated_CricketJarButtonUnlockConditionList_codec);
		if (OpenConditionDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(OpenConditionDescStrKey);
		}
		if (HandbookButtonUnlockConditionDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HandbookButtonUnlockConditionDescStrKey);
		}
		if (CricketJarButtonUnlockConditionDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CricketJarButtonUnlockConditionDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (OpenCondition_ == CommonFields.DefaultConditionInfos)
		{
			OpenCondition_ = CommonFields.TempConditionInfos;
			OpenCondition_.Add(_1.OpenCondition_);
			if (OpenCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				OpenCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			OpenCondition_.Add(_1.OpenCondition_);
		}
		if (MapIdList_ == CommonFields.DefaultInts)
		{
			MapIdList_ = CommonFields.TempInts;
			MapIdList_.Add(_1.MapIdList_);
			if (MapIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MapIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MapIdList_.Add(_1.MapIdList_);
		}
		if (HandbookRewards_ == CommonFields.DefaultTaiWuXSHandBookInfos)
		{
			HandbookRewards_ = CommonFields.TempTaiWuXSHandBookInfos;
			HandbookRewards_.Add(_1.HandbookRewards_);
			if (HandbookRewards_.Count != 0)
			{
				CommonFields.TempTaiWuXSHandBookInfos = new RepeatedField<TaiWuXSHandBookInfo>();
			}
			else
			{
				HandbookRewards_ = CommonFields.DefaultTaiWuXSHandBookInfos;
			}
		}
		else
		{
			HandbookRewards_.Add(_1.HandbookRewards_);
		}
		if (InitItems_ == CommonFields.DefaultTaiWuXSInitIteminfos)
		{
			InitItems_ = CommonFields.TempTaiWuXSInitIteminfos;
			InitItems_.Add(_1.InitItems_);
			if (InitItems_.Count != 0)
			{
				CommonFields.TempTaiWuXSInitIteminfos = new RepeatedField<TaiWuXSInitIteminfo>();
			}
			else
			{
				InitItems_ = CommonFields.DefaultTaiWuXSInitIteminfos;
			}
		}
		else
		{
			InitItems_.Add(_1.InitItems_);
		}
		if (_1.CricketLuckMin != 0)
		{
			CricketLuckMin = _1.CricketLuckMin;
		}
		if (_1.CricketLuckMax != 0)
		{
			CricketLuckMax = _1.CricketLuckMax;
		}
		if (KingGridLuckStepList_ == CommonFields.DefaultTaiWuXSKingGridInfos)
		{
			KingGridLuckStepList_ = CommonFields.TempTaiWuXSKingGridInfos;
			KingGridLuckStepList_.Add(_1.KingGridLuckStepList_);
			if (KingGridLuckStepList_.Count != 0)
			{
				CommonFields.TempTaiWuXSKingGridInfos = new RepeatedField<TaiWuXSKingGridInfo>();
			}
			else
			{
				KingGridLuckStepList_ = CommonFields.DefaultTaiWuXSKingGridInfos;
			}
		}
		else
		{
			KingGridLuckStepList_.Add(_1.KingGridLuckStepList_);
		}
		if (_1.KingGridMax != 0)
		{
			KingGridMax = _1.KingGridMax;
		}
		if (_1.KingPromoteMaxNumerator != 0)
		{
			KingPromoteMaxNumerator = _1.KingPromoteMaxNumerator;
		}
		if (_1.KingPromoteLuckFactor != 0)
		{
			KingPromoteLuckFactor = _1.KingPromoteLuckFactor;
		}
		if (_1.ProbabilityDenominator != 0)
		{
			ProbabilityDenominator = _1.ProbabilityDenominator;
		}
		if (_1.KingWeightInc != 0)
		{
			KingWeightInc = _1.KingWeightInc;
		}
		if (_1.NormalWeightInc != 0)
		{
			NormalWeightInc = _1.NormalWeightInc;
		}
		if (_1.CatchDurationSec != 0)
		{
			CatchDurationSec = _1.CatchDurationSec;
		}
		if (_1.AutoSellMaxGrade != 0)
		{
			AutoSellMaxGrade = _1.AutoSellMaxGrade;
		}
		if (_1.CricketJarCapacity != 0)
		{
			CricketJarCapacity = _1.CricketJarCapacity;
		}
		if (_1.CurrencyItemId != 0)
		{
			CurrencyItemId = _1.CurrencyItemId;
		}
		if (InitCrickets_ == CommonFields.DefaultTaiWuXSInitCricketInfos)
		{
			InitCrickets_ = CommonFields.TempTaiWuXSInitCricketInfos;
			InitCrickets_.Add(_1.InitCrickets_);
			if (InitCrickets_.Count != 0)
			{
				CommonFields.TempTaiWuXSInitCricketInfos = new RepeatedField<TaiWuXSInitCricketInfo>();
			}
			else
			{
				InitCrickets_ = CommonFields.DefaultTaiWuXSInitCricketInfos;
			}
		}
		else
		{
			InitCrickets_.Add(_1.InitCrickets_);
		}
		if (_1.CaptureSingConfigId != 0)
		{
			CaptureSingConfigId = _1.CaptureSingConfigId;
		}
		if (IndentifySuccDialogIds_ == CommonFields.DefaultInts)
		{
			IndentifySuccDialogIds_ = CommonFields.TempInts;
			IndentifySuccDialogIds_.Add(_1.IndentifySuccDialogIds_);
			if (IndentifySuccDialogIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				IndentifySuccDialogIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			IndentifySuccDialogIds_.Add(_1.IndentifySuccDialogIds_);
		}
		if (IndentifyFailDialogIds_ == CommonFields.DefaultInts)
		{
			IndentifyFailDialogIds_ = CommonFields.TempInts;
			IndentifyFailDialogIds_.Add(_1.IndentifyFailDialogIds_);
			if (IndentifyFailDialogIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				IndentifyFailDialogIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			IndentifyFailDialogIds_.Add(_1.IndentifyFailDialogIds_);
		}
		if (HandbookButtonUnlockConditionList_ == CommonFields.DefaultConditionInfos)
		{
			HandbookButtonUnlockConditionList_ = CommonFields.TempConditionInfos;
			HandbookButtonUnlockConditionList_.Add(_1.HandbookButtonUnlockConditionList_);
			if (HandbookButtonUnlockConditionList_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				HandbookButtonUnlockConditionList_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			HandbookButtonUnlockConditionList_.Add(_1.HandbookButtonUnlockConditionList_);
		}
		if (CricketJarButtonUnlockConditionList_ == CommonFields.DefaultConditionInfos)
		{
			CricketJarButtonUnlockConditionList_ = CommonFields.TempConditionInfos;
			CricketJarButtonUnlockConditionList_.Add(_1.CricketJarButtonUnlockConditionList_);
			if (CricketJarButtonUnlockConditionList_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				CricketJarButtonUnlockConditionList_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			CricketJarButtonUnlockConditionList_.Add(_1.CricketJarButtonUnlockConditionList_);
		}
		if (_1.OpenConditionDescStrKey.Length != 0)
		{
			OpenConditionDescStrKey = _1.OpenConditionDescStrKey;
		}
		if (_1.HandbookButtonUnlockConditionDescStrKey.Length != 0)
		{
			HandbookButtonUnlockConditionDescStrKey = _1.HandbookButtonUnlockConditionDescStrKey;
		}
		if (_1.CricketJarButtonUnlockConditionDescStrKey.Length != 0)
		{
			CricketJarButtonUnlockConditionDescStrKey = _1.CricketJarButtonUnlockConditionDescStrKey;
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
				ActivityId = _1.ReadInt32();
				break;
			case 34u:
				if (OpenCondition_ == CommonFields.DefaultConditionInfos)
				{
					OpenCondition_ = CommonFields.TempConditionInfos;
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
					if (OpenCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						OpenCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
				}
				break;
			case 40u:
			case 42u:
				if (MapIdList_ == CommonFields.DefaultInts)
				{
					MapIdList_ = CommonFields.TempInts;
					MapIdList_.AddEntriesFrom(_1, _repeated_MapIdList_codec);
					if (MapIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MapIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MapIdList_.AddEntriesFrom(_1, _repeated_MapIdList_codec);
				}
				break;
			case 50u:
				if (HandbookRewards_ == CommonFields.DefaultTaiWuXSHandBookInfos)
				{
					HandbookRewards_ = CommonFields.TempTaiWuXSHandBookInfos;
					HandbookRewards_.AddEntriesFrom(_1, _repeated_HandbookRewards_codec);
					if (HandbookRewards_.Count != 0)
					{
						CommonFields.TempTaiWuXSHandBookInfos = new RepeatedField<TaiWuXSHandBookInfo>();
					}
					else
					{
						HandbookRewards_ = CommonFields.DefaultTaiWuXSHandBookInfos;
					}
				}
				else
				{
					HandbookRewards_.AddEntriesFrom(_1, _repeated_HandbookRewards_codec);
				}
				break;
			case 58u:
				if (InitItems_ == CommonFields.DefaultTaiWuXSInitIteminfos)
				{
					InitItems_ = CommonFields.TempTaiWuXSInitIteminfos;
					InitItems_.AddEntriesFrom(_1, _repeated_InitItems_codec);
					if (InitItems_.Count != 0)
					{
						CommonFields.TempTaiWuXSInitIteminfos = new RepeatedField<TaiWuXSInitIteminfo>();
					}
					else
					{
						InitItems_ = CommonFields.DefaultTaiWuXSInitIteminfos;
					}
				}
				else
				{
					InitItems_.AddEntriesFrom(_1, _repeated_InitItems_codec);
				}
				break;
			case 64u:
				CricketLuckMin = _1.ReadInt32();
				break;
			case 72u:
				CricketLuckMax = _1.ReadInt32();
				break;
			case 82u:
				if (KingGridLuckStepList_ == CommonFields.DefaultTaiWuXSKingGridInfos)
				{
					KingGridLuckStepList_ = CommonFields.TempTaiWuXSKingGridInfos;
					KingGridLuckStepList_.AddEntriesFrom(_1, _repeated_KingGridLuckStepList_codec);
					if (KingGridLuckStepList_.Count != 0)
					{
						CommonFields.TempTaiWuXSKingGridInfos = new RepeatedField<TaiWuXSKingGridInfo>();
					}
					else
					{
						KingGridLuckStepList_ = CommonFields.DefaultTaiWuXSKingGridInfos;
					}
				}
				else
				{
					KingGridLuckStepList_.AddEntriesFrom(_1, _repeated_KingGridLuckStepList_codec);
				}
				break;
			case 88u:
				KingGridMax = _1.ReadInt32();
				break;
			case 96u:
				KingPromoteMaxNumerator = _1.ReadInt32();
				break;
			case 104u:
				KingPromoteLuckFactor = _1.ReadInt32();
				break;
			case 112u:
				ProbabilityDenominator = _1.ReadInt32();
				break;
			case 120u:
				KingWeightInc = _1.ReadInt32();
				break;
			case 128u:
				NormalWeightInc = _1.ReadInt32();
				break;
			case 136u:
				CatchDurationSec = _1.ReadInt32();
				break;
			case 144u:
				AutoSellMaxGrade = _1.ReadInt32();
				break;
			case 152u:
				CricketJarCapacity = _1.ReadInt32();
				break;
			case 160u:
				CurrencyItemId = _1.ReadInt32();
				break;
			case 170u:
				if (InitCrickets_ == CommonFields.DefaultTaiWuXSInitCricketInfos)
				{
					InitCrickets_ = CommonFields.TempTaiWuXSInitCricketInfos;
					InitCrickets_.AddEntriesFrom(_1, _repeated_InitCrickets_codec);
					if (InitCrickets_.Count != 0)
					{
						CommonFields.TempTaiWuXSInitCricketInfos = new RepeatedField<TaiWuXSInitCricketInfo>();
					}
					else
					{
						InitCrickets_ = CommonFields.DefaultTaiWuXSInitCricketInfos;
					}
				}
				else
				{
					InitCrickets_.AddEntriesFrom(_1, _repeated_InitCrickets_codec);
				}
				break;
			case 176u:
				CaptureSingConfigId = _1.ReadInt32();
				break;
			case 184u:
			case 186u:
				if (IndentifySuccDialogIds_ == CommonFields.DefaultInts)
				{
					IndentifySuccDialogIds_ = CommonFields.TempInts;
					IndentifySuccDialogIds_.AddEntriesFrom(_1, _repeated_IndentifySuccDialogIds_codec);
					if (IndentifySuccDialogIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						IndentifySuccDialogIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					IndentifySuccDialogIds_.AddEntriesFrom(_1, _repeated_IndentifySuccDialogIds_codec);
				}
				break;
			case 192u:
			case 194u:
				if (IndentifyFailDialogIds_ == CommonFields.DefaultInts)
				{
					IndentifyFailDialogIds_ = CommonFields.TempInts;
					IndentifyFailDialogIds_.AddEntriesFrom(_1, _repeated_IndentifyFailDialogIds_codec);
					if (IndentifyFailDialogIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						IndentifyFailDialogIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					IndentifyFailDialogIds_.AddEntriesFrom(_1, _repeated_IndentifyFailDialogIds_codec);
				}
				break;
			case 202u:
				if (HandbookButtonUnlockConditionList_ == CommonFields.DefaultConditionInfos)
				{
					HandbookButtonUnlockConditionList_ = CommonFields.TempConditionInfos;
					HandbookButtonUnlockConditionList_.AddEntriesFrom(_1, _repeated_HandbookButtonUnlockConditionList_codec);
					if (HandbookButtonUnlockConditionList_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						HandbookButtonUnlockConditionList_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					HandbookButtonUnlockConditionList_.AddEntriesFrom(_1, _repeated_HandbookButtonUnlockConditionList_codec);
				}
				break;
			case 210u:
				if (CricketJarButtonUnlockConditionList_ == CommonFields.DefaultConditionInfos)
				{
					CricketJarButtonUnlockConditionList_ = CommonFields.TempConditionInfos;
					CricketJarButtonUnlockConditionList_.AddEntriesFrom(_1, _repeated_CricketJarButtonUnlockConditionList_codec);
					if (CricketJarButtonUnlockConditionList_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						CricketJarButtonUnlockConditionList_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					CricketJarButtonUnlockConditionList_.AddEntriesFrom(_1, _repeated_CricketJarButtonUnlockConditionList_codec);
				}
				break;
			case 218u:
				OpenConditionDescStrKey = string.Intern(_1.ReadString());
				break;
			case 226u:
				HandbookButtonUnlockConditionDescStrKey = string.Intern(_1.ReadString());
				break;
			case 234u:
				CricketJarButtonUnlockConditionDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
