using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaBattleInvitationFlagSetReq : IMessage<ArenaBattleInvitationFlagSetReq>, IMessage, IEquatable<ArenaBattleInvitationFlagSetReq>, IDeepCloneable<ArenaBattleInvitationFlagSetReq>
{
	private static readonly MessageParser<ArenaBattleInvitationFlagSetReq> _parser = new MessageParser<ArenaBattleInvitationFlagSetReq>(() => new ArenaBattleInvitationFlagSetReq());

	private UnknownFieldSet _unknownFields;

	public const int AcceptFieldNumber = 1;

	private bool Accept_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaBattleInvitationFlagSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool Accept
	{
		get
		{
			return Accept_;
		}
		set
		{
			Accept_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaBattleInvitationFlagSetReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaBattleInvitationFlagSetReq(ArenaBattleInvitationFlagSetReq p1)
		: this()
	{
		Accept_ = p1.Accept_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaBattleInvitationFlagSetReq Clone()
	{
		return new ArenaBattleInvitationFlagSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaBattleInvitationFlagSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaBattleInvitationFlagSetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Accept != p1.Accept)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Accept)
		{
			num ^= Accept.GetHashCode();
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
		if (Accept)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(Accept);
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
		if (Accept)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaBattleInvitationFlagSetReq p1)
	{
		if (p1 != null)
		{
			if (p1.Accept)
			{
				Accept = p1.Accept;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Accept = p1.ReadBool();
			}
		}
	}
}
