using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDsamsg;

public sealed class bts_join_room : IMessage<bts_join_room>, IMessage, IEquatable<bts_join_room>, IDeepCloneable<bts_join_room>
{
	private static readonly MessageParser<bts_join_room> _parser = new MessageParser<bts_join_room>(() => new bts_join_room());

	private UnknownFieldSet _unknownFields;

	public const int FailedPlayersFieldNumber = 1;

	private static readonly FieldCodec<uint> _repeated_failedPlayers_codec = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> failedPlayers_ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<bts_join_room> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsDsaReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FailedPlayers => failedPlayers_;

	[DebuggerNonUserCode]
	public bts_join_room()
	{
	}

	[DebuggerNonUserCode]
	public bts_join_room(bts_join_room other)
		: this()
	{
		failedPlayers_ = other.failedPlayers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public bts_join_room Clone()
	{
		return new bts_join_room(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as bts_join_room);
	}

	[DebuggerNonUserCode]
	public bool Equals(bts_join_room other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!failedPlayers_.Equals(other.failedPlayers_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= failedPlayers_.GetHashCode();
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
		failedPlayers_.WriteTo(output, _repeated_failedPlayers_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += failedPlayers_.CalculateSize(_repeated_failedPlayers_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(bts_join_room other)
	{
		if (other != null)
		{
			failedPlayers_.Add(other.failedPlayers_);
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
				failedPlayers_.AddEntriesFrom(input, _repeated_failedPlayers_codec);
			}
		}
	}
}
