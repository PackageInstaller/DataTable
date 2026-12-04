using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class FriendBaseInfo : IMessage<FriendBaseInfo>, IMessage, IEquatable<FriendBaseInfo>, IDeepCloneable<FriendBaseInfo>
{
	private static readonly MessageParser<FriendBaseInfo> _parser = new MessageParser<FriendBaseInfo>(() => new FriendBaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int BaseSimpleShowFieldNumber = 1;

	private UserBaseSimpleShow baseSimpleShow_;

	public const int StateFieldNumber = 4;

	private int state_;

	public const int LastOnlineTimeFieldNumber = 5;

	private long lastOnlineTime_;

	public const int LikedCountFieldNumber = 6;

	private int likedCount_;

	public const int TimeFieldNumber = 7;

	private long time_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendBaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserBaseSimpleShow BaseSimpleShow
	{
		get
		{
			return baseSimpleShow_;
		}
		set
		{
			baseSimpleShow_ = value;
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
	public long LastOnlineTime
	{
		get
		{
			return lastOnlineTime_;
		}
		set
		{
			lastOnlineTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LikedCount
	{
		get
		{
			return likedCount_;
		}
		set
		{
			likedCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Time
	{
		get
		{
			return time_;
		}
		set
		{
			time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendBaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public FriendBaseInfo(FriendBaseInfo other)
		: this()
	{
		baseSimpleShow_ = ((other.baseSimpleShow_ != null) ? other.baseSimpleShow_.Clone() : null);
		state_ = other.state_;
		lastOnlineTime_ = other.lastOnlineTime_;
		likedCount_ = other.likedCount_;
		time_ = other.time_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendBaseInfo Clone()
	{
		return new FriendBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as FriendBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendBaseInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(BaseSimpleShow, other.BaseSimpleShow))
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (LastOnlineTime != other.LastOnlineTime)
		{
			return false;
		}
		if (LikedCount != other.LikedCount)
		{
			return false;
		}
		if (Time != other.Time)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (baseSimpleShow_ != null)
		{
			num ^= BaseSimpleShow.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (LastOnlineTime != 0L)
		{
			num ^= LastOnlineTime.GetHashCode();
		}
		if (LikedCount != 0)
		{
			num ^= LikedCount.GetHashCode();
		}
		if (Time != 0L)
		{
			num ^= Time.GetHashCode();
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
		if (baseSimpleShow_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(BaseSimpleShow);
		}
		if (State != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(State);
		}
		if (LastOnlineTime != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(LastOnlineTime);
		}
		if (LikedCount != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(LikedCount);
		}
		if (Time != 0L)
		{
			output.WriteRawTag(56);
			output.WriteInt64(Time);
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
		if (baseSimpleShow_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseSimpleShow);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (LastOnlineTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastOnlineTime);
		}
		if (LikedCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LikedCount);
		}
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendBaseInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.baseSimpleShow_ != null)
		{
			if (baseSimpleShow_ == null)
			{
				BaseSimpleShow = new UserBaseSimpleShow();
			}
			BaseSimpleShow.MergeFrom(other.BaseSimpleShow);
		}
		if (other.State != 0)
		{
			State = other.State;
		}
		if (other.LastOnlineTime != 0L)
		{
			LastOnlineTime = other.LastOnlineTime;
		}
		if (other.LikedCount != 0)
		{
			LikedCount = other.LikedCount;
		}
		if (other.Time != 0L)
		{
			Time = other.Time;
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
				if (baseSimpleShow_ == null)
				{
					BaseSimpleShow = new UserBaseSimpleShow();
				}
				input.ReadMessage(BaseSimpleShow);
				break;
			case 32u:
				State = input.ReadInt32();
				break;
			case 40u:
				LastOnlineTime = input.ReadInt64();
				break;
			case 48u:
				LikedCount = input.ReadInt32();
				break;
			case 56u:
				Time = input.ReadInt64();
				break;
			}
		}
	}
}
