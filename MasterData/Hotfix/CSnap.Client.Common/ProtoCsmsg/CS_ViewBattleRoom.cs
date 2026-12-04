using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ViewBattleRoom : IMessage<CS_ViewBattleRoom>, IMessage, IEquatable<CS_ViewBattleRoom>, IDeepCloneable<CS_ViewBattleRoom>
{
	private static readonly MessageParser<CS_ViewBattleRoom> _parser = new MessageParser<CS_ViewBattleRoom>(() => new CS_ViewBattleRoom());

	private UnknownFieldSet _unknownFields;

	public const int StartIndexFieldNumber = 1;

	private int startIndex_;

	public const int CountFieldNumber = 2;

	private int count_;

	public const int RoomIdFieldNumber = 3;

	private int roomId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ViewBattleRoom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StartIndex
	{
		get
		{
			return startIndex_;
		}
		set
		{
			startIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoomId
	{
		get
		{
			return roomId_;
		}
		set
		{
			roomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ViewBattleRoom()
	{
	}

	[DebuggerNonUserCode]
	public CS_ViewBattleRoom(CS_ViewBattleRoom other)
		: this()
	{
		startIndex_ = other.startIndex_;
		count_ = other.count_;
		roomId_ = other.roomId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ViewBattleRoom Clone()
	{
		return new CS_ViewBattleRoom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ViewBattleRoom);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ViewBattleRoom other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StartIndex != other.StartIndex)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StartIndex != 0)
		{
			num ^= StartIndex.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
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
		if (StartIndex != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(StartIndex);
		}
		if (Count != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Count);
		}
		if (RoomId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(RoomId);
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
		if (StartIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartIndex);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ViewBattleRoom other)
	{
		if (other != null)
		{
			if (other.StartIndex != 0)
			{
				StartIndex = other.StartIndex;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.RoomId != 0)
			{
				RoomId = other.RoomId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 8u:
				StartIndex = input.ReadInt32();
				break;
			case 16u:
				Count = input.ReadInt32();
				break;
			case 24u:
				RoomId = input.ReadInt32();
				break;
			}
		}
	}
}
