using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserItem : IMessage<UserItem>, IMessage, IEquatable<UserItem>, IDeepCloneable<UserItem>
{
	private static readonly MessageParser<UserItem> _parser = new MessageParser<UserItem>(() => new UserItem());

	private UnknownFieldSet _unknownFields;

	public const int ItemFieldNumber = 1;

	private static readonly FieldCodec<ItemData> _repeated_item_codec = FieldCodec.ForMessage(10u, ItemData.Parser);

	private readonly RepeatedField<ItemData> item_ = new RepeatedField<ItemData>();

	[DebuggerNonUserCode]
	public static MessageParser<UserItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ItemData> Item => item_;

	[DebuggerNonUserCode]
	public UserItem()
	{
	}

	[DebuggerNonUserCode]
	public UserItem(UserItem other)
		: this()
	{
		item_ = other.item_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserItem Clone()
	{
		return new UserItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserItem other)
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
	public void MergeFrom(UserItem other)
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
