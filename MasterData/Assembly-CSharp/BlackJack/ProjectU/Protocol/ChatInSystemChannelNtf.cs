using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChatInSystemChannelNtf : IMessage<ChatInSystemChannelNtf>, IMessage, IEquatable<ChatInSystemChannelNtf>, IDeepCloneable<ChatInSystemChannelNtf>
{
	private static readonly MessageParser<ChatInSystemChannelNtf> _parser = new MessageParser<ChatInSystemChannelNtf>(() => new ChatInSystemChannelNtf());

	private UnknownFieldSet _unknownFields;

	public const int ChatInfoFieldNumber = 1;

	private ProChatInfo ChatInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ChatInSystemChannelNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(20);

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
	public ChatInSystemChannelNtf()
	{
	}

	[DebuggerNonUserCode]
	public ChatInSystemChannelNtf(ChatInSystemChannelNtf _1)
		: this()
	{
		ChatInfo_ = ((_1.ChatInfo_ != null) ? _1.ChatInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatInSystemChannelNtf Clone()
	{
		return new ChatInSystemChannelNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChatInSystemChannelNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatInSystemChannelNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(ChatInfo, _1.ChatInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ChatInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(ChatInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ChatInSystemChannelNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ChatInfo_ != null)
		{
			if (ChatInfo_ == null)
			{
				ChatInfo_ = new ProChatInfo();
			}
			ChatInfo.MergeFrom(_1.ChatInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (ChatInfo_ == null)
			{
				ChatInfo_ = new ProChatInfo();
			}
			_1.ReadMessage(ChatInfo_);
		}
	}
}
