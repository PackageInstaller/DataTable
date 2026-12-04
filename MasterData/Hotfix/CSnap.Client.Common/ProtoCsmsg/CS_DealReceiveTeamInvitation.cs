using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_DealReceiveTeamInvitation : IMessage<CS_DealReceiveTeamInvitation>, IMessage, IEquatable<CS_DealReceiveTeamInvitation>, IDeepCloneable<CS_DealReceiveTeamInvitation>
{
	private static readonly MessageParser<CS_DealReceiveTeamInvitation> _parser = new MessageParser<CS_DealReceiveTeamInvitation>(() => new CS_DealReceiveTeamInvitation());

	private UnknownFieldSet _unknownFields;

	public const int FromUserIdFieldNumber = 1;

	private uint fromUserId_;

	public const int TeamIdFieldNumber = 2;

	private ulong teamId_;

	public const int AgreeFieldNumber = 3;

	private bool agree_;

	public const int TimeFieldNumber = 4;

	private long time_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_DealReceiveTeamInvitation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(21);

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
	public long Time
	{
		get
		{
			return time_;
		}
		set
		{
			time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_DealReceiveTeamInvitation()
	{
	}

	[DebuggerNonUserCode]
	public CS_DealReceiveTeamInvitation(CS_DealReceiveTeamInvitation other)
		: this()
	{
		fromUserId_ = other.fromUserId_;
		teamId_ = other.teamId_;
		agree_ = other.agree_;
		time_ = other.time_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_DealReceiveTeamInvitation Clone()
	{
		return new CS_DealReceiveTeamInvitation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_DealReceiveTeamInvitation);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_DealReceiveTeamInvitation other)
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
		if (TeamId != other.TeamId)
		{
			return false;
		}
		if (Agree != other.Agree)
		{
			return false;
		}
		if (Time != other.Time)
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
		if (TeamId != 0L)
		{
			num ^= TeamId.GetHashCode();
		}
		if (Agree)
		{
			num ^= Agree.GetHashCode();
		}
		if (Time != 0L)
		{
			num ^= Time.GetHashCode();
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
		if (TeamId != 0L)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(TeamId);
		}
		if (Agree)
		{
			output.WriteRawTag(24);
			output.WriteBool(Agree);
		}
		if (Time != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(Time);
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
		if (TeamId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TeamId);
		}
		if (Agree)
		{
			num += 2;
		}
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_DealReceiveTeamInvitation other)
	{
		if (other != null)
		{
			if (other.FromUserId != 0)
			{
				FromUserId = other.FromUserId;
			}
			if (other.TeamId != 0L)
			{
				TeamId = other.TeamId;
			}
			if (other.Agree)
			{
				Agree = other.Agree;
			}
			if (other.Time != 0L)
			{
				Time = other.Time;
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
				TeamId = input.ReadUInt64();
				break;
			case 24u:
				Agree = input.ReadBool();
				break;
			case 32u:
				Time = input.ReadInt64();
				break;
			}
		}
	}
}
