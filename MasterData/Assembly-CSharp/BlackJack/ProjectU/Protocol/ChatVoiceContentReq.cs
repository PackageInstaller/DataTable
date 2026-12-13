using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChatVoiceContentReq : IMessage<ChatVoiceContentReq>, IMessage, IEquatable<ChatVoiceContentReq>, IDeepCloneable<ChatVoiceContentReq>
{
	private static readonly MessageParser<ChatVoiceContentReq> _parser = new MessageParser<ChatVoiceContentReq>(() => new ChatVoiceContentReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int ChatChannelTypeFieldNumber = 2;

	private int ChatChannelType_;

	[DebuggerNonUserCode]
	public static MessageParser<ChatVoiceContentReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ChatVoiceContentReq()
	{
	}

	[DebuggerNonUserCode]
	public ChatVoiceContentReq(ChatVoiceContentReq _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		ChatChannelType_ = _1.ChatChannelType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatVoiceContentReq Clone()
	{
		return new ChatVoiceContentReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChatVoiceContentReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatVoiceContentReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (ChatChannelType != _1.ChatChannelType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (ChatChannelType != 0)
		{
			num ^= ChatChannelType.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (ChatChannelType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ChatChannelType);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (ChatChannelType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatChannelType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChatVoiceContentReq _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.ChatChannelType != 0)
			{
				ChatChannelType = _1.ChatChannelType;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				InstanceId = _1.ReadUInt64();
				break;
			case 16u:
				ChatChannelType = _1.ReadInt32();
				break;
			}
		}
	}
}
