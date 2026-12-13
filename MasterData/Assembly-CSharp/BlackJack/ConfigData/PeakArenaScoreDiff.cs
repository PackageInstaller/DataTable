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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(164);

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
	public PeakArenaScoreDiff(PeakArenaScoreDiff _1)
		: this()
	{
		ScoreDiff_ = _1.ScoreDiff_;
		ScoreBonus_ = _1.ScoreBonus_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaScoreDiff Clone()
	{
		return new PeakArenaScoreDiff(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaScoreDiff);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaScoreDiff _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ScoreDiff != _1.ScoreDiff)
		{
			return false;
		}
		if (ScoreBonus != _1.ScoreBonus)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ScoreDiff != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ScoreDiff);
		}
		if (ScoreBonus != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ScoreBonus);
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
	public void MergeFrom(PeakArenaScoreDiff _1)
	{
		if (_1 != null)
		{
			if (_1.ScoreDiff != 0)
			{
				ScoreDiff = _1.ScoreDiff;
			}
			if (_1.ScoreBonus != 0)
			{
				ScoreBonus = _1.ScoreBonus;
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
				ScoreDiff = _1.ReadInt32();
				break;
			case 16u:
				ScoreBonus = _1.ReadInt32();
				break;
			}
		}
	}
}
