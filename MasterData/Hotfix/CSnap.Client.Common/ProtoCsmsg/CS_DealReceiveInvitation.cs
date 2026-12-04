using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_DealReceiveInvitation : IMessage<CS_DealReceiveInvitation>, IMessage, IEquatable<CS_DealReceiveInvitation>, IDeepCloneable<CS_DealReceiveInvitation>
{
	private static readonly MessageParser<CS_DealReceiveInvitation> _parser = new MessageParser<CS_DealReceiveInvitation>(() => new CS_DealReceiveInvitation());

	private UnknownFieldSet _unknownFields;

	public const int FromUserIdFieldNumber = 1;

	private uint fromUserId_;

	public const int AgreeFieldNumber = 2;

	private bool agree_;

	public const int InviteTypeFieldNumber = 3;

	private int inviteType_;

	public const int InviteToFieldNumber = 4;

	private ulong inviteTo_;

	public const int ApplyJoinFieldNumber = 5;

	private bool applyJoin_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_DealReceiveInvitation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(29);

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
	public bool Agree
	{
		get
		{
			return agree_;
		}
		set
		{
			agree_ = value;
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
	public CS_DealReceiveInvitation()
	{
	}

	[DebuggerNonUserCode]
	public CS_DealReceiveInvitation(CS_DealReceiveInvitation other)
		: this()
	{
		fromUserId_ = other.fromUserId_;
		agree_ = other.agree_;
		inviteType_ = other.inviteType_;
		inviteTo_ = other.inviteTo_;
		applyJoin_ = other.applyJoin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_DealReceiveInvitation Clone()
	{
		return new CS_DealReceiveInvitation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_DealReceiveInvitation);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_DealReceiveInvitation other)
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
		if (Agree != other.Agree)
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
		if (Agree)
		{
			num ^= Agree.GetHashCode();
		}
		if (InviteType != 0)
		{
			num ^= InviteType.GetHashCode();
		}
		if (InviteTo != 0L)
		{
			num ^= InviteTo.GetHashCode();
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
		if (Agree)
		{
			output.WriteRawTag(16);
			output.WriteBool(Agree);
		}
		if (InviteType != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(InviteType);
		}
		if (InviteTo != 0L)
		{
			output.WriteRawTag(32);
			output.WriteUInt64(InviteTo);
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
		if (Agree)
		{
			num += 2;
		}
		if (InviteType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InviteType);
		}
		if (InviteTo != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InviteTo);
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
	public void MergeFrom(CS_DealReceiveInvitation other)
	{
		if (other != null)
		{
			if (other.FromUserId != 0)
			{
				FromUserId = other.FromUserId;
			}
			if (other.Agree)
			{
				Agree = other.Agree;
			}
			if (other.InviteType != 0)
			{
				InviteType = other.InviteType;
			}
			if (other.InviteTo != 0L)
			{
				InviteTo = other.InviteTo;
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
				Agree = input.ReadBool();
				break;
			case 24u:
				InviteType = input.ReadInt32();
				break;
			case 32u:
				InviteTo = input.ReadUInt64();
				break;
			case 40u:
				ApplyJoin = input.ReadBool();
				break;
			}
		}
	}
}
