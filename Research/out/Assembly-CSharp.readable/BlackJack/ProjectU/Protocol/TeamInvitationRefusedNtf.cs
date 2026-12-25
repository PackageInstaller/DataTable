using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamInvitationRefusedNtf : IMessage<TeamInvitationRefusedNtf>, IMessage, IEquatable<TeamInvitationRefusedNtf>, IDeepCloneable<TeamInvitationRefusedNtf>
{
	private static readonly MessageParser<TeamInvitationRefusedNtf> _parser = new MessageParser<TeamInvitationRefusedNtf>(() => new TeamInvitationRefusedNtf());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InviteeUserIdFieldNumber = 2;

	private string InviteeUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<TeamInvitationRefusedNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(30);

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
	public string InviteeUserId
	{
		get
		{
			return InviteeUserId_;
		}
		set
		{
			InviteeUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public TeamInvitationRefusedNtf()
	{
	}

	[DebuggerNonUserCode]
	public TeamInvitationRefusedNtf(TeamInvitationRefusedNtf p1)
		: this()
	{
		Result_ = p1.Result_;
		InviteeUserId_ = p1.InviteeUserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamInvitationRefusedNtf Clone()
	{
		return new TeamInvitationRefusedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamInvitationRefusedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamInvitationRefusedNtf p1)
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
		if (InviteeUserId != p1.InviteeUserId)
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
		if (InviteeUserId.Length != 0)
		{
			num ^= InviteeUserId.GetHashCode();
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
		if (InviteeUserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(InviteeUserId);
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
		if (InviteeUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InviteeUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamInvitationRefusedNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.InviteeUserId.Length != 0)
			{
				InviteeUserId = p1.InviteeUserId;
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
			case 18u:
				InviteeUserId = p1.ReadString();
				break;
			}
		}
	}
}
