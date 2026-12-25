using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAccumulateSelectCardMilestoneInfo : IMessage<ProAccumulateSelectCardMilestoneInfo>, IMessage, IEquatable<ProAccumulateSelectCardMilestoneInfo>, IDeepCloneable<ProAccumulateSelectCardMilestoneInfo>
{
	private static readonly MessageParser<ProAccumulateSelectCardMilestoneInfo> _parser = new MessageParser<ProAccumulateSelectCardMilestoneInfo>(() => new ProAccumulateSelectCardMilestoneInfo());

	private UnknownFieldSet _unknownFields;

	public const int MilestoneIdFieldNumber = 1;

	private int MilestoneId_;

	public const int ClaimedTopRewardIndexFieldNumber = 2;

	private int ClaimedTopRewardIndex_;

	public const int HasClaimedMilestoneRewardFieldNumber = 3;

	private bool HasClaimedMilestoneReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAccumulateSelectCardMilestoneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(171);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MilestoneId
	{
		get
		{
			return MilestoneId_;
		}
		set
		{
			MilestoneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ClaimedTopRewardIndex
	{
		get
		{
			return ClaimedTopRewardIndex_;
		}
		set
		{
			ClaimedTopRewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HasClaimedMilestoneReward
	{
		get
		{
			return HasClaimedMilestoneReward_;
		}
		set
		{
			HasClaimedMilestoneReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAccumulateSelectCardMilestoneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAccumulateSelectCardMilestoneInfo(ProAccumulateSelectCardMilestoneInfo p1)
		: this()
	{
		MilestoneId_ = p1.MilestoneId_;
		ClaimedTopRewardIndex_ = p1.ClaimedTopRewardIndex_;
		HasClaimedMilestoneReward_ = p1.HasClaimedMilestoneReward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAccumulateSelectCardMilestoneInfo Clone()
	{
		return new ProAccumulateSelectCardMilestoneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAccumulateSelectCardMilestoneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAccumulateSelectCardMilestoneInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MilestoneId != p1.MilestoneId)
		{
			return false;
		}
		if (ClaimedTopRewardIndex != p1.ClaimedTopRewardIndex)
		{
			return false;
		}
		if (HasClaimedMilestoneReward != p1.HasClaimedMilestoneReward)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MilestoneId != 0)
		{
			num ^= MilestoneId.GetHashCode();
		}
		if (ClaimedTopRewardIndex != 0)
		{
			num ^= ClaimedTopRewardIndex.GetHashCode();
		}
		if (HasClaimedMilestoneReward)
		{
			num ^= HasClaimedMilestoneReward.GetHashCode();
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
		if (MilestoneId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MilestoneId);
		}
		if (ClaimedTopRewardIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ClaimedTopRewardIndex);
		}
		if (HasClaimedMilestoneReward)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(HasClaimedMilestoneReward);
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
		if (MilestoneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MilestoneId);
		}
		if (ClaimedTopRewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClaimedTopRewardIndex);
		}
		if (HasClaimedMilestoneReward)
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
	public void MergeFrom(ProAccumulateSelectCardMilestoneInfo p1)
	{
		if (p1 != null)
		{
			if (p1.MilestoneId != 0)
			{
				MilestoneId = p1.MilestoneId;
			}
			if (p1.ClaimedTopRewardIndex != 0)
			{
				ClaimedTopRewardIndex = p1.ClaimedTopRewardIndex;
			}
			if (p1.HasClaimedMilestoneReward)
			{
				HasClaimedMilestoneReward = p1.HasClaimedMilestoneReward;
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
				MilestoneId = p1.ReadInt32();
				break;
			case 16u:
				ClaimedTopRewardIndex = p1.ReadInt32();
				break;
			case 24u:
				HasClaimedMilestoneReward = p1.ReadBool();
				break;
			}
		}
	}
}
