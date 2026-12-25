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
	public TeamInviteReq(TeamInviteReq p1)
		: this()
	{
		InviteeUserIds_ = p1.InviteeUserIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamInviteReq Clone()
	{
		return new TeamInviteReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamInviteReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamInviteReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!InviteeUserIds_.Equals(p1.InviteeUserIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		InviteeUserIds_.WriteTo(p1, _repeated_InviteeUserIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(TeamInviteReq p1)
	{
		if (p1 != null)
		{
			InviteeUserIds_.Add(p1.InviteeUserIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				InviteeUserIds_.AddEntriesFrom(p1, _repeated_InviteeUserIds_codec);
			}
		}
	}
}
