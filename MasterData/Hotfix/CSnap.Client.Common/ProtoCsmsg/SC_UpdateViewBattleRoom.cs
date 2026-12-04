using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UpdateViewBattleRoom : IMessage<SC_UpdateViewBattleRoom>, IMessage, IEquatable<SC_UpdateViewBattleRoom>, IDeepCloneable<SC_UpdateViewBattleRoom>
{
	private static readonly MessageParser<SC_UpdateViewBattleRoom> _parser = new MessageParser<SC_UpdateViewBattleRoom>(() => new SC_UpdateViewBattleRoom());

	private UnknownFieldSet _unknownFields;

	public const int RoomFieldNumber = 1;

	private static readonly FieldCodec<GameBattleRoomOverview> _repeated_room_codec = FieldCodec.ForMessage(10u, GameBattleRoomOverview.Parser);

	private readonly RepeatedField<GameBattleRoomOverview> room_ = new RepeatedField<GameBattleRoomOverview>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateViewBattleRoom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<GameBattleRoomOverview> Room => room_;

	[DebuggerNonUserCode]
	public SC_UpdateViewBattleRoom()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateViewBattleRoom(SC_UpdateViewBattleRoom other)
		: this()
	{
		room_ = other.room_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateViewBattleRoom Clone()
	{
		return new SC_UpdateViewBattleRoom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateViewBattleRoom);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateViewBattleRoom other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!room_.Equals(other.room_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= room_.GetHashCode();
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
		room_.WriteTo(output, _repeated_room_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += room_.CalculateSize(_repeated_room_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateViewBattleRoom other)
	{
		if (other != null)
		{
			room_.Add(other.room_);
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
				room_.AddEntriesFrom(input, _repeated_room_codec);
			}
		}
	}
}
