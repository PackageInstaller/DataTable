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
	public ProAccumulateSelectCardMilestoneInfo(ProAccumulateSelectCardMilestoneInfo _1)
		: this()
	{
		MilestoneId_ = _1.MilestoneId_;
		ClaimedTopRewardIndex_ = _1.ClaimedTopRewardIndex_;
		HasClaimedMilestoneReward_ = _1.HasClaimedMilestoneReward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAccumulateSelectCardMilestoneInfo Clone()
	{
		return new ProAccumulateSelectCardMilestoneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAccumulateSelectCardMilestoneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAccumulateSelectCardMilestoneInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MilestoneId != _1.MilestoneId)
		{
			return false;
		}
		if (ClaimedTopRewardIndex != _1.ClaimedTopRewardIndex)
		{
			return false;
		}
		if (HasClaimedMilestoneReward != _1.HasClaimedMilestoneReward)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (MilestoneId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MilestoneId);
		}
		if (ClaimedTopRewardIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ClaimedTopRewardIndex);
		}
		if (HasClaimedMilestoneReward)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(HasClaimedMilestoneReward);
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
	public void MergeFrom(ProAccumulateSelectCardMilestoneInfo _1)
	{
		if (_1 != null)
		{
			if (_1.MilestoneId != 0)
			{
				MilestoneId = _1.MilestoneId;
			}
			if (_1.ClaimedTopRewardIndex != 0)
			{
				ClaimedTopRewardIndex = _1.ClaimedTopRewardIndex;
			}
			if (_1.HasClaimedMilestoneReward)
			{
				HasClaimedMilestoneReward = _1.HasClaimedMilestoneReward;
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
				MilestoneId = _1.ReadInt32();
				break;
			case 16u:
				ClaimedTopRewardIndex = _1.ReadInt32();
				break;
			case 24u:
				HasClaimedMilestoneReward = _1.ReadBool();
				break;
			}
		}
	}
}
