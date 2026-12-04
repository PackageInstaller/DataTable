using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ChatRoomMemberInfo : IMessage<ChatRoomMemberInfo>, IMessage, IEquatable<ChatRoomMemberInfo>, IDeepCloneable<ChatRoomMemberInfo>
{
	private static readonly MessageParser<ChatRoomMemberInfo> _parser = new MessageParser<ChatRoomMemberInfo>(() => new ChatRoomMemberInfo());

	private UnknownFieldSet _unknownFields;

	public const int UidFieldNumber = 1;

	private uint uid_;

	public const int VoiceSwitchInfoFieldNumber = 2;

	private int voiceSwitchInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ChatRoomMemberInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Uid
	{
		get
		{
			return uid_;
		}
		set
		{
			uid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VoiceSwitchInfo
	{
		get
		{
			return voiceSwitchInfo_;
		}
		set
		{
			voiceSwitchInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChatRoomMemberInfo()
	{
	}

	[DebuggerNonUserCode]
	public ChatRoomMemberInfo(ChatRoomMemberInfo other)
		: this()
	{
		uid_ = other.uid_;
		voiceSwitchInfo_ = other.voiceSwitchInfo_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChatRoomMemberInfo Clone()
	{
		return new ChatRoomMemberInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ChatRoomMemberInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChatRoomMemberInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Uid != other.Uid)
		{
			return false;
		}
		if (VoiceSwitchInfo != other.VoiceSwitchInfo)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Uid != 0)
		{
			num ^= Uid.GetHashCode();
		}
		if (VoiceSwitchInfo != 0)
		{
			num ^= VoiceSwitchInfo.GetHashCode();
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
		if (Uid != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Uid);
		}
		if (VoiceSwitchInfo != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(VoiceSwitchInfo);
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
		if (Uid != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Uid);
		}
		if (VoiceSwitchInfo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VoiceSwitchInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChatRoomMemberInfo other)
	{
		if (other != null)
		{
			if (other.Uid != 0)
			{
				Uid = other.Uid;
			}
			if (other.VoiceSwitchInfo != 0)
			{
				VoiceSwitchInfo = other.VoiceSwitchInfo;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Uid = input.ReadUInt32();
				break;
			case 16u:
				VoiceSwitchInfo = input.ReadInt32();
				break;
			}
		}
	}
}
