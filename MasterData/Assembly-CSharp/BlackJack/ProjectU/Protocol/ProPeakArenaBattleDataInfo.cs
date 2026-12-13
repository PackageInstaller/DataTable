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
	public ProPeakArenaBattleDataInfo(ProPeakArenaBattleDataInfo _1)
		: this()
	{
		CharDatas_ = _1.CharDatas_.Clone();
		ReportId_ = _1.ReportId_;
		SeasonId_ = _1.SeasonId_;
		IsWin_ = _1.IsWin_;
		IsPlayOff_ = _1.IsPlayOff_;
		MapId_ = _1.MapId_;
		OldGrade_ = _1.OldGrade_;
		TurnRound_ = _1.TurnRound_;
		AliveChars_ = _1.AliveChars_;
		ArenaInfo_ = ((_1.ArenaInfo_ != null) ? _1.ArenaInfo_.Clone() : null);
		MvpInfo_ = ((_1.MvpInfo_ != null) ? _1.MvpInfo_.Clone() : null);
		TeamCharInfos_ = _1.TeamCharInfos_.Clone();
		SideDetailInfos_ = _1.SideDetailInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleDataInfo Clone()
	{
		return new ProPeakArenaBattleDataInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaBattleDataInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBattleDataInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CharDatas_.Equals(_1.CharDatas_))
		{
			return false;
		}
		if (ReportId != _1.ReportId)
		{
			return false;
		}
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (IsPlayOff != _1.IsPlayOff)
		{
			return false;
		}
		if (MapId != _1.MapId)
		{
			return false;
		}
		if (OldGrade != _1.OldGrade)
		{
			return false;
		}
		if (TurnRound != _1.TurnRound)
		{
			return false;
		}
		if (AliveChars != _1.AliveChars)
		{
			return false;
		}
		if (!object.Equals(ArenaInfo, _1.ArenaInfo))
		{
			return false;
		}
		if (!object.Equals(MvpInfo, _1.MvpInfo))
		{
			return false;
		}
		if (!TeamCharInfos_.Equals(_1.TeamCharInfos_))
		{
			return false;
		}
		if (!SideDetailInfos_.Equals(_1.SideDetailInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		CharDatas_.WriteTo(_1, _repeated_CharDatas_codec);
		if (ReportId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(ReportId);
		}
		if (SeasonId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SeasonId);
		}
		if (IsWin)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsWin);
		}
		if (IsPlayOff)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsPlayOff);
		}
		if (MapId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(MapId);
		}
		if (OldGrade != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(OldGrade);
		}
		if (TurnRound != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(TurnRound);
		}
		if (AliveChars != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(AliveChars);
		}
		if (ArenaInfo_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(ArenaInfo);
		}
		if (MvpInfo_ != null)
		{
			_1.WriteRawTag(90);
			_1.WriteMessage(MvpInfo);
		}
		TeamCharInfos_.WriteTo(_1, _repeated_TeamCharInfos_codec);
		SideDetailInfos_.WriteTo(_1, _repeated_SideDetailInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProPeakArenaBattleDataInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		CharDatas_.Add(_1.CharDatas_);
		if (_1.ReportId != 0L)
		{
			ReportId = _1.ReportId;
		}
		if (_1.SeasonId != 0)
		{
			SeasonId = _1.SeasonId;
		}
		if (_1.IsWin)
		{
			IsWin = _1.IsWin;
		}
		if (_1.IsPlayOff)
		{
			IsPlayOff = _1.IsPlayOff;
		}
		if (_1.MapId != 0)
		{
			MapId = _1.MapId;
		}
		if (_1.OldGrade != 0)
		{
			OldGrade = _1.OldGrade;
		}
		if (_1.TurnRound != 0)
		{
			TurnRound = _1.TurnRound;
		}
		if (_1.AliveChars != 0)
		{
			AliveChars = _1.AliveChars;
		}
		if (_1.ArenaInfo_ != null)
		{
			if (ArenaInfo_ == null)
			{
				ArenaInfo_ = new ProPeakArenaInfo();
			}
			ArenaInfo.MergeFrom(_1.ArenaInfo);
		}
		if (_1.MvpInfo_ != null)
		{
			if (MvpInfo_ == null)
			{
				MvpInfo_ = new ProPeakArenaMvpInfo();
			}
			MvpInfo.MergeFrom(_1.MvpInfo);
		}
		TeamCharInfos_.Add(_1.TeamCharInfos_);
		SideDetailInfos_.Add(_1.SideDetailInfos_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				CharDatas_.AddEntriesFrom(_1, _repeated_CharDatas_codec);
				break;
			case 16u:
				ReportId = _1.ReadUInt64();
				break;
			case 24u:
				SeasonId = _1.ReadInt32();
				break;
			case 32u:
				IsWin = _1.ReadBool();
				break;
			case 40u:
				IsPlayOff = _1.ReadBool();
				break;
			case 48u:
				MapId = _1.ReadInt32();
				break;
			case 56u:
				OldGrade = _1.ReadInt32();
				break;
			case 64u:
				TurnRound = _1.ReadInt32();
				break;
			case 72u:
				AliveChars = _1.ReadInt32();
				break;
			case 82u:
				if (ArenaInfo_ == null)
				{
					ArenaInfo_ = new ProPeakArenaInfo();
				}
				_1.ReadMessage(ArenaInfo_);
				break;
			case 90u:
				if (MvpInfo_ == null)
				{
					MvpInfo_ = new ProPeakArenaMvpInfo();
				}
				_1.ReadMessage(MvpInfo_);
				break;
			case 98u:
				TeamCharInfos_.AddEntriesFrom(_1, _repeated_TeamCharInfos_codec);
				break;
			case 106u:
				SideDetailInfos_.AddEntriesFrom(_1, _repeated_SideDetailInfos_codec);
				break;
			}
		}
	}
}
