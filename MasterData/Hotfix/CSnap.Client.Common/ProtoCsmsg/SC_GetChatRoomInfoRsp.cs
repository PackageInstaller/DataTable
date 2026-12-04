using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_GetChatRoomInfoRsp : IMessage<SC_GetChatRoomInfoRsp>, IMessage, IEquatable<SC_GetChatRoomInfoRsp>, IDeepCloneable<SC_GetChatRoomInfoRsp>
{
	private static readonly MessageParser<SC_GetChatRoomInfoRsp> _parser = new MessageParser<SC_GetChatRoomInfoRsp>(() => new SC_GetChatRoomInfoRsp());

	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 1;

	private int errCode_;

	public const int RoomTypeFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_roomType_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> roomType_ = new RepeatedField<int>();

	public const int WorldRoomInfoFieldNumber = 3;

	private static readonly FieldCodec<WorldRoomInfo> _repeated_worldRoomInfo_codec = FieldCodec.ForMessage(26u, ProtoObject.WorldRoomInfo.Parser);

	private readonly RepeatedField<WorldRoomInfo> worldRoomInfo_ = new RepeatedField<WorldRoomInfo>();

	public const int TeamRoomInfoFieldNumber = 4;

	private static readonly FieldCodec<TeamRoomInfo> _repeated_teamRoomInfo_codec = FieldCodec.ForMessage(34u, ProtoObject.TeamRoomInfo.Parser);

	private readonly RepeatedField<TeamRoomInfo> teamRoomInfo_ = new RepeatedField<TeamRoomInfo>();

	public const int CurrentWorldRoomIdFieldNumber = 5;

	private int currentWorldRoomId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GetChatRoomInfoRsp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(6);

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
	public RepeatedField<int> RoomType => roomType_;

	[DebuggerNonUserCode]
	public RepeatedField<WorldRoomInfo> WorldRoomInfo => worldRoomInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<TeamRoomInfo> TeamRoomInfo => teamRoomInfo_;

	[DebuggerNonUserCode]
	public int CurrentWorldRoomId
	{
		get
		{
			return currentWorldRoomId_;
		}
		set
		{
			currentWorldRoomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_GetChatRoomInfoRsp()
	{
	}

	[DebuggerNonUserCode]
	public SC_GetChatRoomInfoRsp(SC_GetChatRoomInfoRsp other)
		: this()
	{
		errCode_ = other.errCode_;
		roomType_ = other.roomType_.Clone();
		worldRoomInfo_ = other.worldRoomInfo_.Clone();
		teamRoomInfo_ = other.teamRoomInfo_.Clone();
		currentWorldRoomId_ = other.currentWorldRoomId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GetChatRoomInfoRsp Clone()
	{
		return new SC_GetChatRoomInfoRsp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GetChatRoomInfoRsp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GetChatRoomInfoRsp other)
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
		if (!roomType_.Equals(other.roomType_))
		{
			return false;
		}
		if (!worldRoomInfo_.Equals(other.worldRoomInfo_))
		{
			return false;
		}
		if (!teamRoomInfo_.Equals(other.teamRoomInfo_))
		{
			return false;
		}
		if (CurrentWorldRoomId != other.CurrentWorldRoomId)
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
		num ^= roomType_.GetHashCode();
		num ^= worldRoomInfo_.GetHashCode();
		num ^= teamRoomInfo_.GetHashCode();
		if (CurrentWorldRoomId != 0)
		{
			num ^= CurrentWorldRoomId.GetHashCode();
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
		roomType_.WriteTo(output, _repeated_roomType_codec);
		worldRoomInfo_.WriteTo(output, _repeated_worldRoomInfo_codec);
		teamRoomInfo_.WriteTo(output, _repeated_teamRoomInfo_codec);
		if (CurrentWorldRoomId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(CurrentWorldRoomId);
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
		num += roomType_.CalculateSize(_repeated_roomType_codec);
		num += worldRoomInfo_.CalculateSize(_repeated_worldRoomInfo_codec);
		num += teamRoomInfo_.CalculateSize(_repeated_teamRoomInfo_codec);
		if (CurrentWorldRoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentWorldRoomId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GetChatRoomInfoRsp other)
	{
		if (other != null)
		{
			if (other.ErrCode != 0)
			{
				ErrCode = other.ErrCode;
			}
			roomType_.Add(other.roomType_);
			worldRoomInfo_.Add(other.worldRoomInfo_);
			teamRoomInfo_.Add(other.teamRoomInfo_);
			if (other.CurrentWorldRoomId != 0)
			{
				CurrentWorldRoomId = other.CurrentWorldRoomId;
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
				ErrCode = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				roomType_.AddEntriesFrom(input, _repeated_roomType_codec);
				break;
			case 26u:
				worldRoomInfo_.AddEntriesFrom(input, _repeated_worldRoomInfo_codec);
				break;
			case 34u:
				teamRoomInfo_.AddEntriesFrom(input, _repeated_teamRoomInfo_codec);
				break;
			case 40u:
				CurrentWorldRoomId = input.ReadInt32();
				break;
			}
		}
	}
}
