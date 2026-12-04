using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class MailSet : IMessage<MailSet>, IMessage, IEquatable<MailSet>, IDeepCloneable<MailSet>
{
	private static readonly MessageParser<MailSet> _parser = new MessageParser<MailSet>(() => new MailSet());

	private UnknownFieldSet _unknownFields;

	public const int DataFieldNumber = 1;

	private static readonly MapField<ulong, MailBrief>.Codec _map_data_codec = new MapField<ulong, MailBrief>.Codec(FieldCodec.ForUInt64(8u), FieldCodec.ForMessage(18u, MailBrief.Parser), 10u);

	private readonly MapField<ulong, MailBrief> data_ = new MapField<ulong, MailBrief>();

	[DebuggerNonUserCode]
	public static MessageParser<MailSet> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<ulong, MailBrief> Data => data_;

	[DebuggerNonUserCode]
	public MailSet()
	{
	}

	[DebuggerNonUserCode]
	public MailSet(MailSet other)
		: this()
	{
		data_ = other.data_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailSet Clone()
	{
		return new MailSet(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailSet);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailSet other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Data.Equals(other.Data))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Data.GetHashCode();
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
		data_.WriteTo(output, _map_data_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += data_.CalculateSize(_map_data_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailSet other)
	{
		if (other != null)
		{
			data_.Add(other.data_);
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
				data_.AddEntriesFrom(input, _map_data_codec);
			}
		}
	}
}
