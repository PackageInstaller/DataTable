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
	public FriendInviteNtf(FriendInviteNtf _1)
		: this()
	{
		Inviter_ = ((_1.Inviter_ != null) ? _1.Inviter_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteNtf Clone()
	{
		return new FriendInviteNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendInviteNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Inviter, _1.Inviter))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Inviter_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Inviter);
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
	public void MergeFrom(FriendInviteNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Inviter_ != null)
		{
			if (Inviter_ == null)
			{
				Inviter_ = new ProUserSummary();
			}
			Inviter.MergeFrom(_1.Inviter);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				continue;
			}
			if (Inviter_ == null)
			{
				Inviter_ = new ProUserSummary();
			}
			_1.ReadMessage(Inviter_);
		}
	}
}
