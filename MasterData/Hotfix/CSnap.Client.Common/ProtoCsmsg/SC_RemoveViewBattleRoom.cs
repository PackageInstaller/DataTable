using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_RemoveViewBattleRoom : IMessage<SC_RemoveViewBattleRoom>, IMessage, IEquatable<SC_RemoveViewBattleRoom>, IDeepCloneable<SC_RemoveViewBattleRoom>
{
	private static readonly MessageParser<SC_RemoveViewBattleRoom> _parser = new MessageParser<SC_RemoveViewBattleRoom>(() => new SC_RemoveViewBattleRoom());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 1;

	private static readonly FieldCodec<uint> _repeated_roomId_codec = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> roomId_ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_RemoveViewBattleRoom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<uint> RoomId => roomId_;

	[DebuggerNonUserCode]
	public SC_RemoveViewBattleRoom()
	{
	}

	[DebuggerNonUserCode]
	public SC_RemoveViewBattleRoom(SC_RemoveViewBattleRoom other)
		: this()
	{
		roomId_ = other.roomId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_RemoveViewBattleRoom Clone()
	{
		return new SC_RemoveViewBattleRoom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_RemoveViewBattleRoom);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_RemoveViewBattleRoom other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roomId_.Equals(other.roomId_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= roomId_.GetHashCode();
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
		roomId_.WriteTo(output, _repeated_roomId_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += roomId_.CalculateSize(_repeated_roomId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_RemoveViewBattleRoom other)
	{
		if (other != null)
		{
			roomId_.Add(other.roomId_);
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
				roomId_.AddEntriesFrom(input, _repeated_roomId_codec);
			}
		}
	}
}
