using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BackFlowActivityDailySignAck : IMessage<BackFlowActivityDailySignAck>, IMessage, IEquatable<BackFlowActivityDailySignAck>, IDeepCloneable<BackFlowActivityDailySignAck>
{
	private static readonly MessageParser<BackFlowActivityDailySignAck> _parser = new MessageParser<BackFlowActivityDailySignAck>(() => new BackFlowActivityDailySignAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SignedDaysFieldNumber = 2;

	private int SignedDays_;

	public const int InstanceIdFieldNumber = 3;

	private ulong InstanceId_;

	public const int RewardIndexFieldNumber = 4;

	private int RewardIndex_;

	public const int SignedRewardFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_SignedReward_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> SignedReward_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<BackFlowActivityDailySignAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(21);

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
	public int SignedDays
	{
		get
		{
			return SignedDays_;
		}
		set
		{
			SignedDays_ = value;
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
	public RepeatedField<ProBagItemInfo> SignedReward => SignedReward_;

	[DebuggerNonUserCode]
	public BackFlowActivityDailySignAck()
	{
	}

	[DebuggerNonUserCode]
	public BackFlowActivityDailySignAck(BackFlowActivityDailySignAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SignedDays_ = _1.SignedDays_;
		InstanceId_ = _1.InstanceId_;
		RewardIndex_ = _1.RewardIndex_;
		SignedReward_ = _1.SignedReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BackFlowActivityDailySignAck Clone()
	{
		return new BackFlowActivityDailySignAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BackFlowActivityDailySignAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BackFlowActivityDailySignAck _1)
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
		if (SignedDays != _1.SignedDays)
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (RewardIndex != _1.RewardIndex)
		{
			return false;
		}
		if (!SignedReward_.Equals(_1.SignedReward_))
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
		if (SignedDays != 0)
		{
			num ^= SignedDays.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (RewardIndex != 0)
		{
			num ^= RewardIndex.GetHashCode();
		}
		num ^= SignedReward_.GetHashCode();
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
		if (SignedDays != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SignedDays);
		}
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteUInt64(InstanceId);
		}
		if (RewardIndex != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RewardIndex);
		}
		SignedReward_.WriteTo(_1, _repeated_SignedReward_codec);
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
		if (SignedDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignedDays);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (RewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIndex);
		}
		num += SignedReward_.CalculateSize(_repeated_SignedReward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BackFlowActivityDailySignAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.SignedDays != 0)
			{
				SignedDays = _1.SignedDays;
			}
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.RewardIndex != 0)
			{
				RewardIndex = _1.RewardIndex;
			}
			SignedReward_.Add(_1.SignedReward_);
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
				SignedDays = _1.ReadInt32();
				break;
			case 24u:
				InstanceId = _1.ReadUInt64();
				break;
			case 32u:
				RewardIndex = _1.ReadInt32();
				break;
			case 42u:
				SignedReward_.AddEntriesFrom(_1, _repeated_SignedReward_codec);
				break;
			}
		}
	}
}
