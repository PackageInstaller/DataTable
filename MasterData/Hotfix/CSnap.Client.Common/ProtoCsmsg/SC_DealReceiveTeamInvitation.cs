using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_DealReceiveTeamInvitation : IMessage<SC_DealReceiveTeamInvitation>, IMessage, IEquatable<SC_DealReceiveTeamInvitation>, IDeepCloneable<SC_DealReceiveTeamInvitation>
{
	private static readonly MessageParser<SC_DealReceiveTeamInvitation> _parser = new MessageParser<SC_DealReceiveTeamInvitation>(() => new SC_DealReceiveTeamInvitation());

	private UnknownFieldSet _unknownFields;

	public const int FromUserIdFieldNumber = 1;

	private uint fromUserId_;

	public const int TeamIdFieldNumber = 2;

	private ulong teamId_;

	public const int ErrorCodeFieldNumber = 3;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_DealReceiveTeamInvitation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(22);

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
	public SC_DealReceiveTeamInvitation()
	{
	}

	[DebuggerNonUserCode]
	public SC_DealReceiveTeamInvitation(SC_DealReceiveTeamInvitation other)
		: this()
	{
		fromUserId_ = other.fromUserId_;
		teamId_ = other.teamId_;
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_DealReceiveTeamInvitation Clone()
	{
		return new SC_DealReceiveTeamInvitation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_DealReceiveTeamInvitation);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_DealReceiveTeamInvitation other)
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
		if (ErrorCode != other.ErrorCode)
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ErrorCode);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_DealReceiveTeamInvitation other)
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
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
