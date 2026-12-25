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
	public ProCliqueChallengeScoreInfoSummary(ProCliqueChallengeScoreInfoSummary p1)
		: this()
	{
		LastPassLevelId_ = p1.LastPassLevelId_;
		AccumulateRoundCount_ = p1.AccumulateRoundCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeScoreInfoSummary Clone()
	{
		return new ProCliqueChallengeScoreInfoSummary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCliqueChallengeScoreInfoSummary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeScoreInfoSummary p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LastPassLevelId != p1.LastPassLevelId)
		{
			return false;
		}
		if (AccumulateRoundCount != p1.AccumulateRoundCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (LastPassLevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LastPassLevelId);
		}
		if (AccumulateRoundCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(AccumulateRoundCount);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProCliqueChallengeScoreInfoSummary p1)
	{
		if (p1 != null)
		{
			if (p1.LastPassLevelId != 0)
			{
				LastPassLevelId = p1.LastPassLevelId;
			}
			if (p1.AccumulateRoundCount != 0)
			{
				AccumulateRoundCount = p1.AccumulateRoundCount;
			}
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
				LastPassLevelId = p1.ReadInt32();
				break;
			case 16u:
				AccumulateRoundCount = p1.ReadInt32();
				break;
			}
		}
	}
}
