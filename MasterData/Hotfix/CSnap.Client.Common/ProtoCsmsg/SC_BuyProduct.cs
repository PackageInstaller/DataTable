using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_BuyProduct : IMessage<SC_BuyProduct>, IMessage, IEquatable<SC_BuyProduct>, IDeepCloneable<SC_BuyProduct>
{
	private static readonly MessageParser<SC_BuyProduct> _parser = new MessageParser<SC_BuyProduct>(() => new SC_BuyProduct());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int ProductInfoFieldNumber = 2;

	private Product productInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_BuyProduct> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Product ProductInfo
	{
		get
		{
			return productInfo_;
		}
		set
		{
			productInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_BuyProduct()
	{
	}

	[DebuggerNonUserCode]
	public SC_BuyProduct(SC_BuyProduct other)
		: this()
	{
		errorCode_ = other.errorCode_;
		productInfo_ = ((other.productInfo_ != null) ? other.productInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_BuyProduct Clone()
	{
		return new SC_BuyProduct(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_BuyProduct);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_BuyProduct other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!object.Equals(ProductInfo, other.ProductInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (productInfo_ != null)
		{
			num ^= ProductInfo.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (productInfo_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(ProductInfo);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (productInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ProductInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_BuyProduct other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != 0)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.productInfo_ != null)
		{
			if (productInfo_ == null)
			{
				ProductInfo = new Product();
			}
			ProductInfo.MergeFrom(other.ProductInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				ErrorCode = input.ReadInt32();
				break;
			case 18u:
				if (productInfo_ == null)
				{
					ProductInfo = new Product();
				}
				input.ReadMessage(ProductInfo);
				break;
			}
		}
	}
}
