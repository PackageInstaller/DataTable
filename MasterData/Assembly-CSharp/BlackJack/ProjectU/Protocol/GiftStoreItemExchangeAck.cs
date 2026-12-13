using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GiftStoreItemExchangeAck : IMessage<GiftStoreItemExchangeAck>, IMessage, IEquatable<GiftStoreItemExchangeAck>, IDeepCloneable<GiftStoreItemExchangeAck>
{
	private static readonly MessageParser<GiftStoreItemExchangeAck> _parser = new MessageParser<GiftStoreItemExchangeAck>(() => new GiftStoreItemExchangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int ChangedItemsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ChangedItems_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ChangedItems_ = new RepeatedField<ProBagItemInfo>();

	public const int MonthCardExpiredTimeFieldNumber = 4;

	private long MonthCardExpiredTime_;

	[DebuggerNonUserCode]
	public static MessageParser<GiftStoreItemExchangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GiftStoreReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ChangedItems => ChangedItems_;

	[DebuggerNonUserCode]
	public long MonthCardExpiredTime
	{
		get
		{
			return MonthCardExpiredTime_;
		}
		set
		{
			MonthCardExpiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GiftStoreItemExchangeAck()
	{
	}

	[DebuggerNonUserCode]
	public GiftStoreItemExchangeAck(GiftStoreItemExchangeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Id_ = _1.Id_;
		ChangedItems_ = _1.ChangedItems_.Clone();
		MonthCardExpiredTime_ = _1.MonthCardExpiredTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiftStoreItemExchangeAck Clone()
	{
		return new GiftStoreItemExchangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GiftStoreItemExchangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiftStoreItemExchangeAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!ChangedItems_.Equals(_1.ChangedItems_))
		{
			return false;
		}
		if (MonthCardExpiredTime != _1.MonthCardExpiredTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ChangedItems_.GetHashCode();
		if (MonthCardExpiredTime != 0L)
		{
			num ^= MonthCardExpiredTime.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Id != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Id);
		}
		ChangedItems_.WriteTo(_1, _repeated_ChangedItems_codec);
		if (MonthCardExpiredTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(MonthCardExpiredTime);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += ChangedItems_.CalculateSize(_repeated_ChangedItems_codec);
		if (MonthCardExpiredTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MonthCardExpiredTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GiftStoreItemExchangeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			ChangedItems_.Add(_1.ChangedItems_);
			if (_1.MonthCardExpiredTime != 0L)
			{
				MonthCardExpiredTime = _1.MonthCardExpiredTime;
			}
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				Id = _1.ReadInt32();
				break;
			case 26u:
				ChangedItems_.AddEntriesFrom(_1, _repeated_ChangedItems_codec);
				break;
			case 32u:
				MonthCardExpiredTime = _1.ReadInt64();
				break;
			}
		}
	}
}
