using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ReadItems : IMessage<SC_ReadItems>, IMessage, IEquatable<SC_ReadItems>, IDeepCloneable<SC_ReadItems>
{
	private static readonly MessageParser<SC_ReadItems> _parser = new MessageParser<SC_ReadItems>(() => new SC_ReadItems());

	private UnknownFieldSet _unknownFields;

	public const int ItemFieldNumber = 1;

	private static readonly FieldCodec<ItemData> _repeated_item_codec = FieldCodec.ForMessage(10u, ItemData.Parser);

	private readonly RepeatedField<ItemData> item_ = new RepeatedField<ItemData>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_ReadItems> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ItemData> Item => item_;

	[DebuggerNonUserCode]
	public SC_ReadItems()
	{
	}

	[DebuggerNonUserCode]
	public SC_ReadItems(SC_ReadItems other)
		: this()
	{
		item_ = other.item_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ReadItems Clone()
	{
		return new SC_ReadItems(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ReadItems);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ReadItems other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!item_.Equals(other.item_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= item_.GetHashCode();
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
		item_.WriteTo(output, _repeated_item_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += item_.CalculateSize(_repeated_item_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ReadItems other)
	{
		if (other != null)
		{
			item_.Add(other.item_);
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
				item_.AddEntriesFrom(input, _repeated_item_codec);
			}
		}
	}
}
