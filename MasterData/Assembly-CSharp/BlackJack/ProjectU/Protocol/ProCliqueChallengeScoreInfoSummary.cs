using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCliqueChallengeScoreInfoSummary : IMessage<ProCliqueChallengeScoreInfoSummary>, IMessage, IEquatable<ProCliqueChallengeScoreInfoSummary>, IDeepCloneable<ProCliqueChallengeScoreInfoSummary>
{
	private static readonly MessageParser<ProCliqueChallengeScoreInfoSummary> _parser = new MessageParser<ProCliqueChallengeScoreInfoSummary>(() => new ProCliqueChallengeScoreInfoSummary());

	private UnknownFieldSet _unknownFields;

	public const int LastPassLevelIdFieldNumber = 1;

	private int LastPassLevelId_;

	public const int AccumulateRoundCountFieldNumber = 2;

	private int AccumulateRoundCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCliqueChallengeScoreInfoSummary> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(306);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LastPassLevelId
	{
		get
		{
			return LastPassLevelId_;
		}
		set
		{
			LastPassLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AccumulateRoundCount
	{
		get
		{
			return AccumulateRoundCount_;
		}
		set
		{
			AccumulateRoundCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeScoreInfoSummary()
	{
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeScoreInfoSummary(ProCliqueChallengeScoreInfoSummary _1)
		: this()
	{
		LastPassLevelId_ = _1.LastPassLevelId_;
		AccumulateRoundCount_ = _1.AccumulateRoundCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeScoreInfoSummary Clone()
	{
		return new ProCliqueChallengeScoreInfoSummary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCliqueChallengeScoreInfoSummary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeScoreInfoSummary _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LastPassLevelId != _1.LastPassLevelId)
		{
			return false;
		}
		if (AccumulateRoundCount != _1.AccumulateRoundCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LastPassLevelId != 0)
		{
			num ^= LastPassLevelId.GetHashCode();
		}
		if (AccumulateRoundCount != 0)
		{
			num ^= AccumulateRoundCount.GetHashCode();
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
		if (LastPassLevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LastPassLevelId);
		}
		if (AccumulateRoundCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(AccumulateRoundCount);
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
		if (LastPassLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastPassLevelId);
		}
		if (AccumulateRoundCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccumulateRoundCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCliqueChallengeScoreInfoSummary _1)
	{
		if (_1 != null)
		{
			if (_1.LastPassLevelId != 0)
			{
				LastPassLevelId = _1.LastPassLevelId;
			}
			if (_1.AccumulateRoundCount != 0)
			{
				AccumulateRoundCount = _1.AccumulateRoundCount;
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
				LastPassLevelId = _1.ReadInt32();
				break;
			case 16u:
				AccumulateRoundCount = _1.ReadInt32();
				break;
			}
		}
	}
}
