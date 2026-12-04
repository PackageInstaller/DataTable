using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_DeleteBlackFriend : IMessage<CS_DeleteBlackFriend>, IMessage, IEquatable<CS_DeleteBlackFriend>, IDeepCloneable<CS_DeleteBlackFriend>
{
	private static readonly MessageParser<CS_DeleteBlackFriend> _parser = new MessageParser<CS_DeleteBlackFriend>(() => new CS_DeleteBlackFriend());

	private UnknownFieldSet _unknownFields;

	public const int TargetUserIdFieldNumber = 1;

	private uint targetUserId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_DeleteBlackFriend> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint TargetUserId
	{
		get
		{
			return targetUserId_;
		}
		set
		{
			targetUserId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_DeleteBlackFriend()
	{
	}

	[DebuggerNonUserCode]
	public CS_DeleteBlackFriend(CS_DeleteBlackFriend other)
		: this()
	{
		targetUserId_ = other.targetUserId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_DeleteBlackFriend Clone()
	{
		return new CS_DeleteBlackFriend(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_DeleteBlackFriend);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_DeleteBlackFriend other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetUserId != other.TargetUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetUserId != 0)
		{
			num ^= TargetUserId.GetHashCode();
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
		if (TargetUserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(TargetUserId);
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
		if (TargetUserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TargetUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_DeleteBlackFriend other)
	{
		if (other != null)
		{
			if (other.TargetUserId != 0)
			{
				TargetUserId = other.TargetUserId;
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
				TargetUserId = input.ReadUInt32();
			}
		}
	}
}
