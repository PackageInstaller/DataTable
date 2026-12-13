using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamInvitationAcceptReq : IMessage<TeamInvitationAcceptReq>, IMessage, IEquatable<TeamInvitationAcceptReq>, IDeepCloneable<TeamInvitationAcceptReq>
{
	private static readonly MessageParser<TeamInvitationAcceptReq> _parser = new MessageParser<TeamInvitationAcceptReq>(() => new TeamInvitationAcceptReq());

	private UnknownFieldSet _unknownFields;

	public const int TeamInstanceIdFieldNumber = 1;

	private int TeamInstanceId_;

	public const int InviterUserIdFieldNumber = 2;

	private string InviterUserId_ = "";

	public const int GameFunctionTypeFieldNumber = 3;

	private int GameFunctionType_;

	public const int SectionIdFieldNumber = 4;

	private int SectionId_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamInvitationAcceptReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(20);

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
	public int GameFunctionType
	{
		get
		{
			return GameFunctionType_;
		}
		set
		{
			GameFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamInvitationAcceptReq()
	{
	}

	[DebuggerNonUserCode]
	public TeamInvitationAcceptReq(TeamInvitationAcceptReq _1)
		: this()
	{
		TeamInstanceId_ = _1.TeamInstanceId_;
		InviterUserId_ = _1.InviterUserId_;
		GameFunctionType_ = _1.GameFunctionType_;
		SectionId_ = _1.SectionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamInvitationAcceptReq Clone()
	{
		return new TeamInvitationAcceptReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamInvitationAcceptReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamInvitationAcceptReq _1)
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
		if (GameFunctionType != _1.GameFunctionType)
		{
			return false;
		}
		if (SectionId != _1.SectionId)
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
		if (GameFunctionType != 0)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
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
		if (GameFunctionType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GameFunctionType);
		}
		if (SectionId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SectionId);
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
		if (GameFunctionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameFunctionType);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamInvitationAcceptReq _1)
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
			if (_1.GameFunctionType != 0)
			{
				GameFunctionType = _1.GameFunctionType;
			}
			if (_1.SectionId != 0)
			{
				SectionId = _1.SectionId;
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
			case 24u:
				GameFunctionType = _1.ReadInt32();
				break;
			case 32u:
				SectionId = _1.ReadInt32();
				break;
			}
		}
	}
}
