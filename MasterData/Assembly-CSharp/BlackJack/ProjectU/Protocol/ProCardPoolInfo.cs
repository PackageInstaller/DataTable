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
	public ProCardPoolInfo(ProCardPoolInfo _1)
		: this()
	{
		PoolId_ = _1.PoolId_;
		SingleSeletedTimes_ = _1.SingleSeletedTimes_;
		TenSelectedTimes_ = _1.TenSelectedTimes_;
		IsSummonRareCharacter_ = _1.IsSummonRareCharacter_;
		NoExchangeSelectTimesInCurOpen_ = _1.NoExchangeSelectTimesInCurOpen_;
		LastSelectTime_ = _1.LastSelectTime_;
		ExchangeId2Times_ = _1.ExchangeId2Times_.Clone();
		CustomCardIds_ = _1.CustomCardIds_.Clone();
		CustomResetTimes_ = _1.CustomResetTimes_;
		NewExchangeTimes_ = _1.NewExchangeTimes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCardPoolInfo Clone()
	{
		return new ProCardPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCardPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCardPoolInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		if (SingleSeletedTimes != _1.SingleSeletedTimes)
		{
			return false;
		}
		if (TenSelectedTimes != _1.TenSelectedTimes)
		{
			return false;
		}
		if (IsSummonRareCharacter != _1.IsSummonRareCharacter)
		{
			return false;
		}
		if (NoExchangeSelectTimesInCurOpen != _1.NoExchangeSelectTimesInCurOpen)
		{
			return false;
		}
		if (LastSelectTime != _1.LastSelectTime)
		{
			return false;
		}
		if (!ExchangeId2Times_.Equals(_1.ExchangeId2Times_))
		{
			return false;
		}
		if (!CustomCardIds_.Equals(_1.CustomCardIds_))
		{
			return false;
		}
		if (CustomResetTimes != _1.CustomResetTimes)
		{
			return false;
		}
		if (!NewExchangeTimes_.Equals(_1.NewExchangeTimes_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PoolId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PoolId);
		}
		if (SingleSeletedTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SingleSeletedTimes);
		}
		if (TenSelectedTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TenSelectedTimes);
		}
		if (IsSummonRareCharacter)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsSummonRareCharacter);
		}
		if (NoExchangeSelectTimesInCurOpen != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NoExchangeSelectTimesInCurOpen);
		}
		if (LastSelectTime != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(LastSelectTime);
		}
		ExchangeId2Times_.WriteTo(_1, _repeated_ExchangeId2Times_codec);
		CustomCardIds_.WriteTo(_1, _repeated_CustomCardIds_codec);
		if (CustomResetTimes != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(CustomResetTimes);
		}
		NewExchangeTimes_.WriteTo(_1, _repeated_NewExchangeTimes_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProCardPoolInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			if (_1.SingleSeletedTimes != 0)
			{
				SingleSeletedTimes = _1.SingleSeletedTimes;
			}
			if (_1.TenSelectedTimes != 0)
			{
				TenSelectedTimes = _1.TenSelectedTimes;
			}
			if (_1.IsSummonRareCharacter)
			{
				IsSummonRareCharacter = _1.IsSummonRareCharacter;
			}
			if (_1.NoExchangeSelectTimesInCurOpen != 0)
			{
				NoExchangeSelectTimesInCurOpen = _1.NoExchangeSelectTimesInCurOpen;
			}
			if (_1.LastSelectTime != 0L)
			{
				LastSelectTime = _1.LastSelectTime;
			}
			ExchangeId2Times_.Add(_1.ExchangeId2Times_);
			CustomCardIds_.Add(_1.CustomCardIds_);
			if (_1.CustomResetTimes != 0)
			{
				CustomResetTimes = _1.CustomResetTimes;
			}
			NewExchangeTimes_.Add(_1.NewExchangeTimes_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				PoolId = _1.ReadInt32();
				break;
			case 16u:
				SingleSeletedTimes = _1.ReadInt32();
				break;
			case 24u:
				TenSelectedTimes = _1.ReadInt32();
				break;
			case 32u:
				IsSummonRareCharacter = _1.ReadBool();
				break;
			case 40u:
				NoExchangeSelectTimesInCurOpen = _1.ReadInt32();
				break;
			case 48u:
				LastSelectTime = _1.ReadInt64();
				break;
			case 58u:
				ExchangeId2Times_.AddEntriesFrom(_1, _repeated_ExchangeId2Times_codec);
				break;
			case 64u:
			case 66u:
				CustomCardIds_.AddEntriesFrom(_1, _repeated_CustomCardIds_codec);
				break;
			case 72u:
				CustomResetTimes = _1.ReadInt32();
				break;
			case 82u:
				NewExchangeTimes_.AddEntriesFrom(_1, _repeated_NewExchangeTimes_codec);
				break;
			}
		}
	}
}
