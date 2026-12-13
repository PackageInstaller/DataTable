using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamInviteReq : IMessage<TeamInviteReq>, IMessage, IEquatable<TeamInviteReq>, IDeepCloneable<TeamInviteReq>
{
	private static readonly MessageParser<TeamInviteReq> _parser = new MessageParser<TeamInviteReq>(() => new TeamInviteReq());

	private UnknownFieldSet _unknownFields;

	public const int InviteeUserIdsFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_InviteeUserIds_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> InviteeUserIds_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<TeamInviteReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> InviteeUserIds => InviteeUserIds_;

	[DebuggerNonUserCode]
	public TeamInviteReq()
	{
	}

	[DebuggerNonUserCode]
	public TeamInviteReq(TeamInviteReq _1)
		: this()
	{
		InviteeUserIds_ = _1.InviteeUserIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamInviteReq Clone()
	{
		return new TeamInviteReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamInviteReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamInviteReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!InviteeUserIds_.Equals(_1.InviteeUserIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= InviteeUserIds_.GetHashCode();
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
		InviteeUserIds_.WriteTo(_1, _repeated_InviteeUserIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += InviteeUserIds_.CalculateSize(_repeated_InviteeUserIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamInviteReq _1)
	{
		if (_1 != null)
		{
			InviteeUserIds_.Add(_1.InviteeUserIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				InviteeUserIds_.AddEntriesFrom(_1, _repeated_InviteeUserIds_codec);
			}
		}
	}
}
