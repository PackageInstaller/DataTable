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
	public FriendAidAddReputationNtf(FriendAidAddReputationNtf _1)
		: this()
	{
		Reputation_ = _1.Reputation_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAidAddReputationNtf Clone()
	{
		return new FriendAidAddReputationNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendAidAddReputationNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAidAddReputationNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Reputation != _1.Reputation)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Reputation != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(Reputation);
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
	public void MergeFrom(FriendAidAddReputationNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Reputation != 0L)
			{
				Reputation = _1.Reputation;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Reputation = _1.ReadInt64();
			}
		}
	}
}
