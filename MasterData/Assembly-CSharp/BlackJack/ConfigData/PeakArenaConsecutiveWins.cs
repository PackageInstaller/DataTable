using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class PeakArenaConsecutiveWins : IMessage<PeakArenaConsecutiveWins>, IMessage, IEquatable<PeakArenaConsecutiveWins>, IDeepCloneable<PeakArenaConsecutiveWins>
{
	private static readonly MessageParser<PeakArenaConsecutiveWins> _parser = new MessageParser<PeakArenaConsecutiveWins>(() => new PeakArenaConsecutiveWins());

	private UnknownFieldSet _unknownFields;

	public const int ConsecutiveWinsFieldNumber = 1;

	private int ConsecutiveWins_;

	public const int ScoreBonusFieldNumber = 2;

	private int ScoreBonus_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaConsecutiveWins> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(162);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ConsecutiveWins
	{
		get
		{
			return ConsecutiveWins_;
		}
		set
		{
			ConsecutiveWins_ = value;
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
	public PeakArenaConsecutiveWins()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaConsecutiveWins(PeakArenaConsecutiveWins _1)
		: this()
	{
		ConsecutiveWins_ = _1.ConsecutiveWins_;
		ScoreBonus_ = _1.ScoreBonus_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaConsecutiveWins Clone()
	{
		return new PeakArenaConsecutiveWins(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaConsecutiveWins);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaConsecutiveWins _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ConsecutiveWins != _1.ConsecutiveWins)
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
		if (ConsecutiveWins != 0)
		{
			num ^= ConsecutiveWins.GetHashCode();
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
		if (ConsecutiveWins != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ConsecutiveWins);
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
		if (ConsecutiveWins != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsecutiveWins);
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
	public void MergeFrom(PeakArenaConsecutiveWins _1)
	{
		if (_1 != null)
		{
			if (_1.ConsecutiveWins != 0)
			{
				ConsecutiveWins = _1.ConsecutiveWins;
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
				ConsecutiveWins = _1.ReadInt32();
				break;
			case 16u:
				ScoreBonus = _1.ReadInt32();
				break;
			}
		}
	}
}
