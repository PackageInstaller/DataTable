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
	public TeamInvitationRefusedReq(TeamInvitationRefusedReq _1)
		: this()
	{
		TeamInstanceId_ = _1.TeamInstanceId_;
		InviterUserId_ = _1.InviterUserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamInvitationRefusedReq Clone()
	{
		return new TeamInvitationRefusedReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamInvitationRefusedReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamInvitationRefusedReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TeamInstanceId != _1.TeamInstanceId)
		{
			return false;
		}
		if (InviterUserId != _1.InviterUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TeamInstanceId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TeamInstanceId);
		}
		if (InviterUserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(InviterUserId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(TeamInvitationRefusedReq _1)
	{
		if (_1 != null)
		{
			if (_1.TeamInstanceId != 0)
			{
				TeamInstanceId = _1.TeamInstanceId;
			}
			if (_1.InviterUserId.Length != 0)
			{
				InviterUserId = _1.InviterUserId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				TeamInstanceId = _1.ReadInt32();
				break;
			case 18u:
				InviterUserId = _1.ReadString();
				break;
			}
		}
	}
}
