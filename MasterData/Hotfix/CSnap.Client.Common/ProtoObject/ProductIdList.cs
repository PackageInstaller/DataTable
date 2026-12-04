using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ProductIdList : IMessage<ProductIdList>, IMessage, IEquatable<ProductIdList>, IDeepCloneable<ProductIdList>
{
	private static readonly MessageParser<ProductIdList> _parser = new MessageParser<ProductIdList>(() => new ProductIdList());

	private UnknownFieldSet _unknownFields;

	public const int ProductIdList_FieldNumber = 1;

	private static readonly FieldCodec<uint> _repeated_productIdList_codec = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> productIdList_ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ProductIdList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ProductIdList_ => productIdList_;

	[DebuggerNonUserCode]
	public ProductIdList()
	{
	}

	[DebuggerNonUserCode]
	public ProductIdList(ProductIdList other)
		: this()
	{
		productIdList_ = other.productIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProductIdList Clone()
	{
		return new ProductIdList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ProductIdList);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProductIdList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!productIdList_.Equals(other.productIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= productIdList_.GetHashCode();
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
		productIdList_.WriteTo(output, _repeated_productIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += productIdList_.CalculateSize(_repeated_productIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProductIdList other)
	{
		if (other != null)
		{
			productIdList_.Add(other.productIdList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				productIdList_.AddEntriesFrom(input, _repeated_productIdList_codec);
			}
		}
	}
}
