using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAccumulateSelectCardPhaseInfo : IMessage<ProAccumulateSelectCardPhaseInfo>, IMessage, IEquatable<ProAccumulateSelectCardPhaseInfo>, IDeepCloneable<ProAccumulateSelectCardPhaseInfo>
{
	private static readonly MessageParser<ProAccumulateSelectCardPhaseInfo> _parser = new MessageParser<ProAccumulateSelectCardPhaseInfo>(() => new ProAccumulateSelectCardPhaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int PhaseIdFieldNumber = 1;

	private int PhaseId_;

	public const int PhaseCompleteTimeFieldNumber = 2;

	private long PhaseCompleteTime_;

	public const int MilestoneInfosFieldNumber = 3;

	private static readonly FieldCodec<ProAccumulateSelectCardMilestoneInfo> _repeated_MilestoneInfos_codec = FieldCodec.ForMessage(26u, ProAccumulateSelectCardMilestoneInfo.Parser);

	private readonly RepeatedField<ProAccumulateSelectCardMilestoneInfo> MilestoneInfos_ = new RepeatedField<ProAccumulateSelectCardMilestoneInfo>();

	public const int PhaseSelectCardCountFieldNumber = 4;

	private int PhaseSelectCardCount_;

	public const int HasClaimedPhaseRewardFieldNumber = 5;

	private bool HasClaimedPhaseReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAccumulateSelectCardPhaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(170);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PhaseId
	{
		get
		{
			return PhaseId_;
		}
		set
		{
			PhaseId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long PhaseCompleteTime
	{
		get
		{
			return PhaseCompleteTime_;
		}
		set
		{
			PhaseCompleteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProAccumulateSelectCardMilestoneInfo> MilestoneInfos => MilestoneInfos_;

	[DebuggerNonUserCode]
	public int PhaseSelectCardCount
	{
		get
		{
			return PhaseSelectCardCount_;
		}
		set
		{
			PhaseSelectCardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HasClaimedPhaseReward
	{
		get
		{
			return HasClaimedPhaseReward_;
		}
		set
		{
			HasClaimedPhaseReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAccumulateSelectCardPhaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAccumulateSelectCardPhaseInfo(ProAccumulateSelectCardPhaseInfo p1)
		: this()
	{
		PhaseId_ = p1.PhaseId_;
		PhaseCompleteTime_ = p1.PhaseCompleteTime_;
		MilestoneInfos_ = p1.MilestoneInfos_.Clone();
		PhaseSelectCardCount_ = p1.PhaseSelectCardCount_;
		HasClaimedPhaseReward_ = p1.HasClaimedPhaseReward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAccumulateSelectCardPhaseInfo Clone()
	{
		return new ProAccumulateSelectCardPhaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAccumulateSelectCardPhaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAccumulateSelectCardPhaseInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PhaseId != p1.PhaseId)
		{
			return false;
		}
		if (PhaseCompleteTime != p1.PhaseCompleteTime)
		{
			return false;
		}
		if (!MilestoneInfos_.Equals(p1.MilestoneInfos_))
		{
			return false;
		}
		if (PhaseSelectCardCount != p1.PhaseSelectCardCount)
		{
			return false;
		}
		if (HasClaimedPhaseReward != p1.HasClaimedPhaseReward)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PhaseId != 0)
		{
			num ^= PhaseId.GetHashCode();
		}
		if (PhaseCompleteTime != 0L)
		{
			num ^= PhaseCompleteTime.GetHashCode();
		}
		num ^= MilestoneInfos_.GetHashCode();
		if (PhaseSelectCardCount != 0)
		{
			num ^= PhaseSelectCardCount.GetHashCode();
		}
		if (HasClaimedPhaseReward)
		{
			num ^= HasClaimedPhaseReward.GetHashCode();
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
		if (PhaseId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PhaseId);
		}
		if (PhaseCompleteTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(PhaseCompleteTime);
		}
		MilestoneInfos_.WriteTo(p1, _repeated_MilestoneInfos_codec);
		if (PhaseSelectCardCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PhaseSelectCardCount);
		}
		if (HasClaimedPhaseReward)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(HasClaimedPhaseReward);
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
		if (PhaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhaseId);
		}
		if (PhaseCompleteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PhaseCompleteTime);
		}
		num += MilestoneInfos_.CalculateSize(_repeated_MilestoneInfos_codec);
		if (PhaseSelectCardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhaseSelectCardCount);
		}
		if (HasClaimedPhaseReward)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAccumulateSelectCardPhaseInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PhaseId != 0)
			{
				PhaseId = p1.PhaseId;
			}
			if (p1.PhaseCompleteTime != 0L)
			{
				PhaseCompleteTime = p1.PhaseCompleteTime;
			}
			MilestoneInfos_.Add(p1.MilestoneInfos_);
			if (p1.PhaseSelectCardCount != 0)
			{
				PhaseSelectCardCount = p1.PhaseSelectCardCount;
			}
			if (p1.HasClaimedPhaseReward)
			{
				HasClaimedPhaseReward = p1.HasClaimedPhaseReward;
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
				PhaseId = p1.ReadInt32();
				break;
			case 16u:
				PhaseCompleteTime = p1.ReadInt64();
				break;
			case 26u:
				MilestoneInfos_.AddEntriesFrom(p1, _repeated_MilestoneInfos_codec);
				break;
			case 32u:
				PhaseSelectCardCount = p1.ReadInt32();
				break;
			case 40u:
				HasClaimedPhaseReward = p1.ReadBool();
				break;
			}
		}
	}
}
