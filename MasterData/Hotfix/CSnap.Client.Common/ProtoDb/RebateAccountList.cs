using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class RebateAccountList : IMessage<RebateAccountList>, IMessage, IEquatable<RebateAccountList>, IDeepCloneable<RebateAccountList>
{
	private static readonly MessageParser<RebateAccountList> _parser = new MessageParser<RebateAccountList>(() => new RebateAccountList());

	private UnknownFieldSet _unknownFields;

	public const int AccountsFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_accounts_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> accounts_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<RebateAccountList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> Accounts => accounts_;

	[DebuggerNonUserCode]
	public RebateAccountList()
	{
	}

	[DebuggerNonUserCode]
	public RebateAccountList(RebateAccountList other)
		: this()
	{
		accounts_ = other.accounts_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RebateAccountList Clone()
	{
		return new RebateAccountList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RebateAccountList);
	}

	[DebuggerNonUserCode]
	public bool Equals(RebateAccountList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!accounts_.Equals(other.accounts_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= accounts_.GetHashCode();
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
		accounts_.WriteTo(output, _repeated_accounts_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += accounts_.CalculateSize(_repeated_accounts_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RebateAccountList other)
	{
		if (other != null)
		{
			accounts_.Add(other.accounts_);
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
				accounts_.AddEntriesFrom(input, _repeated_accounts_codec);
			}
		}
	}
}
