using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaVictoryPointsRewardGainAck : IMessage<ArenaVictoryPointsRewardGainAck>, IMessage, IEquatable<ArenaVictoryPointsRewardGainAck>, IDeepCloneable<ArenaVictoryPointsRewardGainAck>
{
	private static readonly MessageParser<ArenaVictoryPointsRewardGainAck> _parser = new MessageParser<ArenaVictoryPointsRewardGainAck>(() => new ArenaVictoryPointsRewardGainAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RewardIndexFieldNumber = 2;

	private int RewardIndex_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ArenaVictoryPointsRewardGainAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(14);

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public ArenaVictoryPointsRewardGainAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaVictoryPointsRewardGainAck(ArenaVictoryPointsRewardGainAck _1)
		: this()
	{
		Result_ = _1.Result_;
		RewardIndex_ = _1.RewardIndex_;
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaVictoryPointsRewardGainAck Clone()
	{
		return new ArenaVictoryPointsRewardGainAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaVictoryPointsRewardGainAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaVictoryPointsRewardGainAck _1)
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
		if (RewardIndex != _1.RewardIndex)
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
		if (RewardIndex != 0)
		{
			num ^= RewardIndex.GetHashCode();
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
		if (RewardIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RewardIndex);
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
		if (RewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIndex);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaVictoryPointsRewardGainAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.RewardIndex != 0)
			{
				RewardIndex = _1.RewardIndex;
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
				RewardIndex = _1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
