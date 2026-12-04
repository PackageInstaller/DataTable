using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class RoomChatMsg : IMessage<RoomChatMsg>, IMessage, IEquatable<RoomChatMsg>, IDeepCloneable<RoomChatMsg>
{
	private static readonly MessageParser<RoomChatMsg> _parser = new MessageParser<RoomChatMsg>(() => new RoomChatMsg());

	private UnknownFieldSet _unknownFields;

	public const int UserBaseFieldNumber = 1;

	private UserBaseSimpleShow userBase_;

	public const int MsgDetailFieldNumber = 2;

	private ChatMsgContent msgDetail_;

	public const int UserStateFieldNumber = 3;

	private int userState_;

	public const int TimeFieldNumber = 4;

	private long time_;

	public const int BubbleIdFieldNumber = 5;

	private int bubbleId_;

	[DebuggerNonUserCode]
	public static MessageParser<RoomChatMsg> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserBaseSimpleShow UserBase
	{
		get
		{
			return userBase_;
		}
		set
		{
			userBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChatMsgContent MsgDetail
	{
		get
		{
			return msgDetail_;
		}
		set
		{
			msgDetail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UserState
	{
		get
		{
			return userState_;
		}
		set
		{
			userState_ = value;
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
	public int BubbleId
	{
		get
		{
			return bubbleId_;
		}
		set
		{
			bubbleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RoomChatMsg()
	{
	}

	[DebuggerNonUserCode]
	public RoomChatMsg(RoomChatMsg other)
		: this()
	{
		userBase_ = ((other.userBase_ != null) ? other.userBase_.Clone() : null);
		msgDetail_ = ((other.msgDetail_ != null) ? other.msgDetail_.Clone() : null);
		userState_ = other.userState_;
		time_ = other.time_;
		bubbleId_ = other.bubbleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RoomChatMsg Clone()
	{
		return new RoomChatMsg(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RoomChatMsg);
	}

	[DebuggerNonUserCode]
	public bool Equals(RoomChatMsg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UserBase, other.UserBase))
		{
			return false;
		}
		if (!object.Equals(MsgDetail, other.MsgDetail))
		{
			return false;
		}
		if (UserState != other.UserState)
		{
			return false;
		}
		if (Time != other.Time)
		{
			return false;
		}
		if (BubbleId != other.BubbleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (userBase_ != null)
		{
			num ^= UserBase.GetHashCode();
		}
		if (msgDetail_ != null)
		{
			num ^= MsgDetail.GetHashCode();
		}
		if (UserState != 0)
		{
			num ^= UserState.GetHashCode();
		}
		if (Time != 0L)
		{
			num ^= Time.GetHashCode();
		}
		if (BubbleId != 0)
		{
			num ^= BubbleId.GetHashCode();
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
		if (userBase_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(UserBase);
		}
		if (msgDetail_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(MsgDetail);
		}
		if (UserState != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(UserState);
		}
		if (Time != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(Time);
		}
		if (BubbleId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(BubbleId);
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
		if (userBase_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserBase);
		}
		if (msgDetail_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MsgDetail);
		}
		if (UserState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UserState);
		}
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		if (BubbleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BubbleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RoomChatMsg other)
	{
		if (other == null)
		{
			return;
		}
		if (other.userBase_ != null)
		{
			if (userBase_ == null)
			{
				UserBase = new UserBaseSimpleShow();
			}
			UserBase.MergeFrom(other.UserBase);
		}
		if (other.msgDetail_ != null)
		{
			if (msgDetail_ == null)
			{
				MsgDetail = new ChatMsgContent();
			}
			MsgDetail.MergeFrom(other.MsgDetail);
		}
		if (other.UserState != 0)
		{
			UserState = other.UserState;
		}
		if (other.Time != 0L)
		{
			Time = other.Time;
		}
		if (other.BubbleId != 0)
		{
			BubbleId = other.BubbleId;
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
				if (userBase_ == null)
				{
					UserBase = new UserBaseSimpleShow();
				}
				input.ReadMessage(UserBase);
				break;
			case 18u:
				if (msgDetail_ == null)
				{
					MsgDetail = new ChatMsgContent();
				}
				input.ReadMessage(MsgDetail);
				break;
			case 24u:
				UserState = input.ReadInt32();
				break;
			case 32u:
				Time = input.ReadInt64();
				break;
			case 40u:
				BubbleId = input.ReadInt32();
				break;
			}
		}
	}
}
