using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyNewShopProduct : IMessage<SC_NotifyNewShopProduct>, IMessage, IEquatable<SC_NotifyNewShopProduct>, IDeepCloneable<SC_NotifyNewShopProduct>
{
	private static readonly MessageParser<SC_NotifyNewShopProduct> _parser = new MessageParser<SC_NotifyNewShopProduct>(() => new SC_NotifyNewShopProduct());

	private UnknownFieldSet _unknownFields;

	public const int NewShopProductIdListFieldNumber = 1;

	private static readonly MapField<uint, ProductIdList>.Codec _map_newShopProductIdList_codec = new MapField<uint, ProductIdList>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForMessage(18u, ProductIdList.Parser), 10u);

	private readonly MapField<uint, ProductIdList> newShopProductIdList_ = new MapField<uint, ProductIdList>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyNewShopProduct> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<uint, ProductIdList> NewShopProductIdList => newShopProductIdList_;

	[DebuggerNonUserCode]
	public SC_NotifyNewShopProduct()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyNewShopProduct(SC_NotifyNewShopProduct other)
		: this()
	{
		newShopProductIdList_ = other.newShopProductIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyNewShopProduct Clone()
	{
		return new SC_NotifyNewShopProduct(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyNewShopProduct);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyNewShopProduct other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!NewShopProductIdList.Equals(other.NewShopProductIdList))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NewShopProductIdList.GetHashCode();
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
		newShopProductIdList_.WriteTo(output, _map_newShopProductIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += newShopProductIdList_.CalculateSize(_map_newShopProductIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyNewShopProduct other)
	{
		if (other != null)
		{
			newShopProductIdList_.Add(other.newShopProductIdList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			}
			else
			{
				newShopProductIdList_.AddEntriesFrom(input, _map_newShopProductIdList_codec);
			}
		}
	}
}
