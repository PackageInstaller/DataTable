using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeSweepAck : IMessage<AbysslChallengeSweepAck>, IMessage, IEquatable<AbysslChallengeSweepAck>, IDeepCloneable<AbysslChallengeSweepAck>
{
	private static readonly MessageParser<AbysslChallengeSweepAck> _parser = new MessageParser<AbysslChallengeSweepAck>(() => new AbysslChallengeSweepAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int SweepTimesFieldNumber = 3;

	private int SweepTimes_;

	public const int TopDamageStageRewardFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_TopDamageStageReward_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> TopDamageStageReward_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeSweepAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepTimes
	{
		get
		{
			return SweepTimes_;
		}
		set
		{
			SweepTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> TopDamageStageReward => TopDamageStageReward_;

	[DebuggerNonUserCode]
	public AbysslChallengeSweepAck()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeSweepAck(AbysslChallengeSweepAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelId_ = _1.LevelId_;
		SweepTimes_ = _1.SweepTimes_;
		TopDamageStageReward_ = _1.TopDamageStageReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeSweepAck Clone()
	{
		return new AbysslChallengeSweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeSweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeSweepAck _1)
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
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (SweepTimes != _1.SweepTimes)
		{
			return false;
		}
		if (!TopDamageStageReward_.Equals(_1.TopDamageStageReward_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (SweepTimes != 0)
		{
			num ^= SweepTimes.GetHashCode();
		}
		num ^= TopDamageStageReward_.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		if (SweepTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SweepTimes);
		}
		TopDamageStageReward_.WriteTo(_1, _repeated_TopDamageStageReward_codec);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (SweepTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepTimes);
		}
		num += TopDamageStageReward_.CalculateSize(_repeated_TopDamageStageReward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeSweepAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.SweepTimes != 0)
			{
				SweepTimes = _1.SweepTimes;
			}
			TopDamageStageReward_.Add(_1.TopDamageStageReward_);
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
				LevelId = _1.ReadInt32();
				break;
			case 24u:
				SweepTimes = _1.ReadInt32();
				break;
			case 34u:
				TopDamageStageReward_.AddEntriesFrom(_1, _repeated_TopDamageStageReward_codec);
				break;
			}
		}
	}
}
