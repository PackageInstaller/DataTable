using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_Friend_Chat_Msg_Notify : IMessage<SC_Friend_Chat_Msg_Notify>, IMessage, IEquatable<SC_Friend_Chat_Msg_Notify>, IDeepCloneable<SC_Friend_Chat_Msg_Notify>
{
	private static readonly MessageParser<SC_Friend_Chat_Msg_Notify> _parser = new MessageParser<SC_Friend_Chat_Msg_Notify>(() => new SC_Friend_Chat_Msg_Notify());

	private UnknownFieldSet _unknownFields;

	public const int ChatBoxsFieldNumber = 1;

	private static readonly FieldCodec<UserChatBox> _repeated_chatBoxs_codec = FieldCodec.ForMessage(10u, UserChatBox.Parser);

	private readonly RepeatedField<UserChatBox> chatBoxs_ = new RepeatedField<UserChatBox>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_Friend_Chat_Msg_Notify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserChatBox> ChatBoxs => chatBoxs_;

	[DebuggerNonUserCode]
	public SC_Friend_Chat_Msg_Notify()
	{
	}

	[DebuggerNonUserCode]
	public SC_Friend_Chat_Msg_Notify(SC_Friend_Chat_Msg_Notify other)
		: this()
	{
		chatBoxs_ = other.chatBoxs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_Friend_Chat_Msg_Notify Clone()
	{
		return new SC_Friend_Chat_Msg_Notify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_Friend_Chat_Msg_Notify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_Friend_Chat_Msg_Notify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!chatBoxs_.Equals(other.chatBoxs_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= chatBoxs_.GetHashCode();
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
		chatBoxs_.WriteTo(output, _repeated_chatBoxs_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += chatBoxs_.CalculateSize(_repeated_chatBoxs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_Friend_Chat_Msg_Notify other)
	{
		if (other != null)
		{
			chatBoxs_.Add(other.chatBoxs_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				chatBoxs_.AddEntriesFrom(input, _repeated_chatBoxs_codec);
			}
		}
	}
}
