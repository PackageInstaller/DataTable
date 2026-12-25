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
	public PeakArenaDataSectionNtf(PeakArenaDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		PeakArenaPlayerData_ = ((p1.PeakArenaPlayerData_ != null) ? p1.PeakArenaPlayerData_.Clone() : null);
		PeakArenaSeaonData_ = ((p1.PeakArenaSeaonData_ != null) ? p1.PeakArenaSeaonData_.Clone() : null);
		PeakArenaReports_ = p1.PeakArenaReports_.Clone();
		PeakArenaInfos_ = p1.PeakArenaInfos_.Clone();
		SelectedPeakArenaIndex_ = p1.SelectedPeakArenaIndex_;
		PeakArenaHisInfos_ = p1.PeakArenaHisInfos_.Clone();
		CharTotalInfos_ = p1.CharTotalInfos_.Clone();
		AchieveInfo_ = ((p1.AchieveInfo_ != null) ? p1.AchieveInfo_.Clone() : null);
		PVPLobbyInfo_ = ((p1.PVPLobbyInfo_ != null) ? p1.PVPLobbyInfo_.Clone() : null);
		PVPLobbyReports_ = p1.PVPLobbyReports_.Clone();
		SelectedPVPLobbyIndex_ = p1.SelectedPVPLobbyIndex_;
		NextPVPBattleReportIndex_ = p1.NextPVPBattleReportIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaDataSectionNtf Clone()
	{
		return new PeakArenaDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!object.Equals(PeakArenaPlayerData, p1.PeakArenaPlayerData))
		{
			return false;
		}
		if (!object.Equals(PeakArenaSeaonData, p1.PeakArenaSeaonData))
		{
			return false;
		}
		if (!PeakArenaReports_.Equals(p1.PeakArenaReports_))
		{
			return false;
		}
		if (!PeakArenaInfos_.Equals(p1.PeakArenaInfos_))
		{
			return false;
		}
		if (SelectedPeakArenaIndex != p1.SelectedPeakArenaIndex)
		{
			return false;
		}
		if (!PeakArenaHisInfos_.Equals(p1.PeakArenaHisInfos_))
		{
			return false;
		}
		if (!CharTotalInfos_.Equals(p1.CharTotalInfos_))
		{
			return false;
		}
		if (!object.Equals(AchieveInfo, p1.AchieveInfo))
		{
			return false;
		}
		if (!object.Equals(PVPLobbyInfo, p1.PVPLobbyInfo))
		{
			return false;
		}
		if (!PVPLobbyReports_.Equals(p1.PVPLobbyReports_))
		{
			return false;
		}
		if (SelectedPVPLobbyIndex != p1.SelectedPVPLobbyIndex)
		{
			return false;
		}
		if (NextPVPBattleReportIndex != p1.NextPVPBattleReportIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (PeakArenaPlayerData_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(PeakArenaPlayerData);
		}
		if (PeakArenaSeaonData_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(PeakArenaSeaonData);
		}
		PeakArenaReports_.WriteTo(p1, _repeated_PeakArenaReports_codec);
		PeakArenaInfos_.WriteTo(p1, _repeated_PeakArenaInfos_codec);
		if (SelectedPeakArenaIndex != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SelectedPeakArenaIndex);
		}
		PeakArenaHisInfos_.WriteTo(p1, _repeated_PeakArenaHisInfos_codec);
		CharTotalInfos_.WriteTo(p1, _repeated_CharTotalInfos_codec);
		if (AchieveInfo_ != null)
		{
			p1.WriteRawTag(74);
			p1.WriteMessage(AchieveInfo);
		}
		if (PVPLobbyInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(PVPLobbyInfo);
		}
		PVPLobbyReports_.WriteTo(p1, _repeated_PVPLobbyReports_codec);
		if (SelectedPVPLobbyIndex != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(SelectedPVPLobbyIndex);
		}
		if (NextPVPBattleReportIndex != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(NextPVPBattleReportIndex);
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
	public void MergeFrom(PeakArenaDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.PeakArenaPlayerData_ != null)
		{
			if (PeakArenaPlayerData_ == null)
			{
				PeakArenaPlayerData_ = new ProPeakArenaPlayerInfo();
			}
			PeakArenaPlayerData.MergeFrom(p1.PeakArenaPlayerData);
		}
		if (p1.PeakArenaSeaonData_ != null)
		{
			if (PeakArenaSeaonData_ == null)
			{
				PeakArenaSeaonData_ = new ProPeakArenaSeasonInfo();
			}
			PeakArenaSeaonData.MergeFrom(p1.PeakArenaSeaonData);
		}
		PeakArenaReports_.Add(p1.PeakArenaReports_);
		PeakArenaInfos_.Add(p1.PeakArenaInfos_);
		if (p1.SelectedPeakArenaIndex != 0)
		{
			SelectedPeakArenaIndex = p1.SelectedPeakArenaIndex;
		}
		PeakArenaHisInfos_.Add(p1.PeakArenaHisInfos_);
		CharTotalInfos_.Add(p1.CharTotalInfos_);
		if (p1.AchieveInfo_ != null)
		{
			if (AchieveInfo_ == null)
			{
				AchieveInfo_ = new ProPeakArenaAchieveInfo();
			}
			AchieveInfo.MergeFrom(p1.AchieveInfo);
		}
		if (p1.PVPLobbyInfo_ != null)
		{
			if (PVPLobbyInfo_ == null)
			{
				PVPLobbyInfo_ = new ProGSPVPLobbyInfo();
			}
			PVPLobbyInfo.MergeFrom(p1.PVPLobbyInfo);
		}
		PVPLobbyReports_.Add(p1.PVPLobbyReports_);
		if (p1.SelectedPVPLobbyIndex != 0)
		{
			SelectedPVPLobbyIndex = p1.SelectedPVPLobbyIndex;
		}
		if (p1.NextPVPBattleReportIndex != 0)
		{
			NextPVPBattleReportIndex = p1.NextPVPBattleReportIndex;
		}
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
			case 8u:
				Version = p1.ReadUInt32();
				break;
			case 18u:
				if (PeakArenaPlayerData_ == null)
				{
					PeakArenaPlayerData_ = new ProPeakArenaPlayerInfo();
				}
				p1.ReadMessage(PeakArenaPlayerData_);
				break;
			case 26u:
				if (PeakArenaSeaonData_ == null)
				{
					PeakArenaSeaonData_ = new ProPeakArenaSeasonInfo();
				}
				p1.ReadMessage(PeakArenaSeaonData_);
				break;
			case 34u:
				PeakArenaReports_.AddEntriesFrom(p1, _repeated_PeakArenaReports_codec);
				break;
			case 42u:
				PeakArenaInfos_.AddEntriesFrom(p1, _repeated_PeakArenaInfos_codec);
				break;
			case 48u:
				SelectedPeakArenaIndex = p1.ReadInt32();
				break;
			case 58u:
				PeakArenaHisInfos_.AddEntriesFrom(p1, _repeated_PeakArenaHisInfos_codec);
				break;
			case 66u:
				CharTotalInfos_.AddEntriesFrom(p1, _repeated_CharTotalInfos_codec);
				break;
			case 74u:
				if (AchieveInfo_ == null)
				{
					AchieveInfo_ = new ProPeakArenaAchieveInfo();
				}
				p1.ReadMessage(AchieveInfo_);
				break;
			case 82u:
				if (PVPLobbyInfo_ == null)
				{
					PVPLobbyInfo_ = new ProGSPVPLobbyInfo();
				}
				p1.ReadMessage(PVPLobbyInfo_);
				break;
			case 90u:
				PVPLobbyReports_.AddEntriesFrom(p1, _repeated_PVPLobbyReports_codec);
				break;
			case 96u:
				SelectedPVPLobbyIndex = p1.ReadInt32();
				break;
			case 104u:
				NextPVPBattleReportIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
