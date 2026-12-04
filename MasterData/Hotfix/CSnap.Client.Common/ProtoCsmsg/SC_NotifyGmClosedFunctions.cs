using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyGmClosedFunctions : IMessage<SC_NotifyGmClosedFunctions>, IMessage, IEquatable<SC_NotifyGmClosedFunctions>, IDeepCloneable<SC_NotifyGmClosedFunctions>
{
	private static readonly MessageParser<SC_NotifyGmClosedFunctions> _parser = new MessageParser<SC_NotifyGmClosedFunctions>(() => new SC_NotifyGmClosedFunctions());

	private UnknownFieldSet _unknownFields;

	public const int GmClosedFunctionsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_gmClosedFunctions_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> gmClosedFunctions_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyGmClosedFunctions> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FunctionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> GmClosedFunctions => gmClosedFunctions_;

	[DebuggerNonUserCode]
	public SC_NotifyGmClosedFunctions()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyGmClosedFunctions(SC_NotifyGmClosedFunctions other)
		: this()
	{
		gmClosedFunctions_ = other.gmClosedFunctions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyGmClosedFunctions Clone()
	{
		return new SC_NotifyGmClosedFunctions(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyGmClosedFunctions);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyGmClosedFunctions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!gmClosedFunctions_.Equals(other.gmClosedFunctions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= gmClosedFunctions_.GetHashCode();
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
		gmClosedFunctions_.WriteTo(output, _repeated_gmClosedFunctions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += gmClosedFunctions_.CalculateSize(_repeated_gmClosedFunctions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyGmClosedFunctions other)
	{
		if (other != null)
		{
			gmClosedFunctions_.Add(other.gmClosedFunctions_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				gmClosedFunctions_.AddEntriesFrom(input, _repeated_gmClosedFunctions_codec);
			}
		}
	}
}
