using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattleInfoDataSectionNtf : IMessage<BattleInfoDataSectionNtf>, IMessage, IEquatable<BattleInfoDataSectionNtf>, IDeepCloneable<BattleInfoDataSectionNtf>
{
	private static readonly MessageParser<BattleInfoDataSectionNtf> _parser = new MessageParser<BattleInfoDataSectionNtf>(() => new BattleInfoDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int BattleProcessInfoFieldNumber = 2;

	private ProBattleProcessInfo BattleProcessInfo_;

	public const int CompletedAchievementIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CompletedAchievementIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CompletedAchievementIds_ = new RepeatedField<int>();

	public const int GainedTreasureBoxIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_GainedTreasureBoxIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> GainedTreasureBoxIds_ = new RepeatedField<int>();

	public const int FormationArchiveInfoFieldNumber = 5;

	private static readonly FieldCodec<ProBattleFormationArchiveInfo> _repeated_FormationArchiveInfo_codec = FieldCodec.ForMessage(42u, ProBattleFormationArchiveInfo.Parser);

	private readonly RepeatedField<ProBattleFormationArchiveInfo> FormationArchiveInfo_ = new RepeatedField<ProBattleFormationArchiveInfo>();

	public const int ArenaBattleStatusFieldNumber = 6;

	private int ArenaBattleStatus_;

	public const int ArenaBattleIdFieldNumber = 7;

	private int ArenaBattleId_;

	public const int ArenaBattleRandomSeedFieldNumber = 8;

	private int ArenaBattleRandomSeed_;

	public const int BattleRoomIdFieldNumber = 9;

	private ulong BattleRoomId_;

	public const int GameSessionIdFieldNumber = 10;

	private ulong GameSessionId_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleInfoDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(4);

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
	public ProBattleProcessInfo BattleProcessInfo
	{
		get
		{
			return BattleProcessInfo_;
		}
		set
		{
			BattleProcessInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedAchievementIds => CompletedAchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GainedTreasureBoxIds => GainedTreasureBoxIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBattleFormationArchiveInfo> FormationArchiveInfo => FormationArchiveInfo_;

	[DebuggerNonUserCode]
	public int ArenaBattleStatus
	{
		get
		{
			return ArenaBattleStatus_;
		}
		set
		{
			ArenaBattleStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaBattleId
	{
		get
		{
			return ArenaBattleId_;
		}
		set
		{
			ArenaBattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaBattleRandomSeed
	{
		get
		{
			return ArenaBattleRandomSeed_;
		}
		set
		{
			ArenaBattleRandomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong BattleRoomId
	{
		get
		{
			return BattleRoomId_;
		}
		set
		{
			BattleRoomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong GameSessionId
	{
		get
		{
			return GameSessionId_;
		}
		set
		{
			GameSessionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleInfoDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public BattleInfoDataSectionNtf(BattleInfoDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		BattleProcessInfo_ = ((p1.BattleProcessInfo_ != null) ? p1.BattleProcessInfo_.Clone() : null);
		CompletedAchievementIds_ = p1.CompletedAchievementIds_.Clone();
		GainedTreasureBoxIds_ = p1.GainedTreasureBoxIds_.Clone();
		FormationArchiveInfo_ = p1.FormationArchiveInfo_.Clone();
		ArenaBattleStatus_ = p1.ArenaBattleStatus_;
		ArenaBattleId_ = p1.ArenaBattleId_;
		ArenaBattleRandomSeed_ = p1.ArenaBattleRandomSeed_;
		BattleRoomId_ = p1.BattleRoomId_;
		GameSessionId_ = p1.GameSessionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleInfoDataSectionNtf Clone()
	{
		return new BattleInfoDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleInfoDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleInfoDataSectionNtf p1)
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
		if (!object.Equals(BattleProcessInfo, p1.BattleProcessInfo))
		{
			return false;
		}
		if (!CompletedAchievementIds_.Equals(p1.CompletedAchievementIds_))
		{
			return false;
		}
		if (!GainedTreasureBoxIds_.Equals(p1.GainedTreasureBoxIds_))
		{
			return false;
		}
		if (!FormationArchiveInfo_.Equals(p1.FormationArchiveInfo_))
		{
			return false;
		}
		if (ArenaBattleStatus != p1.ArenaBattleStatus)
		{
			return false;
		}
		if (ArenaBattleId != p1.ArenaBattleId)
		{
			return false;
		}
		if (ArenaBattleRandomSeed != p1.ArenaBattleRandomSeed)
		{
			return false;
		}
		if (BattleRoomId != p1.BattleRoomId)
		{
			return false;
		}
		if (GameSessionId != p1.GameSessionId)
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
		if (BattleProcessInfo_ != null)
		{
			num ^= BattleProcessInfo.GetHashCode();
		}
		num ^= CompletedAchievementIds_.GetHashCode();
		num ^= GainedTreasureBoxIds_.GetHashCode();
		num ^= FormationArchiveInfo_.GetHashCode();
		if (ArenaBattleStatus != 0)
		{
			num ^= ArenaBattleStatus.GetHashCode();
		}
		if (ArenaBattleId != 0)
		{
			num ^= ArenaBattleId.GetHashCode();
		}
		if (ArenaBattleRandomSeed != 0)
		{
			num ^= ArenaBattleRandomSeed.GetHashCode();
		}
		if (BattleRoomId != 0L)
		{
			num ^= BattleRoomId.GetHashCode();
		}
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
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
		if (BattleProcessInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(BattleProcessInfo);
		}
		CompletedAchievementIds_.WriteTo(p1, _repeated_CompletedAchievementIds_codec);
		GainedTreasureBoxIds_.WriteTo(p1, _repeated_GainedTreasureBoxIds_codec);
		FormationArchiveInfo_.WriteTo(p1, _repeated_FormationArchiveInfo_codec);
		if (ArenaBattleStatus != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ArenaBattleStatus);
		}
		if (ArenaBattleId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ArenaBattleId);
		}
		if (ArenaBattleRandomSeed != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ArenaBattleRandomSeed);
		}
		if (BattleRoomId != 0L)
		{
			p1.WriteRawTag(72);
			p1.WriteUInt64(BattleRoomId);
		}
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(80);
			p1.WriteUInt64(GameSessionId);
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
		if (BattleProcessInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleProcessInfo);
		}
		num += CompletedAchievementIds_.CalculateSize(_repeated_CompletedAchievementIds_codec);
		num += GainedTreasureBoxIds_.CalculateSize(_repeated_GainedTreasureBoxIds_codec);
		num += FormationArchiveInfo_.CalculateSize(_repeated_FormationArchiveInfo_codec);
		if (ArenaBattleStatus != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaBattleStatus);
		}
		if (ArenaBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaBattleId);
		}
		if (ArenaBattleRandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaBattleRandomSeed);
		}
		if (BattleRoomId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BattleRoomId);
		}
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleInfoDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.BattleProcessInfo_ != null)
		{
			if (BattleProcessInfo_ == null)
			{
				BattleProcessInfo_ = new ProBattleProcessInfo();
			}
			BattleProcessInfo.MergeFrom(p1.BattleProcessInfo);
		}
		CompletedAchievementIds_.Add(p1.CompletedAchievementIds_);
		GainedTreasureBoxIds_.Add(p1.GainedTreasureBoxIds_);
		FormationArchiveInfo_.Add(p1.FormationArchiveInfo_);
		if (p1.ArenaBattleStatus != 0)
		{
			ArenaBattleStatus = p1.ArenaBattleStatus;
		}
		if (p1.ArenaBattleId != 0)
		{
			ArenaBattleId = p1.ArenaBattleId;
		}
		if (p1.ArenaBattleRandomSeed != 0)
		{
			ArenaBattleRandomSeed = p1.ArenaBattleRandomSeed;
		}
		if (p1.BattleRoomId != 0L)
		{
			BattleRoomId = p1.BattleRoomId;
		}
		if (p1.GameSessionId != 0L)
		{
			GameSessionId = p1.GameSessionId;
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
				if (BattleProcessInfo_ == null)
				{
					BattleProcessInfo_ = new ProBattleProcessInfo();
				}
				p1.ReadMessage(BattleProcessInfo_);
				break;
			case 24u:
			case 26u:
				CompletedAchievementIds_.AddEntriesFrom(p1, _repeated_CompletedAchievementIds_codec);
				break;
			case 32u:
			case 34u:
				GainedTreasureBoxIds_.AddEntriesFrom(p1, _repeated_GainedTreasureBoxIds_codec);
				break;
			case 42u:
				FormationArchiveInfo_.AddEntriesFrom(p1, _repeated_FormationArchiveInfo_codec);
				break;
			case 48u:
				ArenaBattleStatus = p1.ReadInt32();
				break;
			case 56u:
				ArenaBattleId = p1.ReadInt32();
				break;
			case 64u:
				ArenaBattleRandomSeed = p1.ReadInt32();
				break;
			case 72u:
				BattleRoomId = p1.ReadUInt64();
				break;
			case 80u:
				GameSessionId = p1.ReadUInt64();
				break;
			}
		}
	}
}
