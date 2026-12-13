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
	public ChatVoiceContentAck(ChatVoiceContentAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ChatChannelType_ = _1.ChatChannelType_;
		InstanceId_ = _1.InstanceId_;
		ChatContentVoice_ = ((_1.ChatContentVoice_ != null) ? _1.ChatContentVoice_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatVoiceContentAck Clone()
	{
		return new ChatVoiceContentAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChatVoiceContentAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatVoiceContentAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (ChatChannelType != _1.ChatChannelType)
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(ChatContentVoice, _1.ChatContentVoice))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ChatChannelType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ChatChannelType);
		}
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteUInt64(InstanceId);
		}
		if (ChatContentVoice_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(ChatContentVoice);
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
	public void MergeFrom(ChatVoiceContentAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.ChatChannelType != 0)
		{
			ChatChannelType = _1.ChatChannelType;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.ChatContentVoice_ != null)
		{
			if (ChatContentVoice_ == null)
			{
				ChatContentVoice_ = new ProChatContentVoice();
			}
			ChatContentVoice.MergeFrom(_1.ChatContentVoice);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				ChatChannelType = _1.ReadInt32();
				break;
			case 24u:
				InstanceId = _1.ReadUInt64();
				break;
			case 34u:
				if (ChatContentVoice_ == null)
				{
					ChatContentVoice_ = new ProChatContentVoice();
				}
				_1.ReadMessage(ChatContentVoice_);
				break;
			}
		}
	}
}
