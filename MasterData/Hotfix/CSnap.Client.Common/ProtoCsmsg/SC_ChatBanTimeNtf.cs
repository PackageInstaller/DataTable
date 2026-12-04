using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ChatBanTimeNtf : IMessage<SC_ChatBanTimeNtf>, IMessage, IEquatable<SC_ChatBanTimeNtf>, IDeepCloneable<SC_ChatBanTimeNtf>
{
	private static readonly MessageParser<SC_ChatBanTimeNtf> _parser = new MessageParser<SC_ChatBanTimeNtf>(() => new SC_ChatBanTimeNtf());

	private UnknownFieldSet _unknownFields;

	public const int ChatBanTimeFieldNumber = 1;

	private long chatBanTime_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ChatBanTimeNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long ChatBanTime
	{
		get
		{
			return chatBanTime_;
		}
		set
		{
			chatBanTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_ChatBanTimeNtf()
	{
	}

	[DebuggerNonUserCode]
	public SC_ChatBanTimeNtf(SC_ChatBanTimeNtf other)
		: this()
	{
		chatBanTime_ = other.chatBanTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ChatBanTimeNtf Clone()
	{
		return new SC_ChatBanTimeNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ChatBanTimeNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ChatBanTimeNtf other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChatBanTime != other.ChatBanTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChatBanTime != 0L)
		{
			num ^= ChatBanTime.GetHashCode();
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
		if (ChatBanTime != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(ChatBanTime);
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
		if (ChatBanTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ChatBanTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ChatBanTimeNtf other)
	{
		if (other != null)
		{
			if (other.ChatBanTime != 0L)
			{
				ChatBanTime = other.ChatBanTime;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				ChatBanTime = input.ReadInt64();
			}
		}
	}
}
