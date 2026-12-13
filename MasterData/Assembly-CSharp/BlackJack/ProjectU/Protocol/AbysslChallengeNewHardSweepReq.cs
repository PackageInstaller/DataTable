using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeNewHardSweepReq : IMessage<AbysslChallengeNewHardSweepReq>, IMessage, IEquatable<AbysslChallengeNewHardSweepReq>, IDeepCloneable<AbysslChallengeNewHardSweepReq>
{
	private static readonly MessageParser<AbysslChallengeNewHardSweepReq> _parser = new MessageParser<AbysslChallengeNewHardSweepReq>(() => new AbysslChallengeNewHardSweepReq());

	private UnknownFieldSet _unknownFields;

	public const int RoundFieldNumber = 1;

	private int Round_;

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeNewHardSweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(16);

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
	public AbysslChallengeNewHardSweepReq()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardSweepReq(AbysslChallengeNewHardSweepReq _1)
		: this()
	{
		Round_ = _1.Round_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardSweepReq Clone()
	{
		return new AbysslChallengeNewHardSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeNewHardSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeNewHardSweepReq _1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeNewHardSweepReq _1)
	{
		if (_1 != null)
		{
			if (_1.Round != 0)
			{
				Round = _1.Round;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Round = _1.ReadInt32();
			}
		}
	}
}
