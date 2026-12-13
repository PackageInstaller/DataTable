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
	public FriendInviteReq(FriendInviteReq _1)
		: this()
	{
		InviteUserId_ = _1.InviteUserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteReq Clone()
	{
		return new FriendInviteReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendInviteReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InviteUserId != _1.InviteUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (InviteUserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(InviteUserId);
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
	public void MergeFrom(FriendInviteReq _1)
	{
		if (_1 != null)
		{
			if (_1.InviteUserId.Length != 0)
			{
				InviteUserId = _1.InviteUserId;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				InviteUserId = _1.ReadString();
			}
		}
	}
}
