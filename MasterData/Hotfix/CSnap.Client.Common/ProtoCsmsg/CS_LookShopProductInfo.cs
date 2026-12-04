using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_LookShopProductInfo : IMessage<CS_LookShopProductInfo>, IMessage, IEquatable<CS_LookShopProductInfo>, IDeepCloneable<CS_LookShopProductInfo>
{
	private static readonly MessageParser<CS_LookShopProductInfo> _parser = new MessageParser<CS_LookShopProductInfo>(() => new CS_LookShopProductInfo());

	private UnknownFieldSet _unknownFields;

	public const int ShopIdFieldNumber = 1;

	private uint shopId_;

	public const int ProductIdFieldNumber = 2;

	private uint productId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_LookShopProductInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(14);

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
	public CS_LookShopProductInfo()
	{
	}

	[DebuggerNonUserCode]
	public CS_LookShopProductInfo(CS_LookShopProductInfo other)
		: this()
	{
		shopId_ = other.shopId_;
		productId_ = other.productId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_LookShopProductInfo Clone()
	{
		return new CS_LookShopProductInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_LookShopProductInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_LookShopProductInfo other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_LookShopProductInfo other)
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
			}
		}
	}
}
