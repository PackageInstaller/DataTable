using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamInvitationRefusedAck : IMessage<TeamInvitationRefusedAck>, IMessage, IEquatable<TeamInvitationRefusedAck>, IDeepCloneable<TeamInvitationRefusedAck>
{
	private static readonly MessageParser<TeamInvitationRefusedAck> _parser = new MessageParser<TeamInvitationRefusedAck>(() => new TeamInvitationRefusedAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TeamInstanceIdFieldNumber = 2;

	private int TeamInstanceId_;

	public const int InviterUserIdFieldNumber = 3;

	private string InviterUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<TeamInvitationRefusedAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamInstanceId
	{
		get
		{
			return TeamInstanceId_;
		}
		set
		{
			TeamInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string InviterUserId
	{
		get
		{
			return InviterUserId_;
		}
		set
		{
			InviterUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public TeamInvitationRefusedAck()
	{
	}

	[DebuggerNonUserCode]
	public TeamInvitationRefusedAck(TeamInvitationRefusedAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TeamInstanceId_ = p1.TeamInstanceId_;
		InviterUserId_ = p1.InviterUserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamInvitationRefusedAck Clone()
	{
		return new TeamInvitationRefusedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamInvitationRefusedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamInvitationRefusedAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (TeamInstanceId != p1.TeamInstanceId)
		{
			return false;
		}
		if (InviterUserId != p1.InviterUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (TeamInstanceId != 0)
		{
			num ^= TeamInstanceId.GetHashCode();
		}
		if (InviterUserId.Length != 0)
		{
			num ^= InviterUserId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (TeamInstanceId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TeamInstanceId);
		}
		if (InviterUserId.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(InviterUserId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (TeamInstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamInstanceId);
		}
		if (InviterUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InviterUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamInvitationRefusedAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.TeamInstanceId != 0)
			{
				TeamInstanceId = p1.TeamInstanceId;
			}
			if (p1.InviterUserId.Length != 0)
			{
				InviterUserId = p1.InviterUserId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				TeamInstanceId = p1.ReadInt32();
				break;
			case 26u:
				InviterUserId = p1.ReadString();
				break;
			}
		}
	}
}
