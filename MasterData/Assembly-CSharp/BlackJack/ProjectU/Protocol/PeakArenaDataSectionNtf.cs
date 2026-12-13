using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaDataSectionNtf : IMessage<PeakArenaDataSectionNtf>, IMessage, IEquatable<PeakArenaDataSectionNtf>, IDeepCloneable<PeakArenaDataSectionNtf>
{
	private static readonly MessageParser<PeakArenaDataSectionNtf> _parser = new MessageParser<PeakArenaDataSectionNtf>(() => new PeakArenaDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int PeakArenaPlayerDataFieldNumber = 2;

	private ProPeakArenaPlayerInfo PeakArenaPlayerData_;

	public const int PeakArenaSeaonDataFieldNumber = 3;

	private ProPeakArenaSeasonInfo PeakArenaSeaonData_;

	public const int PeakArenaReportsFieldNumber = 4;

	private static readonly FieldCodec<ProPeakArenaBattleReportInfo> _repeated_PeakArenaReports_codec = FieldCodec.ForMessage(34u, ProPeakArenaBattleReportInfo.Parser);

	private readonly RepeatedField<ProPeakArenaBattleReportInfo> PeakArenaReports_ = new RepeatedField<ProPeakArenaBattleReportInfo>();

	public const int PeakArenaInfosFieldNumber = 5;

	private static readonly FieldCodec<ProPeakArenaInfo> _repeated_PeakArenaInfos_codec = FieldCodec.ForMessage(42u, ProPeakArenaInfo.Parser);

	private readonly RepeatedField<ProPeakArenaInfo> PeakArenaInfos_ = new RepeatedField<ProPeakArenaInfo>();

	public const int SelectedPeakArenaIndexFieldNumber = 6;

	private int SelectedPeakArenaIndex_;

	public const int PeakArenaHisInfosFieldNumber = 7;

	private static readonly FieldCodec<ProPeakArenaPlayerSeasonInfo> _repeated_PeakArenaHisInfos_codec = FieldCodec.ForMessage(58u, ProPeakArenaPlayerSeasonInfo.Parser);

	private readonly RepeatedField<ProPeakArenaPlayerSeasonInfo> PeakArenaHisInfos_ = new RepeatedField<ProPeakArenaPlayerSeasonInfo>();

	public const int CharTotalInfosFieldNumber = 8;

	private static readonly FieldCodec<ProPeakArenaCharacterTotalInfo> _repeated_CharTotalInfos_codec = FieldCodec.ForMessage(66u, ProPeakArenaCharacterTotalInfo.Parser);

	private readonly RepeatedField<ProPeakArenaCharacterTotalInfo> CharTotalInfos_ = new RepeatedField<ProPeakArenaCharacterTotalInfo>();

	public const int AchieveInfoFieldNumber = 9;

	private ProPeakArenaAchieveInfo AchieveInfo_;

	public const int PVPLobbyInfoFieldNumber = 10;

	private ProGSPVPLobbyInfo PVPLobbyInfo_;

	public const int PVPLobbyReportsFieldNumber = 11;

	private static readonly FieldCodec<ProPVPLobbyBattleReportInfo> _repeated_PVPLobbyReports_codec = FieldCodec.ForMessage(90u, ProPVPLobbyBattleReportInfo.Parser);

	private readonly RepeatedField<ProPVPLobbyBattleReportInfo> PVPLobbyReports_ = new RepeatedField<ProPVPLobbyBattleReportInfo>();

	public const int SelectedPVPLobbyIndexFieldNumber = 12;

	private int SelectedPVPLobbyIndex_;

	public const int NextPVPBattleReportIndexFieldNumber = 13;

	private int NextPVPBattleReportIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayerInfo PeakArenaPlayerData
	{
		get
		{
			return PeakArenaPlayerData_;
		}
		set
		{
			PeakArenaPlayerData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSeasonInfo PeakArenaSeaonData
	{
		get
		{
			return PeakArenaSeaonData_;
		}
		set
		{
			PeakArenaSeaonData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaBattleReportInfo> PeakArenaReports => PeakArenaReports_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaInfo> PeakArenaInfos => PeakArenaInfos_;

	[DebuggerNonUserCode]
	public int SelectedPeakArenaIndex
	{
		get
		{
			return SelectedPeakArenaIndex_;
		}
		set
		{
			SelectedPeakArenaIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaPlayerSeasonInfo> PeakArenaHisInfos => PeakArenaHisInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaCharacterTotalInfo> CharTotalInfos => CharTotalInfos_;

	[DebuggerNonUserCode]
	public ProPeakArenaAchieveInfo AchieveInfo
	{
		get
		{
			return AchieveInfo_;
		}
		set
		{
			AchieveInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGSPVPLobbyInfo PVPLobbyInfo
	{
		get
		{
			return PVPLobbyInfo_;
		}
		set
		{
			PVPLobbyInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPVPLobbyBattleReportInfo> PVPLobbyReports => PVPLobbyReports_;

	[DebuggerNonUserCode]
	public int SelectedPVPLobbyIndex
	{
		get
		{
			return SelectedPVPLobbyIndex_;
		}
		set
		{
			SelectedPVPLobbyIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NextPVPBattleReportIndex
	{
		get
		{
			return NextPVPBattleReportIndex_;
		}
		set
		{
			NextPVPBattleReportIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaDataSectionNtf(PeakArenaDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		PeakArenaPlayerData_ = ((_1.PeakArenaPlayerData_ != null) ? _1.PeakArenaPlayerData_.Clone() : null);
		PeakArenaSeaonData_ = ((_1.PeakArenaSeaonData_ != null) ? _1.PeakArenaSeaonData_.Clone() : null);
		PeakArenaReports_ = _1.PeakArenaReports_.Clone();
		PeakArenaInfos_ = _1.PeakArenaInfos_.Clone();
		SelectedPeakArenaIndex_ = _1.SelectedPeakArenaIndex_;
		PeakArenaHisInfos_ = _1.PeakArenaHisInfos_.Clone();
		CharTotalInfos_ = _1.CharTotalInfos_.Clone();
		AchieveInfo_ = ((_1.AchieveInfo_ != null) ? _1.AchieveInfo_.Clone() : null);
		PVPLobbyInfo_ = ((_1.PVPLobbyInfo_ != null) ? _1.PVPLobbyInfo_.Clone() : null);
		PVPLobbyReports_ = _1.PVPLobbyReports_.Clone();
		SelectedPVPLobbyIndex_ = _1.SelectedPVPLobbyIndex_;
		NextPVPBattleReportIndex_ = _1.NextPVPBattleReportIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaDataSectionNtf Clone()
	{
		return new PeakArenaDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!object.Equals(PeakArenaPlayerData, _1.PeakArenaPlayerData))
		{
			return false;
		}
		if (!object.Equals(PeakArenaSeaonData, _1.PeakArenaSeaonData))
		{
			return false;
		}
		if (!PeakArenaReports_.Equals(_1.PeakArenaReports_))
		{
			return false;
		}
		if (!PeakArenaInfos_.Equals(_1.PeakArenaInfos_))
		{
			return false;
		}
		if (SelectedPeakArenaIndex != _1.SelectedPeakArenaIndex)
		{
			return false;
		}
		if (!PeakArenaHisInfos_.Equals(_1.PeakArenaHisInfos_))
		{
			return false;
		}
		if (!CharTotalInfos_.Equals(_1.CharTotalInfos_))
		{
			return false;
		}
		if (!object.Equals(AchieveInfo, _1.AchieveInfo))
		{
			return false;
		}
		if (!object.Equals(PVPLobbyInfo, _1.PVPLobbyInfo))
		{
			return false;
		}
		if (!PVPLobbyReports_.Equals(_1.PVPLobbyReports_))
		{
			return false;
		}
		if (SelectedPVPLobbyIndex != _1.SelectedPVPLobbyIndex)
		{
			return false;
		}
		if (NextPVPBattleReportIndex != _1.NextPVPBattleReportIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (PeakArenaPlayerData_ != null)
		{
			num ^= PeakArenaPlayerData.GetHashCode();
		}
		if (PeakArenaSeaonData_ != null)
		{
			num ^= PeakArenaSeaonData.GetHashCode();
		}
		num ^= PeakArenaReports_.GetHashCode();
		num ^= PeakArenaInfos_.GetHashCode();
		if (SelectedPeakArenaIndex != 0)
		{
			num ^= SelectedPeakArenaIndex.GetHashCode();
		}
		num ^= PeakArenaHisInfos_.GetHashCode();
		num ^= CharTotalInfos_.GetHashCode();
		if (AchieveInfo_ != null)
		{
			num ^= AchieveInfo.GetHashCode();
		}
		if (PVPLobbyInfo_ != null)
		{
			num ^= PVPLobbyInfo.GetHashCode();
		}
		num ^= PVPLobbyReports_.GetHashCode();
		if (SelectedPVPLobbyIndex != 0)
		{
			num ^= SelectedPVPLobbyIndex.GetHashCode();
		}
		if (NextPVPBattleReportIndex != 0)
		{
			num ^= NextPVPBattleReportIndex.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (PeakArenaPlayerData_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(PeakArenaPlayerData);
		}
		if (PeakArenaSeaonData_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(PeakArenaSeaonData);
		}
		PeakArenaReports_.WriteTo(_1, _repeated_PeakArenaReports_codec);
		PeakArenaInfos_.WriteTo(_1, _repeated_PeakArenaInfos_codec);
		if (SelectedPeakArenaIndex != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SelectedPeakArenaIndex);
		}
		PeakArenaHisInfos_.WriteTo(_1, _repeated_PeakArenaHisInfos_codec);
		CharTotalInfos_.WriteTo(_1, _repeated_CharTotalInfos_codec);
		if (AchieveInfo_ != null)
		{
			_1.WriteRawTag(74);
			_1.WriteMessage(AchieveInfo);
		}
		if (PVPLobbyInfo_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(PVPLobbyInfo);
		}
		PVPLobbyReports_.WriteTo(_1, _repeated_PVPLobbyReports_codec);
		if (SelectedPVPLobbyIndex != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(SelectedPVPLobbyIndex);
		}
		if (NextPVPBattleReportIndex != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(NextPVPBattleReportIndex);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (PeakArenaPlayerData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PeakArenaPlayerData);
		}
		if (PeakArenaSeaonData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PeakArenaSeaonData);
		}
		num += PeakArenaReports_.CalculateSize(_repeated_PeakArenaReports_codec);
		num += PeakArenaInfos_.CalculateSize(_repeated_PeakArenaInfos_codec);
		if (SelectedPeakArenaIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedPeakArenaIndex);
		}
		num += PeakArenaHisInfos_.CalculateSize(_repeated_PeakArenaHisInfos_codec);
		num += CharTotalInfos_.CalculateSize(_repeated_CharTotalInfos_codec);
		if (AchieveInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AchieveInfo);
		}
		if (PVPLobbyInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PVPLobbyInfo);
		}
		num += PVPLobbyReports_.CalculateSize(_repeated_PVPLobbyReports_codec);
		if (SelectedPVPLobbyIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedPVPLobbyIndex);
		}
		if (NextPVPBattleReportIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextPVPBattleReportIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.PeakArenaPlayerData_ != null)
		{
			if (PeakArenaPlayerData_ == null)
			{
				PeakArenaPlayerData_ = new ProPeakArenaPlayerInfo();
			}
			PeakArenaPlayerData.MergeFrom(_1.PeakArenaPlayerData);
		}
		if (_1.PeakArenaSeaonData_ != null)
		{
			if (PeakArenaSeaonData_ == null)
			{
				PeakArenaSeaonData_ = new ProPeakArenaSeasonInfo();
			}
			PeakArenaSeaonData.MergeFrom(_1.PeakArenaSeaonData);
		}
		PeakArenaReports_.Add(_1.PeakArenaReports_);
		PeakArenaInfos_.Add(_1.PeakArenaInfos_);
		if (_1.SelectedPeakArenaIndex != 0)
		{
			SelectedPeakArenaIndex = _1.SelectedPeakArenaIndex;
		}
		PeakArenaHisInfos_.Add(_1.PeakArenaHisInfos_);
		CharTotalInfos_.Add(_1.CharTotalInfos_);
		if (_1.AchieveInfo_ != null)
		{
			if (AchieveInfo_ == null)
			{
				AchieveInfo_ = new ProPeakArenaAchieveInfo();
			}
			AchieveInfo.MergeFrom(_1.AchieveInfo);
		}
		if (_1.PVPLobbyInfo_ != null)
		{
			if (PVPLobbyInfo_ == null)
			{
				PVPLobbyInfo_ = new ProGSPVPLobbyInfo();
			}
			PVPLobbyInfo.MergeFrom(_1.PVPLobbyInfo);
		}
		PVPLobbyReports_.Add(_1.PVPLobbyReports_);
		if (_1.SelectedPVPLobbyIndex != 0)
		{
			SelectedPVPLobbyIndex = _1.SelectedPVPLobbyIndex;
		}
		if (_1.NextPVPBattleReportIndex != 0)
		{
			NextPVPBattleReportIndex = _1.NextPVPBattleReportIndex;
		}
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
			case 8u:
				Version = _1.ReadUInt32();
				break;
			case 18u:
				if (PeakArenaPlayerData_ == null)
				{
					PeakArenaPlayerData_ = new ProPeakArenaPlayerInfo();
				}
				_1.ReadMessage(PeakArenaPlayerData_);
				break;
			case 26u:
				if (PeakArenaSeaonData_ == null)
				{
					PeakArenaSeaonData_ = new ProPeakArenaSeasonInfo();
				}
				_1.ReadMessage(PeakArenaSeaonData_);
				break;
			case 34u:
				PeakArenaReports_.AddEntriesFrom(_1, _repeated_PeakArenaReports_codec);
				break;
			case 42u:
				PeakArenaInfos_.AddEntriesFrom(_1, _repeated_PeakArenaInfos_codec);
				break;
			case 48u:
				SelectedPeakArenaIndex = _1.ReadInt32();
				break;
			case 58u:
				PeakArenaHisInfos_.AddEntriesFrom(_1, _repeated_PeakArenaHisInfos_codec);
				break;
			case 66u:
				CharTotalInfos_.AddEntriesFrom(_1, _repeated_CharTotalInfos_codec);
				break;
			case 74u:
				if (AchieveInfo_ == null)
				{
					AchieveInfo_ = new ProPeakArenaAchieveInfo();
				}
				_1.ReadMessage(AchieveInfo_);
				break;
			case 82u:
				if (PVPLobbyInfo_ == null)
				{
					PVPLobbyInfo_ = new ProGSPVPLobbyInfo();
				}
				_1.ReadMessage(PVPLobbyInfo_);
				break;
			case 90u:
				PVPLobbyReports_.AddEntriesFrom(_1, _repeated_PVPLobbyReports_codec);
				break;
			case 96u:
				SelectedPVPLobbyIndex = _1.ReadInt32();
				break;
			case 104u:
				NextPVPBattleReportIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
