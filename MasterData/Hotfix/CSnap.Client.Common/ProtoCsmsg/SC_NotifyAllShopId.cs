using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyAllShopId : IMessage<SC_NotifyAllShopId>, IMessage, IEquatable<SC_NotifyAllShopId>, IDeepCloneable<SC_NotifyAllShopId>
{
	private static readonly MessageParser<SC_NotifyAllShopId> _parser = new MessageParser<SC_NotifyAllShopId>(() => new SC_NotifyAllShopId());

	private UnknownFieldSet _unknownFields;

	public const int ShopIdListFieldNumber = 1;

	private static readonly FieldCodec<uint> _repeated_shopIdList_codec = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> shopIdList_ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyAllShopId> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ShopIdList => shopIdList_;

	[DebuggerNonUserCode]
	public SC_NotifyAllShopId()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllShopId(SC_NotifyAllShopId other)
		: this()
	{
		shopIdList_ = other.shopIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllShopId Clone()
	{
		return new SC_NotifyAllShopId(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyAllShopId);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyAllShopId other)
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= shopIdList_.GetHashCode();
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyAllShopId other)
	{
		if (other != null)
		{
			shopIdList_.Add(other.shopIdList_);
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
				shopIdList_.AddEntriesFrom(input, _repeated_shopIdList_codec);
			}
		}
	}
}
