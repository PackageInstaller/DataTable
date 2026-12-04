using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ItemSimpleDatas : IMessage<ItemSimpleDatas>, IMessage, IEquatable<ItemSimpleDatas>, IDeepCloneable<ItemSimpleDatas>
{
	private static readonly MessageParser<ItemSimpleDatas> _parser = new MessageParser<ItemSimpleDatas>(() => new ItemSimpleDatas());

	private UnknownFieldSet _unknownFields;

	public const int ItemsFieldNumber = 1;

	private static readonly FieldCodec<ItemSimpleData> _repeated_items_codec = FieldCodec.ForMessage(10u, ItemSimpleData.Parser);

	private readonly RepeatedField<ItemSimpleData> items_ = new RepeatedField<ItemSimpleData>();

	[DebuggerNonUserCode]
	public static MessageParser<ItemSimpleDatas> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ItemSimpleData> Items => items_;

	[DebuggerNonUserCode]
	public ItemSimpleDatas()
	{
	}

	[DebuggerNonUserCode]
	public ItemSimpleDatas(ItemSimpleDatas other)
		: this()
	{
		items_ = other.items_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ItemSimpleDatas Clone()
	{
		return new ItemSimpleDatas(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ItemSimpleDatas);
	}

	[DebuggerNonUserCode]
	public bool Equals(ItemSimpleDatas other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!items_.Equals(other.items_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= items_.GetHashCode();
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
		items_.WriteTo(output, _repeated_items_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += items_.CalculateSize(_repeated_items_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ItemSimpleDatas other)
	{
		if (other != null)
		{
			items_.Add(other.items_);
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
				items_.AddEntriesFrom(input, _repeated_items_codec);
			}
		}
	}
}
