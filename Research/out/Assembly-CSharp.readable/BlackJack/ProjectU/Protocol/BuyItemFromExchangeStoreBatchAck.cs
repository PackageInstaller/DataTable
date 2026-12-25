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
	public BuyItemFromExchangeStoreBatchAck(BuyItemFromExchangeStoreBatchAck p1)
		: this()
	{
		Result_ = p1.Result_;
		StoreId_ = p1.StoreId_;
		StoreItemInfos_ = p1.StoreItemInfos_.Clone();
		ChangedItems_ = p1.ChangedItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreBatchAck Clone()
	{
		return new BuyItemFromExchangeStoreBatchAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BuyItemFromExchangeStoreBatchAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuyItemFromExchangeStoreBatchAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (StoreId != p1.StoreId)
		{
			return false;
		}
		if (!StoreItemInfos_.Equals(p1.StoreItemInfos_))
		{
			return false;
		}
		if (!ChangedItems_.Equals(p1.ChangedItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (StoreId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StoreId);
		}
		StoreItemInfos_.WriteTo(p1, _repeated_StoreItemInfos_codec);
		ChangedItems_.WriteTo(p1, _repeated_ChangedItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(BuyItemFromExchangeStoreBatchAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.StoreId != 0)
			{
				StoreId = p1.StoreId;
			}
			StoreItemInfos_.Add(p1.StoreItemInfos_);
			ChangedItems_.Add(p1.ChangedItems_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				StoreId = p1.ReadInt32();
				break;
			case 26u:
				StoreItemInfos_.AddEntriesFrom(p1, _repeated_StoreItemInfos_codec);
				break;
			case 34u:
				ChangedItems_.AddEntriesFrom(p1, _repeated_ChangedItems_codec);
				break;
			}
		}
	}
}
