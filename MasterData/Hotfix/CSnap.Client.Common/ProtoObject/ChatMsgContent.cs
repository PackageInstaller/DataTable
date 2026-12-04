using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ChatMsgContent : IMessage<ChatMsgContent>, IMessage, IEquatable<ChatMsgContent>, IDeepCloneable<ChatMsgContent>
{
	private static readonly MessageParser<ChatMsgContent> _parser = new MessageParser<ChatMsgContent>(() => new ChatMsgContent());

	private UnknownFieldSet _unknownFields;

	public const int MsgTypeFieldNumber = 1;

	private int msgType_;

	public const int ContentFieldNumber = 2;

	private string content_ = "";

	public const int EmojiIdFieldNumber = 3;

	private int emojiId_;

	public const int ItemIdFieldNumber = 4;

	private int itemId_;

	public const int NavigateIdFieldNumber = 5;

	private int navigateId_;

	public const int VoiceSwitchInfoFieldNumber = 6;

	private int voiceSwitchInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ChatMsgContent> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MsgType
	{
		get
		{
			return msgType_;
		}
		set
		{
			msgType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Content
	{
		get
		{
			return content_;
		}
		set
		{
			content_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EmojiId
	{
		get
		{
			return emojiId_;
		}
		set
		{
			emojiId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NavigateId
	{
		get
		{
			return navigateId_;
		}
		set
		{
			navigateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VoiceSwitchInfo
	{
		get
		{
			return voiceSwitchInfo_;
		}
		set
		{
			voiceSwitchInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChatMsgContent()
	{
	}

	[DebuggerNonUserCode]
	public ChatMsgContent(ChatMsgContent other)
		: this()
	{
		msgType_ = other.msgType_;
		content_ = other.content_;
		emojiId_ = other.emojiId_;
		itemId_ = other.itemId_;
		navigateId_ = other.navigateId_;
		voiceSwitchInfo_ = other.voiceSwitchInfo_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatMsgContent Clone()
	{
		return new ChatMsgContent(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ChatMsgContent);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatMsgContent other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MsgType != other.MsgType)
		{
			return false;
		}
		if (Content != other.Content)
		{
			return false;
		}
		if (EmojiId != other.EmojiId)
		{
			return false;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (NavigateId != other.NavigateId)
		{
			return false;
		}
		if (VoiceSwitchInfo != other.VoiceSwitchInfo)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MsgType != 0)
		{
			num ^= MsgType.GetHashCode();
		}
		if (Content.Length != 0)
		{
			num ^= Content.GetHashCode();
		}
		if (EmojiId != 0)
		{
			num ^= EmojiId.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (NavigateId != 0)
		{
			num ^= NavigateId.GetHashCode();
		}
		if (VoiceSwitchInfo != 0)
		{
			num ^= VoiceSwitchInfo.GetHashCode();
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
		if (MsgType != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(MsgType);
		}
		if (Content.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Content);
		}
		if (EmojiId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(EmojiId);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ItemId);
		}
		if (NavigateId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(NavigateId);
		}
		if (VoiceSwitchInfo != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(VoiceSwitchInfo);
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
		if (MsgType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MsgType);
		}
		if (Content.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Content);
		}
		if (EmojiId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EmojiId);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (NavigateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NavigateId);
		}
		if (VoiceSwitchInfo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VoiceSwitchInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChatMsgContent other)
	{
		if (other != null)
		{
			if (other.MsgType != 0)
			{
				MsgType = other.MsgType;
			}
			if (other.Content.Length != 0)
			{
				Content = other.Content;
			}
			if (other.EmojiId != 0)
			{
				EmojiId = other.EmojiId;
			}
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.NavigateId != 0)
			{
				NavigateId = other.NavigateId;
			}
			if (other.VoiceSwitchInfo != 0)
			{
				VoiceSwitchInfo = other.VoiceSwitchInfo;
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
				MsgType = input.ReadInt32();
				break;
			case 18u:
				Content = input.ReadString();
				break;
			case 24u:
				EmojiId = input.ReadInt32();
				break;
			case 32u:
				ItemId = input.ReadInt32();
				break;
			case 40u:
				NavigateId = input.ReadInt32();
				break;
			case 48u:
				VoiceSwitchInfo = input.ReadInt32();
				break;
			}
		}
	}
}
