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
	public FriendInviteDeclineReq(FriendInviteDeclineReq _1)
		: this()
	{
		InviterUserIds_ = _1.InviterUserIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteDeclineReq Clone()
	{
		return new FriendInviteDeclineReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendInviteDeclineReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteDeclineReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!InviterUserIds_.Equals(_1.InviterUserIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		InviterUserIds_.WriteTo(_1, _repeated_InviterUserIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(FriendInviteDeclineReq _1)
	{
		if (_1 != null)
		{
			InviterUserIds_.Add(_1.InviterUserIds_);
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
				InviterUserIds_.AddEntriesFrom(_1, _repeated_InviterUserIds_codec);
			}
		}
	}
}
