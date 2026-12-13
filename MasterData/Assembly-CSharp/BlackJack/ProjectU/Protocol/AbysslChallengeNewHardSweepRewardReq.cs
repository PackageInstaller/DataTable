using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeNewHardSweepRewardReq : IMessage<AbysslChallengeNewHardSweepRewardReq>, IMessage, IEquatable<AbysslChallengeNewHardSweepRewardReq>, IDeepCloneable<AbysslChallengeNewHardSweepRewardReq>
{
	private static readonly MessageParser<AbysslChallengeNewHardSweepRewardReq> _parser = new MessageParser<AbysslChallengeNewHardSweepRewardReq>(() => new AbysslChallengeNewHardSweepRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int RoundFieldNumber = 1;

	private int Round_;

	public const int SweepNumFieldNumber = 2;

	private int SweepNum_;

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeNewHardSweepRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int SweepNum
	{
		get
		{
			return SweepNum_;
		}
		set
		{
			SweepNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardSweepRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardSweepRewardReq(AbysslChallengeNewHardSweepRewardReq _1)
		: this()
	{
		Round_ = _1.Round_;
		SweepNum_ = _1.SweepNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardSweepRewardReq Clone()
	{
		return new AbysslChallengeNewHardSweepRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeNewHardSweepRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeNewHardSweepRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (SweepNum != _1.SweepNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (SweepNum != 0)
		{
			num ^= SweepNum.GetHashCode();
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
		if (Round != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Round);
		}
		if (SweepNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SweepNum);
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
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (SweepNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeNewHardSweepRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			if (_1.SweepNum != 0)
			{
				SweepNum = _1.SweepNum;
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
				Round = _1.ReadInt32();
				break;
			case 16u:
				SweepNum = _1.ReadInt32();
				break;
			}
		}
	}
}
