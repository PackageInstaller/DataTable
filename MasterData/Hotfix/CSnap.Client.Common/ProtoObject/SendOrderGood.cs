using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class SendOrderGood : IMessage<SendOrderGood>, IMessage, IEquatable<SendOrderGood>, IDeepCloneable<SendOrderGood>
{
	private static readonly MessageParser<SendOrderGood> _parser = new MessageParser<SendOrderGood>(() => new SendOrderGood());

	private UnknownFieldSet _unknownFields;

	public const int OrderIdFieldNumber = 1;

	private string orderId_ = "";

	public const int AccountFieldNumber = 2;

	private string account_ = "";

	public const int ProductIdFieldNumber = 3;

	private string productId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SendOrderGood> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserOrderReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SendOrderGood()
	{
	}

	[DebuggerNonUserCode]
	public SendOrderGood(SendOrderGood other)
		: this()
	{
		orderId_ = other.orderId_;
		account_ = other.account_;
		productId_ = other.productId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SendOrderGood Clone()
	{
		return new SendOrderGood(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SendOrderGood);
	}

	[DebuggerNonUserCode]
	public bool Equals(SendOrderGood other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OrderId != other.OrderId)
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OrderId.Length != 0)
		{
			num ^= OrderId.GetHashCode();
		}
		if (Account.Length != 0)
		{
			num ^= Account.GetHashCode();
		}
		if (ProductId.Length != 0)
		{
			num ^= ProductId.GetHashCode();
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
		if (OrderId.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(OrderId);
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OrderId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OrderId);
		}
		if (Account.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Account);
		}
		if (ProductId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ProductId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SendOrderGood other)
	{
		if (other != null)
		{
			if (other.OrderId.Length != 0)
			{
				OrderId = other.OrderId;
			}
			if (other.Account.Length != 0)
			{
				Account = other.Account;
			}
			if (other.ProductId.Length != 0)
			{
				ProductId = other.ProductId;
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
			case 10u:
				OrderId = input.ReadString();
				break;
			case 18u:
				Account = input.ReadString();
				break;
			case 26u:
				ProductId = input.ReadString();
				break;
			}
		}
	}
}
