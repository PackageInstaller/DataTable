using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_DecorationNotify : IMessage<SC_DecorationNotify>, IMessage, IEquatable<SC_DecorationNotify>, IDeepCloneable<SC_DecorationNotify>
{
	private static readonly MessageParser<SC_DecorationNotify> _parser = new MessageParser<SC_DecorationNotify>(() => new SC_DecorationNotify());

	private UnknownFieldSet _unknownFields;

	public const int DecorationsFieldNumber = 1;

	private static readonly FieldCodec<DecorationInfo> _repeated_decorations_codec = FieldCodec.ForMessage(10u, DecorationInfo.Parser);

	private readonly RepeatedField<DecorationInfo> decorations_ = new RepeatedField<DecorationInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_DecorationNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DecorationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<DecorationInfo> Decorations => decorations_;

	[DebuggerNonUserCode]
	public SC_DecorationNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_DecorationNotify(SC_DecorationNotify other)
		: this()
	{
		decorations_ = other.decorations_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_DecorationNotify Clone()
	{
		return new SC_DecorationNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_DecorationNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_DecorationNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!decorations_.Equals(other.decorations_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= decorations_.GetHashCode();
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
		decorations_.WriteTo(output, _repeated_decorations_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += decorations_.CalculateSize(_repeated_decorations_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_DecorationNotify other)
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
				decorations_.AddEntriesFrom(input, _repeated_decorations_codec);
			}
		}
	}
}
