using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_InviteFriend : IMessage<SC_InviteFriend>, IMessage, IEquatable<SC_InviteFriend>, IDeepCloneable<SC_InviteFriend>
{
	private static readonly MessageParser<SC_InviteFriend> _parser = new MessageParser<SC_InviteFriend>(() => new SC_InviteFriend());

	private UnknownFieldSet _unknownFields;

	public const int TargetUserIdFieldNumber = 1;

	private uint targetUserId_;

	public const int InviteTypeFieldNumber = 2;

	private int inviteType_;

	public const int ErrorCodeFieldNumber = 3;

	private int errorCode_;

	public const int ApplyJoinFieldNumber = 4;

	private bool applyJoin_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_InviteFriend> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(27);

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
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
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
	public SC_InviteFriend()
	{
	}

	[DebuggerNonUserCode]
	public SC_InviteFriend(SC_InviteFriend other)
		: this()
	{
		targetUserId_ = other.targetUserId_;
		inviteType_ = other.inviteType_;
		errorCode_ = other.errorCode_;
		applyJoin_ = other.applyJoin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_InviteFriend Clone()
	{
		return new SC_InviteFriend(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_InviteFriend);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_InviteFriend other)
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
		if (ErrorCode != other.ErrorCode)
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ErrorCode);
		}
		if (ApplyJoin)
		{
			output.WriteRawTag(32);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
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
	public void MergeFrom(SC_InviteFriend other)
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
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				ErrorCode = input.ReadInt32();
				break;
			case 32u:
				ApplyJoin = input.ReadBool();
				break;
			}
		}
	}
}
