using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class WorldRoomInfo : IMessage<WorldRoomInfo>, IMessage, IEquatable<WorldRoomInfo>, IDeepCloneable<WorldRoomInfo>
{
	private static readonly MessageParser<WorldRoomInfo> _parser = new MessageParser<WorldRoomInfo>(() => new WorldRoomInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 1;

	private int roomId_;

	public const int RoomNameFieldNumber = 2;

	private string roomName_ = "";

	public const int IsHotFieldNumber = 3;

	private bool isHot_;

	[DebuggerNonUserCode]
	public static MessageParser<WorldRoomInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public string RoomName
	{
		get
		{
			return roomName_;
		}
		set
		{
			roomName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsHot
	{
		get
		{
			return isHot_;
		}
		set
		{
			isHot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WorldRoomInfo()
	{
	}

	[DebuggerNonUserCode]
	public WorldRoomInfo(WorldRoomInfo other)
		: this()
	{
		roomId_ = other.roomId_;
		roomName_ = other.roomName_;
		isHot_ = other.isHot_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public WorldRoomInfo Clone()
	{
		return new WorldRoomInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as WorldRoomInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(WorldRoomInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		if (RoomName != other.RoomName)
		{
			return false;
		}
		if (IsHot != other.IsHot)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (RoomName.Length != 0)
		{
			num ^= RoomName.GetHashCode();
		}
		if (IsHot)
		{
			num ^= IsHot.GetHashCode();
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
		if (RoomId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(RoomId);
		}
		if (RoomName.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(RoomName);
		}
		if (IsHot)
		{
			output.WriteRawTag(24);
			output.WriteBool(IsHot);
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
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (RoomName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RoomName);
		}
		if (IsHot)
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
	public void MergeFrom(WorldRoomInfo other)
	{
		if (other != null)
		{
			if (other.RoomId != 0)
			{
				RoomId = other.RoomId;
			}
			if (other.RoomName.Length != 0)
			{
				RoomName = other.RoomName;
			}
			if (other.IsHot)
			{
				IsHot = other.IsHot;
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
				RoomId = input.ReadInt32();
				break;
			case 18u:
				RoomName = input.ReadString();
				break;
			case 24u:
				IsHot = input.ReadBool();
				break;
			}
		}
	}
}
