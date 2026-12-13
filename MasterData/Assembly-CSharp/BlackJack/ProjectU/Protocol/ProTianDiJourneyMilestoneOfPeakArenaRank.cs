using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyMilestoneOfPeakArenaRank : IMessage<ProTianDiJourneyMilestoneOfPeakArenaRank>, IMessage, IEquatable<ProTianDiJourneyMilestoneOfPeakArenaRank>, IDeepCloneable<ProTianDiJourneyMilestoneOfPeakArenaRank>
{
	private static readonly MessageParser<ProTianDiJourneyMilestoneOfPeakArenaRank> _parser = new MessageParser<ProTianDiJourneyMilestoneOfPeakArenaRank>(() => new ProTianDiJourneyMilestoneOfPeakArenaRank());

	private UnknownFieldSet _unknownFields;

	public const int GradeFieldNumber = 1;

	private int Grade_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyMilestoneOfPeakArenaRank> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfPeakArenaRank()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfPeakArenaRank(ProTianDiJourneyMilestoneOfPeakArenaRank _1)
		: this()
	{
		Grade_ = _1.Grade_;
		Score_ = _1.Score_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneOfPeakArenaRank Clone()
	{
		return new ProTianDiJourneyMilestoneOfPeakArenaRank(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiJourneyMilestoneOfPeakArenaRank);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneOfPeakArenaRank _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (Grade != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Grade);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Score);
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
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyMilestoneOfPeakArenaRank _1)
	{
		if (_1 != null)
		{
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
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
				Grade = _1.ReadInt32();
				break;
			case 16u:
				Score = _1.ReadInt32();
				break;
			}
		}
	}
}
