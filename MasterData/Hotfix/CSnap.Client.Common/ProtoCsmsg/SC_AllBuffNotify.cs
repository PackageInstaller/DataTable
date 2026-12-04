using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_AllBuffNotify : IMessage<SC_AllBuffNotify>, IMessage, IEquatable<SC_AllBuffNotify>, IDeepCloneable<SC_AllBuffNotify>
{
	private static readonly MessageParser<SC_AllBuffNotify> _parser = new MessageParser<SC_AllBuffNotify>(() => new SC_AllBuffNotify());

	private UnknownFieldSet _unknownFields;

	public const int BuffsFieldNumber = 1;

	private static readonly FieldCodec<Buff> _repeated_buffs_codec = FieldCodec.ForMessage(10u, Buff.Parser);

	private readonly RepeatedField<Buff> buffs_ = new RepeatedField<Buff>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_AllBuffNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuffReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<Buff> Buffs => buffs_;

	[DebuggerNonUserCode]
	public SC_AllBuffNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_AllBuffNotify(SC_AllBuffNotify other)
		: this()
	{
		buffs_ = other.buffs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_AllBuffNotify Clone()
	{
		return new SC_AllBuffNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_AllBuffNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_AllBuffNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!buffs_.Equals(other.buffs_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= buffs_.GetHashCode();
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
		buffs_.WriteTo(output, _repeated_buffs_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += buffs_.CalculateSize(_repeated_buffs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_AllBuffNotify other)
	{
		if (other != null)
		{
			buffs_.Add(other.buffs_);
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
				buffs_.AddEntriesFrom(input, _repeated_buffs_codec);
			}
		}
	}
}
