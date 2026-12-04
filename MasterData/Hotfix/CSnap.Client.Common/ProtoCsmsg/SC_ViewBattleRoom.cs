using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ViewBattleRoom : IMessage<SC_ViewBattleRoom>, IMessage, IEquatable<SC_ViewBattleRoom>, IDeepCloneable<SC_ViewBattleRoom>
{
	private static readonly MessageParser<SC_ViewBattleRoom> _parser = new MessageParser<SC_ViewBattleRoom>(() => new SC_ViewBattleRoom());

	private UnknownFieldSet _unknownFields;

	public const int RoomFieldNumber = 1;

	private static readonly FieldCodec<GameBattleRoomOverview> _repeated_room_codec = FieldCodec.ForMessage(10u, GameBattleRoomOverview.Parser);

	private readonly RepeatedField<GameBattleRoomOverview> room_ = new RepeatedField<GameBattleRoomOverview>();

	public const int StartIndexFieldNumber = 2;

	private int startIndex_;

	public const int CountFieldNumber = 3;

	private int count_;

	public const int TotalCountFieldNumber = 4;

	private int totalCount_;

	public const int RoomIdFieldNumber = 5;

	private int roomId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ViewBattleRoom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<GameBattleRoomOverview> Room => room_;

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
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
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
	public SC_ViewBattleRoom()
	{
	}

	[DebuggerNonUserCode]
	public SC_ViewBattleRoom(SC_ViewBattleRoom other)
		: this()
	{
		room_ = other.room_.Clone();
		startIndex_ = other.startIndex_;
		count_ = other.count_;
		totalCount_ = other.totalCount_;
		roomId_ = other.roomId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ViewBattleRoom Clone()
	{
		return new SC_ViewBattleRoom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ViewBattleRoom);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ViewBattleRoom other)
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
		if (StartIndex != other.StartIndex)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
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
		num ^= room_.GetHashCode();
		if (StartIndex != 0)
		{
			num ^= StartIndex.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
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
		room_.WriteTo(output, _repeated_room_codec);
		if (StartIndex != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(StartIndex);
		}
		if (Count != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Count);
		}
		if (TotalCount != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(TotalCount);
		}
		if (RoomId != 0)
		{
			output.WriteRawTag(40);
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
		num += room_.CalculateSize(_repeated_room_codec);
		if (StartIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartIndex);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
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
	public void MergeFrom(SC_ViewBattleRoom other)
	{
		if (other != null)
		{
			room_.Add(other.room_);
			if (other.StartIndex != 0)
			{
				StartIndex = other.StartIndex;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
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
			case 10u:
				room_.AddEntriesFrom(input, _repeated_room_codec);
				break;
			case 16u:
				StartIndex = input.ReadInt32();
				break;
			case 24u:
				Count = input.ReadInt32();
				break;
			case 32u:
				TotalCount = input.ReadInt32();
				break;
			case 40u:
				RoomId = input.ReadInt32();
				break;
			}
		}
	}
}
