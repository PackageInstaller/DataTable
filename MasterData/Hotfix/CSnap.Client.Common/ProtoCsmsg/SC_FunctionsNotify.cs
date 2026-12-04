using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_FunctionsNotify : IMessage<SC_FunctionsNotify>, IMessage, IEquatable<SC_FunctionsNotify>, IDeepCloneable<SC_FunctionsNotify>
{
	private static readonly MessageParser<SC_FunctionsNotify> _parser = new MessageParser<SC_FunctionsNotify>(() => new SC_FunctionsNotify());

	private UnknownFieldSet _unknownFields;

	public const int UserOpenedFunctionsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_userOpenedFunctions_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> userOpenedFunctions_ = new RepeatedField<int>();

	public const int GmClosedFunctionsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_gmClosedFunctions_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> gmClosedFunctions_ = new RepeatedField<int>();

	public const int TippedFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_tipped_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> tipped_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_FunctionsNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FunctionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> UserOpenedFunctions => userOpenedFunctions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GmClosedFunctions => gmClosedFunctions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Tipped => tipped_;

	[DebuggerNonUserCode]
	public SC_FunctionsNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_FunctionsNotify(SC_FunctionsNotify other)
		: this()
	{
		userOpenedFunctions_ = other.userOpenedFunctions_.Clone();
		gmClosedFunctions_ = other.gmClosedFunctions_.Clone();
		tipped_ = other.tipped_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_FunctionsNotify Clone()
	{
		return new SC_FunctionsNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_FunctionsNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_FunctionsNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!userOpenedFunctions_.Equals(other.userOpenedFunctions_))
		{
			return false;
		}
		if (!gmClosedFunctions_.Equals(other.gmClosedFunctions_))
		{
			return false;
		}
		if (!tipped_.Equals(other.tipped_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= userOpenedFunctions_.GetHashCode();
		num ^= gmClosedFunctions_.GetHashCode();
		num ^= tipped_.GetHashCode();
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
		userOpenedFunctions_.WriteTo(output, _repeated_userOpenedFunctions_codec);
		gmClosedFunctions_.WriteTo(output, _repeated_gmClosedFunctions_codec);
		tipped_.WriteTo(output, _repeated_tipped_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += userOpenedFunctions_.CalculateSize(_repeated_userOpenedFunctions_codec);
		num += gmClosedFunctions_.CalculateSize(_repeated_gmClosedFunctions_codec);
		num += tipped_.CalculateSize(_repeated_tipped_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_FunctionsNotify other)
	{
		if (other != null)
		{
			userOpenedFunctions_.Add(other.userOpenedFunctions_);
			gmClosedFunctions_.Add(other.gmClosedFunctions_);
			tipped_.Add(other.tipped_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
			case 10u:
				userOpenedFunctions_.AddEntriesFrom(input, _repeated_userOpenedFunctions_codec);
				break;
			case 16u:
			case 18u:
				gmClosedFunctions_.AddEntriesFrom(input, _repeated_gmClosedFunctions_codec);
				break;
			case 24u:
			case 26u:
				tipped_.AddEntriesFrom(input, _repeated_tipped_codec);
				break;
			}
		}
	}
}
