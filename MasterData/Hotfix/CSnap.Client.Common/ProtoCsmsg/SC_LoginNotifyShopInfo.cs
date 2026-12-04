using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_LoginNotifyShopInfo : IMessage<SC_LoginNotifyShopInfo>, IMessage, IEquatable<SC_LoginNotifyShopInfo>, IDeepCloneable<SC_LoginNotifyShopInfo>
{
	private static readonly MessageParser<SC_LoginNotifyShopInfo> _parser = new MessageParser<SC_LoginNotifyShopInfo>(() => new SC_LoginNotifyShopInfo());

	private UnknownFieldSet _unknownFields;

	public const int ShopIdListFieldNumber = 1;

	private static readonly FieldCodec<uint> _repeated_shopIdList_codec = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> shopIdList_ = new RepeatedField<uint>();

	public const int NewShopProductIdListFieldNumber = 2;

	private static readonly MapField<uint, ProductIdList>.Codec _map_newShopProductIdList_codec = new MapField<uint, ProductIdList>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForMessage(18u, ProductIdList.Parser), 18u);

	private readonly MapField<uint, ProductIdList> newShopProductIdList_ = new MapField<uint, ProductIdList>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_LoginNotifyShopInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ShopIdList => shopIdList_;

	[DebuggerNonUserCode]
	public MapField<uint, ProductIdList> NewShopProductIdList => newShopProductIdList_;

	[DebuggerNonUserCode]
	public SC_LoginNotifyShopInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_LoginNotifyShopInfo(SC_LoginNotifyShopInfo other)
		: this()
	{
		shopIdList_ = other.shopIdList_.Clone();
		newShopProductIdList_ = other.newShopProductIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_LoginNotifyShopInfo Clone()
	{
		return new SC_LoginNotifyShopInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_LoginNotifyShopInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_LoginNotifyShopInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!shopIdList_.Equals(other.shopIdList_))
		{
			return false;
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
		num ^= shopIdList_.GetHashCode();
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
		shopIdList_.WriteTo(output, _repeated_shopIdList_codec);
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
		num += shopIdList_.CalculateSize(_repeated_shopIdList_codec);
		num += newShopProductIdList_.CalculateSize(_map_newShopProductIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_LoginNotifyShopInfo other)
	{
		if (other != null)
		{
			shopIdList_.Add(other.shopIdList_);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
			case 10u:
				shopIdList_.AddEntriesFrom(input, _repeated_shopIdList_codec);
				break;
			case 18u:
				newShopProductIdList_.AddEntriesFrom(input, _map_newShopProductIdList_codec);
				break;
			}
		}
	}
}
