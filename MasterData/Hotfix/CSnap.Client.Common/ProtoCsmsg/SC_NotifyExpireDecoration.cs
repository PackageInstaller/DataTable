using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyExpireDecoration : IMessage<SC_NotifyExpireDecoration>, IMessage, IEquatable<SC_NotifyExpireDecoration>, IDeepCloneable<SC_NotifyExpireDecoration>
{
	private static readonly MessageParser<SC_NotifyExpireDecoration> _parser = new MessageParser<SC_NotifyExpireDecoration>(() => new SC_NotifyExpireDecoration());

	private UnknownFieldSet _unknownFields;

	public const int DecorationIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_decorationIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> decorationIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyExpireDecoration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DecorationReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> DecorationIds => decorationIds_;

	[DebuggerNonUserCode]
	public SC_NotifyExpireDecoration()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyExpireDecoration(SC_NotifyExpireDecoration other)
		: this()
	{
		decorationIds_ = other.decorationIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyExpireDecoration Clone()
	{
		return new SC_NotifyExpireDecoration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyExpireDecoration);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyExpireDecoration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!decorationIds_.Equals(other.decorationIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= decorationIds_.GetHashCode();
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
		decorationIds_.WriteTo(output, _repeated_decorationIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += decorationIds_.CalculateSize(_repeated_decorationIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyExpireDecoration other)
	{
		if (other != null)
		{
			decorationIds_.Add(other.decorationIds_);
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
				decorationIds_.AddEntriesFrom(input, _repeated_decorationIds_codec);
			}
		}
	}
}
