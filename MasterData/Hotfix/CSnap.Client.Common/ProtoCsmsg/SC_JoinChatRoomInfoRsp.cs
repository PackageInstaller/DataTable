using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_JoinChatRoomInfoRsp : IMessage<SC_JoinChatRoomInfoRsp>, IMessage, IEquatable<SC_JoinChatRoomInfoRsp>, IDeepCloneable<SC_JoinChatRoomInfoRsp>
{
	private static readonly MessageParser<SC_JoinChatRoomInfoRsp> _parser = new MessageParser<SC_JoinChatRoomInfoRsp>(() => new SC_JoinChatRoomInfoRsp());

	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 1;

	private int errCode_;

	public const int RoomTypeFieldNumber = 2;

	private int roomType_;

	public const int WorldRoomInfoFieldNumber = 3;

	private WorldRoomInfo worldRoomInfo_;

	public const int TeamRoomInfoFieldNumber = 4;

	private TeamRoomInfo teamRoomInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_JoinChatRoomInfoRsp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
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
	public WorldRoomInfo WorldRoomInfo
	{
		get
		{
			return worldRoomInfo_;
		}
		set
		{
			worldRoomInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamRoomInfo TeamRoomInfo
	{
		get
		{
			return teamRoomInfo_;
		}
		set
		{
			teamRoomInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_JoinChatRoomInfoRsp()
	{
	}

	[DebuggerNonUserCode]
	public SC_JoinChatRoomInfoRsp(SC_JoinChatRoomInfoRsp other)
		: this()
	{
		errCode_ = other.errCode_;
		roomType_ = other.roomType_;
		worldRoomInfo_ = ((other.worldRoomInfo_ != null) ? other.worldRoomInfo_.Clone() : null);
		teamRoomInfo_ = ((other.teamRoomInfo_ != null) ? other.teamRoomInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_JoinChatRoomInfoRsp Clone()
	{
		return new SC_JoinChatRoomInfoRsp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_JoinChatRoomInfoRsp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_JoinChatRoomInfoRsp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (RoomType != other.RoomType)
		{
			return false;
		}
		if (!object.Equals(WorldRoomInfo, other.WorldRoomInfo))
		{
			return false;
		}
		if (!object.Equals(TeamRoomInfo, other.TeamRoomInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrCode != 0)
		{
			num ^= ErrCode.GetHashCode();
		}
		if (RoomType != 0)
		{
			num ^= RoomType.GetHashCode();
		}
		if (worldRoomInfo_ != null)
		{
			num ^= WorldRoomInfo.GetHashCode();
		}
		if (teamRoomInfo_ != null)
		{
			num ^= TeamRoomInfo.GetHashCode();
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
		if (ErrCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrCode);
		}
		if (RoomType != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RoomType);
		}
		if (worldRoomInfo_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(WorldRoomInfo);
		}
		if (teamRoomInfo_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(TeamRoomInfo);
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
		if (ErrCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrCode);
		}
		if (RoomType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomType);
		}
		if (worldRoomInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(WorldRoomInfo);
		}
		if (teamRoomInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TeamRoomInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_JoinChatRoomInfoRsp other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrCode != 0)
		{
			ErrCode = other.ErrCode;
		}
		if (other.RoomType != 0)
		{
			RoomType = other.RoomType;
		}
		if (other.worldRoomInfo_ != null)
		{
			if (worldRoomInfo_ == null)
			{
				WorldRoomInfo = new WorldRoomInfo();
			}
			WorldRoomInfo.MergeFrom(other.WorldRoomInfo);
		}
		if (other.teamRoomInfo_ != null)
		{
			if (teamRoomInfo_ == null)
			{
				TeamRoomInfo = new TeamRoomInfo();
			}
			TeamRoomInfo.MergeFrom(other.TeamRoomInfo);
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
			case 8u:
				ErrCode = input.ReadInt32();
				break;
			case 16u:
				RoomType = input.ReadInt32();
				break;
			case 26u:
				if (worldRoomInfo_ == null)
				{
					WorldRoomInfo = new WorldRoomInfo();
				}
				input.ReadMessage(WorldRoomInfo);
				break;
			case 34u:
				if (teamRoomInfo_ == null)
				{
					TeamRoomInfo = new TeamRoomInfo();
				}
				input.ReadMessage(TeamRoomInfo);
				break;
			}
		}
	}
}
