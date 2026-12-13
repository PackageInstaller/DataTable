using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProUserSummary : IMessage<ProUserSummary>, IMessage, IEquatable<ProUserSummary>, IDeepCloneable<ProUserSummary>
{
	private static readonly MessageParser<ProUserSummary> _parser = new MessageParser<ProUserSummary>(() => new ProUserSummary());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int NameFieldNumber = 2;

	private string Name_ = "";

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int OnlineFieldNumber = 4;

	private bool Online_;

	public const int HeadIconFieldNumber = 5;

	private long HeadIcon_;

	public const int LogoutTimeFieldNumber = 6;

	private long LogoutTime_;

	public const int ChampionCharIdFieldNumber = 8;

	private int ChampionCharId_;

	public const int AllCharBattlePowerFieldNumber = 9;

	private int AllCharBattlePower_;

	public const int CurrChannelIdFieldNumber = 10;

	private int CurrChannelId_;

	public const int GuildNameFieldNumber = 11;

	private string GuildName_ = "";

	public const int PeakArenaPlayOffRankFieldNumber = 12;

	private int PeakArenaPlayOffRank_;

	public const int PeakArenaFlagFieldNumber = 25;

	private static readonly FieldCodec<int> _repeated_PeakArenaFlag_codec = FieldCodec.ForInt32(202u);

	private readonly RepeatedField<int> PeakArenaFlag_ = new RepeatedField<int>();

	public const int EquipTitleIdFieldNumber = 26;

	private int EquipTitleId_;

	public const int CharacterShowSwitchStatesFieldNumber = 27;

	private static readonly FieldCodec<ProInt2BoolPair> _repeated_CharacterShowSwitchStates_codec = FieldCodec.ForMessage(218u, ProInt2BoolPair.Parser);

	private readonly RepeatedField<ProInt2BoolPair> CharacterShowSwitchStates_ = new RepeatedField<ProInt2BoolPair>();

	public const int SBSectPlaqueStyleIdFieldNumber = 28;

	private int SBSectPlaqueStyleId_;

	public const int BattleShowIconFieldNumber = 29;

	private long BattleShowIcon_;

	[DebuggerNonUserCode]
	public static MessageParser<ProUserSummary> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public bool Online
	{
		get
		{
			return Online_;
		}
		set
		{
			Online_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long HeadIcon
	{
		get
		{
			return HeadIcon_;
		}
		set
		{
			HeadIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LogoutTime
	{
		get
		{
			return LogoutTime_;
		}
		set
		{
			LogoutTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChampionCharId
	{
		get
		{
			return ChampionCharId_;
		}
		set
		{
			ChampionCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AllCharBattlePower
	{
		get
		{
			return AllCharBattlePower_;
		}
		set
		{
			AllCharBattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrChannelId
	{
		get
		{
			return CurrChannelId_;
		}
		set
		{
			CurrChannelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string GuildName
	{
		get
		{
			return GuildName_;
		}
		set
		{
			GuildName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int PeakArenaPlayOffRank
	{
		get
		{
			return PeakArenaPlayOffRank_;
		}
		set
		{
			PeakArenaPlayOffRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PeakArenaFlag => PeakArenaFlag_;

	[DebuggerNonUserCode]
	public int EquipTitleId
	{
		get
		{
			return EquipTitleId_;
		}
		set
		{
			EquipTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProInt2BoolPair> CharacterShowSwitchStates => CharacterShowSwitchStates_;

	[DebuggerNonUserCode]
	public int SBSectPlaqueStyleId
	{
		get
		{
			return SBSectPlaqueStyleId_;
		}
		set
		{
			SBSectPlaqueStyleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BattleShowIcon
	{
		get
		{
			return BattleShowIcon_;
		}
		set
		{
			BattleShowIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProUserSummary()
	{
	}

	[DebuggerNonUserCode]
	public ProUserSummary(ProUserSummary _1)
		: this()
	{
		UserId_ = _1.UserId_;
		Name_ = _1.Name_;
		Level_ = _1.Level_;
		Online_ = _1.Online_;
		HeadIcon_ = _1.HeadIcon_;
		LogoutTime_ = _1.LogoutTime_;
		ChampionCharId_ = _1.ChampionCharId_;
		AllCharBattlePower_ = _1.AllCharBattlePower_;
		CurrChannelId_ = _1.CurrChannelId_;
		GuildName_ = _1.GuildName_;
		PeakArenaPlayOffRank_ = _1.PeakArenaPlayOffRank_;
		PeakArenaFlag_ = _1.PeakArenaFlag_.Clone();
		EquipTitleId_ = _1.EquipTitleId_;
		CharacterShowSwitchStates_ = _1.CharacterShowSwitchStates_.Clone();
		SBSectPlaqueStyleId_ = _1.SBSectPlaqueStyleId_;
		BattleShowIcon_ = _1.BattleShowIcon_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProUserSummary Clone()
	{
		return new ProUserSummary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProUserSummary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProUserSummary _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Online != _1.Online)
		{
			return false;
		}
		if (HeadIcon != _1.HeadIcon)
		{
			return false;
		}
		if (LogoutTime != _1.LogoutTime)
		{
			return false;
		}
		if (ChampionCharId != _1.ChampionCharId)
		{
			return false;
		}
		if (AllCharBattlePower != _1.AllCharBattlePower)
		{
			return false;
		}
		if (CurrChannelId != _1.CurrChannelId)
		{
			return false;
		}
		if (GuildName != _1.GuildName)
		{
			return false;
		}
		if (PeakArenaPlayOffRank != _1.PeakArenaPlayOffRank)
		{
			return false;
		}
		if (!PeakArenaFlag_.Equals(_1.PeakArenaFlag_))
		{
			return false;
		}
		if (EquipTitleId != _1.EquipTitleId)
		{
			return false;
		}
		if (!CharacterShowSwitchStates_.Equals(_1.CharacterShowSwitchStates_))
		{
			return false;
		}
		if (SBSectPlaqueStyleId != _1.SBSectPlaqueStyleId)
		{
			return false;
		}
		if (BattleShowIcon != _1.BattleShowIcon)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Online)
		{
			num ^= Online.GetHashCode();
		}
		if (HeadIcon != 0L)
		{
			num ^= HeadIcon.GetHashCode();
		}
		if (LogoutTime != 0L)
		{
			num ^= LogoutTime.GetHashCode();
		}
		if (ChampionCharId != 0)
		{
			num ^= ChampionCharId.GetHashCode();
		}
		if (AllCharBattlePower != 0)
		{
			num ^= AllCharBattlePower.GetHashCode();
		}
		if (CurrChannelId != 0)
		{
			num ^= CurrChannelId.GetHashCode();
		}
		if (GuildName.Length != 0)
		{
			num ^= GuildName.GetHashCode();
		}
		if (PeakArenaPlayOffRank != 0)
		{
			num ^= PeakArenaPlayOffRank.GetHashCode();
		}
		num ^= PeakArenaFlag_.GetHashCode();
		if (EquipTitleId != 0)
		{
			num ^= EquipTitleId.GetHashCode();
		}
		num ^= CharacterShowSwitchStates_.GetHashCode();
		if (SBSectPlaqueStyleId != 0)
		{
			num ^= SBSectPlaqueStyleId.GetHashCode();
		}
		if (BattleShowIcon != 0L)
		{
			num ^= BattleShowIcon.GetHashCode();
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
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Name);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (Online)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(Online);
		}
		if (HeadIcon != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(HeadIcon);
		}
		if (LogoutTime != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(LogoutTime);
		}
		if (ChampionCharId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ChampionCharId);
		}
		if (AllCharBattlePower != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(AllCharBattlePower);
		}
		if (CurrChannelId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(CurrChannelId);
		}
		if (GuildName.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(GuildName);
		}
		if (PeakArenaPlayOffRank != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(PeakArenaPlayOffRank);
		}
		PeakArenaFlag_.WriteTo(_1, _repeated_PeakArenaFlag_codec);
		if (EquipTitleId != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(EquipTitleId);
		}
		CharacterShowSwitchStates_.WriteTo(_1, _repeated_CharacterShowSwitchStates_codec);
		if (SBSectPlaqueStyleId != 0)
		{
			_1.WriteRawTag(224, 1);
			_1.WriteInt32(SBSectPlaqueStyleId);
		}
		if (BattleShowIcon != 0L)
		{
			_1.WriteRawTag(232, 1);
			_1.WriteInt64(BattleShowIcon);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Online)
		{
			num += 2;
		}
		if (HeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HeadIcon);
		}
		if (LogoutTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LogoutTime);
		}
		if (ChampionCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChampionCharId);
		}
		if (AllCharBattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AllCharBattlePower);
		}
		if (CurrChannelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrChannelId);
		}
		if (GuildName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GuildName);
		}
		if (PeakArenaPlayOffRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PeakArenaPlayOffRank);
		}
		num += PeakArenaFlag_.CalculateSize(_repeated_PeakArenaFlag_codec);
		if (EquipTitleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EquipTitleId);
		}
		num += CharacterShowSwitchStates_.CalculateSize(_repeated_CharacterShowSwitchStates_codec);
		if (SBSectPlaqueStyleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SBSectPlaqueStyleId);
		}
		if (BattleShowIcon != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(BattleShowIcon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProUserSummary _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.Online)
			{
				Online = _1.Online;
			}
			if (_1.HeadIcon != 0L)
			{
				HeadIcon = _1.HeadIcon;
			}
			if (_1.LogoutTime != 0L)
			{
				LogoutTime = _1.LogoutTime;
			}
			if (_1.ChampionCharId != 0)
			{
				ChampionCharId = _1.ChampionCharId;
			}
			if (_1.AllCharBattlePower != 0)
			{
				AllCharBattlePower = _1.AllCharBattlePower;
			}
			if (_1.CurrChannelId != 0)
			{
				CurrChannelId = _1.CurrChannelId;
			}
			if (_1.GuildName.Length != 0)
			{
				GuildName = _1.GuildName;
			}
			if (_1.PeakArenaPlayOffRank != 0)
			{
				PeakArenaPlayOffRank = _1.PeakArenaPlayOffRank;
			}
			PeakArenaFlag_.Add(_1.PeakArenaFlag_);
			if (_1.EquipTitleId != 0)
			{
				EquipTitleId = _1.EquipTitleId;
			}
			CharacterShowSwitchStates_.Add(_1.CharacterShowSwitchStates_);
			if (_1.SBSectPlaqueStyleId != 0)
			{
				SBSectPlaqueStyleId = _1.SBSectPlaqueStyleId;
			}
			if (_1.BattleShowIcon != 0L)
			{
				BattleShowIcon = _1.BattleShowIcon;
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
				UserId = _1.ReadString();
				break;
			case 18u:
				Name = _1.ReadString();
				break;
			case 24u:
				Level = _1.ReadInt32();
				break;
			case 32u:
				Online = _1.ReadBool();
				break;
			case 40u:
				HeadIcon = _1.ReadInt64();
				break;
			case 48u:
				LogoutTime = _1.ReadInt64();
				break;
			case 64u:
				ChampionCharId = _1.ReadInt32();
				break;
			case 72u:
				AllCharBattlePower = _1.ReadInt32();
				break;
			case 80u:
				CurrChannelId = _1.ReadInt32();
				break;
			case 90u:
				GuildName = _1.ReadString();
				break;
			case 96u:
				PeakArenaPlayOffRank = _1.ReadInt32();
				break;
			case 200u:
			case 202u:
				PeakArenaFlag_.AddEntriesFrom(_1, _repeated_PeakArenaFlag_codec);
				break;
			case 208u:
				EquipTitleId = _1.ReadInt32();
				break;
			case 218u:
				CharacterShowSwitchStates_.AddEntriesFrom(_1, _repeated_CharacterShowSwitchStates_codec);
				break;
			case 224u:
				SBSectPlaqueStyleId = _1.ReadInt32();
				break;
			case 232u:
				BattleShowIcon = _1.ReadInt64();
				break;
			}
		}
	}
}
