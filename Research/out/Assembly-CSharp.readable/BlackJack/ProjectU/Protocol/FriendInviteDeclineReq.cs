using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendInviteDeclineReq : IMessage<FriendInviteDeclineReq>, IMessage, IEquatable<FriendInviteDeclineReq>, IDeepCloneable<FriendInviteDeclineReq>
{
	private static readonly MessageParser<FriendInviteDeclineReq> _parser = new MessageParser<FriendInviteDeclineReq>(() => new FriendInviteDeclineReq());

	private UnknownFieldSet _unknownFields;

	public const int InviterUserIdsFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_InviterUserIds_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> InviterUserIds_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<FriendInviteDeclineReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> InviterUserIds => InviterUserIds_;

	[DebuggerNonUserCode]
	public FriendInviteDeclineReq()
	{
	}

	[DebuggerNonUserCode]
	public FriendInviteDeclineReq(FriendInviteDeclineReq p1)
		: this()
	{
		InviterUserIds_ = p1.InviterUserIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteDeclineReq Clone()
	{
		return new FriendInviteDeclineReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendInviteDeclineReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteDeclineReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!InviterUserIds_.Equals(p1.InviterUserIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= InviterUserIds_.GetHashCode();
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
		InviterUserIds_.WriteTo(p1, _repeated_InviterUserIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += InviterUserIds_.CalculateSize(_repeated_InviterUserIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendInviteDeclineReq p1)
	{
		if (p1 != null)
		{
			InviterUserIds_.Add(p1.InviterUserIds_);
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
				InviterUserIds_.AddEntriesFrom(p1, _repeated_InviterUserIds_codec);
			}
		}
	}
}
