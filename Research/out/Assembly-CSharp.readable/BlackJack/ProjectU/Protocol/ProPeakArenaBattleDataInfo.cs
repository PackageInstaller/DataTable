using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaBattleDataInfo : IMessage<ProPeakArenaBattleDataInfo>, IMessage, IEquatable<ProPeakArenaBattleDataInfo>, IDeepCloneable<ProPeakArenaBattleDataInfo>
{
	private static readonly MessageParser<ProPeakArenaBattleDataInfo> _parser = new MessageParser<ProPeakArenaBattleDataInfo>(() => new ProPeakArenaBattleDataInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharDatasFieldNumber = 1;

	private static readonly FieldCodec<ProPeakArenaBattleDateItemInfo> _repeated_CharDatas_codec = FieldCodec.ForMessage(10u, ProPeakArenaBattleDateItemInfo.Parser);

	private readonly RepeatedField<ProPeakArenaBattleDateItemInfo> CharDatas_ = new RepeatedField<ProPeakArenaBattleDateItemInfo>();

	public const int ReportIdFieldNumber = 2;

	private ulong ReportId_;

	public const int SeasonIdFieldNumber = 3;

	private int SeasonId_;

	public const int IsWinFieldNumber = 4;

	private bool IsWin_;

	public const int IsPlayOffFieldNumber = 5;

	private bool IsPlayOff_;

	public const int MapIdFieldNumber = 6;

	private int MapId_;

	public const int OldGradeFieldNumber = 7;

	private int OldGrade_;

	public const int TurnRoundFieldNumber = 8;

	private int TurnRound_;

	public const int AliveCharsFieldNumber = 9;

	private int AliveChars_;

	public const int ArenaInfoFieldNumber = 10;

	private ProPeakArenaInfo ArenaInfo_;

	public const int MvpInfoFieldNumber = 11;

	private ProPeakArenaMvpInfo MvpInfo_;

	public const int TeamCharInfosFieldNumber = 12;

	private static readonly FieldCodec<ProPeakArenaTeamCharInfo> _repeated_TeamCharInfos_codec = FieldCodec.ForMessage(98u, ProPeakArenaTeamCharInfo.Parser);

	private readonly RepeatedField<ProPeakArenaTeamCharInfo> TeamCharInfos_ = new RepeatedField<ProPeakArenaTeamCharInfo>();

	public const int SideDetailInfosFieldNumber = 13;

	private static readonly FieldCodec<ProPeakArenaSideDetailInfo> _repeated_SideDetailInfos_codec = FieldCodec.ForMessage(106u, ProPeakArenaSideDetailInfo.Parser);

	private readonly RepeatedField<ProPeakArenaSideDetailInfo> SideDetailInfos_ = new RepeatedField<ProPeakArenaSideDetailInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaBattleDataInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(82);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaBattleDateItemInfo> CharDatas => CharDatas_;

	[DebuggerNonUserCode]
	public ulong ReportId
	{
		get
		{
			return ReportId_;
		}
		set
		{
			ReportId_ = value;
		}
	}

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
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsPlayOff
	{
		get
		{
			return IsPlayOff_;
		}
		set
		{
			IsPlayOff_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OldGrade
	{
		get
		{
			return OldGrade_;
		}
		set
		{
			OldGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TurnRound
	{
		get
		{
			return TurnRound_;
		}
		set
		{
			TurnRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AliveChars
	{
		get
		{
			return AliveChars_;
		}
		set
		{
			AliveChars_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaInfo ArenaInfo
	{
		get
		{
			return ArenaInfo_;
		}
		set
		{
			ArenaInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaMvpInfo MvpInfo
	{
		get
		{
			return MvpInfo_;
		}
		set
		{
			MvpInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaTeamCharInfo> TeamCharInfos => TeamCharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaSideDetailInfo> SideDetailInfos => SideDetailInfos_;

	[DebuggerNonUserCode]
	public ProPeakArenaBattleDataInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleDataInfo(ProPeakArenaBattleDataInfo p1)
		: this()
	{
		CharDatas_ = p1.CharDatas_.Clone();
		ReportId_ = p1.ReportId_;
		SeasonId_ = p1.SeasonId_;
		IsWin_ = p1.IsWin_;
		IsPlayOff_ = p1.IsPlayOff_;
		MapId_ = p1.MapId_;
		OldGrade_ = p1.OldGrade_;
		TurnRound_ = p1.TurnRound_;
		AliveChars_ = p1.AliveChars_;
		ArenaInfo_ = ((p1.ArenaInfo_ != null) ? p1.ArenaInfo_.Clone() : null);
		MvpInfo_ = ((p1.MvpInfo_ != null) ? p1.MvpInfo_.Clone() : null);
		TeamCharInfos_ = p1.TeamCharInfos_.Clone();
		SideDetailInfos_ = p1.SideDetailInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleDataInfo Clone()
	{
		return new ProPeakArenaBattleDataInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaBattleDataInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBattleDataInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CharDatas_.Equals(p1.CharDatas_))
		{
			return false;
		}
		if (ReportId != p1.ReportId)
		{
			return false;
		}
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (IsPlayOff != p1.IsPlayOff)
		{
			return false;
		}
		if (MapId != p1.MapId)
		{
			return false;
		}
		if (OldGrade != p1.OldGrade)
		{
			return false;
		}
		if (TurnRound != p1.TurnRound)
		{
			return false;
		}
		if (AliveChars != p1.AliveChars)
		{
			return false;
		}
		if (!object.Equals(ArenaInfo, p1.ArenaInfo))
		{
			return false;
		}
		if (!object.Equals(MvpInfo, p1.MvpInfo))
		{
			return false;
		}
		if (!TeamCharInfos_.Equals(p1.TeamCharInfos_))
		{
			return false;
		}
		if (!SideDetailInfos_.Equals(p1.SideDetailInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CharDatas_.GetHashCode();
		if (ReportId != 0L)
		{
			num ^= ReportId.GetHashCode();
		}
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		if (IsPlayOff)
		{
			num ^= IsPlayOff.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (OldGrade != 0)
		{
			num ^= OldGrade.GetHashCode();
		}
		if (TurnRound != 0)
		{
			num ^= TurnRound.GetHashCode();
		}
		if (AliveChars != 0)
		{
			num ^= AliveChars.GetHashCode();
		}
		if (ArenaInfo_ != null)
		{
			num ^= ArenaInfo.GetHashCode();
		}
		if (MvpInfo_ != null)
		{
			num ^= MvpInfo.GetHashCode();
		}
		num ^= TeamCharInfos_.GetHashCode();
		num ^= SideDetailInfos_.GetHashCode();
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
		CharDatas_.WriteTo(p1, _repeated_CharDatas_codec);
		if (ReportId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(ReportId);
		}
		if (SeasonId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SeasonId);
		}
		if (IsWin)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsWin);
		}
		if (IsPlayOff)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsPlayOff);
		}
		if (MapId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MapId);
		}
		if (OldGrade != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(OldGrade);
		}
		if (TurnRound != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(TurnRound);
		}
		if (AliveChars != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(AliveChars);
		}
		if (ArenaInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(ArenaInfo);
		}
		if (MvpInfo_ != null)
		{
			p1.WriteRawTag(90);
			p1.WriteMessage(MvpInfo);
		}
		TeamCharInfos_.WriteTo(p1, _repeated_TeamCharInfos_codec);
		SideDetailInfos_.WriteTo(p1, _repeated_SideDetailInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CharDatas_.CalculateSize(_repeated_CharDatas_codec);
		if (ReportId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ReportId);
		}
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (IsWin)
		{
			num += 2;
		}
		if (IsPlayOff)
		{
			num += 2;
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (OldGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OldGrade);
		}
		if (TurnRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TurnRound);
		}
		if (AliveChars != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AliveChars);
		}
		if (ArenaInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ArenaInfo);
		}
		if (MvpInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MvpInfo);
		}
		num += TeamCharInfos_.CalculateSize(_repeated_TeamCharInfos_codec);
		num += SideDetailInfos_.CalculateSize(_repeated_SideDetailInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaBattleDataInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		CharDatas_.Add(p1.CharDatas_);
		if (p1.ReportId != 0L)
		{
			ReportId = p1.ReportId;
		}
		if (p1.SeasonId != 0)
		{
			SeasonId = p1.SeasonId;
		}
		if (p1.IsWin)
		{
			IsWin = p1.IsWin;
		}
		if (p1.IsPlayOff)
		{
			IsPlayOff = p1.IsPlayOff;
		}
		if (p1.MapId != 0)
		{
			MapId = p1.MapId;
		}
		if (p1.OldGrade != 0)
		{
			OldGrade = p1.OldGrade;
		}
		if (p1.TurnRound != 0)
		{
			TurnRound = p1.TurnRound;
		}
		if (p1.AliveChars != 0)
		{
			AliveChars = p1.AliveChars;
		}
		if (p1.ArenaInfo_ != null)
		{
			if (ArenaInfo_ == null)
			{
				ArenaInfo_ = new ProPeakArenaInfo();
			}
			ArenaInfo.MergeFrom(p1.ArenaInfo);
		}
		if (p1.MvpInfo_ != null)
		{
			if (MvpInfo_ == null)
			{
				MvpInfo_ = new ProPeakArenaMvpInfo();
			}
			MvpInfo.MergeFrom(p1.MvpInfo);
		}
		TeamCharInfos_.Add(p1.TeamCharInfos_);
		SideDetailInfos_.Add(p1.SideDetailInfos_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				CharDatas_.AddEntriesFrom(p1, _repeated_CharDatas_codec);
				break;
			case 16u:
				ReportId = p1.ReadUInt64();
				break;
			case 24u:
				SeasonId = p1.ReadInt32();
				break;
			case 32u:
				IsWin = p1.ReadBool();
				break;
			case 40u:
				IsPlayOff = p1.ReadBool();
				break;
			case 48u:
				MapId = p1.ReadInt32();
				break;
			case 56u:
				OldGrade = p1.ReadInt32();
				break;
			case 64u:
				TurnRound = p1.ReadInt32();
				break;
			case 72u:
				AliveChars = p1.ReadInt32();
				break;
			case 82u:
				if (ArenaInfo_ == null)
				{
					ArenaInfo_ = new ProPeakArenaInfo();
				}
				p1.ReadMessage(ArenaInfo_);
				break;
			case 90u:
				if (MvpInfo_ == null)
				{
					MvpInfo_ = new ProPeakArenaMvpInfo();
				}
				p1.ReadMessage(MvpInfo_);
				break;
			case 98u:
				TeamCharInfos_.AddEntriesFrom(p1, _repeated_TeamCharInfos_codec);
				break;
			case 106u:
				SideDetailInfos_.AddEntriesFrom(p1, _repeated_SideDetailInfos_codec);
				break;
			}
		}
	}
}
