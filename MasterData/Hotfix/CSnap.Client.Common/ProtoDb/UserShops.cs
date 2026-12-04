using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserShops : IMessage<UserShops>, IMessage, IEquatable<UserShops>, IDeepCloneable<UserShops>
{
	private static readonly MessageParser<UserShops> _parser = new MessageParser<UserShops>(() => new UserShops());

	private UnknownFieldSet _unknownFields;

	public const int ShopListFieldNumber = 1;

	private static readonly FieldCodec<Shop> _repeated_shopList_codec = FieldCodec.ForMessage(10u, Shop.Parser);

	private readonly RepeatedField<Shop> shopList_ = new RepeatedField<Shop>();

	public const int CloseShopIdListFieldNumber = 2;

	private static readonly FieldCodec<uint> _repeated_closeShopIdList_codec = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> closeShopIdList_ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<UserShops> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<Shop> ShopList => shopList_;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CloseShopIdList => closeShopIdList_;

	[DebuggerNonUserCode]
	public UserShops()
	{
	}

	[DebuggerNonUserCode]
	public UserShops(UserShops other)
		: this()
	{
		shopList_ = other.shopList_.Clone();
		closeShopIdList_ = other.closeShopIdList_.Clone();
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
		if (!shopList_.Equals(other.shopList_))
		{
			return false;
		}
		if (!closeShopIdList_.Equals(other.closeShopIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= shopList_.GetHashCode();
		num ^= closeShopIdList_.GetHashCode();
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
		shopList_.WriteTo(output, _repeated_shopList_codec);
		closeShopIdList_.WriteTo(output, _repeated_closeShopIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += shopList_.CalculateSize(_repeated_shopList_codec);
		num += closeShopIdList_.CalculateSize(_repeated_closeShopIdList_codec);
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
			shopList_.Add(other.shopList_);
			closeShopIdList_.Add(other.closeShopIdList_);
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
				shopList_.AddEntriesFrom(input, _repeated_shopList_codec);
				break;
			case 16u:
			case 18u:
				closeShopIdList_.AddEntriesFrom(input, _repeated_closeShopIdList_codec);
				break;
			}
		}
	}
}
