using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AccumulateSelectCardReceiveRewardsAck : IMessage<AccumulateSelectCardReceiveRewardsAck>, IMessage, IEquatable<AccumulateSelectCardReceiveRewardsAck>, IDeepCloneable<AccumulateSelectCardReceiveRewardsAck>
{
	private static readonly MessageParser<AccumulateSelectCardReceiveRewardsAck> _parser = new MessageParser<AccumulateSelectCardReceiveRewardsAck>(() => new AccumulateSelectCardReceiveRewardsAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstanceIdFieldNumber = 2;

	private ulong InstanceId_;

	public const int RelatedIdFieldNumber = 3;

	private int RelatedId_;

	public const int ReceiveRewardTypeFieldNumber = 4;

	private int ReceiveRewardType_;

	public const int RewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<AccumulateSelectCardReceiveRewardsAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(49);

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public AccumulateSelectCardReceiveRewardsAck()
	{
	}

	[DebuggerNonUserCode]
	public AccumulateSelectCardReceiveRewardsAck(AccumulateSelectCardReceiveRewardsAck p1)
		: this()
	{
		Result_ = p1.Result_;
		InstanceId_ = p1.InstanceId_;
		RelatedId_ = p1.RelatedId_;
		ReceiveRewardType_ = p1.ReceiveRewardType_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AccumulateSelectCardReceiveRewardsAck Clone()
	{
		return new AccumulateSelectCardReceiveRewardsAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AccumulateSelectCardReceiveRewardsAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AccumulateSelectCardReceiveRewardsAck p1)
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
		if (!Rewards_.Equals(p1.Rewards_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(InstanceId);
		}
		if (RelatedId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RelatedId);
		}
		if (ReceiveRewardType != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ReceiveRewardType);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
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
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AccumulateSelectCardReceiveRewardsAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
			Rewards_.Add(p1.Rewards_);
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
				InstanceId = p1.ReadUInt64();
				break;
			case 24u:
				RelatedId = p1.ReadInt32();
				break;
			case 32u:
				ReceiveRewardType = p1.ReadInt32();
				break;
			case 42u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
