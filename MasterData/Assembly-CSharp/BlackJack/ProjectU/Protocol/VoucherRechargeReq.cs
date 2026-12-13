using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class VoucherRechargeReq : IMessage<VoucherRechargeReq>, IMessage, IEquatable<VoucherRechargeReq>, IDeepCloneable<VoucherRechargeReq>
{
	private static readonly MessageParser<VoucherRechargeReq> _parser = new MessageParser<VoucherRechargeReq>(() => new VoucherRechargeReq());

	private UnknownFieldSet _unknownFields;

	public const int ZiLongVoucherIdFieldNumber = 1;

	private string ZiLongVoucherId_ = "";

	public const int ZiLongItemIdFieldNumber = 2;

	private string ZiLongItemId_ = "";

	public const int ZiLongItemRegisterIdFieldNumber = 3;

	private string ZiLongItemRegisterId_ = "";

	public const int CustomParamsFieldNumber = 4;

	private string CustomParams_ = "";

	public const int ZiLongItemPriceFieldNumber = 5;

	private long ZiLongItemPrice_;

	[DebuggerNonUserCode]
	public static MessageParser<VoucherRechargeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RechargeStoreReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string ZiLongVoucherId
	{
		get
		{
			return ZiLongVoucherId_;
		}
		set
		{
			ZiLongVoucherId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ZiLongItemId
	{
		get
		{
			return ZiLongItemId_;
		}
		set
		{
			ZiLongItemId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ZiLongItemRegisterId
	{
		get
		{
			return ZiLongItemRegisterId_;
		}
		set
		{
			ZiLongItemRegisterId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CustomParams
	{
		get
		{
			return CustomParams_;
		}
		set
		{
			CustomParams_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long ZiLongItemPrice
	{
		get
		{
			return ZiLongItemPrice_;
		}
		set
		{
			ZiLongItemPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	public VoucherRechargeReq()
	{
	}

	[DebuggerNonUserCode]
	public VoucherRechargeReq(VoucherRechargeReq _1)
		: this()
	{
		ZiLongVoucherId_ = _1.ZiLongVoucherId_;
		ZiLongItemId_ = _1.ZiLongItemId_;
		ZiLongItemRegisterId_ = _1.ZiLongItemRegisterId_;
		CustomParams_ = _1.CustomParams_;
		ZiLongItemPrice_ = _1.ZiLongItemPrice_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public VoucherRechargeReq Clone()
	{
		return new VoucherRechargeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as VoucherRechargeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(VoucherRechargeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ZiLongVoucherId != _1.ZiLongVoucherId)
		{
			return false;
		}
		if (ZiLongItemId != _1.ZiLongItemId)
		{
			return false;
		}
		if (ZiLongItemRegisterId != _1.ZiLongItemRegisterId)
		{
			return false;
		}
		if (CustomParams != _1.CustomParams)
		{
			return false;
		}
		if (ZiLongItemPrice != _1.ZiLongItemPrice)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ZiLongVoucherId.Length != 0)
		{
			num ^= ZiLongVoucherId.GetHashCode();
		}
		if (ZiLongItemId.Length != 0)
		{
			num ^= ZiLongItemId.GetHashCode();
		}
		if (ZiLongItemRegisterId.Length != 0)
		{
			num ^= ZiLongItemRegisterId.GetHashCode();
		}
		if (CustomParams.Length != 0)
		{
			num ^= CustomParams.GetHashCode();
		}
		if (ZiLongItemPrice != 0L)
		{
			num ^= ZiLongItemPrice.GetHashCode();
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
		if (ZiLongVoucherId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(ZiLongVoucherId);
		}
		if (ZiLongItemId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(ZiLongItemId);
		}
		if (ZiLongItemRegisterId.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ZiLongItemRegisterId);
		}
		if (CustomParams.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(CustomParams);
		}
		if (ZiLongItemPrice != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(ZiLongItemPrice);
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
		if (ZiLongVoucherId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ZiLongVoucherId);
		}
		if (ZiLongItemId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ZiLongItemId);
		}
		if (ZiLongItemRegisterId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ZiLongItemRegisterId);
		}
		if (CustomParams.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CustomParams);
		}
		if (ZiLongItemPrice != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ZiLongItemPrice);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(VoucherRechargeReq _1)
	{
		if (_1 != null)
		{
			if (_1.ZiLongVoucherId.Length != 0)
			{
				ZiLongVoucherId = _1.ZiLongVoucherId;
			}
			if (_1.ZiLongItemId.Length != 0)
			{
				ZiLongItemId = _1.ZiLongItemId;
			}
			if (_1.ZiLongItemRegisterId.Length != 0)
			{
				ZiLongItemRegisterId = _1.ZiLongItemRegisterId;
			}
			if (_1.CustomParams.Length != 0)
			{
				CustomParams = _1.CustomParams;
			}
			if (_1.ZiLongItemPrice != 0L)
			{
				ZiLongItemPrice = _1.ZiLongItemPrice;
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
			case 10u:
				ZiLongVoucherId = _1.ReadString();
				break;
			case 18u:
				ZiLongItemId = _1.ReadString();
				break;
			case 26u:
				ZiLongItemRegisterId = _1.ReadString();
				break;
			case 34u:
				CustomParams = _1.ReadString();
				break;
			case 40u:
				ZiLongItemPrice = _1.ReadInt64();
				break;
			}
		}
	}
}
