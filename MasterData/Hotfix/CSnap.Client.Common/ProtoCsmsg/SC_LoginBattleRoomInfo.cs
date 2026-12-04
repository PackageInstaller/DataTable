using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_LoginBattleRoomInfo : IMessage<SC_LoginBattleRoomInfo>, IMessage, IEquatable<SC_LoginBattleRoomInfo>, IDeepCloneable<SC_LoginBattleRoomInfo>
{
	private static readonly MessageParser<SC_LoginBattleRoomInfo> _parser = new MessageParser<SC_LoginBattleRoomInfo>(() => new SC_LoginBattleRoomInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoomFieldNumber = 1;

	private GameBattleRoom room_;

	public const int DsEntryForbiddenFieldNumber = 2;

	private bool dsEntryForbidden_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_LoginBattleRoomInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(11);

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
	public bool DsEntryForbidden
	{
		get
		{
			return dsEntryForbidden_;
		}
		set
		{
			dsEntryForbidden_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_LoginBattleRoomInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_LoginBattleRoomInfo(SC_LoginBattleRoomInfo other)
		: this()
	{
		room_ = ((other.room_ != null) ? other.room_.Clone() : null);
		dsEntryForbidden_ = other.dsEntryForbidden_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_LoginBattleRoomInfo Clone()
	{
		return new SC_LoginBattleRoomInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_LoginBattleRoomInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_LoginBattleRoomInfo other)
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
		if (DsEntryForbidden != other.DsEntryForbidden)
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
		if (DsEntryForbidden)
		{
			num ^= DsEntryForbidden.GetHashCode();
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
		if (DsEntryForbidden)
		{
			output.WriteRawTag(16);
			output.WriteBool(DsEntryForbidden);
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
		if (DsEntryForbidden)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_LoginBattleRoomInfo other)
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
		if (other.DsEntryForbidden)
		{
			DsEntryForbidden = other.DsEntryForbidden;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
				if (room_ == null)
				{
					Room = new GameBattleRoom();
				}
				input.ReadMessage(Room);
				break;
			case 16u:
				DsEntryForbidden = input.ReadBool();
				break;
			}
		}
	}
}
