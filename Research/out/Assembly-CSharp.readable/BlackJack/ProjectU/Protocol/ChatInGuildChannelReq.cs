using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChatInGuildChannelReq : IMessage<ChatInGuildChannelReq>, IMessage, IEquatable<ChatInGuildChannelReq>, IDeepCloneable<ChatInGuildChannelReq>
{
	private static readonly MessageParser<ChatInGuildChannelReq> _parser = new MessageParser<ChatInGuildChannelReq>(() => new ChatInGuildChannelReq());

	private UnknownFieldSet _unknownFields;

	public const int ChatInfoFieldNumber = 1;

	private ProChatInfo ChatInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ChatInGuildChannelReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProChatInfo ChatInfo
	{
		get
		{
			return ChatInfo_;
		}
		set
		{
			ChatInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChatInGuildChannelReq()
	{
	}

	[DebuggerNonUserCode]
	public ChatInGuildChannelReq(ChatInGuildChannelReq p1)
		: this()
	{
		ChatInfo_ = ((p1.ChatInfo_ != null) ? p1.ChatInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatInGuildChannelReq Clone()
	{
		return new ChatInGuildChannelReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChatInGuildChannelReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatInGuildChannelReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(ChatInfo, p1.ChatInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChatInfo_ != null)
		{
			num ^= ChatInfo.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ChatInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(ChatInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ChatInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChatInGuildChannelReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ChatInfo_ != null)
		{
			if (ChatInfo_ == null)
			{
				ChatInfo_ = new ProChatInfo();
			}
			ChatInfo.MergeFrom(p1.ChatInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (ChatInfo_ == null)
			{
				ChatInfo_ = new ProChatInfo();
			}
			p1.ReadMessage(ChatInfo_);
		}
	}
}
