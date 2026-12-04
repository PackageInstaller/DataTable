using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserShops : IMessage<UserShops>, IMessage, IEquatable<UserShops>, IDeepCloneable<UserShops>
{
	private static readonly MessageParser<UserShops> _parser = new MessageParser<UserShops>(() => new UserShops());

	private UnknownFieldSet _unknownFields;

	public const int ShopMapFieldNumber = 1;

	private static readonly MapField<uint, Shop>.Codec _map_shopMap_codec = new MapField<uint, Shop>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForMessage(18u, Shop.Parser), 10u);

	private readonly MapField<uint, Shop> shopMap_ = new MapField<uint, Shop>();

	[DebuggerNonUserCode]
	public static MessageParser<UserShops> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<uint, Shop> ShopMap => shopMap_;

	[DebuggerNonUserCode]
	public UserShops()
	{
	}

	[DebuggerNonUserCode]
	public UserShops(UserShops other)
		: this()
	{
		shopMap_ = other.shopMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserShops Clone()
	{
		return new UserShops(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserShops);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserShops other)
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
	public void MergeFrom(UserShops other)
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
			if (num != 10)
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
