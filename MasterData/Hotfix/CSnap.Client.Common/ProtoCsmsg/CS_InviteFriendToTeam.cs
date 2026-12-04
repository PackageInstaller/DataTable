using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_InviteFriendToTeam : IMessage<CS_InviteFriendToTeam>, IMessage, IEquatable<CS_InviteFriendToTeam>, IDeepCloneable<CS_InviteFriendToTeam>
{
	private static readonly MessageParser<CS_InviteFriendToTeam> _parser = new MessageParser<CS_InviteFriendToTeam>(() => new CS_InviteFriendToTeam());

	private UnknownFieldSet _unknownFields;

	public const int TargetUserIdFieldNumber = 1;

	private uint targetUserId_;

	public const int TeamIdFieldNumber = 2;

	private ulong teamId_;

	public const int ModeIdFieldNumber = 3;

	private int modeId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_InviteFriendToTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(18);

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
	public CS_InviteFriendToTeam()
	{
	}

	[DebuggerNonUserCode]
	public CS_InviteFriendToTeam(CS_InviteFriendToTeam other)
		: this()
	{
		targetUserId_ = other.targetUserId_;
		teamId_ = other.teamId_;
		modeId_ = other.modeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_InviteFriendToTeam Clone()
	{
		return new CS_InviteFriendToTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_InviteFriendToTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_InviteFriendToTeam other)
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
		if (TeamId != other.TeamId)
		{
			return false;
		}
		if (ModeId != other.ModeId)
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
		if (TeamId != 0L)
		{
			num ^= TeamId.GetHashCode();
		}
		if (ModeId != 0)
		{
			num ^= ModeId.GetHashCode();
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
		if (TeamId != 0L)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(TeamId);
		}
		if (ModeId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ModeId);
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
		if (TeamId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TeamId);
		}
		if (ModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_InviteFriendToTeam other)
	{
		if (other != null)
		{
			if (other.TargetUserId != 0)
			{
				TargetUserId = other.TargetUserId;
			}
			if (other.TeamId != 0L)
			{
				TeamId = other.TeamId;
			}
			if (other.ModeId != 0)
			{
				ModeId = other.ModeId;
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
				TeamId = input.ReadUInt64();
				break;
			case 24u:
				ModeId = input.ReadInt32();
				break;
			}
		}
	}
}
