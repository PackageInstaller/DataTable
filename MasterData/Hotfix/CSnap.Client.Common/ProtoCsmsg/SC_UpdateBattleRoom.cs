using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UpdateBattleRoom : IMessage<SC_UpdateBattleRoom>, IMessage, IEquatable<SC_UpdateBattleRoom>, IDeepCloneable<SC_UpdateBattleRoom>
{
	private static readonly MessageParser<SC_UpdateBattleRoom> _parser = new MessageParser<SC_UpdateBattleRoom>(() => new SC_UpdateBattleRoom());

	private UnknownFieldSet _unknownFields;

	public const int RoomFieldNumber = 1;

	private GameBattleRoom room_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateBattleRoom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public GameBattleRoom Room
	{
		get
		{
			return room_;
		}
		set
		{
			room_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_UpdateBattleRoom()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateBattleRoom(SC_UpdateBattleRoom other)
		: this()
	{
		room_ = ((other.room_ != null) ? other.room_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateBattleRoom Clone()
	{
		return new SC_UpdateBattleRoom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateBattleRoom);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateBattleRoom other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Room, other.Room))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (room_ != null)
		{
			num ^= Room.GetHashCode();
		}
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
		if (room_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Room);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (room_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Room);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateBattleRoom other)
	{
		if (other == null)
		{
			return;
		}
		if (other.room_ != null)
		{
			if (room_ == null)
			{
				Room = new GameBattleRoom();
			}
			Room.MergeFrom(other.Room);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				continue;
			}
			if (room_ == null)
			{
				Room = new GameBattleRoom();
			}
			input.ReadMessage(Room);
		}
	}
}
