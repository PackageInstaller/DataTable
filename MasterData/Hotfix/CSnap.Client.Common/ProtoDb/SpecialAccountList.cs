using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class SpecialAccountList : IMessage<SpecialAccountList>, IMessage, IEquatable<SpecialAccountList>, IDeepCloneable<SpecialAccountList>
{
	private static readonly MessageParser<SpecialAccountList> _parser = new MessageParser<SpecialAccountList>(() => new SpecialAccountList());

	private UnknownFieldSet _unknownFields;

	public const int AccountFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_account_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> account_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<SpecialAccountList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> Account => account_;

	[DebuggerNonUserCode]
	public SpecialAccountList()
	{
	}

	[DebuggerNonUserCode]
	public SpecialAccountList(SpecialAccountList other)
		: this()
	{
		account_ = other.account_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SpecialAccountList Clone()
	{
		return new SpecialAccountList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SpecialAccountList);
	}

	[DebuggerNonUserCode]
	public bool Equals(SpecialAccountList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!account_.Equals(other.account_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= account_.GetHashCode();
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
		account_.WriteTo(output, _repeated_account_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += account_.CalculateSize(_repeated_account_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SpecialAccountList other)
	{
		if (other != null)
		{
			account_.Add(other.account_);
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
				account_.AddEntriesFrom(input, _repeated_account_codec);
			}
		}
	}
}
