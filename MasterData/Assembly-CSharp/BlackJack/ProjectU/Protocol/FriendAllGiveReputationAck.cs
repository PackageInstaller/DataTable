using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendAllGiveReputationAck : IMessage<FriendAllGiveReputationAck>, IMessage, IEquatable<FriendAllGiveReputationAck>, IDeepCloneable<FriendAllGiveReputationAck>
{
	private static readonly MessageParser<FriendAllGiveReputationAck> _parser = new MessageParser<FriendAllGiveReputationAck>(() => new FriendAllGiveReputationAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GiveCountFieldNumber = 2;

	private int GiveCount_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendAllGiveReputationAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiveCount
	{
		get
		{
			return GiveCount_;
		}
		set
		{
			GiveCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendAllGiveReputationAck()
	{
	}

	[DebuggerNonUserCode]
	public FriendAllGiveReputationAck(FriendAllGiveReputationAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GiveCount_ = _1.GiveCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAllGiveReputationAck Clone()
	{
		return new FriendAllGiveReputationAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendAllGiveReputationAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAllGiveReputationAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (GiveCount != _1.GiveCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (GiveCount != 0)
		{
			num ^= GiveCount.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (GiveCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GiveCount);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (GiveCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiveCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendAllGiveReputationAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.GiveCount != 0)
			{
				GiveCount = _1.GiveCount;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				GiveCount = _1.ReadInt32();
				break;
			}
		}
	}
}
