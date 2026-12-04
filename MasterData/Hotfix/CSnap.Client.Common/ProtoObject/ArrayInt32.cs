using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ArrayInt32 : IMessage<ArrayInt32>, IMessage, IEquatable<ArrayInt32>, IDeepCloneable<ArrayInt32>
{
	private static readonly MessageParser<ArrayInt32> _parser = new MessageParser<ArrayInt32>(() => new ArrayInt32());

	private UnknownFieldSet _unknownFields;

	public const int IdListFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_idList_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> idList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ArrayInt32> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> IdList => idList_;

	[DebuggerNonUserCode]
	public ArrayInt32()
	{
	}

	[DebuggerNonUserCode]
	public ArrayInt32(ArrayInt32 other)
		: this()
	{
		idList_ = other.idList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArrayInt32 Clone()
	{
		return new ArrayInt32(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ArrayInt32);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArrayInt32 other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!idList_.Equals(other.idList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= idList_.GetHashCode();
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
		idList_.WriteTo(output, _repeated_idList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += idList_.CalculateSize(_repeated_idList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArrayInt32 other)
	{
		if (other != null)
		{
			idList_.Add(other.idList_);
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
				idList_.AddEntriesFrom(input, _repeated_idList_codec);
			}
		}
	}
}
