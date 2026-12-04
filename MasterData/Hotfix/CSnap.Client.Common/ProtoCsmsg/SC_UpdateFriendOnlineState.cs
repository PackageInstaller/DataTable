using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_UpdateFriendOnlineState : IMessage<SC_UpdateFriendOnlineState>, IMessage, IEquatable<SC_UpdateFriendOnlineState>, IDeepCloneable<SC_UpdateFriendOnlineState>
{
	private static readonly MessageParser<SC_UpdateFriendOnlineState> _parser = new MessageParser<SC_UpdateFriendOnlineState>(() => new SC_UpdateFriendOnlineState());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int StateFieldNumber = 2;

	private int state_;

	public const int StartTimeFieldNumber = 3;

	private long startTime_;

	public const int MemberCountFieldNumber = 4;

	private int memberCount_;

	public const int MaxMemberCountFieldNumber = 5;

	private int maxMemberCount_;

	public const int ModeIdFieldNumber = 6;

	private int modeId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateFriendOnlineState> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MemberCount
	{
		get
		{
			return memberCount_;
		}
		set
		{
			memberCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxMemberCount
	{
		get
		{
			return maxMemberCount_;
		}
		set
		{
			maxMemberCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ModeId
	{
		get
		{
			return modeId_;
		}
		set
		{
			modeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_UpdateFriendOnlineState()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateFriendOnlineState(SC_UpdateFriendOnlineState other)
		: this()
	{
		userId_ = other.userId_;
		state_ = other.state_;
		startTime_ = other.startTime_;
		memberCount_ = other.memberCount_;
		maxMemberCount_ = other.maxMemberCount_;
		modeId_ = other.modeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateFriendOnlineState Clone()
	{
		return new SC_UpdateFriendOnlineState(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateFriendOnlineState);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateFriendOnlineState other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (StartTime != other.StartTime)
		{
			return false;
		}
		if (MemberCount != other.MemberCount)
		{
			return false;
		}
		if (MaxMemberCount != other.MaxMemberCount)
		{
			return false;
		}
		if (ModeId != other.ModeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (MemberCount != 0)
		{
			num ^= MemberCount.GetHashCode();
		}
		if (MaxMemberCount != 0)
		{
			num ^= MaxMemberCount.GetHashCode();
		}
		if (ModeId != 0)
		{
			num ^= ModeId.GetHashCode();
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
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (State != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(State);
		}
		if (StartTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(StartTime);
		}
		if (MemberCount != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(MemberCount);
		}
		if (MaxMemberCount != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(MaxMemberCount);
		}
		if (ModeId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(ModeId);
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
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (MemberCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MemberCount);
		}
		if (MaxMemberCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxMemberCount);
		}
		if (ModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateFriendOnlineState other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			if (other.State != 0)
			{
				State = other.State;
			}
			if (other.StartTime != 0L)
			{
				StartTime = other.StartTime;
			}
			if (other.MemberCount != 0)
			{
				MemberCount = other.MemberCount;
			}
			if (other.MaxMemberCount != 0)
			{
				MaxMemberCount = other.MaxMemberCount;
			}
			if (other.ModeId != 0)
			{
				ModeId = other.ModeId;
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
				UserId = input.ReadUInt32();
				break;
			case 16u:
				State = input.ReadInt32();
				break;
			case 24u:
				StartTime = input.ReadInt64();
				break;
			case 32u:
				MemberCount = input.ReadInt32();
				break;
			case 40u:
				MaxMemberCount = input.ReadInt32();
				break;
			case 48u:
				ModeId = input.ReadInt32();
				break;
			}
		}
	}
}
