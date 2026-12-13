using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GiftStoreDeliverItemNtf : IMessage<GiftStoreDeliverItemNtf>, IMessage, IEquatable<GiftStoreDeliverItemNtf>, IDeepCloneable<GiftStoreDeliverItemNtf>
{
	private static readonly MessageParser<GiftStoreDeliverItemNtf> _parser = new MessageParser<GiftStoreDeliverItemNtf>(() => new GiftStoreDeliverItemNtf());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int ItemId_;

	public const int BoughtNumFieldNumber = 2;

	private int BoughtNum_;

	public const int NextRefreshTimeFieldNumber = 3;

	private long NextRefreshTime_;

	public const int ChangedItemsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ChangedItems_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ChangedItems_ = new RepeatedField<ProBagItemInfo>();

	public const int OrderIdFieldNumber = 5;

	private string OrderId_ = "";

	public const int IsCompensationFieldNumber = 6;

	private bool IsCompensation_;

	public const int RechargeMoneyNumFieldNumber = 7;

	private int RechargeMoneyNum_;

	public const int MonthCardExpiredTimeFieldNumber = 8;

	private long MonthCardExpiredTime_;

	public const int BoughtTimeFieldNumber = 9;

	private long BoughtTime_;

	public const int VoucherNumFieldNumber = 10;

	private int VoucherNum_;

	[DebuggerNonUserCode]
	public static MessageParser<GiftStoreDeliverItemNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GiftStoreReflection.Descriptor.MessageTypes.get_Item(2);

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
	public int BoughtNum
	{
		get
		{
			return BoughtNum_;
		}
		set
		{
			BoughtNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long NextRefreshTime
	{
		get
		{
			return NextRefreshTime_;
		}
		set
		{
			NextRefreshTime_ = value;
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
	public bool IsCompensation
	{
		get
		{
			return IsCompensation_;
		}
		set
		{
			IsCompensation_ = value;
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
	public long BoughtTime
	{
		get
		{
			return BoughtTime_;
		}
		set
		{
			BoughtTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VoucherNum
	{
		get
		{
			return VoucherNum_;
		}
		set
		{
			VoucherNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GiftStoreDeliverItemNtf()
	{
	}

	[DebuggerNonUserCode]
	public GiftStoreDeliverItemNtf(GiftStoreDeliverItemNtf _1)
		: this()
	{
		ItemId_ = _1.ItemId_;
		BoughtNum_ = _1.BoughtNum_;
		NextRefreshTime_ = _1.NextRefreshTime_;
		ChangedItems_ = _1.ChangedItems_.Clone();
		OrderId_ = _1.OrderId_;
		IsCompensation_ = _1.IsCompensation_;
		RechargeMoneyNum_ = _1.RechargeMoneyNum_;
		MonthCardExpiredTime_ = _1.MonthCardExpiredTime_;
		BoughtTime_ = _1.BoughtTime_;
		VoucherNum_ = _1.VoucherNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiftStoreDeliverItemNtf Clone()
	{
		return new GiftStoreDeliverItemNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GiftStoreDeliverItemNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiftStoreDeliverItemNtf _1)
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
		if (BoughtNum != _1.BoughtNum)
		{
			return false;
		}
		if (NextRefreshTime != _1.NextRefreshTime)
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
		if (IsCompensation != _1.IsCompensation)
		{
			return false;
		}
		if (RechargeMoneyNum != _1.RechargeMoneyNum)
		{
			return false;
		}
		if (MonthCardExpiredTime != _1.MonthCardExpiredTime)
		{
			return false;
		}
		if (BoughtTime != _1.BoughtTime)
		{
			return false;
		}
		if (VoucherNum != _1.VoucherNum)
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
		if (BoughtNum != 0)
		{
			num ^= BoughtNum.GetHashCode();
		}
		if (NextRefreshTime != 0L)
		{
			num ^= NextRefreshTime.GetHashCode();
		}
		num ^= ChangedItems_.GetHashCode();
		if (OrderId.Length != 0)
		{
			num ^= OrderId.GetHashCode();
		}
		if (IsCompensation)
		{
			num ^= IsCompensation.GetHashCode();
		}
		if (RechargeMoneyNum != 0)
		{
			num ^= RechargeMoneyNum.GetHashCode();
		}
		if (MonthCardExpiredTime != 0L)
		{
			num ^= MonthCardExpiredTime.GetHashCode();
		}
		if (BoughtTime != 0L)
		{
			num ^= BoughtTime.GetHashCode();
		}
		if (VoucherNum != 0)
		{
			num ^= VoucherNum.GetHashCode();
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
		if (BoughtNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BoughtNum);
		}
		if (NextRefreshTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(NextRefreshTime);
		}
		ChangedItems_.WriteTo(_1, _repeated_ChangedItems_codec);
		if (OrderId.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(OrderId);
		}
		if (IsCompensation)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsCompensation);
		}
		if (RechargeMoneyNum != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(RechargeMoneyNum);
		}
		if (MonthCardExpiredTime != 0L)
		{
			_1.WriteRawTag(64);
			_1.WriteInt64(MonthCardExpiredTime);
		}
		if (BoughtTime != 0L)
		{
			_1.WriteRawTag(72);
			_1.WriteInt64(BoughtTime);
		}
		if (VoucherNum != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(VoucherNum);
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
		if (BoughtNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoughtNum);
		}
		if (NextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRefreshTime);
		}
		num += ChangedItems_.CalculateSize(_repeated_ChangedItems_codec);
		if (OrderId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OrderId);
		}
		if (IsCompensation)
		{
			num += 2;
		}
		if (RechargeMoneyNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RechargeMoneyNum);
		}
		if (MonthCardExpiredTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MonthCardExpiredTime);
		}
		if (BoughtTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BoughtTime);
		}
		if (VoucherNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VoucherNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GiftStoreDeliverItemNtf _1)
	{
		if (_1 != null)
		{
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
			if (_1.BoughtNum != 0)
			{
				BoughtNum = _1.BoughtNum;
			}
			if (_1.NextRefreshTime != 0L)
			{
				NextRefreshTime = _1.NextRefreshTime;
			}
			ChangedItems_.Add(_1.ChangedItems_);
			if (_1.OrderId.Length != 0)
			{
				OrderId = _1.OrderId;
			}
			if (_1.IsCompensation)
			{
				IsCompensation = _1.IsCompensation;
			}
			if (_1.RechargeMoneyNum != 0)
			{
				RechargeMoneyNum = _1.RechargeMoneyNum;
			}
			if (_1.MonthCardExpiredTime != 0L)
			{
				MonthCardExpiredTime = _1.MonthCardExpiredTime;
			}
			if (_1.BoughtTime != 0L)
			{
				BoughtTime = _1.BoughtTime;
			}
			if (_1.VoucherNum != 0)
			{
				VoucherNum = _1.VoucherNum;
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
				BoughtNum = _1.ReadInt32();
				break;
			case 24u:
				NextRefreshTime = _1.ReadInt64();
				break;
			case 34u:
				ChangedItems_.AddEntriesFrom(_1, _repeated_ChangedItems_codec);
				break;
			case 42u:
				OrderId = _1.ReadString();
				break;
			case 48u:
				IsCompensation = _1.ReadBool();
				break;
			case 56u:
				RechargeMoneyNum = _1.ReadInt32();
				break;
			case 64u:
				MonthCardExpiredTime = _1.ReadInt64();
				break;
			case 72u:
				BoughtTime = _1.ReadInt64();
				break;
			case 80u:
				VoucherNum = _1.ReadInt32();
				break;
			}
		}
	}
}
