using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuyItemFromExchangeStoreBatchAck : IMessage<BuyItemFromExchangeStoreBatchAck>, IMessage, IEquatable<BuyItemFromExchangeStoreBatchAck>, IDeepCloneable<BuyItemFromExchangeStoreBatchAck>
{
	private static readonly MessageParser<BuyItemFromExchangeStoreBatchAck> _parser = new MessageParser<BuyItemFromExchangeStoreBatchAck>(() => new BuyItemFromExchangeStoreBatchAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int StoreIdFieldNumber = 2;

	private int StoreId_;

	public const int StoreItemInfosFieldNumber = 3;

	private static readonly FieldCodec<ProStoreItemInfo> _repeated_StoreItemInfos_codec = FieldCodec.ForMessage(26u, ProStoreItemInfo.Parser);

	private readonly RepeatedField<ProStoreItemInfo> StoreItemInfos_ = new RepeatedField<ProStoreItemInfo>();

	public const int ChangedItemsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ChangedItems_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ChangedItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<BuyItemFromExchangeStoreBatchAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ExchangeStoreReflection.Descriptor.MessageTypes.get_Item(3);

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
	public RepeatedField<ProStoreItemInfo> StoreItemInfos => StoreItemInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ChangedItems => ChangedItems_;

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreBatchAck()
	{
	}

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreBatchAck(BuyItemFromExchangeStoreBatchAck _1)
		: this()
	{
		Result_ = _1.Result_;
		StoreId_ = _1.StoreId_;
		StoreItemInfos_ = _1.StoreItemInfos_.Clone();
		ChangedItems_ = _1.ChangedItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreBatchAck Clone()
	{
		return new BuyItemFromExchangeStoreBatchAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BuyItemFromExchangeStoreBatchAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuyItemFromExchangeStoreBatchAck _1)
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
		if (!StoreItemInfos_.Equals(_1.StoreItemInfos_))
		{
			return false;
		}
		if (!ChangedItems_.Equals(_1.ChangedItems_))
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
		num ^= StoreItemInfos_.GetHashCode();
		num ^= ChangedItems_.GetHashCode();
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
		StoreItemInfos_.WriteTo(_1, _repeated_StoreItemInfos_codec);
		ChangedItems_.WriteTo(_1, _repeated_ChangedItems_codec);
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
		num += StoreItemInfos_.CalculateSize(_repeated_StoreItemInfos_codec);
		num += ChangedItems_.CalculateSize(_repeated_ChangedItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BuyItemFromExchangeStoreBatchAck _1)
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
			StoreItemInfos_.Add(_1.StoreItemInfos_);
			ChangedItems_.Add(_1.ChangedItems_);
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
			case 26u:
				StoreItemInfos_.AddEntriesFrom(_1, _repeated_StoreItemInfos_codec);
				break;
			case 34u:
				ChangedItems_.AddEntriesFrom(_1, _repeated_ChangedItems_codec);
				break;
			}
		}
	}
}
