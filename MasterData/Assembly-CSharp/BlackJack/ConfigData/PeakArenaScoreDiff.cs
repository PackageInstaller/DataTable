using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class PeakArenaScoreDiff : IMessage<PeakArenaScoreDiff>, IMessage, IEquatable<PeakArenaScoreDiff>, IDeepCloneable<PeakArenaScoreDiff>
{
	private static readonly MessageParser<PeakArenaScoreDiff> _parser = new MessageParser<PeakArenaScoreDiff>(() => new PeakArenaScoreDiff());

	private UnknownFieldSet _unknownFields;

	public const int ScoreDiffFieldNumber = 1;

	private int ScoreDiff_;

	public const int ScoreBonusFieldNumber = 2;

	private int ScoreBonus_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaScoreDiff> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(167);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ScoreDiff
	{
		get
		{
			return ScoreDiff_;
		}
		set
		{
			ScoreDiff_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScoreBonus
	{
		get
		{
			return ScoreBonus_;
		}
		set
		{
			ScoreBonus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaScoreDiff()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaScoreDiff(PeakArenaScoreDiff p1)
		: this()
	{
		ScoreDiff_ = p1.ScoreDiff_;
		ScoreBonus_ = p1.ScoreBonus_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaScoreDiff Clone()
	{
		return new PeakArenaScoreDiff(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaScoreDiff);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaScoreDiff p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ScoreDiff != p1.ScoreDiff)
		{
			return false;
		}
		if (ScoreBonus != p1.ScoreBonus)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ScoreDiff != 0)
		{
			num ^= ScoreDiff.GetHashCode();
		}
		if (ScoreBonus != 0)
		{
			num ^= ScoreBonus.GetHashCode();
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
		if (ScoreDiff != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ScoreDiff);
		}
		if (ScoreBonus != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ScoreBonus);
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
		if (ScoreDiff != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreDiff);
		}
		if (ScoreBonus != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreBonus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaScoreDiff p1)
	{
		if (p1 != null)
		{
			if (p1.ScoreDiff != 0)
			{
				ScoreDiff = p1.ScoreDiff;
			}
			if (p1.ScoreBonus != 0)
			{
				ScoreBonus = p1.ScoreBonus;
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
				ScoreDiff = p1.ReadInt32();
				break;
			case 16u:
				ScoreBonus = p1.ReadInt32();
				break;
			}
		}
	}
}
