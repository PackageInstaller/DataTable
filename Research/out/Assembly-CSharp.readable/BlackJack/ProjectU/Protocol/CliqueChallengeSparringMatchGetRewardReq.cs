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
	public CliqueChallengeSparringMatchGetRewardReq(CliqueChallengeSparringMatchGetRewardReq p1)
		: this()
	{
		Racing_ = p1.Racing_;
		ChallengeId_ = p1.ChallengeId_;
		RewardIndex_ = p1.RewardIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeSparringMatchGetRewardReq Clone()
	{
		return new CliqueChallengeSparringMatchGetRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CliqueChallengeSparringMatchGetRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeSparringMatchGetRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Racing != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Racing);
		}
		if (ChallengeId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ChallengeId);
		}
		if (RewardIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RewardIndex);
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
	public void MergeFrom(CliqueChallengeSparringMatchGetRewardReq p1)
	{
		if (p1 != null)
		{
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
				Racing = p1.ReadInt32();
				break;
			case 16u:
				ChallengeId = p1.ReadInt32();
				break;
			case 24u:
				RewardIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
