using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_InviteFriend : IMessage<CS_InviteFriend>, IMessage, IEquatable<CS_InviteFriend>, IDeepCloneable<CS_InviteFriend>
{
	private static readonly MessageParser<CS_InviteFriend> _parser = new MessageParser<CS_InviteFriend>(() => new CS_InviteFriend());

	private UnknownFieldSet _unknownFields;

	public const int TargetUserIdFieldNumber = 1;

	private uint targetUserId_;

	public const int InviteTypeFieldNumber = 2;

	private int inviteType_;

	public const int ApplyJoinFieldNumber = 3;

	private bool applyJoin_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_InviteFriend> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(26);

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
	public int InviteType
	{
		get
		{
			return inviteType_;
		}
		set
		{
			inviteType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ApplyJoin
	{
		get
		{
			return applyJoin_;
		}
		set
		{
			applyJoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_InviteFriend()
	{
	}

	[DebuggerNonUserCode]
	public CS_InviteFriend(CS_InviteFriend other)
		: this()
	{
		targetUserId_ = other.targetUserId_;
		inviteType_ = other.inviteType_;
		applyJoin_ = other.applyJoin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_InviteFriend Clone()
	{
		return new CS_InviteFriend(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_InviteFriend);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_InviteFriend other)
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
		if (InviteType != other.InviteType)
		{
			return false;
		}
		if (ApplyJoin != other.ApplyJoin)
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
		if (InviteType != 0)
		{
			num ^= InviteType.GetHashCode();
		}
		if (ApplyJoin)
		{
			num ^= ApplyJoin.GetHashCode();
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
		if (InviteType != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(InviteType);
		}
		if (ApplyJoin)
		{
			output.WriteRawTag(24);
			output.WriteBool(ApplyJoin);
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
		if (InviteType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InviteType);
		}
		if (ApplyJoin)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_InviteFriend other)
	{
		if (other != null)
		{
			if (other.TargetUserId != 0)
			{
				TargetUserId = other.TargetUserId;
			}
			if (other.InviteType != 0)
			{
				InviteType = other.InviteType;
			}
			if (other.ApplyJoin)
			{
				ApplyJoin = other.ApplyJoin;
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
				TargetUserId = input.ReadUInt32();
				break;
			case 16u:
				InviteType = input.ReadInt32();
				break;
			case 24u:
				ApplyJoin = input.ReadBool();
				break;
			}
		}
	}
}
