using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChatVoiceContentAck : IMessage<ChatVoiceContentAck>, IMessage, IEquatable<ChatVoiceContentAck>, IDeepCloneable<ChatVoiceContentAck>
{
	private static readonly MessageParser<ChatVoiceContentAck> _parser = new MessageParser<ChatVoiceContentAck>(() => new ChatVoiceContentAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ChatChannelTypeFieldNumber = 2;

	private int ChatChannelType_;

	public const int InstanceIdFieldNumber = 3;

	private ulong InstanceId_;

	public const int ChatContentVoiceFieldNumber = 4;

	private ProChatContentVoice ChatContentVoice_;

	[DebuggerNonUserCode]
	public static MessageParser<ChatVoiceContentAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChatChannelType
	{
		get
		{
			return ChatChannelType_;
		}
		set
		{
			ChatChannelType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentVoice ChatContentVoice
	{
		get
		{
			return ChatContentVoice_;
		}
		set
		{
			ChatContentVoice_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChatVoiceContentAck()
	{
	}

	[DebuggerNonUserCode]
	public ChatVoiceContentAck(ChatVoiceContentAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ChatChannelType_ = p1.ChatChannelType_;
		InstanceId_ = p1.InstanceId_;
		ChatContentVoice_ = ((p1.ChatContentVoice_ != null) ? p1.ChatContentVoice_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatVoiceContentAck Clone()
	{
		return new ChatVoiceContentAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChatVoiceContentAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatVoiceContentAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (ChatChannelType != p1.ChatChannelType)
		{
			return false;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(ChatContentVoice, p1.ChatContentVoice))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ChatChannelType != 0)
		{
			num ^= ChatChannelType.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (ChatContentVoice_ != null)
		{
			num ^= ChatContentVoice.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ChatChannelType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ChatChannelType);
		}
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt64(InstanceId);
		}
		if (ChatContentVoice_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(ChatContentVoice);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ChatChannelType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatChannelType);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (ChatContentVoice_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatContentVoice);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChatVoiceContentAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.ChatChannelType != 0)
		{
			ChatChannelType = p1.ChatChannelType;
		}
		if (p1.InstanceId != 0L)
		{
			InstanceId = p1.InstanceId;
		}
		if (p1.ChatContentVoice_ != null)
		{
			if (ChatContentVoice_ == null)
			{
				ChatContentVoice_ = new ProChatContentVoice();
			}
			ChatContentVoice.MergeFrom(p1.ChatContentVoice);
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				ChatChannelType = p1.ReadInt32();
				break;
			case 24u:
				InstanceId = p1.ReadUInt64();
				break;
			case 34u:
				if (ChatContentVoice_ == null)
				{
					ChatContentVoice_ = new ProChatContentVoice();
				}
				p1.ReadMessage(ChatContentVoice_);
				break;
			}
		}
	}
}
