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
	public BattleInfoDataSectionNtf(BattleInfoDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		BattleProcessInfo_ = ((_1.BattleProcessInfo_ != null) ? _1.BattleProcessInfo_.Clone() : null);
		CompletedAchievementIds_ = _1.CompletedAchievementIds_.Clone();
		GainedTreasureBoxIds_ = _1.GainedTreasureBoxIds_.Clone();
		FormationArchiveInfo_ = _1.FormationArchiveInfo_.Clone();
		ArenaBattleStatus_ = _1.ArenaBattleStatus_;
		ArenaBattleId_ = _1.ArenaBattleId_;
		ArenaBattleRandomSeed_ = _1.ArenaBattleRandomSeed_;
		BattleRoomId_ = _1.BattleRoomId_;
		GameSessionId_ = _1.GameSessionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleInfoDataSectionNtf Clone()
	{
		return new BattleInfoDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleInfoDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleInfoDataSectionNtf _1)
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
		if (!object.Equals(BattleProcessInfo, _1.BattleProcessInfo))
		{
			return false;
		}
		if (!CompletedAchievementIds_.Equals(_1.CompletedAchievementIds_))
		{
			return false;
		}
		if (!GainedTreasureBoxIds_.Equals(_1.GainedTreasureBoxIds_))
		{
			return false;
		}
		if (!FormationArchiveInfo_.Equals(_1.FormationArchiveInfo_))
		{
			return false;
		}
		if (ArenaBattleStatus != _1.ArenaBattleStatus)
		{
			return false;
		}
		if (ArenaBattleId != _1.ArenaBattleId)
		{
			return false;
		}
		if (ArenaBattleRandomSeed != _1.ArenaBattleRandomSeed)
		{
			return false;
		}
		if (BattleRoomId != _1.BattleRoomId)
		{
			return false;
		}
		if (GameSessionId != _1.GameSessionId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (BattleProcessInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(BattleProcessInfo);
		}
		CompletedAchievementIds_.WriteTo(_1, _repeated_CompletedAchievementIds_codec);
		GainedTreasureBoxIds_.WriteTo(_1, _repeated_GainedTreasureBoxIds_codec);
		FormationArchiveInfo_.WriteTo(_1, _repeated_FormationArchiveInfo_codec);
		if (ArenaBattleStatus != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ArenaBattleStatus);
		}
		if (ArenaBattleId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ArenaBattleId);
		}
		if (ArenaBattleRandomSeed != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ArenaBattleRandomSeed);
		}
		if (BattleRoomId != 0L)
		{
			_1.WriteRawTag(72);
			_1.WriteUInt64(BattleRoomId);
		}
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(80);
			_1.WriteUInt64(GameSessionId);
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
	public void MergeFrom(BattleInfoDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.BattleProcessInfo_ != null)
		{
			if (BattleProcessInfo_ == null)
			{
				BattleProcessInfo_ = new ProBattleProcessInfo();
			}
			BattleProcessInfo.MergeFrom(_1.BattleProcessInfo);
		}
		CompletedAchievementIds_.Add(_1.CompletedAchievementIds_);
		GainedTreasureBoxIds_.Add(_1.GainedTreasureBoxIds_);
		FormationArchiveInfo_.Add(_1.FormationArchiveInfo_);
		if (_1.ArenaBattleStatus != 0)
		{
			ArenaBattleStatus = _1.ArenaBattleStatus;
		}
		if (_1.ArenaBattleId != 0)
		{
			ArenaBattleId = _1.ArenaBattleId;
		}
		if (_1.ArenaBattleRandomSeed != 0)
		{
			ArenaBattleRandomSeed = _1.ArenaBattleRandomSeed;
		}
		if (_1.BattleRoomId != 0L)
		{
			BattleRoomId = _1.BattleRoomId;
		}
		if (_1.GameSessionId != 0L)
		{
			GameSessionId = _1.GameSessionId;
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
				if (BattleProcessInfo_ == null)
				{
					BattleProcessInfo_ = new ProBattleProcessInfo();
				}
				_1.ReadMessage(BattleProcessInfo_);
				break;
			case 24u:
			case 26u:
				CompletedAchievementIds_.AddEntriesFrom(_1, _repeated_CompletedAchievementIds_codec);
				break;
			case 32u:
			case 34u:
				GainedTreasureBoxIds_.AddEntriesFrom(_1, _repeated_GainedTreasureBoxIds_codec);
				break;
			case 42u:
				FormationArchiveInfo_.AddEntriesFrom(_1, _repeated_FormationArchiveInfo_codec);
				break;
			case 48u:
				ArenaBattleStatus = _1.ReadInt32();
				break;
			case 56u:
				ArenaBattleId = _1.ReadInt32();
				break;
			case 64u:
				ArenaBattleRandomSeed = _1.ReadInt32();
				break;
			case 72u:
				BattleRoomId = _1.ReadUInt64();
				break;
			case 80u:
				GameSessionId = _1.ReadUInt64();
				break;
			}
		}
	}
}
