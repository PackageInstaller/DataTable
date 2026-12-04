using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserSdkOrder : IMessage<UserSdkOrder>, IMessage, IEquatable<UserSdkOrder>, IDeepCloneable<UserSdkOrder>
{
	private static readonly MessageParser<UserSdkOrder> _parser = new MessageParser<UserSdkOrder>(() => new UserSdkOrder());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int AccountFieldNumber = 2;

	private string account_ = "";

	public const int ProductIdFieldNumber = 3;

	private string productId_ = "";

	public const int AmountFieldNumber = 4;

	private int amount_;

	public const int OrderIdFieldNumber = 5;

	private string orderId_ = "";

	public const int TimeFieldNumber = 6;

	private long time_;

	public const int CodeFieldNumber = 7;

	private int code_;

	public const int RechargeIdFieldNumber = 8;

	private int rechargeId_;

	public const int PayWayFieldNumber = 9;

	private string payWay_ = "";

	public const int CurrencyFieldNumber = 10;

	private string currency_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<UserSdkOrder> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserOrderReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Account
	{
		get
		{
			return account_;
		}
		set
		{
			account_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ProductId
	{
		get
		{
			return productId_;
		}
		set
		{
			productId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Amount
	{
		get
		{
			return amount_;
		}
		set
		{
			amount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string OrderId
	{
		get
		{
			return orderId_;
		}
		set
		{
			orderId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long Time
	{
		get
		{
			return time_;
		}
		set
		{
			time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RechargeId
	{
		get
		{
			return rechargeId_;
		}
		set
		{
			rechargeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PayWay
	{
		get
		{
			return payWay_;
		}
		set
		{
			payWay_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Currency
	{
		get
		{
			return currency_;
		}
		set
		{
			currency_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public UserSdkOrder()
	{
	}

	[DebuggerNonUserCode]
	public UserSdkOrder(UserSdkOrder other)
		: this()
	{
		userId_ = other.userId_;
		account_ = other.account_;
		productId_ = other.productId_;
		amount_ = other.amount_;
		orderId_ = other.orderId_;
		time_ = other.time_;
		code_ = other.code_;
		rechargeId_ = other.rechargeId_;
		payWay_ = other.payWay_;
		currency_ = other.currency_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSdkOrder Clone()
	{
		return new UserSdkOrder(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserSdkOrder);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSdkOrder other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (Account != other.Account)
		{
			return false;
		}
		if (ProductId != other.ProductId)
		{
			return false;
		}
		if (Amount != other.Amount)
		{
			return false;
		}
		if (OrderId != other.OrderId)
		{
			return false;
		}
		if (Time != other.Time)
		{
			return false;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (RechargeId != other.RechargeId)
		{
			return false;
		}
		if (PayWay != other.PayWay)
		{
			return false;
		}
		if (Currency != other.Currency)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Account.Length != 0)
		{
			num ^= Account.GetHashCode();
		}
		if (ProductId.Length != 0)
		{
			num ^= ProductId.GetHashCode();
		}
		if (Amount != 0)
		{
			num ^= Amount.GetHashCode();
		}
		if (OrderId.Length != 0)
		{
			num ^= OrderId.GetHashCode();
		}
		if (Time != 0L)
		{
			num ^= Time.GetHashCode();
		}
		if (Code != 0)
		{
			num ^= Code.GetHashCode();
		}
		if (RechargeId != 0)
		{
			num ^= RechargeId.GetHashCode();
		}
		if (PayWay.Length != 0)
		{
			num ^= PayWay.GetHashCode();
		}
		if (Currency.Length != 0)
		{
			num ^= Currency.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (Account.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Account);
		}
		if (ProductId.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(ProductId);
		}
		if (Amount != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Amount);
		}
		if (OrderId.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(OrderId);
		}
		if (Time != 0L)
		{
			output.WriteRawTag(48);
			output.WriteInt64(Time);
		}
		if (Code != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(Code);
		}
		if (RechargeId != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(RechargeId);
		}
		if (PayWay.Length != 0)
		{
			output.WriteRawTag(74);
			output.WriteString(PayWay);
		}
		if (Currency.Length != 0)
		{
			output.WriteRawTag(82);
			output.WriteString(Currency);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (Account.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Account);
		}
		if (ProductId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ProductId);
		}
		if (Amount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Amount);
		}
		if (OrderId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OrderId);
		}
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		if (Code != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Code);
		}
		if (RechargeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RechargeId);
		}
		if (PayWay.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PayWay);
		}
		if (Currency.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Currency);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserSdkOrder other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			if (other.Account.Length != 0)
			{
				Account = other.Account;
			}
			if (other.ProductId.Length != 0)
			{
				ProductId = other.ProductId;
			}
			if (other.Amount != 0)
			{
				Amount = other.Amount;
			}
			if (other.OrderId.Length != 0)
			{
				OrderId = other.OrderId;
			}
			if (other.Time != 0L)
			{
				Time = other.Time;
			}
			if (other.Code != 0)
			{
				Code = other.Code;
			}
			if (other.RechargeId != 0)
			{
				RechargeId = other.RechargeId;
			}
			if (other.PayWay.Length != 0)
			{
				PayWay = other.PayWay;
			}
			if (other.Currency.Length != 0)
			{
				Currency = other.Currency;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				UserId = input.ReadUInt32();
				break;
			case 18u:
				Account = input.ReadString();
				break;
			case 26u:
				ProductId = input.ReadString();
				break;
			case 32u:
				Amount = input.ReadInt32();
				break;
			case 42u:
				OrderId = input.ReadString();
				break;
			case 48u:
				Time = input.ReadInt64();
				break;
			case 56u:
				Code = input.ReadInt32();
				break;
			case 64u:
				RechargeId = input.ReadInt32();
				break;
			case 74u:
				PayWay = input.ReadString();
				break;
			case 82u:
				Currency = input.ReadString();
				break;
			}
		}
	}
}
