using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserItemOutputInfo : IMessage<UserItemOutputInfo>, IMessage, IEquatable<UserItemOutputInfo>, IDeepCloneable<UserItemOutputInfo>
{
	private static readonly MessageParser<UserItemOutputInfo> _parser = new MessageParser<UserItemOutputInfo>(() => new UserItemOutputInfo());

	private UnknownFieldSet _unknownFields;

	public const int ItemsFieldNumber = 1;

	private static readonly MapField<int, ItemOutputInfo>.Codec _map_items_codec = new MapField<int, ItemOutputInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ItemOutputInfo.Parser), 10u);

	private readonly MapField<int, ItemOutputInfo> items_ = new MapField<int, ItemOutputInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UserItemOutputInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemOutputMoniterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, ItemOutputInfo> Items => items_;

	[DebuggerNonUserCode]
	public UserItemOutputInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserItemOutputInfo(UserItemOutputInfo other)
		: this()
	{
		items_ = other.items_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserItemOutputInfo Clone()
	{
		return new UserItemOutputInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserItemOutputInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserItemOutputInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Items.Equals(other.Items))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Items.GetHashCode();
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
		items_.WriteTo(output, _map_items_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += items_.CalculateSize(_map_items_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserItemOutputInfo other)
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
				items_.AddEntriesFrom(input, _map_items_codec);
			}
		}
	}
}
