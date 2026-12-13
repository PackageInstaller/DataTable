using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeNewHardSweepAck : IMessage<AbysslChallengeNewHardSweepAck>, IMessage, IEquatable<AbysslChallengeNewHardSweepAck>, IDeepCloneable<AbysslChallengeNewHardSweepAck>
{
	private static readonly MessageParser<AbysslChallengeNewHardSweepAck> _parser = new MessageParser<AbysslChallengeNewHardSweepAck>(() => new AbysslChallengeNewHardSweepAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RoundFieldNumber = 2;

	private int Round_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int MCRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_MCRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> MCRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeNewHardSweepAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(17);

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
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> MCRewards => MCRewards_;

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardSweepAck()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardSweepAck(AbysslChallengeNewHardSweepAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Round_ = _1.Round_;
		Rewards_ = _1.Rewards_.Clone();
		MCRewards_ = _1.MCRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardSweepAck Clone()
	{
		return new AbysslChallengeNewHardSweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeNewHardSweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeNewHardSweepAck _1)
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
		if (Round != _1.Round)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (!MCRewards_.Equals(_1.MCRewards_))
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
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		num ^= MCRewards_.GetHashCode();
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
		if (Round != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Round);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		MCRewards_.WriteTo(_1, _repeated_MCRewards_codec);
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
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += MCRewards_.CalculateSize(_repeated_MCRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeNewHardSweepAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			Rewards_.Add(_1.Rewards_);
			MCRewards_.Add(_1.MCRewards_);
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
				Round = _1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 34u:
				MCRewards_.AddEntriesFrom(_1, _repeated_MCRewards_codec);
				break;
			}
		}
	}
}
