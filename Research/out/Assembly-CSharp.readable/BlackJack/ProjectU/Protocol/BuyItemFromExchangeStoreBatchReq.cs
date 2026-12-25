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
	public BuyItemFromExchangeStoreBatchReq(BuyItemFromExchangeStoreBatchReq p1)
		: this()
	{
		StoreId_ = p1.StoreId_;
		StoreItemInfos_ = p1.StoreItemInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreBatchReq Clone()
	{
		return new BuyItemFromExchangeStoreBatchReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BuyItemFromExchangeStoreBatchReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuyItemFromExchangeStoreBatchReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (StoreId != p1.StoreId)
		{
			return false;
		}
		if (!StoreItemInfos_.Equals(p1.StoreItemInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (StoreId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StoreId);
		}
		StoreItemInfos_.WriteTo(p1, _repeated_StoreItemInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(BuyItemFromExchangeStoreBatchReq p1)
	{
		if (p1 != null)
		{
			if (p1.StoreId != 0)
			{
				StoreId = p1.StoreId;
			}
			StoreItemInfos_.Add(p1.StoreItemInfos_);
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
				StoreId = p1.ReadInt32();
				break;
			case 18u:
				StoreItemInfos_.AddEntriesFrom(p1, _repeated_StoreItemInfos_codec);
				break;
			}
		}
	}
}
