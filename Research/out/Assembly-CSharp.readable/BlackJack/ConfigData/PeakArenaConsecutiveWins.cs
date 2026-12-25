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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(165);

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
	public PeakArenaConsecutiveWins(PeakArenaConsecutiveWins p1)
		: this()
	{
		ConsecutiveWins_ = p1.ConsecutiveWins_;
		ScoreBonus_ = p1.ScoreBonus_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaConsecutiveWins Clone()
	{
		return new PeakArenaConsecutiveWins(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaConsecutiveWins);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaConsecutiveWins p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ConsecutiveWins != p1.ConsecutiveWins)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ConsecutiveWins != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ConsecutiveWins);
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
	public void MergeFrom(PeakArenaConsecutiveWins p1)
	{
		if (p1 != null)
		{
			if (p1.ConsecutiveWins != 0)
			{
				ConsecutiveWins = p1.ConsecutiveWins;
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
				ConsecutiveWins = p1.ReadInt32();
				break;
			case 16u:
				ScoreBonus = p1.ReadInt32();
				break;
			}
		}
	}
}
