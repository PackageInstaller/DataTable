using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class Product : IMessage<Product>, IMessage, IEquatable<Product>, IDeepCloneable<Product>
{
	private static readonly MessageParser<Product> _parser = new MessageParser<Product>(() => new Product());

	private UnknownFieldSet _unknownFields;

	public const int ProductIdFieldNumber = 1;

	private uint productId_;

	public const int TimesFieldNumber = 2;

	private uint times_;

	public const int StateFieldNumber = 3;

	private uint state_;

	public const int IsNewFieldNumber = 4;

	private bool isNew_;

	public const int DiscountIdxFieldNumber = 5;

	private int discountIdx_;

	public const int RefreshTimeFieldNumber = 6;

	private long refreshTime_;

	[DebuggerNonUserCode]
	public static MessageParser<Product> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public uint Times
	{
		get
		{
			return times_;
		}
		set
		{
			times_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DiscountIdx
	{
		get
		{
			return discountIdx_;
		}
		set
		{
			discountIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long RefreshTime
	{
		get
		{
			return refreshTime_;
		}
		set
		{
			refreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Product()
	{
	}

	[DebuggerNonUserCode]
	public Product(Product other)
		: this()
	{
		productId_ = other.productId_;
		times_ = other.times_;
		state_ = other.state_;
		isNew_ = other.isNew_;
		discountIdx_ = other.discountIdx_;
		refreshTime_ = other.refreshTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public Product Clone()
	{
		return new Product(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as Product);
	}

	[DebuggerNonUserCode]
	public bool Equals(Product other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ProductId != other.ProductId)
		{
			return false;
		}
		if (Times != other.Times)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (IsNew != other.IsNew)
		{
			return false;
		}
		if (DiscountIdx != other.DiscountIdx)
		{
			return false;
		}
		if (RefreshTime != other.RefreshTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ProductId != 0)
		{
			num ^= ProductId.GetHashCode();
		}
		if (Times != 0)
		{
			num ^= Times.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
		}
		if (DiscountIdx != 0)
		{
			num ^= DiscountIdx.GetHashCode();
		}
		if (RefreshTime != 0L)
		{
			num ^= RefreshTime.GetHashCode();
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
		if (ProductId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(ProductId);
		}
		if (Times != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(Times);
		}
		if (State != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(State);
		}
		if (IsNew)
		{
			output.WriteRawTag(32);
			output.WriteBool(IsNew);
		}
		if (DiscountIdx != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(DiscountIdx);
		}
		if (RefreshTime != 0L)
		{
			output.WriteRawTag(48);
			output.WriteInt64(RefreshTime);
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
		if (ProductId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ProductId);
		}
		if (Times != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Times);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(State);
		}
		if (IsNew)
		{
			num += 2;
		}
		if (DiscountIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiscountIdx);
		}
		if (RefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Product other)
	{
		if (other != null)
		{
			if (other.ProductId != 0)
			{
				ProductId = other.ProductId;
			}
			if (other.Times != 0)
			{
				Times = other.Times;
			}
			if (other.State != 0)
			{
				State = other.State;
			}
			if (other.IsNew)
			{
				IsNew = other.IsNew;
			}
			if (other.DiscountIdx != 0)
			{
				DiscountIdx = other.DiscountIdx;
			}
			if (other.RefreshTime != 0L)
			{
				RefreshTime = other.RefreshTime;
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
				ProductId = input.ReadUInt32();
				break;
			case 16u:
				Times = input.ReadUInt32();
				break;
			case 24u:
				State = input.ReadUInt32();
				break;
			case 32u:
				IsNew = input.ReadBool();
				break;
			case 40u:
				DiscountIdx = input.ReadInt32();
				break;
			case 48u:
				RefreshTime = input.ReadInt64();
				break;
			}
		}
	}
}
