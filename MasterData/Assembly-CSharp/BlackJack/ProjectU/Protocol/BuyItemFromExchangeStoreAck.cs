using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuyItemFromExchangeStoreAck : IMessage<BuyItemFromExchangeStoreAck>, IMessage, IEquatable<BuyItemFromExchangeStoreAck>, IDeepCloneable<BuyItemFromExchangeStoreAck>
{
	private static readonly MessageParser<BuyItemFromExchangeStoreAck> _parser = new MessageParser<BuyItemFromExchangeStoreAck>(() => new BuyItemFromExchangeStoreAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int StoreIdFieldNumber = 2;

	private int StoreId_;

	public const int StoreItemIdFieldNumber = 3;

	private int StoreItemId_;

	public const int ChangedItemsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ChangedItems_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ChangedItems_ = new RepeatedField<ProBagItemInfo>();

	public const int CountFieldNumber = 5;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<BuyItemFromExchangeStoreAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ExchangeStoreReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int StoreId
	{
		get
		{
			return StoreId_;
		}
		set
		{
			StoreId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreItemId
	{
		get
		{
			return StoreItemId_;
		}
		set
		{
			StoreItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ChangedItems => ChangedItems_;

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreAck()
	{
	}

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreAck(BuyItemFromExchangeStoreAck _1)
		: this()
	{
		Result_ = _1.Result_;
		StoreId_ = _1.StoreId_;
		StoreItemId_ = _1.StoreItemId_;
		ChangedItems_ = _1.ChangedItems_.Clone();
		Count_ = _1.Count_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreAck Clone()
	{
		return new BuyItemFromExchangeStoreAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BuyItemFromExchangeStoreAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuyItemFromExchangeStoreAck _1)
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
		if (StoreId != _1.StoreId)
		{
			return false;
		}
		if (StoreItemId != _1.StoreItemId)
		{
			return false;
		}
		if (!ChangedItems_.Equals(_1.ChangedItems_))
		{
			return false;
		}
		if (Count != _1.Count)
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
		if (StoreId != 0)
		{
			num ^= StoreId.GetHashCode();
		}
		if (StoreItemId != 0)
		{
			num ^= StoreItemId.GetHashCode();
		}
		num ^= ChangedItems_.GetHashCode();
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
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
		if (StoreId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(StoreId);
		}
		if (StoreItemId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StoreItemId);
		}
		ChangedItems_.WriteTo(_1, _repeated_ChangedItems_codec);
		if (Count != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Count);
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
		if (StoreId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreId);
		}
		if (StoreItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreItemId);
		}
		num += ChangedItems_.CalculateSize(_repeated_ChangedItems_codec);
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BuyItemFromExchangeStoreAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.StoreId != 0)
			{
				StoreId = _1.StoreId;
			}
			if (_1.StoreItemId != 0)
			{
				StoreItemId = _1.StoreItemId;
			}
			ChangedItems_.Add(_1.ChangedItems_);
			if (_1.Count != 0)
			{
				Count = _1.Count;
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
				StoreId = _1.ReadInt32();
				break;
			case 24u:
				StoreItemId = _1.ReadInt32();
				break;
			case 34u:
				ChangedItems_.AddEntriesFrom(_1, _repeated_ChangedItems_codec);
				break;
			case 40u:
				Count = _1.ReadInt32();
				break;
			}
		}
	}
}
