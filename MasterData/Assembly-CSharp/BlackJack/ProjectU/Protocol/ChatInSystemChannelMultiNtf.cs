using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChatInSystemChannelMultiNtf : IMessage<ChatInSystemChannelMultiNtf>, IMessage, IEquatable<ChatInSystemChannelMultiNtf>, IDeepCloneable<ChatInSystemChannelMultiNtf>
{
	private static readonly MessageParser<ChatInSystemChannelMultiNtf> _parser = new MessageParser<ChatInSystemChannelMultiNtf>(() => new ChatInSystemChannelMultiNtf());

	private UnknownFieldSet _unknownFields;

	public const int ChatInfoListFieldNumber = 1;

	private static readonly FieldCodec<ChatInSystemChannelNtf> _repeated_ChatInfoList_codec = FieldCodec.ForMessage(10u, ChatInSystemChannelNtf.Parser);

	private readonly RepeatedField<ChatInSystemChannelNtf> ChatInfoList_ = new RepeatedField<ChatInSystemChannelNtf>();

	[DebuggerNonUserCode]
	public static MessageParser<ChatInSystemChannelMultiNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ChatInSystemChannelNtf> ChatInfoList => ChatInfoList_;

	[DebuggerNonUserCode]
	public ChatInSystemChannelMultiNtf()
	{
	}

	[DebuggerNonUserCode]
	public ChatInSystemChannelMultiNtf(ChatInSystemChannelMultiNtf _1)
		: this()
	{
		ChatInfoList_ = _1.ChatInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatInSystemChannelMultiNtf Clone()
	{
		return new ChatInSystemChannelMultiNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChatInSystemChannelMultiNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatInSystemChannelMultiNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!ChatInfoList_.Equals(_1.ChatInfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		ChatInfoList_.WriteTo(_1, _repeated_ChatInfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ChatInSystemChannelMultiNtf _1)
	{
		if (_1 != null)
		{
			ChatInfoList_.Add(_1.ChatInfoList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			}
			else
			{
				ChatInfoList_.AddEntriesFrom(_1, _repeated_ChatInfoList_codec);
			}
		}
	}
}
