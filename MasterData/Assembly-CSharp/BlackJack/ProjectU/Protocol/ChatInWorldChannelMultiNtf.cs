using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChatInWorldChannelMultiNtf : IMessage<ChatInWorldChannelMultiNtf>, IMessage, IEquatable<ChatInWorldChannelMultiNtf>, IDeepCloneable<ChatInWorldChannelMultiNtf>
{
	private static readonly MessageParser<ChatInWorldChannelMultiNtf> _parser = new MessageParser<ChatInWorldChannelMultiNtf>(() => new ChatInWorldChannelMultiNtf());

	private UnknownFieldSet _unknownFields;

	public const int ChatInfoListFieldNumber = 1;

	private static readonly FieldCodec<ChatInWorldChannelNtf> _repeated_ChatInfoList_codec = FieldCodec.ForMessage(10u, ChatInWorldChannelNtf.Parser);

	private readonly RepeatedField<ChatInWorldChannelNtf> ChatInfoList_ = new RepeatedField<ChatInWorldChannelNtf>();

	[DebuggerNonUserCode]
	public static MessageParser<ChatInWorldChannelMultiNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ChatInWorldChannelNtf> ChatInfoList => ChatInfoList_;

	[DebuggerNonUserCode]
	public ChatInWorldChannelMultiNtf()
	{
	}

	[DebuggerNonUserCode]
	public ChatInWorldChannelMultiNtf(ChatInWorldChannelMultiNtf p1)
		: this()
	{
		ChatInfoList_ = p1.ChatInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatInWorldChannelMultiNtf Clone()
	{
		return new ChatInWorldChannelMultiNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChatInWorldChannelMultiNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatInWorldChannelMultiNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!ChatInfoList_.Equals(p1.ChatInfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ChatInfoList_.GetHashCode();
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
		ChatInfoList_.WriteTo(p1, _repeated_ChatInfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ChatInfoList_.CalculateSize(_repeated_ChatInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChatInWorldChannelMultiNtf p1)
	{
		if (p1 != null)
		{
			ChatInfoList_.Add(p1.ChatInfoList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			}
			else
			{
				ChatInfoList_.AddEntriesFrom(p1, _repeated_ChatInfoList_codec);
			}
		}
	}
}
