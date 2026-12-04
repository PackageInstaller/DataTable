using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_DealReceiveInvitation : IMessage<SC_DealReceiveInvitation>, IMessage, IEquatable<SC_DealReceiveInvitation>, IDeepCloneable<SC_DealReceiveInvitation>
{
	private static readonly MessageParser<SC_DealReceiveInvitation> _parser = new MessageParser<SC_DealReceiveInvitation>(() => new SC_DealReceiveInvitation());

	private UnknownFieldSet _unknownFields;

	public const int FromUserIdFieldNumber = 1;

	private uint fromUserId_;

	public const int InviteTypeFieldNumber = 2;

	private int inviteType_;

	public const int InviteToFieldNumber = 3;

	private ulong inviteTo_;

	public const int ErrorCodeFieldNumber = 4;

	private int errorCode_;

	public const int ApplyJoinFieldNumber = 5;

	private bool applyJoin_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_DealReceiveInvitation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint FromUserId
	{
		get
		{
			return fromUserId_;
		}
		set
		{
			fromUserId_ = value;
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
	public ulong InviteTo
	{
		get
		{
			return inviteTo_;
		}
		set
		{
			inviteTo_ = value;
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
	public SC_DealReceiveInvitation()
	{
	}

	[DebuggerNonUserCode]
	public SC_DealReceiveInvitation(SC_DealReceiveInvitation other)
		: this()
	{
		fromUserId_ = other.fromUserId_;
		inviteType_ = other.inviteType_;
		inviteTo_ = other.inviteTo_;
		errorCode_ = other.errorCode_;
		applyJoin_ = other.applyJoin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_DealReceiveInvitation Clone()
	{
		return new SC_DealReceiveInvitation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_DealReceiveInvitation);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_DealReceiveInvitation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FromUserId != other.FromUserId)
		{
			return false;
		}
		if (InviteType != other.InviteType)
		{
			return false;
		}
		if (InviteTo != other.InviteTo)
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
		if (FromUserId != 0)
		{
			num ^= FromUserId.GetHashCode();
		}
		if (InviteType != 0)
		{
			num ^= InviteType.GetHashCode();
		}
		if (InviteTo != 0L)
		{
			num ^= InviteTo.GetHashCode();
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
		if (FromUserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(FromUserId);
		}
		if (InviteType != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(InviteType);
		}
		if (InviteTo != 0L)
		{
			output.WriteRawTag(24);
			output.WriteUInt64(InviteTo);
		}
		if (ErrorCode != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ErrorCode);
		}
		if (ApplyJoin)
		{
			output.WriteRawTag(40);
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
		if (FromUserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FromUserId);
		}
		if (InviteType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InviteType);
		}
		if (InviteTo != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InviteTo);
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
	public void MergeFrom(SC_DealReceiveInvitation other)
	{
		if (other != null)
		{
			if (other.FromUserId != 0)
			{
				FromUserId = other.FromUserId;
			}
			if (other.InviteType != 0)
			{
				InviteType = other.InviteType;
			}
			if (other.InviteTo != 0L)
			{
				InviteTo = other.InviteTo;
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
				FromUserId = input.ReadUInt32();
				break;
			case 16u:
				InviteType = input.ReadInt32();
				break;
			case 24u:
				InviteTo = input.ReadUInt64();
				break;
			case 32u:
				ErrorCode = input.ReadInt32();
				break;
			case 40u:
				ApplyJoin = input.ReadBool();
				break;
			}
		}
	}
}
