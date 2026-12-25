using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AccumulateSelectCardReceiveRewardsReq : IMessage<AccumulateSelectCardReceiveRewardsReq>, IMessage, IEquatable<AccumulateSelectCardReceiveRewardsReq>, IDeepCloneable<AccumulateSelectCardReceiveRewardsReq>
{
	private static readonly MessageParser<AccumulateSelectCardReceiveRewardsReq> _parser = new MessageParser<AccumulateSelectCardReceiveRewardsReq>(() => new AccumulateSelectCardReceiveRewardsReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int RelatedIdFieldNumber = 2;

	private int RelatedId_;

	public const int ReceiveRewardTypeFieldNumber = 3;

	private int ReceiveRewardType_;

	[DebuggerNonUserCode]
	public static MessageParser<AccumulateSelectCardReceiveRewardsReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RelatedId
	{
		get
		{
			return RelatedId_;
		}
		set
		{
			RelatedId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReceiveRewardType
	{
		get
		{
			return ReceiveRewardType_;
		}
		set
		{
			ReceiveRewardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AccumulateSelectCardReceiveRewardsReq()
	{
	}

	[DebuggerNonUserCode]
	public AccumulateSelectCardReceiveRewardsReq(AccumulateSelectCardReceiveRewardsReq p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		RelatedId_ = p1.RelatedId_;
		ReceiveRewardType_ = p1.ReceiveRewardType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AccumulateSelectCardReceiveRewardsReq Clone()
	{
		return new AccumulateSelectCardReceiveRewardsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AccumulateSelectCardReceiveRewardsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AccumulateSelectCardReceiveRewardsReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (RelatedId != p1.RelatedId)
		{
			return false;
		}
		if (ReceiveRewardType != p1.ReceiveRewardType)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (RelatedId != 0)
		{
			num ^= RelatedId.GetHashCode();
		}
		if (ReceiveRewardType != 0)
		{
			num ^= ReceiveRewardType.GetHashCode();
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
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		if (RelatedId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RelatedId);
		}
		if (ReceiveRewardType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ReceiveRewardType);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (RelatedId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelatedId);
		}
		if (ReceiveRewardType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReceiveRewardType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AccumulateSelectCardReceiveRewardsReq p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.RelatedId != 0)
			{
				RelatedId = p1.RelatedId;
			}
			if (p1.ReceiveRewardType != 0)
			{
				ReceiveRewardType = p1.ReceiveRewardType;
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
				InstanceId = p1.ReadUInt64();
				break;
			case 16u:
				RelatedId = p1.ReadInt32();
				break;
			case 24u:
				ReceiveRewardType = p1.ReadInt32();
				break;
			}
		}
	}
}
