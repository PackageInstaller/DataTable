using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class Account : IMessage<Account>, IMessage, IEquatable<Account>, IDeepCloneable<Account>
{
	private static readonly MessageParser<Account> _parser = new MessageParser<Account>(() => new Account());

	private UnknownFieldSet _unknownFields;

	public const int CharactersFieldNumber = 1;

	private static readonly FieldCodec<Character> _repeated_characters_codec = FieldCodec.ForMessage(10u, Character.Parser);

	private readonly RepeatedField<Character> characters_ = new RepeatedField<Character>();

	[DebuggerNonUserCode]
	public static MessageParser<Account> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<Character> Characters => characters_;

	[DebuggerNonUserCode]
	public Account()
	{
	}

	[DebuggerNonUserCode]
	public Account(Account other)
		: this()
	{
		characters_ = other.characters_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public Account Clone()
	{
		return new Account(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as Account);
	}

	[DebuggerNonUserCode]
	public bool Equals(Account other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!characters_.Equals(other.characters_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= characters_.GetHashCode();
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
		characters_.WriteTo(output, _repeated_characters_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += characters_.CalculateSize(_repeated_characters_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Account other)
	{
		if (other != null)
		{
			characters_.Add(other.characters_);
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
				characters_.AddEntriesFrom(input, _repeated_characters_codec);
			}
		}
	}
}
