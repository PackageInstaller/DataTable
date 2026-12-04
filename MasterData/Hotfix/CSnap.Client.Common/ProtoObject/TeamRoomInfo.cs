using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class TeamRoomInfo : IMessage<TeamRoomInfo>, IMessage, IEquatable<TeamRoomInfo>, IDeepCloneable<TeamRoomInfo>
{
	private static readonly MessageParser<TeamRoomInfo> _parser = new MessageParser<TeamRoomInfo>(() => new TeamRoomInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 1;

	private int roomId_;

	public const int RoomTypeFieldNumber = 2;

	private int roomType_;

	public const int MembersFieldNumber = 3;

	private static readonly FieldCodec<ChatRoomMemberInfo> _repeated_members_codec = FieldCodec.ForMessage(26u, ChatRoomMemberInfo.Parser);

	private readonly RepeatedField<ChatRoomMemberInfo> members_ = new RepeatedField<ChatRoomMemberInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<TeamRoomInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(2);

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
	public int RoomType
	{
		get
		{
			return roomType_;
		}
		set
		{
			roomType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ChatRoomMemberInfo> Members => members_;

	[DebuggerNonUserCode]
	public TeamRoomInfo()
	{
	}

	[DebuggerNonUserCode]
	public TeamRoomInfo(TeamRoomInfo other)
		: this()
	{
		roomId_ = other.roomId_;
		roomType_ = other.roomType_;
		members_ = other.members_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamRoomInfo Clone()
	{
		return new TeamRoomInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as TeamRoomInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamRoomInfo other)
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
		if (RoomType != other.RoomType)
		{
			return false;
		}
		if (!members_.Equals(other.members_))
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
		if (RoomType != 0)
		{
			num ^= RoomType.GetHashCode();
		}
		num ^= members_.GetHashCode();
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
		if (RoomType != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RoomType);
		}
		members_.WriteTo(output, _repeated_members_codec);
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
		if (RoomType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomType);
		}
		num += members_.CalculateSize(_repeated_members_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamRoomInfo other)
	{
		if (other != null)
		{
			if (other.RoomId != 0)
			{
				RoomId = other.RoomId;
			}
			if (other.RoomType != 0)
			{
				RoomType = other.RoomType;
			}
			members_.Add(other.members_);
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
			case 16u:
				RoomType = input.ReadInt32();
				break;
			case 26u:
				members_.AddEntriesFrom(input, _repeated_members_codec);
				break;
			}
		}
	}
}
