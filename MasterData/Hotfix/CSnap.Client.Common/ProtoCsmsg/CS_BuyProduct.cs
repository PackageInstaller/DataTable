using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_BuyProduct : IMessage<CS_BuyProduct>, IMessage, IEquatable<CS_BuyProduct>, IDeepCloneable<CS_BuyProduct>
{
	private static readonly MessageParser<CS_BuyProduct> _parser = new MessageParser<CS_BuyProduct>(() => new CS_BuyProduct());

	private UnknownFieldSet _unknownFields;

	public const int ShopIdFieldNumber = 1;

	private uint shopId_;

	public const int ProductIdFieldNumber = 2;

	private uint productId_;

	public const int ProductNumFieldNumber = 3;

	private uint productNum_;

	public const int IndexFieldNumber = 4;

	private int index_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_BuyProduct> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint ShopId
	{
		get
		{
			return shopId_;
		}
		set
		{
			shopId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ProductId
	{
		get
		{
			return productId_;
		}
		set
		{
			productId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ProductNum
	{
		get
		{
			return productNum_;
		}
		set
		{
			productNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_BuyProduct()
	{
	}

	[DebuggerNonUserCode]
	public CS_BuyProduct(CS_BuyProduct other)
		: this()
	{
		shopId_ = other.shopId_;
		productId_ = other.productId_;
		productNum_ = other.productNum_;
		index_ = other.index_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_BuyProduct Clone()
	{
		return new CS_BuyProduct(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_BuyProduct);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_BuyProduct other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShopId != other.ShopId)
		{
			return false;
		}
		if (ProductId != other.ProductId)
		{
			return false;
		}
		if (ProductNum != other.ProductNum)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ShopId != 0)
		{
			num ^= ShopId.GetHashCode();
		}
		if (ProductId != 0)
		{
			num ^= ProductId.GetHashCode();
		}
		if (ProductNum != 0)
		{
			num ^= ProductNum.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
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
		if (ShopId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(ShopId);
		}
		if (ProductId != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(ProductId);
		}
		if (ProductNum != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(ProductNum);
		}
		if (Index != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Index);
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
		if (ShopId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ShopId);
		}
		if (ProductId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ProductId);
		}
		if (ProductNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ProductNum);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_BuyProduct other)
	{
		if (other != null)
		{
			if (other.ShopId != 0)
			{
				ShopId = other.ShopId;
			}
			if (other.ProductId != 0)
			{
				ProductId = other.ProductId;
			}
			if (other.ProductNum != 0)
			{
				ProductNum = other.ProductNum;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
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
				ShopId = input.ReadUInt32();
				break;
			case 16u:
				ProductId = input.ReadUInt32();
				break;
			case 24u:
				ProductNum = input.ReadUInt32();
				break;
			case 32u:
				Index = input.ReadInt32();
				break;
			}
		}
	}
}
