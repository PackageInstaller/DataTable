using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendInviteAcceptNtf : IMessage<FriendInviteAcceptNtf>, IMessage, IEquatable<FriendInviteAcceptNtf>, IDeepCloneable<FriendInviteAcceptNtf>
{
	private static readonly MessageParser<FriendInviteAcceptNtf> _parser = new MessageParser<FriendInviteAcceptNtf>(() => new FriendInviteAcceptNtf());

	private UnknownFieldSet _unknownFields;

	public const int AccepterFieldNumber = 1;

	private ProUserSummary Accepter_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendInviteAcceptNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProUserSummary Accepter
	{
		get
		{
			return Accepter_;
		}
		set
		{
			Accepter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendInviteAcceptNtf()
	{
	}

	[DebuggerNonUserCode]
	public FriendInviteAcceptNtf(FriendInviteAcceptNtf p1)
		: this()
	{
		Accepter_ = ((p1.Accepter_ != null) ? p1.Accepter_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteAcceptNtf Clone()
	{
		return new FriendInviteAcceptNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendInviteAcceptNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteAcceptNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Accepter, p1.Accepter))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Accepter_ != null)
		{
			num ^= Accepter.GetHashCode();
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
		if (Accepter_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Accepter);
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
		if (Accepter_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Accepter);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendInviteAcceptNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Accepter_ != null)
		{
			if (Accepter_ == null)
			{
				Accepter_ = new ProUserSummary();
			}
			Accepter.MergeFrom(p1.Accepter);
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
			if (Accepter_ == null)
			{
				Accepter_ = new ProUserSummary();
			}
			p1.ReadMessage(Accepter_);
		}
	}
}
