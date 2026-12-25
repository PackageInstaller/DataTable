using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChatInWisperReq : IMessage<ChatInWisperReq>, IMessage, IEquatable<ChatInWisperReq>, IDeepCloneable<ChatInWisperReq>
{
	private static readonly MessageParser<ChatInWisperReq> _parser = new MessageParser<ChatInWisperReq>(() => new ChatInWisperReq());

	private UnknownFieldSet _unknownFields;

	public const int ChatInfoFieldNumber = 1;

	private ProChatInfo ChatInfo_;

	public const int DestGameUserIdFieldNumber = 3;

	private string DestGameUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ChatInWisperReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(15);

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
	public string DestGameUserId
	{
		get
		{
			return DestGameUserId_;
		}
		set
		{
			DestGameUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ChatInWisperReq()
	{
	}

	[DebuggerNonUserCode]
	public ChatInWisperReq(ChatInWisperReq p1)
		: this()
	{
		ChatInfo_ = ((p1.ChatInfo_ != null) ? p1.ChatInfo_.Clone() : null);
		DestGameUserId_ = p1.DestGameUserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatInWisperReq Clone()
	{
		return new ChatInWisperReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChatInWisperReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatInWisperReq p1)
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
		if (DestGameUserId != p1.DestGameUserId)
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
		if (DestGameUserId.Length != 0)
		{
			num ^= DestGameUserId.GetHashCode();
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
		if (DestGameUserId.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(DestGameUserId);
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
		if (DestGameUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DestGameUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChatInWisperReq p1)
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
		if (p1.DestGameUserId.Length != 0)
		{
			DestGameUserId = p1.DestGameUserId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 10u:
				if (ChatInfo_ == null)
				{
					ChatInfo_ = new ProChatInfo();
				}
				p1.ReadMessage(ChatInfo_);
				break;
			case 26u:
				DestGameUserId = p1.ReadString();
				break;
			}
		}
	}
}
