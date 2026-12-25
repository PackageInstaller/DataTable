using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamInvitationRefusedReq : IMessage<TeamInvitationRefusedReq>, IMessage, IEquatable<TeamInvitationRefusedReq>, IDeepCloneable<TeamInvitationRefusedReq>
{
	private static readonly MessageParser<TeamInvitationRefusedReq> _parser = new MessageParser<TeamInvitationRefusedReq>(() => new TeamInvitationRefusedReq());

	private UnknownFieldSet _unknownFields;

	public const int TeamInstanceIdFieldNumber = 1;

	private int TeamInstanceId_;

	public const int InviterUserIdFieldNumber = 2;

	private string InviterUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<TeamInvitationRefusedReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public TeamInvitationRefusedReq()
	{
	}

	[DebuggerNonUserCode]
	public TeamInvitationRefusedReq(TeamInvitationRefusedReq p1)
		: this()
	{
		TeamInstanceId_ = p1.TeamInstanceId_;
		InviterUserId_ = p1.InviterUserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamInvitationRefusedReq Clone()
	{
		return new TeamInvitationRefusedReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamInvitationRefusedReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamInvitationRefusedReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (TeamInstanceId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TeamInstanceId);
		}
		if (InviterUserId.Length != 0)
		{
			p1.WriteRawTag(18);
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
	public void MergeFrom(TeamInvitationRefusedReq p1)
	{
		if (p1 != null)
		{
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
				TeamInstanceId = p1.ReadInt32();
				break;
			case 18u:
				InviterUserId = p1.ReadString();
				break;
			}
		}
	}
}
