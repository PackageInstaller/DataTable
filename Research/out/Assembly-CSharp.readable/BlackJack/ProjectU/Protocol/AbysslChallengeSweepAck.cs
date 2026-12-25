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
	public AbysslChallengeSweepAck(AbysslChallengeSweepAck p1)
		: this()
	{
		Result_ = p1.Result_;
		LevelId_ = p1.LevelId_;
		SweepTimes_ = p1.SweepTimes_;
		TopDamageStageReward_ = p1.TopDamageStageReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeSweepAck Clone()
	{
		return new AbysslChallengeSweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbysslChallengeSweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeSweepAck p1)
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
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (SweepTimes != p1.SweepTimes)
		{
			return false;
		}
		if (!TopDamageStageReward_.Equals(p1.TopDamageStageReward_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelId);
		}
		if (SweepTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SweepTimes);
		}
		TopDamageStageReward_.WriteTo(p1, _repeated_TopDamageStageReward_codec);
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
	public void MergeFrom(AbysslChallengeSweepAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.SweepTimes != 0)
			{
				SweepTimes = p1.SweepTimes;
			}
			TopDamageStageReward_.Add(p1.TopDamageStageReward_);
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
				LevelId = p1.ReadInt32();
				break;
			case 24u:
				SweepTimes = p1.ReadInt32();
				break;
			case 34u:
				TopDamageStageReward_.AddEntriesFrom(p1, _repeated_TopDamageStageReward_codec);
				break;
			}
		}
	}
}
