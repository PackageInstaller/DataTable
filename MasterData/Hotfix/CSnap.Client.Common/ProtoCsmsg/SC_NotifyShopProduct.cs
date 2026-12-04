using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyShopProduct : IMessage<SC_NotifyShopProduct>, IMessage, IEquatable<SC_NotifyShopProduct>, IDeepCloneable<SC_NotifyShopProduct>
{
	private static readonly MessageParser<SC_NotifyShopProduct> _parser = new MessageParser<SC_NotifyShopProduct>(() => new SC_NotifyShopProduct());

	private UnknownFieldSet _unknownFields;

	public const int ProductFieldNumber = 1;

	private Product product_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyShopProduct> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public Product Product
	{
		get
		{
			return product_;
		}
		set
		{
			product_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyShopProduct()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyShopProduct(SC_NotifyShopProduct other)
		: this()
	{
		product_ = ((other.product_ != null) ? other.product_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyShopProduct Clone()
	{
		return new SC_NotifyShopProduct(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyShopProduct);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyShopProduct other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Product, other.Product))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (product_ != null)
		{
			num ^= Product.GetHashCode();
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
		if (product_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Product);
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
		if (product_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Product);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyShopProduct other)
	{
		if (other == null)
		{
			return;
		}
		if (other.product_ != null)
		{
			if (product_ == null)
			{
				Product = new Product();
			}
			Product.MergeFrom(other.Product);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				continue;
			}
			if (product_ == null)
			{
				Product = new Product();
			}
			input.ReadMessage(Product);
		}
	}
}
