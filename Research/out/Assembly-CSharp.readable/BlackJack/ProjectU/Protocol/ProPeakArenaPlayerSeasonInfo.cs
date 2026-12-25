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
	public ProPeakArenaPlayerSeasonInfo(ProPeakArenaPlayerSeasonInfo p1)
		: this()
	{
		CharInfos_ = p1.CharInfos_.Clone();
		MapInfos_ = p1.MapInfos_.Clone();
		SeasonId_ = p1.SeasonId_;
		Grade_ = p1.Grade_;
		Score_ = p1.Score_;
		Wins_ = p1.Wins_;
		PlayOffRank_ = p1.PlayOffRank_;
		WinStreakMax_ = p1.WinStreakMax_;
		WinStreaks_ = p1.WinStreaks_;
		TotalBattles_ = p1.TotalBattles_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayerSeasonInfo Clone()
	{
		return new ProPeakArenaPlayerSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaPlayerSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPlayerSeasonInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CharInfos.Equals(p1.CharInfos))
		{
			return false;
		}
		if (!MapInfos.Equals(p1.MapInfos))
		{
			return false;
		}
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (Wins != p1.Wins)
		{
			return false;
		}
		if (PlayOffRank != p1.PlayOffRank)
		{
			return false;
		}
		if (WinStreakMax != p1.WinStreakMax)
		{
			return false;
		}
		if (WinStreaks != p1.WinStreaks)
		{
			return false;
		}
		if (TotalBattles != p1.TotalBattles)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		CharInfos_.WriteTo(p1, _map_CharInfos_codec);
		MapInfos_.WriteTo(p1, _map_MapInfos_codec);
		if (SeasonId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SeasonId);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Grade);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Score);
		}
		if (Wins != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Wins);
		}
		if (PlayOffRank != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(PlayOffRank);
		}
		if (WinStreakMax != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(WinStreakMax);
		}
		if (WinStreaks != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(WinStreaks);
		}
		if (TotalBattles != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(TotalBattles);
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
	public void MergeFrom(ProPeakArenaPlayerSeasonInfo p1)
	{
		if (p1 != null)
		{
			CharInfos_.Add(p1.CharInfos_);
			MapInfos_.Add(p1.MapInfos_);
			if (p1.SeasonId != 0)
			{
				SeasonId = p1.SeasonId;
			}
			if (p1.Grade != 0)
			{
				Grade = p1.Grade;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.Wins != 0)
			{
				Wins = p1.Wins;
			}
			if (p1.PlayOffRank != 0)
			{
				PlayOffRank = p1.PlayOffRank;
			}
			if (p1.WinStreakMax != 0)
			{
				WinStreakMax = p1.WinStreakMax;
			}
			if (p1.WinStreaks != 0)
			{
				WinStreaks = p1.WinStreaks;
			}
			if (p1.TotalBattles != 0)
			{
				TotalBattles = p1.TotalBattles;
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
			case 10u:
				CharInfos_.AddEntriesFrom(p1, _map_CharInfos_codec);
				break;
			case 18u:
				MapInfos_.AddEntriesFrom(p1, _map_MapInfos_codec);
				break;
			case 24u:
				SeasonId = p1.ReadInt32();
				break;
			case 32u:
				Grade = p1.ReadInt32();
				break;
			case 40u:
				Score = p1.ReadInt32();
				break;
			case 48u:
				Wins = p1.ReadInt32();
				break;
			case 56u:
				PlayOffRank = p1.ReadInt32();
				break;
			case 64u:
				WinStreakMax = p1.ReadInt32();
				break;
			case 72u:
				WinStreaks = p1.ReadInt32();
				break;
			case 80u:
				TotalBattles = p1.ReadInt32();
				break;
			}
		}
	}
}
