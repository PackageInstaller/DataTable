using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendAidAddReputationNtf : IMessage<FriendAidAddReputationNtf>, IMessage, IEquatable<FriendAidAddReputationNtf>, IDeepCloneable<FriendAidAddReputationNtf>
{
	private static readonly MessageParser<FriendAidAddReputationNtf> _parser = new MessageParser<FriendAidAddReputationNtf>(() => new FriendAidAddReputationNtf());

	private UnknownFieldSet _unknownFields;

	public const int ReputationFieldNumber = 1;

	private long Reputation_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendAidAddReputationNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(64);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long Reputation
	{
		get
		{
			return Reputation_;
		}
		set
		{
			Reputation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendAidAddReputationNtf()
	{
	}

	[DebuggerNonUserCode]
	public FriendAidAddReputationNtf(FriendAidAddReputationNtf p1)
		: this()
	{
		Reputation_ = p1.Reputation_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAidAddReputationNtf Clone()
	{
		return new FriendAidAddReputationNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendAidAddReputationNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAidAddReputationNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Reputation != p1.Reputation)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Reputation != 0L)
		{
			num ^= Reputation.GetHashCode();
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
		if (Reputation != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(Reputation);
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
		if (Reputation != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Reputation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendAidAddReputationNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Reputation != 0L)
			{
				Reputation = p1.Reputation;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Reputation = p1.ReadInt64();
			}
		}
	}
}
