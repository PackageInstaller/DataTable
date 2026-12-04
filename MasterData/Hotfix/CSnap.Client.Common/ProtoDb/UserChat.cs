using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserChat : IMessage<UserChat>, IMessage, IEquatable<UserChat>, IDeepCloneable<UserChat>
{
	private static readonly MessageParser<UserChat> _parser = new MessageParser<UserChat>(() => new UserChat());

	private UnknownFieldSet _unknownFields;

	public const int ChatBoxMapFieldNumber = 1;

	private static readonly MapField<uint, UserChatBox>.Codec _map_chatBoxMap_codec = new MapField<uint, UserChatBox>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForMessage(18u, UserChatBox.Parser), 10u);

	private readonly MapField<uint, UserChatBox> chatBoxMap_ = new MapField<uint, UserChatBox>();

	[DebuggerNonUserCode]
	public static MessageParser<UserChat> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<uint, UserChatBox> ChatBoxMap => chatBoxMap_;

	[DebuggerNonUserCode]
	public UserChat()
	{
	}

	[DebuggerNonUserCode]
	public UserChat(UserChat other)
		: this()
	{
		chatBoxMap_ = other.chatBoxMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserChat Clone()
	{
		return new UserChat(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserChat);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserChat other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ChatBoxMap.Equals(other.ChatBoxMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ChatBoxMap.GetHashCode();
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
		chatBoxMap_.WriteTo(output, _map_chatBoxMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += chatBoxMap_.CalculateSize(_map_chatBoxMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserChat other)
	{
		if (other != null)
		{
			chatBoxMap_.Add(other.chatBoxMap_);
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
				chatBoxMap_.AddEntriesFrom(input, _map_chatBoxMap_codec);
			}
		}
	}
}
