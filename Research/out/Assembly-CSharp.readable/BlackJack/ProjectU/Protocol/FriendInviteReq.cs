using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendInviteReq : IMessage<FriendInviteReq>, IMessage, IEquatable<FriendInviteReq>, IDeepCloneable<FriendInviteReq>
{
	private static readonly MessageParser<FriendInviteReq> _parser = new MessageParser<FriendInviteReq>(() => new FriendInviteReq());

	private UnknownFieldSet _unknownFields;

	public const int InviteUserIdFieldNumber = 1;

	private string InviteUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<FriendInviteReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string InviteUserId
	{
		get
		{
			return InviteUserId_;
		}
		set
		{
			InviteUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public FriendInviteReq()
	{
	}

	[DebuggerNonUserCode]
	public FriendInviteReq(FriendInviteReq p1)
		: this()
	{
		InviteUserId_ = p1.InviteUserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteReq Clone()
	{
		return new FriendInviteReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendInviteReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InviteUserId != p1.InviteUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InviteUserId.Length != 0)
		{
			num ^= InviteUserId.GetHashCode();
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
		if (InviteUserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(InviteUserId);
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
		if (InviteUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InviteUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendInviteReq p1)
	{
		if (p1 != null)
		{
			if (p1.InviteUserId.Length != 0)
			{
				InviteUserId = p1.InviteUserId;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				InviteUserId = p1.ReadString();
			}
		}
	}
}
