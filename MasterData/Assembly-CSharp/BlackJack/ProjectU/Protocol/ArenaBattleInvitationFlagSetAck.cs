using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaBattleInvitationFlagSetAck : IMessage<ArenaBattleInvitationFlagSetAck>, IMessage, IEquatable<ArenaBattleInvitationFlagSetAck>, IDeepCloneable<ArenaBattleInvitationFlagSetAck>
{
	private static readonly MessageParser<ArenaBattleInvitationFlagSetAck> _parser = new MessageParser<ArenaBattleInvitationFlagSetAck>(() => new ArenaBattleInvitationFlagSetAck());

	private UnknownFieldSet _unknownFields;

	public const int AcceptFieldNumber = 1;

	private bool Accept_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaBattleInvitationFlagSetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(41);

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
	public ArenaBattleInvitationFlagSetAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaBattleInvitationFlagSetAck(ArenaBattleInvitationFlagSetAck p1)
		: this()
	{
		Accept_ = p1.Accept_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaBattleInvitationFlagSetAck Clone()
	{
		return new ArenaBattleInvitationFlagSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaBattleInvitationFlagSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaBattleInvitationFlagSetAck p1)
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
	public void MergeFrom(ArenaBattleInvitationFlagSetAck p1)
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
