using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuyItemFromExchangeStoreReq : IMessage<BuyItemFromExchangeStoreReq>, IMessage, IEquatable<BuyItemFromExchangeStoreReq>, IDeepCloneable<BuyItemFromExchangeStoreReq>
{
	private static readonly MessageParser<BuyItemFromExchangeStoreReq> _parser = new MessageParser<BuyItemFromExchangeStoreReq>(() => new BuyItemFromExchangeStoreReq());

	private UnknownFieldSet _unknownFields;

	public const int StoreIdFieldNumber = 1;

	private int StoreId_;

	public const int StoreItemIdFieldNumber = 2;

	private int StoreItemId_;

	public const int CountFieldNumber = 3;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<BuyItemFromExchangeStoreReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ExchangeStoreReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BuyItemFromExchangeStoreReq()
	{
	}

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreReq(BuyItemFromExchangeStoreReq p1)
		: this()
	{
		StoreId_ = p1.StoreId_;
		StoreItemId_ = p1.StoreItemId_;
		Count_ = p1.Count_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuyItemFromExchangeStoreReq Clone()
	{
		return new BuyItemFromExchangeStoreReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BuyItemFromExchangeStoreReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuyItemFromExchangeStoreReq p1)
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
		if (StoreItemId != p1.StoreItemId)
		{
			return false;
		}
		if (Count != p1.Count)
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
		if (StoreItemId != 0)
		{
			num ^= StoreItemId.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (StoreId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StoreId);
		}
		if (StoreItemId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StoreItemId);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Count);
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
		if (StoreId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreId);
		}
		if (StoreItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreItemId);
		}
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
	public void MergeFrom(BuyItemFromExchangeStoreReq p1)
	{
		if (p1 != null)
		{
			if (p1.StoreId != 0)
			{
				StoreId = p1.StoreId;
			}
			if (p1.StoreItemId != 0)
			{
				StoreItemId = p1.StoreItemId;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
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
				StoreId = p1.ReadInt32();
				break;
			case 16u:
				StoreItemId = p1.ReadInt32();
				break;
			case 24u:
				Count = p1.ReadInt32();
				break;
			}
		}
	}
}
