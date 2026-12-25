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
	public BackFlowActivityDailySignAck(BackFlowActivityDailySignAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SignedDays_ = p1.SignedDays_;
		InstanceId_ = p1.InstanceId_;
		RewardIndex_ = p1.RewardIndex_;
		SignedReward_ = p1.SignedReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BackFlowActivityDailySignAck Clone()
	{
		return new BackFlowActivityDailySignAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BackFlowActivityDailySignAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BackFlowActivityDailySignAck p1)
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
		if (SignedDays != p1.SignedDays)
		{
			return false;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (RewardIndex != p1.RewardIndex)
		{
			return false;
		}
		if (!SignedReward_.Equals(p1.SignedReward_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (SignedDays != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SignedDays);
		}
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt64(InstanceId);
		}
		if (RewardIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RewardIndex);
		}
		SignedReward_.WriteTo(p1, _repeated_SignedReward_codec);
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
	public void MergeFrom(BackFlowActivityDailySignAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.SignedDays != 0)
			{
				SignedDays = p1.SignedDays;
			}
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.RewardIndex != 0)
			{
				RewardIndex = p1.RewardIndex;
			}
			SignedReward_.Add(p1.SignedReward_);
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
				SignedDays = p1.ReadInt32();
				break;
			case 24u:
				InstanceId = p1.ReadUInt64();
				break;
			case 32u:
				RewardIndex = p1.ReadInt32();
				break;
			case 42u:
				SignedReward_.AddEntriesFrom(p1, _repeated_SignedReward_codec);
				break;
			}
		}
	}
}
