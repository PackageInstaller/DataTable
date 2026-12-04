using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ReadItems : IMessage<CS_ReadItems>, IMessage, IEquatable<CS_ReadItems>, IDeepCloneable<CS_ReadItems>
{
	private static readonly MessageParser<CS_ReadItems> _parser = new MessageParser<CS_ReadItems>(() => new CS_ReadItems());

	private UnknownFieldSet _unknownFields;

	public const int ItemTypeFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_itemType_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> itemType_ = new RepeatedField<int>();

	public const int ItemGuidFieldNumber = 2;

	private static readonly FieldCodec<ulong> _repeated_itemGuid_codec = FieldCodec.ForUInt64(18u);

	private readonly RepeatedField<ulong> itemGuid_ = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_ReadItems> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> ItemType => itemType_;

	[DebuggerNonUserCode]
	public RepeatedField<ulong> ItemGuid => itemGuid_;

	[DebuggerNonUserCode]
	public CS_ReadItems()
	{
	}

	[DebuggerNonUserCode]
	public CS_ReadItems(CS_ReadItems other)
		: this()
	{
		itemType_ = other.itemType_.Clone();
		itemGuid_ = other.itemGuid_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ReadItems Clone()
	{
		return new CS_ReadItems(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ReadItems);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ReadItems other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!itemType_.Equals(other.itemType_))
		{
			return false;
		}
		if (!itemGuid_.Equals(other.itemGuid_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= itemType_.GetHashCode();
		num ^= itemGuid_.GetHashCode();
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
		itemType_.WriteTo(output, _repeated_itemType_codec);
		itemGuid_.WriteTo(output, _repeated_itemGuid_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += itemType_.CalculateSize(_repeated_itemType_codec);
		num += itemGuid_.CalculateSize(_repeated_itemGuid_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ReadItems other)
	{
		if (other != null)
		{
			itemType_.Add(other.itemType_);
			itemGuid_.Add(other.itemGuid_);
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
				itemType_.AddEntriesFrom(input, _repeated_itemType_codec);
				break;
			case 16u:
			case 18u:
				itemGuid_.AddEntriesFrom(input, _repeated_itemGuid_codec);
				break;
			}
		}
	}
}
