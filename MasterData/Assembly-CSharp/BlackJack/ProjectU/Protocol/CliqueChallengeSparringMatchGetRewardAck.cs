using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeSparringMatchGetRewardAck : IMessage<CliqueChallengeSparringMatchGetRewardAck>, IMessage, IEquatable<CliqueChallengeSparringMatchGetRewardAck>, IDeepCloneable<CliqueChallengeSparringMatchGetRewardAck>
{
	private static readonly MessageParser<CliqueChallengeSparringMatchGetRewardAck> _parser = new MessageParser<CliqueChallengeSparringMatchGetRewardAck>(() => new CliqueChallengeSparringMatchGetRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RacingFieldNumber = 2;

	private int Racing_;

	public const int ChallengeIdFieldNumber = 3;

	private int ChallengeId_;

	public const int RewardIndexFieldNumber = 4;

	private int RewardIndex_;

	public const int RewardItemsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_RewardItems_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> RewardItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeSparringMatchGetRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(20);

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
	public int Racing
	{
		get
		{
			return Racing_;
		}
		set
		{
			Racing_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChallengeId
	{
		get
		{
			return ChallengeId_;
		}
		set
		{
			ChallengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardIndex
	{
		get
		{
			return RewardIndex_;
		}
		set
		{
			RewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> RewardItems => RewardItems_;

	[DebuggerNonUserCode]
	public CliqueChallengeSparringMatchGetRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeSparringMatchGetRewardAck(CliqueChallengeSparringMatchGetRewardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Racing_ = p1.Racing_;
		ChallengeId_ = p1.ChallengeId_;
		RewardIndex_ = p1.RewardIndex_;
		RewardItems_ = p1.RewardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeSparringMatchGetRewardAck Clone()
	{
		return new CliqueChallengeSparringMatchGetRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CliqueChallengeSparringMatchGetRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeSparringMatchGetRewardAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (Racing != p1.Racing)
		{
			return false;
		}
		if (ChallengeId != p1.ChallengeId)
		{
			return false;
		}
		if (RewardIndex != p1.RewardIndex)
		{
			return false;
		}
		if (!RewardItems_.Equals(p1.RewardItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (Racing != 0)
		{
			num ^= Racing.GetHashCode();
		}
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (RewardIndex != 0)
		{
			num ^= RewardIndex.GetHashCode();
		}
		num ^= RewardItems_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Racing != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Racing);
		}
		if (ChallengeId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ChallengeId);
		}
		if (RewardIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RewardIndex);
		}
		RewardItems_.WriteTo(p1, _repeated_RewardItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		if (Racing != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Racing);
		}
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (RewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIndex);
		}
		num += RewardItems_.CalculateSize(_repeated_RewardItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CliqueChallengeSparringMatchGetRewardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.Racing != 0)
			{
				Racing = p1.Racing;
			}
			if (p1.ChallengeId != 0)
			{
				ChallengeId = p1.ChallengeId;
			}
			if (p1.RewardIndex != 0)
			{
				RewardIndex = p1.RewardIndex;
			}
			RewardItems_.Add(p1.RewardItems_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				Racing = p1.ReadInt32();
				break;
			case 24u:
				ChallengeId = p1.ReadInt32();
				break;
			case 32u:
				RewardIndex = p1.ReadInt32();
				break;
			case 42u:
				RewardItems_.AddEntriesFrom(p1, _repeated_RewardItems_codec);
				break;
			}
		}
	}
}
