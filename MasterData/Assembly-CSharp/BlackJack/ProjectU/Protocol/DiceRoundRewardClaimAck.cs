using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DiceRoundRewardClaimAck : IMessage<DiceRoundRewardClaimAck>, IMessage, IEquatable<DiceRoundRewardClaimAck>, IDeepCloneable<DiceRoundRewardClaimAck>
{
	private static readonly MessageParser<DiceRoundRewardClaimAck> _parser = new MessageParser<DiceRoundRewardClaimAck>(() => new DiceRoundRewardClaimAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int ClaimRoundFieldNumber = 3;

	private int ClaimRound_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<DiceRoundRewardClaimAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DiceReflection.Descriptor.MessageTypes.get_Item(4);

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public DiceRoundRewardClaimAck()
	{
	}

	[DebuggerNonUserCode]
	public DiceRoundRewardClaimAck(DiceRoundRewardClaimAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ActivityId_ = _1.ActivityId_;
		ClaimRound_ = _1.ClaimRound_;
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DiceRoundRewardClaimAck Clone()
	{
		return new DiceRoundRewardClaimAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DiceRoundRewardClaimAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DiceRoundRewardClaimAck _1)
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
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (ClaimRound != _1.ClaimRound)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (ClaimRound != 0)
		{
			num ^= ClaimRound.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActivityId);
		}
		if (ClaimRound != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ClaimRound);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (ClaimRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClaimRound);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DiceRoundRewardClaimAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.ClaimRound != 0)
			{
				ClaimRound = _1.ClaimRound;
			}
			Rewards_.Add(_1.Rewards_);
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
				ActivityId = _1.ReadInt32();
				break;
			case 24u:
				ClaimRound = _1.ReadInt32();
				break;
			case 34u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
