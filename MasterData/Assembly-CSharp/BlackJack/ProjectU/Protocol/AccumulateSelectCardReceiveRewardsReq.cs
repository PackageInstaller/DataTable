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
	public AccumulateSelectCardReceiveRewardsReq(AccumulateSelectCardReceiveRewardsReq _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		RelatedId_ = _1.RelatedId_;
		ReceiveRewardType_ = _1.ReceiveRewardType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AccumulateSelectCardReceiveRewardsReq Clone()
	{
		return new AccumulateSelectCardReceiveRewardsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AccumulateSelectCardReceiveRewardsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AccumulateSelectCardReceiveRewardsReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (RelatedId != _1.RelatedId)
		{
			return false;
		}
		if (ReceiveRewardType != _1.ReceiveRewardType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (RelatedId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RelatedId);
		}
		if (ReceiveRewardType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ReceiveRewardType);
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
	public void MergeFrom(AccumulateSelectCardReceiveRewardsReq _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.RelatedId != 0)
			{
				RelatedId = _1.RelatedId;
			}
			if (_1.ReceiveRewardType != 0)
			{
				ReceiveRewardType = _1.ReceiveRewardType;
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
				InstanceId = _1.ReadUInt64();
				break;
			case 16u:
				RelatedId = _1.ReadInt32();
				break;
			case 24u:
				ReceiveRewardType = _1.ReadInt32();
				break;
			}
		}
	}
}
