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
	public AccumulateSelectCardReceiveRewardsAck(AccumulateSelectCardReceiveRewardsAck _1)
		: this()
	{
		Result_ = _1.Result_;
		InstanceId_ = _1.InstanceId_;
		RelatedId_ = _1.RelatedId_;
		ReceiveRewardType_ = _1.ReceiveRewardType_;
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AccumulateSelectCardReceiveRewardsAck Clone()
	{
		return new AccumulateSelectCardReceiveRewardsAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AccumulateSelectCardReceiveRewardsAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AccumulateSelectCardReceiveRewardsAck _1)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(InstanceId);
		}
		if (RelatedId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RelatedId);
		}
		if (ReceiveRewardType != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ReceiveRewardType);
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
	public void MergeFrom(AccumulateSelectCardReceiveRewardsAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
				InstanceId = _1.ReadUInt64();
				break;
			case 24u:
				RelatedId = _1.ReadInt32();
				break;
			case 32u:
				ReceiveRewardType = _1.ReadInt32();
				break;
			case 42u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
