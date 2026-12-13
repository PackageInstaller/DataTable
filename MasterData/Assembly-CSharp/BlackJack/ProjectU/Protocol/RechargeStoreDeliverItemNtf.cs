using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RechargeStoreDeliverItemNtf : IMessage<RechargeStoreDeliverItemNtf>, IMessage, IEquatable<RechargeStoreDeliverItemNtf>, IDeepCloneable<RechargeStoreDeliverItemNtf>
{
	private static readonly MessageParser<RechargeStoreDeliverItemNtf> _parser = new MessageParser<RechargeStoreDeliverItemNtf>(() => new RechargeStoreDeliverItemNtf());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int ItemId_;

	public const int RechargeMoneyNumFieldNumber = 2;

	private int RechargeMoneyNum_;

	public const int ChangedItemsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ChangedItems_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ChangedItems_ = new RepeatedField<ProBagItemInfo>();

	public const int OrderIdFieldNumber = 4;

	private string OrderId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<RechargeStoreDeliverItemNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RechargeStoreReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RechargeMoneyNum
	{
		get
		{
			return RechargeMoneyNum_;
		}
		set
		{
			RechargeMoneyNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ChangedItems => ChangedItems_;

	[DebuggerNonUserCode]
	public string OrderId
	{
		get
		{
			return OrderId_;
		}
		set
		{
			OrderId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RechargeStoreDeliverItemNtf()
	{
	}

	[DebuggerNonUserCode]
	public RechargeStoreDeliverItemNtf(RechargeStoreDeliverItemNtf _1)
		: this()
	{
		ItemId_ = _1.ItemId_;
		RechargeMoneyNum_ = _1.RechargeMoneyNum_;
		ChangedItems_ = _1.ChangedItems_.Clone();
		OrderId_ = _1.OrderId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RechargeStoreDeliverItemNtf Clone()
	{
		return new RechargeStoreDeliverItemNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RechargeStoreDeliverItemNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RechargeStoreDeliverItemNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (RechargeMoneyNum != _1.RechargeMoneyNum)
		{
			return false;
		}
		if (!ChangedItems_.Equals(_1.ChangedItems_))
		{
			return false;
		}
		if (OrderId != _1.OrderId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (RechargeMoneyNum != 0)
		{
			num ^= RechargeMoneyNum.GetHashCode();
		}
		num ^= ChangedItems_.GetHashCode();
		if (OrderId.Length != 0)
		{
			num ^= OrderId.GetHashCode();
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
		if (ItemId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ItemId);
		}
		if (RechargeMoneyNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RechargeMoneyNum);
		}
		ChangedItems_.WriteTo(_1, _repeated_ChangedItems_codec);
		if (OrderId.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(OrderId);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (RechargeMoneyNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RechargeMoneyNum);
		}
		num += ChangedItems_.CalculateSize(_repeated_ChangedItems_codec);
		if (OrderId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OrderId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RechargeStoreDeliverItemNtf _1)
	{
		if (_1 != null)
		{
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
			if (_1.RechargeMoneyNum != 0)
			{
				RechargeMoneyNum = _1.RechargeMoneyNum;
			}
			ChangedItems_.Add(_1.ChangedItems_);
			if (_1.OrderId.Length != 0)
			{
				OrderId = _1.OrderId;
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
				ItemId = _1.ReadInt32();
				break;
			case 16u:
				RechargeMoneyNum = _1.ReadInt32();
				break;
			case 26u:
				ChangedItems_.AddEntriesFrom(_1, _repeated_ChangedItems_codec);
				break;
			case 34u:
				OrderId = _1.ReadString();
				break;
			}
		}
	}
}
