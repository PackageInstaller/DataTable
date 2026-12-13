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
	public ArenaBattleInvitationFlagSetAck(ArenaBattleInvitationFlagSetAck _1)
		: this()
	{
		Accept_ = _1.Accept_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaBattleInvitationFlagSetAck Clone()
	{
		return new ArenaBattleInvitationFlagSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaBattleInvitationFlagSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaBattleInvitationFlagSetAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Accept != _1.Accept)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Accept)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(Accept);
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
	public void MergeFrom(ArenaBattleInvitationFlagSetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Accept)
			{
				Accept = _1.Accept;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Accept = _1.ReadBool();
			}
		}
	}
}
