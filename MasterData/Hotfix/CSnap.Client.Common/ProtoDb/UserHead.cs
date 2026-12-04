using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserHead : IMessage<UserHead>, IMessage, IEquatable<UserHead>, IDeepCloneable<UserHead>
{
	private static readonly MessageParser<UserHead> _parser = new MessageParser<UserHead>(() => new UserHead());

	private UnknownFieldSet _unknownFields;

	public const int DecorationsFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_decorations_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> decorations_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserHead> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserBaseReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> Decorations => decorations_;

	[DebuggerNonUserCode]
	public UserHead()
	{
	}

	[DebuggerNonUserCode]
	public UserHead(UserHead other)
		: this()
	{
		decorations_ = other.decorations_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserHead Clone()
	{
		return new UserHead(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserHead);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserHead other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Decorations.Equals(other.Decorations))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Decorations.GetHashCode();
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
		decorations_.WriteTo(output, _map_decorations_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += decorations_.CalculateSize(_map_decorations_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserHead other)
	{
		if (other != null)
		{
			decorations_.Add(other.decorations_);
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
				decorations_.AddEntriesFrom(input, _map_decorations_codec);
			}
		}
	}
}
