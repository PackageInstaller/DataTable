using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChatInWisperAck : IMessage<ChatInWisperAck>, IMessage, IEquatable<ChatInWisperAck>, IDeepCloneable<ChatInWisperAck>
{
	private static readonly MessageParser<ChatInWisperAck> _parser = new MessageParser<ChatInWisperAck>(() => new ChatInWisperAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int DestGameUserIdFieldNumber = 2;

	private string DestGameUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ChatInWisperAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(16);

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
	public ChatInWisperAck()
	{
	}

	[DebuggerNonUserCode]
	public ChatInWisperAck(ChatInWisperAck p1)
		: this()
	{
		Result_ = p1.Result_;
		DestGameUserId_ = p1.DestGameUserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatInWisperAck Clone()
	{
		return new ChatInWisperAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChatInWisperAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatInWisperAck p1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (DestGameUserId.Length != 0)
		{
			p1.WriteRawTag(18);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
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
	public void MergeFrom(ChatInWisperAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.DestGameUserId.Length != 0)
			{
				DestGameUserId = p1.DestGameUserId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 18u:
				DestGameUserId = p1.ReadString();
				break;
			}
		}
	}
}
