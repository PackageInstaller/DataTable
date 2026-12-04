using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class AvatarDecorationList : IMessage<AvatarDecorationList>, IMessage, IEquatable<AvatarDecorationList>, IDeepCloneable<AvatarDecorationList>
{
	private static readonly MessageParser<AvatarDecorationList> _parser = new MessageParser<AvatarDecorationList>(() => new AvatarDecorationList());

	private UnknownFieldSet _unknownFields;

	public const int AvatarDecorationsFieldNumber = 1;

	private static readonly FieldCodec<AvatarDecoration> _repeated_avatarDecorations_codec = FieldCodec.ForMessage(10u, AvatarDecoration.Parser);

	private readonly RepeatedField<AvatarDecoration> avatarDecorations_ = new RepeatedField<AvatarDecoration>();

	[DebuggerNonUserCode]
	public static MessageParser<AvatarDecorationList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AvatarDecorationReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<AvatarDecoration> AvatarDecorations => avatarDecorations_;

	[DebuggerNonUserCode]
	public AvatarDecorationList()
	{
	}

	[DebuggerNonUserCode]
	public AvatarDecorationList(AvatarDecorationList other)
		: this()
	{
		avatarDecorations_ = other.avatarDecorations_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public AvatarDecorationList Clone()
	{
		return new AvatarDecorationList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as AvatarDecorationList);
	}

	[DebuggerNonUserCode]
	public bool Equals(AvatarDecorationList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!avatarDecorations_.Equals(other.avatarDecorations_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= avatarDecorations_.GetHashCode();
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
		avatarDecorations_.WriteTo(output, _repeated_avatarDecorations_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += avatarDecorations_.CalculateSize(_repeated_avatarDecorations_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AvatarDecorationList other)
	{
		if (other != null)
		{
			avatarDecorations_.Add(other.avatarDecorations_);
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
				avatarDecorations_.AddEntriesFrom(input, _repeated_avatarDecorations_codec);
			}
		}
	}
}
