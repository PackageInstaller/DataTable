using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ReceiveTeamInvitation : IMessage<SC_ReceiveTeamInvitation>, IMessage, IEquatable<SC_ReceiveTeamInvitation>, IDeepCloneable<SC_ReceiveTeamInvitation>
{
	private static readonly MessageParser<SC_ReceiveTeamInvitation> _parser = new MessageParser<SC_ReceiveTeamInvitation>(() => new SC_ReceiveTeamInvitation());

	private UnknownFieldSet _unknownFields;

	public const int FromUserIdFieldNumber = 1;

	private uint fromUserId_;

	public const int UserHeadFieldNumber = 2;

	private UserHead userHead_;

	public const int NameFieldNumber = 3;

	private string name_ = "";

	public const int TeamIdFieldNumber = 4;

	private ulong teamId_;

	public const int ModeIdFieldNumber = 5;

	private int modeId_;

	public const int CombatTypeFieldNumber = 6;

	private int combatType_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ReceiveTeamInvitation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(20);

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
	public ulong TeamId
	{
		get
		{
			return teamId_;
		}
		set
		{
			teamId_ = value;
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
	public SC_ReceiveTeamInvitation()
	{
	}

	[DebuggerNonUserCode]
	public SC_ReceiveTeamInvitation(SC_ReceiveTeamInvitation other)
		: this()
	{
		fromUserId_ = other.fromUserId_;
		userHead_ = ((other.userHead_ != null) ? other.userHead_.Clone() : null);
		name_ = other.name_;
		teamId_ = other.teamId_;
		modeId_ = other.modeId_;
		combatType_ = other.combatType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ReceiveTeamInvitation Clone()
	{
		return new SC_ReceiveTeamInvitation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ReceiveTeamInvitation);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ReceiveTeamInvitation other)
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
		if (TeamId != other.TeamId)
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
		if (TeamId != 0L)
		{
			num ^= TeamId.GetHashCode();
		}
		if (ModeId != 0)
		{
			num ^= ModeId.GetHashCode();
		}
		if (CombatType != 0)
		{
			num ^= CombatType.GetHashCode();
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
		if (TeamId != 0L)
		{
			output.WriteRawTag(32);
			output.WriteUInt64(TeamId);
		}
		if (ModeId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(ModeId);
		}
		if (CombatType != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(CombatType);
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
		if (TeamId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TeamId);
		}
		if (ModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeId);
		}
		if (CombatType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CombatType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ReceiveTeamInvitation other)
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
		if (other.TeamId != 0L)
		{
			TeamId = other.TeamId;
		}
		if (other.ModeId != 0)
		{
			ModeId = other.ModeId;
		}
		if (other.CombatType != 0)
		{
			CombatType = other.CombatType;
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
				TeamId = input.ReadUInt64();
				break;
			case 40u:
				ModeId = input.ReadInt32();
				break;
			case 48u:
				CombatType = input.ReadInt32();
				break;
			}
		}
	}
}
