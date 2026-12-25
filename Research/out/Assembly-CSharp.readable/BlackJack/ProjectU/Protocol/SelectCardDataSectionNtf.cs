using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectCardDataSectionNtf : IMessage<SelectCardDataSectionNtf>, IMessage, IEquatable<SelectCardDataSectionNtf>, IDeepCloneable<SelectCardDataSectionNtf>
{
	private static readonly MessageParser<SelectCardDataSectionNtf> _parser = new MessageParser<SelectCardDataSectionNtf>(() => new SelectCardDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int NextAccumulateRewardIdFieldNumber = 2;

	private int NextAccumulateRewardId_;

	public const int SurplusAccumulateSelectTimesFieldNumber = 3;

	private int SurplusAccumulateSelectTimes_;

	public const int DailySelectedPoolIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DailySelectedPoolIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> DailySelectedPoolIds_ = new RepeatedField<int>();

	public const int CardPoolsFieldNumber = 5;

	private static readonly FieldCodec<ProCardPoolInfo> _repeated_CardPools_codec = FieldCodec.ForMessage(42u, ProCardPoolInfo.Parser);

	private readonly RepeatedField<ProCardPoolInfo> CardPools_ = new RepeatedField<ProCardPoolInfo>();

	public const int GuaranteedTimesInfoFieldNumber = 6;

	private static readonly FieldCodec<ProCardGuaranteeTimesInfo> _repeated_GuaranteedTimesInfo_codec = FieldCodec.ForMessage(50u, ProCardGuaranteeTimesInfo.Parser);

	private readonly RepeatedField<ProCardGuaranteeTimesInfo> GuaranteedTimesInfo_ = new RepeatedField<ProCardGuaranteeTimesInfo>();

	public const int ExchangeTimesFieldNumber = 7;

	private static readonly FieldCodec<ProDictionary> _repeated_ExchangeTimes_codec = FieldCodec.ForMessage(58u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> ExchangeTimes_ = new RepeatedField<ProDictionary>();

	public const int PoolId2CondCardPoolUnlockInfoFieldNumber = 8;

	private static readonly MapField<int, ProCondCardPoolUnlockInfo>.Codec _map_PoolId2CondCardPoolUnlockInfo_codec = new MapField<int, ProCondCardPoolUnlockInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProCondCardPoolUnlockInfo.Parser), 66u);

	private readonly MapField<int, ProCondCardPoolUnlockInfo> PoolId2CondCardPoolUnlockInfo_ = new MapField<int, ProCondCardPoolUnlockInfo>();

	public const int BackFlowGiftId2UsedFreeTimesFieldNumber = 9;

	private static readonly MapField<int, int>.Codec _map_BackFlowGiftId2UsedFreeTimes_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 74u);

	private readonly MapField<int, int> BackFlowGiftId2UsedFreeTimes_ = new MapField<int, int>();

	public const int SelectTimesByMonthCardDailyFreeFieldNumber = 10;

	private int SelectTimesByMonthCardDailyFree_;

	[DebuggerNonUserCode]
	public static MessageParser<SelectCardDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NextAccumulateRewardId
	{
		get
		{
			return NextAccumulateRewardId_;
		}
		set
		{
			NextAccumulateRewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SurplusAccumulateSelectTimes
	{
		get
		{
			return SurplusAccumulateSelectTimes_;
		}
		set
		{
			SurplusAccumulateSelectTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DailySelectedPoolIds => DailySelectedPoolIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCardPoolInfo> CardPools => CardPools_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCardGuaranteeTimesInfo> GuaranteedTimesInfo => GuaranteedTimesInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> ExchangeTimes => ExchangeTimes_;

	[DebuggerNonUserCode]
	public MapField<int, ProCondCardPoolUnlockInfo> PoolId2CondCardPoolUnlockInfo => PoolId2CondCardPoolUnlockInfo_;

	[DebuggerNonUserCode]
	public MapField<int, int> BackFlowGiftId2UsedFreeTimes => BackFlowGiftId2UsedFreeTimes_;

	[DebuggerNonUserCode]
	public int SelectTimesByMonthCardDailyFree
	{
		get
		{
			return SelectTimesByMonthCardDailyFree_;
		}
		set
		{
			SelectTimesByMonthCardDailyFree_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SelectCardDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public SelectCardDataSectionNtf(SelectCardDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		NextAccumulateRewardId_ = p1.NextAccumulateRewardId_;
		SurplusAccumulateSelectTimes_ = p1.SurplusAccumulateSelectTimes_;
		DailySelectedPoolIds_ = p1.DailySelectedPoolIds_.Clone();
		CardPools_ = p1.CardPools_.Clone();
		GuaranteedTimesInfo_ = p1.GuaranteedTimesInfo_.Clone();
		ExchangeTimes_ = p1.ExchangeTimes_.Clone();
		PoolId2CondCardPoolUnlockInfo_ = p1.PoolId2CondCardPoolUnlockInfo_.Clone();
		BackFlowGiftId2UsedFreeTimes_ = p1.BackFlowGiftId2UsedFreeTimes_.Clone();
		SelectTimesByMonthCardDailyFree_ = p1.SelectTimesByMonthCardDailyFree_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectCardDataSectionNtf Clone()
	{
		return new SelectCardDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SelectCardDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectCardDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (NextAccumulateRewardId != p1.NextAccumulateRewardId)
		{
			return false;
		}
		if (SurplusAccumulateSelectTimes != p1.SurplusAccumulateSelectTimes)
		{
			return false;
		}
		if (!DailySelectedPoolIds_.Equals(p1.DailySelectedPoolIds_))
		{
			return false;
		}
		if (!CardPools_.Equals(p1.CardPools_))
		{
			return false;
		}
		if (!GuaranteedTimesInfo_.Equals(p1.GuaranteedTimesInfo_))
		{
			return false;
		}
		if (!ExchangeTimes_.Equals(p1.ExchangeTimes_))
		{
			return false;
		}
		if (!PoolId2CondCardPoolUnlockInfo.Equals(p1.PoolId2CondCardPoolUnlockInfo))
		{
			return false;
		}
		if (!BackFlowGiftId2UsedFreeTimes.Equals(p1.BackFlowGiftId2UsedFreeTimes))
		{
			return false;
		}
		if (SelectTimesByMonthCardDailyFree != p1.SelectTimesByMonthCardDailyFree)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (NextAccumulateRewardId != 0)
		{
			num ^= NextAccumulateRewardId.GetHashCode();
		}
		if (SurplusAccumulateSelectTimes != 0)
		{
			num ^= SurplusAccumulateSelectTimes.GetHashCode();
		}
		num ^= DailySelectedPoolIds_.GetHashCode();
		num ^= CardPools_.GetHashCode();
		num ^= GuaranteedTimesInfo_.GetHashCode();
		num ^= ExchangeTimes_.GetHashCode();
		num ^= PoolId2CondCardPoolUnlockInfo.GetHashCode();
		num ^= BackFlowGiftId2UsedFreeTimes.GetHashCode();
		if (SelectTimesByMonthCardDailyFree != 0)
		{
			num ^= SelectTimesByMonthCardDailyFree.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		if (NextAccumulateRewardId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(NextAccumulateRewardId);
		}
		if (SurplusAccumulateSelectTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SurplusAccumulateSelectTimes);
		}
		DailySelectedPoolIds_.WriteTo(p1, _repeated_DailySelectedPoolIds_codec);
		CardPools_.WriteTo(p1, _repeated_CardPools_codec);
		GuaranteedTimesInfo_.WriteTo(p1, _repeated_GuaranteedTimesInfo_codec);
		ExchangeTimes_.WriteTo(p1, _repeated_ExchangeTimes_codec);
		PoolId2CondCardPoolUnlockInfo_.WriteTo(p1, _map_PoolId2CondCardPoolUnlockInfo_codec);
		BackFlowGiftId2UsedFreeTimes_.WriteTo(p1, _map_BackFlowGiftId2UsedFreeTimes_codec);
		if (SelectTimesByMonthCardDailyFree != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(SelectTimesByMonthCardDailyFree);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (NextAccumulateRewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextAccumulateRewardId);
		}
		if (SurplusAccumulateSelectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SurplusAccumulateSelectTimes);
		}
		num += DailySelectedPoolIds_.CalculateSize(_repeated_DailySelectedPoolIds_codec);
		num += CardPools_.CalculateSize(_repeated_CardPools_codec);
		num += GuaranteedTimesInfo_.CalculateSize(_repeated_GuaranteedTimesInfo_codec);
		num += ExchangeTimes_.CalculateSize(_repeated_ExchangeTimes_codec);
		num += PoolId2CondCardPoolUnlockInfo_.CalculateSize(_map_PoolId2CondCardPoolUnlockInfo_codec);
		num += BackFlowGiftId2UsedFreeTimes_.CalculateSize(_map_BackFlowGiftId2UsedFreeTimes_codec);
		if (SelectTimesByMonthCardDailyFree != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectTimesByMonthCardDailyFree);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectCardDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.NextAccumulateRewardId != 0)
			{
				NextAccumulateRewardId = p1.NextAccumulateRewardId;
			}
			if (p1.SurplusAccumulateSelectTimes != 0)
			{
				SurplusAccumulateSelectTimes = p1.SurplusAccumulateSelectTimes;
			}
			DailySelectedPoolIds_.Add(p1.DailySelectedPoolIds_);
			CardPools_.Add(p1.CardPools_);
			GuaranteedTimesInfo_.Add(p1.GuaranteedTimesInfo_);
			ExchangeTimes_.Add(p1.ExchangeTimes_);
			PoolId2CondCardPoolUnlockInfo_.Add(p1.PoolId2CondCardPoolUnlockInfo_);
			BackFlowGiftId2UsedFreeTimes_.Add(p1.BackFlowGiftId2UsedFreeTimes_);
			if (p1.SelectTimesByMonthCardDailyFree != 0)
			{
				SelectTimesByMonthCardDailyFree = p1.SelectTimesByMonthCardDailyFree;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 8u:
				Version = p1.ReadInt32();
				break;
			case 16u:
				NextAccumulateRewardId = p1.ReadInt32();
				break;
			case 24u:
				SurplusAccumulateSelectTimes = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				DailySelectedPoolIds_.AddEntriesFrom(p1, _repeated_DailySelectedPoolIds_codec);
				break;
			case 42u:
				CardPools_.AddEntriesFrom(p1, _repeated_CardPools_codec);
				break;
			case 50u:
				GuaranteedTimesInfo_.AddEntriesFrom(p1, _repeated_GuaranteedTimesInfo_codec);
				break;
			case 58u:
				ExchangeTimes_.AddEntriesFrom(p1, _repeated_ExchangeTimes_codec);
				break;
			case 66u:
				PoolId2CondCardPoolUnlockInfo_.AddEntriesFrom(p1, _map_PoolId2CondCardPoolUnlockInfo_codec);
				break;
			case 74u:
				BackFlowGiftId2UsedFreeTimes_.AddEntriesFrom(p1, _map_BackFlowGiftId2UsedFreeTimes_codec);
				break;
			case 80u:
				SelectTimesByMonthCardDailyFree = p1.ReadInt32();
				break;
			}
		}
	}
}
