using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaPlayerSeasonInfo : IMessage<ProPeakArenaPlayerSeasonInfo>, IMessage, IEquatable<ProPeakArenaPlayerSeasonInfo>, IDeepCloneable<ProPeakArenaPlayerSeasonInfo>
{
	private static readonly MessageParser<ProPeakArenaPlayerSeasonInfo> _parser = new MessageParser<ProPeakArenaPlayerSeasonInfo>(() => new ProPeakArenaPlayerSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharInfosFieldNumber = 1;

	private static readonly MapField<int, ProPeakArenaCharacterSeasonInfo>.Codec _map_CharInfos_codec = new MapField<int, ProPeakArenaCharacterSeasonInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProPeakArenaCharacterSeasonInfo.Parser), 10u);

	private readonly MapField<int, ProPeakArenaCharacterSeasonInfo> CharInfos_ = new MapField<int, ProPeakArenaCharacterSeasonInfo>();

	public const int MapInfosFieldNumber = 2;

	private static readonly MapField<int, ProPeakArenaBattleMapInfo>.Codec _map_MapInfos_codec = new MapField<int, ProPeakArenaBattleMapInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProPeakArenaBattleMapInfo.Parser), 18u);

	private readonly MapField<int, ProPeakArenaBattleMapInfo> MapInfos_ = new MapField<int, ProPeakArenaBattleMapInfo>();

	public const int SeasonIdFieldNumber = 3;

	private int SeasonId_;

	public const int GradeFieldNumber = 4;

	private int Grade_;

	public const int ScoreFieldNumber = 5;

	private int Score_;

	public const int WinsFieldNumber = 6;

	private int Wins_;

	public const int PlayOffRankFieldNumber = 7;

	private int PlayOffRank_;

	public const int WinStreakMaxFieldNumber = 8;

	private int WinStreakMax_;

	public const int WinStreaksFieldNumber = 9;

	private int WinStreaks_;

	public const int TotalBattlesFieldNumber = 10;

	private int TotalBattles_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaPlayerSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(72);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, ProPeakArenaCharacterSeasonInfo> CharInfos => CharInfos_;

	[DebuggerNonUserCode]
	public MapField<int, ProPeakArenaBattleMapInfo> MapInfos => MapInfos_;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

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
	public int PlayOffRank
	{
		get
		{
			return PlayOffRank_;
		}
		set
		{
			PlayOffRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinStreakMax
	{
		get
		{
			return WinStreakMax_;
		}
		set
		{
			WinStreakMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinStreaks
	{
		get
		{
			return WinStreaks_;
		}
		set
		{
			WinStreaks_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalBattles
	{
		get
		{
			return TotalBattles_;
		}
		set
		{
			TotalBattles_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayerSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayerSeasonInfo(ProPeakArenaPlayerSeasonInfo _1)
		: this()
	{
		CharInfos_ = _1.CharInfos_.Clone();
		MapInfos_ = _1.MapInfos_.Clone();
		SeasonId_ = _1.SeasonId_;
		Grade_ = _1.Grade_;
		Score_ = _1.Score_;
		Wins_ = _1.Wins_;
		PlayOffRank_ = _1.PlayOffRank_;
		WinStreakMax_ = _1.WinStreakMax_;
		WinStreaks_ = _1.WinStreaks_;
		TotalBattles_ = _1.TotalBattles_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayerSeasonInfo Clone()
	{
		return new ProPeakArenaPlayerSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaPlayerSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPlayerSeasonInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CharInfos.Equals(_1.CharInfos))
		{
			return false;
		}
		if (!MapInfos.Equals(_1.MapInfos))
		{
			return false;
		}
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (Wins != _1.Wins)
		{
			return false;
		}
		if (PlayOffRank != _1.PlayOffRank)
		{
			return false;
		}
		if (WinStreakMax != _1.WinStreakMax)
		{
			return false;
		}
		if (WinStreaks != _1.WinStreaks)
		{
			return false;
		}
		if (TotalBattles != _1.TotalBattles)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CharInfos.GetHashCode();
		num ^= MapInfos.GetHashCode();
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Wins != 0)
		{
			num ^= Wins.GetHashCode();
		}
		if (PlayOffRank != 0)
		{
			num ^= PlayOffRank.GetHashCode();
		}
		if (WinStreakMax != 0)
		{
			num ^= WinStreakMax.GetHashCode();
		}
		if (WinStreaks != 0)
		{
			num ^= WinStreaks.GetHashCode();
		}
		if (TotalBattles != 0)
		{
			num ^= TotalBattles.GetHashCode();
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
		CharInfos_.WriteTo(_1, _map_CharInfos_codec);
		MapInfos_.WriteTo(_1, _map_MapInfos_codec);
		if (SeasonId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SeasonId);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Grade);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Score);
		}
		if (Wins != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Wins);
		}
		if (PlayOffRank != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(PlayOffRank);
		}
		if (WinStreakMax != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(WinStreakMax);
		}
		if (WinStreaks != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(WinStreaks);
		}
		if (TotalBattles != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(TotalBattles);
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
		num += CharInfos_.CalculateSize(_map_CharInfos_codec);
		num += MapInfos_.CalculateSize(_map_MapInfos_codec);
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Wins != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Wins);
		}
		if (PlayOffRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayOffRank);
		}
		if (WinStreakMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinStreakMax);
		}
		if (WinStreaks != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinStreaks);
		}
		if (TotalBattles != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalBattles);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaPlayerSeasonInfo _1)
	{
		if (_1 != null)
		{
			CharInfos_.Add(_1.CharInfos_);
			MapInfos_.Add(_1.MapInfos_);
			if (_1.SeasonId != 0)
			{
				SeasonId = _1.SeasonId;
			}
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.Wins != 0)
			{
				Wins = _1.Wins;
			}
			if (_1.PlayOffRank != 0)
			{
				PlayOffRank = _1.PlayOffRank;
			}
			if (_1.WinStreakMax != 0)
			{
				WinStreakMax = _1.WinStreakMax;
			}
			if (_1.WinStreaks != 0)
			{
				WinStreaks = _1.WinStreaks;
			}
			if (_1.TotalBattles != 0)
			{
				TotalBattles = _1.TotalBattles;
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
			case 10u:
				CharInfos_.AddEntriesFrom(_1, _map_CharInfos_codec);
				break;
			case 18u:
				MapInfos_.AddEntriesFrom(_1, _map_MapInfos_codec);
				break;
			case 24u:
				SeasonId = _1.ReadInt32();
				break;
			case 32u:
				Grade = _1.ReadInt32();
				break;
			case 40u:
				Score = _1.ReadInt32();
				break;
			case 48u:
				Wins = _1.ReadInt32();
				break;
			case 56u:
				PlayOffRank = _1.ReadInt32();
				break;
			case 64u:
				WinStreakMax = _1.ReadInt32();
				break;
			case 72u:
				WinStreaks = _1.ReadInt32();
				break;
			case 80u:
				TotalBattles = _1.ReadInt32();
				break;
			}
		}
	}
}
