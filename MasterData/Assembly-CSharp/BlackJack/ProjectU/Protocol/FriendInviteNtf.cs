using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendInviteNtf : IMessage<FriendInviteNtf>, IMessage, IEquatable<FriendInviteNtf>, IDeepCloneable<FriendInviteNtf>
{
	private static readonly MessageParser<FriendInviteNtf> _parser = new MessageParser<FriendInviteNtf>(() => new FriendInviteNtf());

	private UnknownFieldSet _unknownFields;

	public const int InviterFieldNumber = 1;

	private ProUserSummary Inviter_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendInviteNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProUserSummary Inviter
	{
		get
		{
			return Inviter_;
		}
		set
		{
			Inviter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendInviteNtf()
	{
	}

	[DebuggerNonUserCode]
	public FriendInviteNtf(FriendInviteNtf p1)
		: this()
	{
		Inviter_ = ((p1.Inviter_ != null) ? p1.Inviter_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteNtf Clone()
	{
		return new FriendInviteNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendInviteNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Inviter, p1.Inviter))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Inviter_ != null)
		{
			num ^= Inviter.GetHashCode();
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
		if (Inviter_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Inviter);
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
		if (Inviter_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Inviter);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendInviteNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Inviter_ != null)
		{
			if (Inviter_ == null)
			{
				Inviter_ = new ProUserSummary();
			}
			Inviter.MergeFrom(p1.Inviter);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				continue;
			}
			if (Inviter_ == null)
			{
				Inviter_ = new ProUserSummary();
			}
			p1.ReadMessage(Inviter_);
		}
	}
}
