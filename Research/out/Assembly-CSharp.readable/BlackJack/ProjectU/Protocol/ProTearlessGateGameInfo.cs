using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateGameInfo : IMessage<ProTearlessGateGameInfo>, IMessage, IEquatable<ProTearlessGateGameInfo>, IDeepCloneable<ProTearlessGateGameInfo>
{
	private static readonly MessageParser<ProTearlessGateGameInfo> _parser = new MessageParser<ProTearlessGateGameInfo>(() => new ProTearlessGateGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int GameConfIdFieldNumber = 1;

	private int GameConfId_;

	public const int CurLevelIndexFieldNumber = 2;

	private int CurLevelIndex_;

	public const int LevelInfosFieldNumber = 3;

	private static readonly FieldCodec<ProTearlessGateLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(26u, ProTearlessGateLevelInfo.Parser);

	private readonly RepeatedField<ProTearlessGateLevelInfo> LevelInfos_ = new RepeatedField<ProTearlessGateLevelInfo>();

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int TotalLevelFieldNumber = 5;

	private int TotalLevel_;

	public const int FatigueValueFieldNumber = 6;

	private int FatigueValue_;

	public const int MaxFatigueValueFieldNumber = 7;

	private int MaxFatigueValue_;

	public const int DeadCharIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_DeadCharIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> DeadCharIds_ = new RepeatedField<int>();

	public const int UsedBattleActiveItemsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_UsedBattleActiveItems_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> UsedBattleActiveItems_ = new RepeatedField<int>();

	public const int StatInfoFieldNumber = 10;

	private ProTearlessGateStatInfo StatInfo_;

	public const int LevelStatInfoFieldNumber = 11;

	private static readonly MapField<int, ProTearlessGateStatInfo>.Codec _map_LevelStatInfo_codec = new MapField<int, ProTearlessGateStatInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProTearlessGateStatInfo.Parser), 90u);

	private readonly MapField<int, ProTearlessGateStatInfo> LevelStatInfo_ = new MapField<int, ProTearlessGateStatInfo>();

	public const int ResidentShopInfoFieldNumber = 12;

	private ProTearlessGateResidentShopInfo ResidentShopInfo_;

	public const int UsedFaBaoListFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_UsedFaBaoList_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> UsedFaBaoList_ = new RepeatedField<int>();

	public const int FabaoEnergyFieldNumber = 14;

	private int FabaoEnergy_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GameConfId
	{
		get
		{
			return GameConfId_;
		}
		set
		{
			GameConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurLevelIndex
	{
		get
		{
			return CurLevelIndex_;
		}
		set
		{
			CurLevelIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProTearlessGateLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalLevel
	{
		get
		{
			return TotalLevel_;
		}
		set
		{
			TotalLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FatigueValue
	{
		get
		{
			return FatigueValue_;
		}
		set
		{
			FatigueValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxFatigueValue
	{
		get
		{
			return MaxFatigueValue_;
		}
		set
		{
			MaxFatigueValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DeadCharIds => DeadCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UsedBattleActiveItems => UsedBattleActiveItems_;

	[DebuggerNonUserCode]
	public ProTearlessGateStatInfo StatInfo
	{
		get
		{
			return StatInfo_;
		}
		set
		{
			StatInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, ProTearlessGateStatInfo> LevelStatInfo => LevelStatInfo_;

	[DebuggerNonUserCode]
	public ProTearlessGateResidentShopInfo ResidentShopInfo
	{
		get
		{
			return ResidentShopInfo_;
		}
		set
		{
			ResidentShopInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UsedFaBaoList => UsedFaBaoList_;

	[DebuggerNonUserCode]
	public int FabaoEnergy
	{
		get
		{
			return FabaoEnergy_;
		}
		set
		{
			FabaoEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGameInfo(ProTearlessGateGameInfo p1)
		: this()
	{
		GameConfId_ = p1.GameConfId_;
		CurLevelIndex_ = p1.CurLevelIndex_;
		LevelInfos_ = p1.LevelInfos_.Clone();
		Level_ = p1.Level_;
		TotalLevel_ = p1.TotalLevel_;
		FatigueValue_ = p1.FatigueValue_;
		MaxFatigueValue_ = p1.MaxFatigueValue_;
		DeadCharIds_ = p1.DeadCharIds_.Clone();
		UsedBattleActiveItems_ = p1.UsedBattleActiveItems_.Clone();
		StatInfo_ = ((p1.StatInfo_ != null) ? p1.StatInfo_.Clone() : null);
		LevelStatInfo_ = p1.LevelStatInfo_.Clone();
		ResidentShopInfo_ = ((p1.ResidentShopInfo_ != null) ? p1.ResidentShopInfo_.Clone() : null);
		UsedFaBaoList_ = p1.UsedFaBaoList_.Clone();
		FabaoEnergy_ = p1.FabaoEnergy_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGameInfo Clone()
	{
		return new ProTearlessGateGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateGameInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameConfId != p1.GameConfId)
		{
			return false;
		}
		if (CurLevelIndex != p1.CurLevelIndex)
		{
			return false;
		}
		if (!LevelInfos_.Equals(p1.LevelInfos_))
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (TotalLevel != p1.TotalLevel)
		{
			return false;
		}
		if (FatigueValue != p1.FatigueValue)
		{
			return false;
		}
		if (MaxFatigueValue != p1.MaxFatigueValue)
		{
			return false;
		}
		if (!DeadCharIds_.Equals(p1.DeadCharIds_))
		{
			return false;
		}
		if (!UsedBattleActiveItems_.Equals(p1.UsedBattleActiveItems_))
		{
			return false;
		}
		if (!object.Equals(StatInfo, p1.StatInfo))
		{
			return false;
		}
		if (!LevelStatInfo.Equals(p1.LevelStatInfo))
		{
			return false;
		}
		if (!object.Equals(ResidentShopInfo, p1.ResidentShopInfo))
		{
			return false;
		}
		if (!UsedFaBaoList_.Equals(p1.UsedFaBaoList_))
		{
			return false;
		}
		if (FabaoEnergy != p1.FabaoEnergy)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameConfId != 0)
		{
			num ^= GameConfId.GetHashCode();
		}
		if (CurLevelIndex != 0)
		{
			num ^= CurLevelIndex.GetHashCode();
		}
		num ^= LevelInfos_.GetHashCode();
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (TotalLevel != 0)
		{
			num ^= TotalLevel.GetHashCode();
		}
		if (FatigueValue != 0)
		{
			num ^= FatigueValue.GetHashCode();
		}
		if (MaxFatigueValue != 0)
		{
			num ^= MaxFatigueValue.GetHashCode();
		}
		num ^= DeadCharIds_.GetHashCode();
		num ^= UsedBattleActiveItems_.GetHashCode();
		if (StatInfo_ != null)
		{
			num ^= StatInfo.GetHashCode();
		}
		num ^= LevelStatInfo.GetHashCode();
		if (ResidentShopInfo_ != null)
		{
			num ^= ResidentShopInfo.GetHashCode();
		}
		num ^= UsedFaBaoList_.GetHashCode();
		if (FabaoEnergy != 0)
		{
			num ^= FabaoEnergy.GetHashCode();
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
		if (GameConfId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GameConfId);
		}
		if (CurLevelIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CurLevelIndex);
		}
		LevelInfos_.WriteTo(p1, _repeated_LevelInfos_codec);
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		if (TotalLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(TotalLevel);
		}
		if (FatigueValue != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FatigueValue);
		}
		if (MaxFatigueValue != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MaxFatigueValue);
		}
		DeadCharIds_.WriteTo(p1, _repeated_DeadCharIds_codec);
		UsedBattleActiveItems_.WriteTo(p1, _repeated_UsedBattleActiveItems_codec);
		if (StatInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(StatInfo);
		}
		LevelStatInfo_.WriteTo(p1, _map_LevelStatInfo_codec);
		if (ResidentShopInfo_ != null)
		{
			p1.WriteRawTag(98);
			p1.WriteMessage(ResidentShopInfo);
		}
		UsedFaBaoList_.WriteTo(p1, _repeated_UsedFaBaoList_codec);
		if (FabaoEnergy != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(FabaoEnergy);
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
		if (GameConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameConfId);
		}
		if (CurLevelIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLevelIndex);
		}
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (TotalLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalLevel);
		}
		if (FatigueValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FatigueValue);
		}
		if (MaxFatigueValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxFatigueValue);
		}
		num += DeadCharIds_.CalculateSize(_repeated_DeadCharIds_codec);
		num += UsedBattleActiveItems_.CalculateSize(_repeated_UsedBattleActiveItems_codec);
		if (StatInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatInfo);
		}
		num += LevelStatInfo_.CalculateSize(_map_LevelStatInfo_codec);
		if (ResidentShopInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ResidentShopInfo);
		}
		num += UsedFaBaoList_.CalculateSize(_repeated_UsedFaBaoList_codec);
		if (FabaoEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FabaoEnergy);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateGameInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.GameConfId != 0)
		{
			GameConfId = p1.GameConfId;
		}
		if (p1.CurLevelIndex != 0)
		{
			CurLevelIndex = p1.CurLevelIndex;
		}
		LevelInfos_.Add(p1.LevelInfos_);
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.TotalLevel != 0)
		{
			TotalLevel = p1.TotalLevel;
		}
		if (p1.FatigueValue != 0)
		{
			FatigueValue = p1.FatigueValue;
		}
		if (p1.MaxFatigueValue != 0)
		{
			MaxFatigueValue = p1.MaxFatigueValue;
		}
		DeadCharIds_.Add(p1.DeadCharIds_);
		UsedBattleActiveItems_.Add(p1.UsedBattleActiveItems_);
		if (p1.StatInfo_ != null)
		{
			if (StatInfo_ == null)
			{
				StatInfo_ = new ProTearlessGateStatInfo();
			}
			StatInfo.MergeFrom(p1.StatInfo);
		}
		LevelStatInfo_.Add(p1.LevelStatInfo_);
		if (p1.ResidentShopInfo_ != null)
		{
			if (ResidentShopInfo_ == null)
			{
				ResidentShopInfo_ = new ProTearlessGateResidentShopInfo();
			}
			ResidentShopInfo.MergeFrom(p1.ResidentShopInfo);
		}
		UsedFaBaoList_.Add(p1.UsedFaBaoList_);
		if (p1.FabaoEnergy != 0)
		{
			FabaoEnergy = p1.FabaoEnergy;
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
				GameConfId = p1.ReadInt32();
				break;
			case 16u:
				CurLevelIndex = p1.ReadInt32();
				break;
			case 26u:
				LevelInfos_.AddEntriesFrom(p1, _repeated_LevelInfos_codec);
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
				TotalLevel = p1.ReadInt32();
				break;
			case 48u:
				FatigueValue = p1.ReadInt32();
				break;
			case 56u:
				MaxFatigueValue = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				DeadCharIds_.AddEntriesFrom(p1, _repeated_DeadCharIds_codec);
				break;
			case 72u:
			case 74u:
				UsedBattleActiveItems_.AddEntriesFrom(p1, _repeated_UsedBattleActiveItems_codec);
				break;
			case 82u:
				if (StatInfo_ == null)
				{
					StatInfo_ = new ProTearlessGateStatInfo();
				}
				p1.ReadMessage(StatInfo_);
				break;
			case 90u:
				LevelStatInfo_.AddEntriesFrom(p1, _map_LevelStatInfo_codec);
				break;
			case 98u:
				if (ResidentShopInfo_ == null)
				{
					ResidentShopInfo_ = new ProTearlessGateResidentShopInfo();
				}
				p1.ReadMessage(ResidentShopInfo_);
				break;
			case 104u:
			case 106u:
				UsedFaBaoList_.AddEntriesFrom(p1, _repeated_UsedFaBaoList_codec);
				break;
			case 112u:
				FabaoEnergy = p1.ReadInt32();
				break;
			}
		}
	}
}
