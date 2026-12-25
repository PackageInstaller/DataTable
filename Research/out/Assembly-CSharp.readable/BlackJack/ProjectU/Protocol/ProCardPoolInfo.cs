using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCardPoolInfo : IMessage<ProCardPoolInfo>, IMessage, IEquatable<ProCardPoolInfo>, IDeepCloneable<ProCardPoolInfo>
{
	private static readonly MessageParser<ProCardPoolInfo> _parser = new MessageParser<ProCardPoolInfo>(() => new ProCardPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int PoolIdFieldNumber = 1;

	private int PoolId_;

	public const int SingleSeletedTimesFieldNumber = 2;

	private int SingleSeletedTimes_;

	public const int TenSelectedTimesFieldNumber = 3;

	private int TenSelectedTimes_;

	public const int IsSummonRareCharacterFieldNumber = 4;

	private bool IsSummonRareCharacter_;

	public const int NoExchangeSelectTimesInCurOpenFieldNumber = 5;

	private int NoExchangeSelectTimesInCurOpen_;

	public const int LastSelectTimeFieldNumber = 6;

	private long LastSelectTime_;

	public const int ExchangeId2TimesFieldNumber = 7;

	private static readonly FieldCodec<ProDictionary> _repeated_ExchangeId2Times_codec = FieldCodec.ForMessage(58u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> ExchangeId2Times_ = new RepeatedField<ProDictionary>();

	public const int CustomCardIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_CustomCardIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> CustomCardIds_ = new RepeatedField<int>();

	public const int CustomResetTimesFieldNumber = 9;

	private int CustomResetTimes_;

	public const int NewExchangeTimesFieldNumber = 10;

	private static readonly FieldCodec<ProSelectCardExchangeInfo> _repeated_NewExchangeTimes_codec = FieldCodec.ForMessage(82u, ProSelectCardExchangeInfo.Parser);

	private readonly RepeatedField<ProSelectCardExchangeInfo> NewExchangeTimes_ = new RepeatedField<ProSelectCardExchangeInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCardPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SingleSeletedTimes
	{
		get
		{
			return SingleSeletedTimes_;
		}
		set
		{
			SingleSeletedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TenSelectedTimes
	{
		get
		{
			return TenSelectedTimes_;
		}
		set
		{
			TenSelectedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSummonRareCharacter
	{
		get
		{
			return IsSummonRareCharacter_;
		}
		set
		{
			IsSummonRareCharacter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NoExchangeSelectTimesInCurOpen
	{
		get
		{
			return NoExchangeSelectTimesInCurOpen_;
		}
		set
		{
			NoExchangeSelectTimesInCurOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastSelectTime
	{
		get
		{
			return LastSelectTime_;
		}
		set
		{
			LastSelectTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> ExchangeId2Times => ExchangeId2Times_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CustomCardIds => CustomCardIds_;

	[DebuggerNonUserCode]
	public int CustomResetTimes
	{
		get
		{
			return CustomResetTimes_;
		}
		set
		{
			CustomResetTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSelectCardExchangeInfo> NewExchangeTimes => NewExchangeTimes_;

	[DebuggerNonUserCode]
	public ProCardPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCardPoolInfo(ProCardPoolInfo p1)
		: this()
	{
		PoolId_ = p1.PoolId_;
		SingleSeletedTimes_ = p1.SingleSeletedTimes_;
		TenSelectedTimes_ = p1.TenSelectedTimes_;
		IsSummonRareCharacter_ = p1.IsSummonRareCharacter_;
		NoExchangeSelectTimesInCurOpen_ = p1.NoExchangeSelectTimesInCurOpen_;
		LastSelectTime_ = p1.LastSelectTime_;
		ExchangeId2Times_ = p1.ExchangeId2Times_.Clone();
		CustomCardIds_ = p1.CustomCardIds_.Clone();
		CustomResetTimes_ = p1.CustomResetTimes_;
		NewExchangeTimes_ = p1.NewExchangeTimes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCardPoolInfo Clone()
	{
		return new ProCardPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCardPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCardPoolInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PoolId != p1.PoolId)
		{
			return false;
		}
		if (SingleSeletedTimes != p1.SingleSeletedTimes)
		{
			return false;
		}
		if (TenSelectedTimes != p1.TenSelectedTimes)
		{
			return false;
		}
		if (IsSummonRareCharacter != p1.IsSummonRareCharacter)
		{
			return false;
		}
		if (NoExchangeSelectTimesInCurOpen != p1.NoExchangeSelectTimesInCurOpen)
		{
			return false;
		}
		if (LastSelectTime != p1.LastSelectTime)
		{
			return false;
		}
		if (!ExchangeId2Times_.Equals(p1.ExchangeId2Times_))
		{
			return false;
		}
		if (!CustomCardIds_.Equals(p1.CustomCardIds_))
		{
			return false;
		}
		if (CustomResetTimes != p1.CustomResetTimes)
		{
			return false;
		}
		if (!NewExchangeTimes_.Equals(p1.NewExchangeTimes_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		if (SingleSeletedTimes != 0)
		{
			num ^= SingleSeletedTimes.GetHashCode();
		}
		if (TenSelectedTimes != 0)
		{
			num ^= TenSelectedTimes.GetHashCode();
		}
		if (IsSummonRareCharacter)
		{
			num ^= IsSummonRareCharacter.GetHashCode();
		}
		if (NoExchangeSelectTimesInCurOpen != 0)
		{
			num ^= NoExchangeSelectTimesInCurOpen.GetHashCode();
		}
		if (LastSelectTime != 0L)
		{
			num ^= LastSelectTime.GetHashCode();
		}
		num ^= ExchangeId2Times_.GetHashCode();
		num ^= CustomCardIds_.GetHashCode();
		if (CustomResetTimes != 0)
		{
			num ^= CustomResetTimes.GetHashCode();
		}
		num ^= NewExchangeTimes_.GetHashCode();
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
		if (PoolId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PoolId);
		}
		if (SingleSeletedTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SingleSeletedTimes);
		}
		if (TenSelectedTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TenSelectedTimes);
		}
		if (IsSummonRareCharacter)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsSummonRareCharacter);
		}
		if (NoExchangeSelectTimesInCurOpen != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(NoExchangeSelectTimesInCurOpen);
		}
		if (LastSelectTime != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(LastSelectTime);
		}
		ExchangeId2Times_.WriteTo(p1, _repeated_ExchangeId2Times_codec);
		CustomCardIds_.WriteTo(p1, _repeated_CustomCardIds_codec);
		if (CustomResetTimes != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(CustomResetTimes);
		}
		NewExchangeTimes_.WriteTo(p1, _repeated_NewExchangeTimes_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (SingleSeletedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SingleSeletedTimes);
		}
		if (TenSelectedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TenSelectedTimes);
		}
		if (IsSummonRareCharacter)
		{
			num += 2;
		}
		if (NoExchangeSelectTimesInCurOpen != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NoExchangeSelectTimesInCurOpen);
		}
		if (LastSelectTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastSelectTime);
		}
		num += ExchangeId2Times_.CalculateSize(_repeated_ExchangeId2Times_codec);
		num += CustomCardIds_.CalculateSize(_repeated_CustomCardIds_codec);
		if (CustomResetTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomResetTimes);
		}
		num += NewExchangeTimes_.CalculateSize(_repeated_NewExchangeTimes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCardPoolInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PoolId != 0)
			{
				PoolId = p1.PoolId;
			}
			if (p1.SingleSeletedTimes != 0)
			{
				SingleSeletedTimes = p1.SingleSeletedTimes;
			}
			if (p1.TenSelectedTimes != 0)
			{
				TenSelectedTimes = p1.TenSelectedTimes;
			}
			if (p1.IsSummonRareCharacter)
			{
				IsSummonRareCharacter = p1.IsSummonRareCharacter;
			}
			if (p1.NoExchangeSelectTimesInCurOpen != 0)
			{
				NoExchangeSelectTimesInCurOpen = p1.NoExchangeSelectTimesInCurOpen;
			}
			if (p1.LastSelectTime != 0L)
			{
				LastSelectTime = p1.LastSelectTime;
			}
			ExchangeId2Times_.Add(p1.ExchangeId2Times_);
			CustomCardIds_.Add(p1.CustomCardIds_);
			if (p1.CustomResetTimes != 0)
			{
				CustomResetTimes = p1.CustomResetTimes;
			}
			NewExchangeTimes_.Add(p1.NewExchangeTimes_);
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
				PoolId = p1.ReadInt32();
				break;
			case 16u:
				SingleSeletedTimes = p1.ReadInt32();
				break;
			case 24u:
				TenSelectedTimes = p1.ReadInt32();
				break;
			case 32u:
				IsSummonRareCharacter = p1.ReadBool();
				break;
			case 40u:
				NoExchangeSelectTimesInCurOpen = p1.ReadInt32();
				break;
			case 48u:
				LastSelectTime = p1.ReadInt64();
				break;
			case 58u:
				ExchangeId2Times_.AddEntriesFrom(p1, _repeated_ExchangeId2Times_codec);
				break;
			case 64u:
			case 66u:
				CustomCardIds_.AddEntriesFrom(p1, _repeated_CustomCardIds_codec);
				break;
			case 72u:
				CustomResetTimes = p1.ReadInt32();
				break;
			case 82u:
				NewExchangeTimes_.AddEntriesFrom(p1, _repeated_NewExchangeTimes_codec);
				break;
			}
		}
	}
}
