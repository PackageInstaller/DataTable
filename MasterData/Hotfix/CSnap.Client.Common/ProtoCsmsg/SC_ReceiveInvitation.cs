using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ReceiveInvitation : IMessage<SC_ReceiveInvitation>, IMessage, IEquatable<SC_ReceiveInvitation>, IDeepCloneable<SC_ReceiveInvitation>
{
	private static readonly MessageParser<SC_ReceiveInvitation> _parser = new MessageParser<SC_ReceiveInvitation>(() => new SC_ReceiveInvitation());

	private UnknownFieldSet _unknownFields;

	public const int FromUserIdFieldNumber = 1;

	private uint fromUserId_;

	public const int UserHeadFieldNumber = 2;

	private UserHead userHead_;

	public const int NameFieldNumber = 3;

	private string name_ = "";

	public const int ModeIdFieldNumber = 4;

	private int modeId_;

	public const int CombatTypeFieldNumber = 5;

	private int combatType_;

	public const int InviteTypeFieldNumber = 6;

	private int inviteType_;

	public const int InviteToFieldNumber = 7;

	private ulong inviteTo_;

	public const int ApplyJoinFieldNumber = 8;

	private bool applyJoin_;

	public const int DanIdFieldNumber = 9;

	private int danId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ReceiveInvitation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(28);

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
	public UserHead UserHead
	{
		get
		{
			return userHead_;
		}
		set
		{
			userHead_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ModeId
	{
		get
		{
			return modeId_;
		}
		set
		{
			modeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CombatType
	{
		get
		{
			return combatType_;
		}
		set
		{
			combatType_ = value;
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
	public int DanId
	{
		get
		{
			return danId_;
		}
		set
		{
			danId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_ReceiveInvitation()
	{
	}

	[DebuggerNonUserCode]
	public SC_ReceiveInvitation(SC_ReceiveInvitation other)
		: this()
	{
		fromUserId_ = other.fromUserId_;
		userHead_ = ((other.userHead_ != null) ? other.userHead_.Clone() : null);
		name_ = other.name_;
		modeId_ = other.modeId_;
		combatType_ = other.combatType_;
		inviteType_ = other.inviteType_;
		inviteTo_ = other.inviteTo_;
		applyJoin_ = other.applyJoin_;
		danId_ = other.danId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ReceiveInvitation Clone()
	{
		return new SC_ReceiveInvitation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ReceiveInvitation);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ReceiveInvitation other)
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
		if (!object.Equals(UserHead, other.UserHead))
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (ModeId != other.ModeId)
		{
			return false;
		}
		if (CombatType != other.CombatType)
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
		if (DanId != other.DanId)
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
		if (userHead_ != null)
		{
			num ^= UserHead.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (ModeId != 0)
		{
			num ^= ModeId.GetHashCode();
		}
		if (CombatType != 0)
		{
			num ^= CombatType.GetHashCode();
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
		if (DanId != 0)
		{
			num ^= DanId.GetHashCode();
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
		if (userHead_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(UserHead);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(Name);
		}
		if (ModeId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ModeId);
		}
		if (CombatType != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(CombatType);
		}
		if (InviteType != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(InviteType);
		}
		if (InviteTo != 0L)
		{
			output.WriteRawTag(56);
			output.WriteUInt64(InviteTo);
		}
		if (ApplyJoin)
		{
			output.WriteRawTag(64);
			output.WriteBool(ApplyJoin);
		}
		if (DanId != 0)
		{
			output.WriteRawTag(72);
			output.WriteInt32(DanId);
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
		if (userHead_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserHead);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (ModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeId);
		}
		if (CombatType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CombatType);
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
		if (DanId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DanId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ReceiveInvitation other)
	{
		if (other == null)
		{
			return;
		}
		if (other.FromUserId != 0)
		{
			FromUserId = other.FromUserId;
		}
		if (other.userHead_ != null)
		{
			if (userHead_ == null)
			{
				UserHead = new UserHead();
			}
			UserHead.MergeFrom(other.UserHead);
		}
		if (other.Name.Length != 0)
		{
			Name = other.Name;
		}
		if (other.ModeId != 0)
		{
			ModeId = other.ModeId;
		}
		if (other.CombatType != 0)
		{
			CombatType = other.CombatType;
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
		if (other.DanId != 0)
		{
			DanId = other.DanId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 18u:
				if (userHead_ == null)
				{
					UserHead = new UserHead();
				}
				input.ReadMessage(UserHead);
				break;
			case 26u:
				Name = input.ReadString();
				break;
			case 32u:
				ModeId = input.ReadInt32();
				break;
			case 40u:
				CombatType = input.ReadInt32();
				break;
			case 48u:
				InviteType = input.ReadInt32();
				break;
			case 56u:
				InviteTo = input.ReadUInt64();
				break;
			case 64u:
				ApplyJoin = input.ReadBool();
				break;
			case 72u:
				DanId = input.ReadInt32();
				break;
			}
		}
	}
}
