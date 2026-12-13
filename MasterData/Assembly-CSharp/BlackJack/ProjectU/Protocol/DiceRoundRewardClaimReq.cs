using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DiceRoundRewardClaimReq : IMessage<DiceRoundRewardClaimReq>, IMessage, IEquatable<DiceRoundRewardClaimReq>, IDeepCloneable<DiceRoundRewardClaimReq>
{
	private static readonly MessageParser<DiceRoundRewardClaimReq> _parser = new MessageParser<DiceRoundRewardClaimReq>(() => new DiceRoundRewardClaimReq());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int ActivityId_;

	public const int ClaimRoundFieldNumber = 2;

	private int ClaimRound_;

	[DebuggerNonUserCode]
	public static MessageParser<DiceRoundRewardClaimReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DiceReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ClaimRound
	{
		get
		{
			return ClaimRound_;
		}
		set
		{
			ClaimRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DiceRoundRewardClaimReq()
	{
	}

	[DebuggerNonUserCode]
	public DiceRoundRewardClaimReq(DiceRoundRewardClaimReq _1)
		: this()
	{
		ActivityId_ = _1.ActivityId_;
		ClaimRound_ = _1.ClaimRound_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DiceRoundRewardClaimReq Clone()
	{
		return new DiceRoundRewardClaimReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DiceRoundRewardClaimReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DiceRoundRewardClaimReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (ClaimRound != _1.ClaimRound)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (ClaimRound != 0)
		{
			num ^= ClaimRound.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActivityId);
		}
		if (ClaimRound != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ClaimRound);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (ClaimRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClaimRound);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DiceRoundRewardClaimReq _1)
	{
		if (_1 != null)
		{
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.ClaimRound != 0)
			{
				ClaimRound = _1.ClaimRound;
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
				ActivityId = _1.ReadInt32();
				break;
			case 16u:
				ClaimRound = _1.ReadInt32();
				break;
			}
		}
	}
}
