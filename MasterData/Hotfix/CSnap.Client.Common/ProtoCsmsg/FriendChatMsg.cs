using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class FriendChatMsg : IMessage<FriendChatMsg>, IMessage, IEquatable<FriendChatMsg>, IDeepCloneable<FriendChatMsg>
{
	private static readonly MessageParser<FriendChatMsg> _parser = new MessageParser<FriendChatMsg>(() => new FriendChatMsg());

	private UnknownFieldSet _unknownFields;

	public const int MsgDetailFieldNumber = 1;

	private ChatMsgContent msgDetail_;

	public const int TimeFieldNumber = 2;

	private long time_;

	public const int BubbleIdFieldNumber = 3;

	private int bubbleId_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendChatMsg> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public FriendChatMsg()
	{
	}

	[DebuggerNonUserCode]
	public FriendChatMsg(FriendChatMsg other)
		: this()
	{
		msgDetail_ = ((other.msgDetail_ != null) ? other.msgDetail_.Clone() : null);
		time_ = other.time_;
		bubbleId_ = other.bubbleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendChatMsg Clone()
	{
		return new FriendChatMsg(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as FriendChatMsg);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendChatMsg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MsgDetail, other.MsgDetail))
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
		if (msgDetail_ != null)
		{
			num ^= MsgDetail.GetHashCode();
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
		if (msgDetail_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(MsgDetail);
		}
		if (Time != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(Time);
		}
		if (BubbleId != 0)
		{
			output.WriteRawTag(24);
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
		if (msgDetail_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MsgDetail);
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
	public void MergeFrom(FriendChatMsg other)
	{
		if (other == null)
		{
			return;
		}
		if (other.msgDetail_ != null)
		{
			if (msgDetail_ == null)
			{
				MsgDetail = new ChatMsgContent();
			}
			MsgDetail.MergeFrom(other.MsgDetail);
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
				if (msgDetail_ == null)
				{
					MsgDetail = new ChatMsgContent();
				}
				input.ReadMessage(MsgDetail);
				break;
			case 16u:
				Time = input.ReadInt64();
				break;
			case 24u:
				BubbleId = input.ReadInt32();
				break;
			}
		}
	}
}
