using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public sealed class FriendChatMsg : IMessage<FriendChatMsg>, IMessage, IEquatable<FriendChatMsg>, IDeepCloneable<FriendChatMsg>
{
	private static readonly MessageParser<FriendChatMsg> _parser = new MessageParser<FriendChatMsg>(() => new FriendChatMsg());

	private UnknownFieldSet _unknownFields;

	public const int TimeFieldNumber = 2;

	private long time_;

	public const int BubbleIdFieldNumber = 3;

	private int bubbleId_;

	public const int ContentFieldNumber = 4;

	private ChatMsgContent content_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendChatMsg> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ChatMsgContent Content
	{
		get
		{
			return content_;
		}
		set
		{
			content_ = value;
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
		time_ = other.time_;
		bubbleId_ = other.bubbleId_;
		content_ = ((other.content_ != null) ? other.content_.Clone() : null);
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
		if (Time != other.Time)
		{
			return false;
		}
		if (BubbleId != other.BubbleId)
		{
			return false;
		}
		if (!object.Equals(Content, other.Content))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Time != 0L)
		{
			num ^= Time.GetHashCode();
		}
		if (BubbleId != 0)
		{
			num ^= BubbleId.GetHashCode();
		}
		if (content_ != null)
		{
			num ^= Content.GetHashCode();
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
		if (content_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(Content);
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
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		if (BubbleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BubbleId);
		}
		if (content_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Content);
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
		if (other.Time != 0L)
		{
			Time = other.Time;
		}
		if (other.BubbleId != 0)
		{
			BubbleId = other.BubbleId;
		}
		if (other.content_ != null)
		{
			if (content_ == null)
			{
				Content = new ChatMsgContent();
			}
			Content.MergeFrom(other.Content);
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
			case 16u:
				Time = input.ReadInt64();
				break;
			case 24u:
				BubbleId = input.ReadInt32();
				break;
			case 34u:
				if (content_ == null)
				{
					Content = new ChatMsgContent();
				}
				input.ReadMessage(Content);
				break;
			}
		}
	}
}
