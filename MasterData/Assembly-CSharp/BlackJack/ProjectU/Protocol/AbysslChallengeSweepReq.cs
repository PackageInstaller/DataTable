using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeSweepReq : IMessage<AbysslChallengeSweepReq>, IMessage, IEquatable<AbysslChallengeSweepReq>, IDeepCloneable<AbysslChallengeSweepReq>
{
	private static readonly MessageParser<AbysslChallengeSweepReq> _parser = new MessageParser<AbysslChallengeSweepReq>(() => new AbysslChallengeSweepReq());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int SweepTimesFieldNumber = 2;

	private int SweepTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeSweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public AbysslChallengeSweepReq()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeSweepReq(AbysslChallengeSweepReq _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		SweepTimes_ = _1.SweepTimes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeSweepReq Clone()
	{
		return new AbysslChallengeSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeSweepReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (SweepTimes != _1.SweepTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (SweepTimes != 0)
		{
			num ^= SweepTimes.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		if (SweepTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SweepTimes);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (SweepTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeSweepReq _1)
	{
		if (_1 != null)
		{
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.SweepTimes != 0)
			{
				SweepTimes = _1.SweepTimes;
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
				LevelId = _1.ReadInt32();
				break;
			case 16u:
				SweepTimes = _1.ReadInt32();
				break;
			}
		}
	}
}
