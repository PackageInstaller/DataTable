using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyALLShop : IMessage<SC_NotifyALLShop>, IMessage, IEquatable<SC_NotifyALLShop>, IDeepCloneable<SC_NotifyALLShop>
{
	private static readonly MessageParser<SC_NotifyALLShop> _parser = new MessageParser<SC_NotifyALLShop>(() => new SC_NotifyALLShop());

	private UnknownFieldSet _unknownFields;

	public const int ShopMapFieldNumber = 2;

	private static readonly MapField<uint, Shop>.Codec _map_shopMap_codec = new MapField<uint, Shop>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForMessage(18u, Shop.Parser), 18u);

	private readonly MapField<uint, Shop> shopMap_ = new MapField<uint, Shop>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyALLShop> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<uint, Shop> ShopMap => shopMap_;

	[DebuggerNonUserCode]
	public SC_NotifyALLShop()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyALLShop(SC_NotifyALLShop other)
		: this()
	{
		shopMap_ = other.shopMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyALLShop Clone()
	{
		return new SC_NotifyALLShop(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyALLShop);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyALLShop other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ShopMap.Equals(other.ShopMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ShopMap.GetHashCode();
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
		shopMap_.WriteTo(output, _map_shopMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += shopMap_.CalculateSize(_map_shopMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyALLShop other)
	{
		if (other != null)
		{
			shopMap_.Add(other.shopMap_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				shopMap_.AddEntriesFrom(input, _map_shopMap_codec);
			}
		}
	}
}
