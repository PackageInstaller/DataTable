using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuyItemFromExchangeStoreBatchReq : IMessage<BuyItemFromExchangeStoreBatchReq>, IMessage, IEquatable<BuyItemFromExchangeStoreBatchReq>, IDeepCloneable<BuyItemFromExchangeStoreBatchReq>
{
	private static readonly MessageParser<BuyItemFromExchangeStoreBatchReq> _parser = new MessageParser<BuyItemFromExchangeStoreBatchReq>(() => new BuyItemFromExchangeStoreBatchReq());

	private UnknownFieldSet _unknownFields;

	public const int StoreIdFieldNumber = 1;

	private int StoreId_;

	public const int StoreItemInfosFieldNumber = 2;

	private static readonly FieldCodec<ProStoreItemInfo> _repeated_StoreItemInfos_codec = FieldCodec.ForMessage(18u, ProStoreItemInfo.Parser);

	private readonly RepeatedField<ProStoreItemInfo> StoreItemInfos_ = new RepeatedField<ProStoreItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<BuyItemFromExchangeStoreBatchReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ExchangeStoreReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public BuyItemFromExchangeStoreBatchReq()
	{
	}

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreBatchReq(BuyItemFromExchangeStoreBatchReq _1)
		: this()
	{
		StoreId_ = _1.StoreId_;
		StoreItemInfos_ = _1.StoreItemInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreBatchReq Clone()
	{
		return new BuyItemFromExchangeStoreBatchReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BuyItemFromExchangeStoreBatchReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuyItemFromExchangeStoreBatchReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StoreId != _1.StoreId)
		{
			return false;
		}
		if (!StoreItemInfos_.Equals(_1.StoreItemInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StoreId != 0)
		{
			num ^= StoreId.GetHashCode();
		}
		num ^= StoreItemInfos_.GetHashCode();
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
		if (StoreId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StoreId);
		}
		StoreItemInfos_.WriteTo(_1, _repeated_StoreItemInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (StoreId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreId);
		}
		num += StoreItemInfos_.CalculateSize(_repeated_StoreItemInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BuyItemFromExchangeStoreBatchReq _1)
	{
		if (_1 != null)
		{
			if (_1.StoreId != 0)
			{
				StoreId = _1.StoreId;
			}
			StoreItemInfos_.Add(_1.StoreItemInfos_);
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
				StoreId = _1.ReadInt32();
				break;
			case 18u:
				StoreItemInfos_.AddEntriesFrom(_1, _repeated_StoreItemInfos_codec);
				break;
			}
		}
	}
}
