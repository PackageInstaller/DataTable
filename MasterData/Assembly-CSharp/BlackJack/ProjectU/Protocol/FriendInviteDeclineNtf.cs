using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendInviteDeclineNtf : IMessage<FriendInviteDeclineNtf>, IMessage, IEquatable<FriendInviteDeclineNtf>, IDeepCloneable<FriendInviteDeclineNtf>
{
	private static readonly MessageParser<FriendInviteDeclineNtf> _parser = new MessageParser<FriendInviteDeclineNtf>(() => new FriendInviteDeclineNtf());

	private UnknownFieldSet _unknownFields;

	public const int DeclinerFieldNumber = 1;

	private ProUserSummary Decliner_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendInviteDeclineNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProUserSummary Decliner
	{
		get
		{
			return Decliner_;
		}
		set
		{
			Decliner_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendInviteDeclineNtf()
	{
	}

	[DebuggerNonUserCode]
	public FriendInviteDeclineNtf(FriendInviteDeclineNtf p1)
		: this()
	{
		Decliner_ = ((p1.Decliner_ != null) ? p1.Decliner_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteDeclineNtf Clone()
	{
		return new FriendInviteDeclineNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendInviteDeclineNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteDeclineNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Decliner, p1.Decliner))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Decliner_ != null)
		{
			num ^= Decliner.GetHashCode();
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
		if (Decliner_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Decliner);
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
		if (Decliner_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Decliner);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendInviteDeclineNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Decliner_ != null)
		{
			if (Decliner_ == null)
			{
				Decliner_ = new ProUserSummary();
			}
			Decliner.MergeFrom(p1.Decliner);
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
			if (Decliner_ == null)
			{
				Decliner_ = new ProUserSummary();
			}
			p1.ReadMessage(Decliner_);
		}
	}
}
