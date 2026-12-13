using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeSparringMatchGetRewardReq : IMessage<CliqueChallengeSparringMatchGetRewardReq>, IMessage, IEquatable<CliqueChallengeSparringMatchGetRewardReq>, IDeepCloneable<CliqueChallengeSparringMatchGetRewardReq>
{
	private static readonly MessageParser<CliqueChallengeSparringMatchGetRewardReq> _parser = new MessageParser<CliqueChallengeSparringMatchGetRewardReq>(() => new CliqueChallengeSparringMatchGetRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int RacingFieldNumber = 1;

	private int Racing_;

	public const int ChallengeIdFieldNumber = 2;

	private int ChallengeId_;

	public const int RewardIndexFieldNumber = 3;

	private int RewardIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeSparringMatchGetRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CliqueChallengeSparringMatchGetRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeSparringMatchGetRewardReq(CliqueChallengeSparringMatchGetRewardReq _1)
		: this()
	{
		Racing_ = _1.Racing_;
		ChallengeId_ = _1.ChallengeId_;
		RewardIndex_ = _1.RewardIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeSparringMatchGetRewardReq Clone()
	{
		return new CliqueChallengeSparringMatchGetRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CliqueChallengeSparringMatchGetRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeSparringMatchGetRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Racing != _1.Racing)
		{
			return false;
		}
		if (ChallengeId != _1.ChallengeId)
		{
			return false;
		}
		if (RewardIndex != _1.RewardIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (Racing != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Racing);
		}
		if (ChallengeId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ChallengeId);
		}
		if (RewardIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RewardIndex);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CliqueChallengeSparringMatchGetRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.Racing != 0)
			{
				Racing = _1.Racing;
			}
			if (_1.ChallengeId != 0)
			{
				ChallengeId = _1.ChallengeId;
			}
			if (_1.RewardIndex != 0)
			{
				RewardIndex = _1.RewardIndex;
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
				Racing = _1.ReadInt32();
				break;
			case 16u:
				ChallengeId = _1.ReadInt32();
				break;
			case 24u:
				RewardIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
