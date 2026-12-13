using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaMatchStats : IMessage<ProPeakArenaMatchStats>, IMessage, IEquatable<ProPeakArenaMatchStats>, IDeepCloneable<ProPeakArenaMatchStats>
{
	private static readonly MessageParser<ProPeakArenaMatchStats> _parser = new MessageParser<ProPeakArenaMatchStats>(() => new ProPeakArenaMatchStats());

	private UnknownFieldSet _unknownFields;

	public const int MatchesFieldNumber = 1;

	private int Matches_;

	public const int WinsFieldNumber = 2;

	private int Wins_;

	public const int ConsecutiveWinsFieldNumber = 3;

	private int ConsecutiveWins_;

	public const int RecentMatchResultsFieldNumber = 4;

	private static readonly FieldCodec<bool> _repeated_RecentMatchResults_codec = FieldCodec.ForBool(34u);

	private readonly RepeatedField<bool> RecentMatchResults_ = new RepeatedField<bool>();

	public const int IgnorePlayersFieldNumber = 5;

	private static readonly FieldCodec<string> _repeated_IgnorePlayers_codec = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> IgnorePlayers_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaMatchStats> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Matches
	{
		get
		{
			return Matches_;
		}
		set
		{
			Matches_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Wins
	{
		get
		{
			return Wins_;
		}
		set
		{
			Wins_ = value;
		}
	}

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
	public RepeatedField<bool> RecentMatchResults => RecentMatchResults_;

	[DebuggerNonUserCode]
	public RepeatedField<string> IgnorePlayers => IgnorePlayers_;

	[DebuggerNonUserCode]
	public ProPeakArenaMatchStats()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaMatchStats(ProPeakArenaMatchStats _1)
		: this()
	{
		Matches_ = _1.Matches_;
		Wins_ = _1.Wins_;
		ConsecutiveWins_ = _1.ConsecutiveWins_;
		RecentMatchResults_ = _1.RecentMatchResults_.Clone();
		IgnorePlayers_ = _1.IgnorePlayers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaMatchStats Clone()
	{
		return new ProPeakArenaMatchStats(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaMatchStats);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaMatchStats _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Matches != _1.Matches)
		{
			return false;
		}
		if (Wins != _1.Wins)
		{
			return false;
		}
		if (ConsecutiveWins != _1.ConsecutiveWins)
		{
			return false;
		}
		if (!RecentMatchResults_.Equals(_1.RecentMatchResults_))
		{
			return false;
		}
		if (!IgnorePlayers_.Equals(_1.IgnorePlayers_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Matches != 0)
		{
			num ^= Matches.GetHashCode();
		}
		if (Wins != 0)
		{
			num ^= Wins.GetHashCode();
		}
		if (ConsecutiveWins != 0)
		{
			num ^= ConsecutiveWins.GetHashCode();
		}
		num ^= RecentMatchResults_.GetHashCode();
		num ^= IgnorePlayers_.GetHashCode();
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
		if (Matches != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Matches);
		}
		if (Wins != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Wins);
		}
		if (ConsecutiveWins != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ConsecutiveWins);
		}
		RecentMatchResults_.WriteTo(_1, _repeated_RecentMatchResults_codec);
		IgnorePlayers_.WriteTo(_1, _repeated_IgnorePlayers_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Matches != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Matches);
		}
		if (Wins != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Wins);
		}
		if (ConsecutiveWins != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsecutiveWins);
		}
		num += RecentMatchResults_.CalculateSize(_repeated_RecentMatchResults_codec);
		num += IgnorePlayers_.CalculateSize(_repeated_IgnorePlayers_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaMatchStats _1)
	{
		if (_1 != null)
		{
			if (_1.Matches != 0)
			{
				Matches = _1.Matches;
			}
			if (_1.Wins != 0)
			{
				Wins = _1.Wins;
			}
			if (_1.ConsecutiveWins != 0)
			{
				ConsecutiveWins = _1.ConsecutiveWins;
			}
			RecentMatchResults_.Add(_1.RecentMatchResults_);
			IgnorePlayers_.Add(_1.IgnorePlayers_);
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
				Matches = _1.ReadInt32();
				break;
			case 16u:
				Wins = _1.ReadInt32();
				break;
			case 24u:
				ConsecutiveWins = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				RecentMatchResults_.AddEntriesFrom(_1, _repeated_RecentMatchResults_codec);
				break;
			case 42u:
				IgnorePlayers_.AddEntriesFrom(_1, _repeated_IgnorePlayers_codec);
				break;
			}
		}
	}
}
