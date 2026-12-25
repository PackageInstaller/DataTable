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
	public DiceRoundRewardClaimReq(DiceRoundRewardClaimReq p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		ClaimRound_ = p1.ClaimRound_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DiceRoundRewardClaimReq Clone()
	{
		return new DiceRoundRewardClaimReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DiceRoundRewardClaimReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DiceRoundRewardClaimReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (ClaimRound != p1.ClaimRound)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ActivityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActivityId);
		}
		if (ClaimRound != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ClaimRound);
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
	public void MergeFrom(DiceRoundRewardClaimReq p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.ClaimRound != 0)
			{
				ClaimRound = p1.ClaimRound;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				ActivityId = p1.ReadInt32();
				break;
			case 16u:
				ClaimRound = p1.ReadInt32();
				break;
			}
		}
	}
}
