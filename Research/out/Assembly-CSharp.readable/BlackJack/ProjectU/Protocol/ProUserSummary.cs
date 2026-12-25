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
	public ProUserSummary(ProUserSummary p1)
		: this()
	{
		UserId_ = p1.UserId_;
		Name_ = p1.Name_;
		Level_ = p1.Level_;
		Online_ = p1.Online_;
		HeadIcon_ = p1.HeadIcon_;
		LogoutTime_ = p1.LogoutTime_;
		ChampionCharId_ = p1.ChampionCharId_;
		AllCharBattlePower_ = p1.AllCharBattlePower_;
		CurrChannelId_ = p1.CurrChannelId_;
		GuildName_ = p1.GuildName_;
		PeakArenaPlayOffRank_ = p1.PeakArenaPlayOffRank_;
		PeakArenaFlag_ = p1.PeakArenaFlag_.Clone();
		EquipTitleId_ = p1.EquipTitleId_;
		CharacterShowSwitchStates_ = p1.CharacterShowSwitchStates_.Clone();
		SBSectPlaqueStyleId_ = p1.SBSectPlaqueStyleId_;
		BattleShowIcon_ = p1.BattleShowIcon_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProUserSummary Clone()
	{
		return new ProUserSummary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProUserSummary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProUserSummary p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Online != p1.Online)
		{
			return false;
		}
		if (HeadIcon != p1.HeadIcon)
		{
			return false;
		}
		if (LogoutTime != p1.LogoutTime)
		{
			return false;
		}
		if (ChampionCharId != p1.ChampionCharId)
		{
			return false;
		}
		if (AllCharBattlePower != p1.AllCharBattlePower)
		{
			return false;
		}
		if (CurrChannelId != p1.CurrChannelId)
		{
			return false;
		}
		if (GuildName != p1.GuildName)
		{
			return false;
		}
		if (PeakArenaPlayOffRank != p1.PeakArenaPlayOffRank)
		{
			return false;
		}
		if (!PeakArenaFlag_.Equals(p1.PeakArenaFlag_))
		{
			return false;
		}
		if (EquipTitleId != p1.EquipTitleId)
		{
			return false;
		}
		if (!CharacterShowSwitchStates_.Equals(p1.CharacterShowSwitchStates_))
		{
			return false;
		}
		if (SBSectPlaqueStyleId != p1.SBSectPlaqueStyleId)
		{
			return false;
		}
		if (BattleShowIcon != p1.BattleShowIcon)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Name);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (Online)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(Online);
		}
		if (HeadIcon != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(HeadIcon);
		}
		if (LogoutTime != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(LogoutTime);
		}
		if (ChampionCharId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ChampionCharId);
		}
		if (AllCharBattlePower != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(AllCharBattlePower);
		}
		if (CurrChannelId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(CurrChannelId);
		}
		if (GuildName.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(GuildName);
		}
		if (PeakArenaPlayOffRank != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(PeakArenaPlayOffRank);
		}
		PeakArenaFlag_.WriteTo(p1, _repeated_PeakArenaFlag_codec);
		if (EquipTitleId != 0)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteInt32(EquipTitleId);
		}
		CharacterShowSwitchStates_.WriteTo(p1, _repeated_CharacterShowSwitchStates_codec);
		if (SBSectPlaqueStyleId != 0)
		{
			p1.WriteRawTag(224, 1);
			p1.WriteInt32(SBSectPlaqueStyleId);
		}
		if (BattleShowIcon != 0L)
		{
			p1.WriteRawTag(232, 1);
			p1.WriteInt64(BattleShowIcon);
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
	public void MergeFrom(ProUserSummary p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.Online)
			{
				Online = p1.Online;
			}
			if (p1.HeadIcon != 0L)
			{
				HeadIcon = p1.HeadIcon;
			}
			if (p1.LogoutTime != 0L)
			{
				LogoutTime = p1.LogoutTime;
			}
			if (p1.ChampionCharId != 0)
			{
				ChampionCharId = p1.ChampionCharId;
			}
			if (p1.AllCharBattlePower != 0)
			{
				AllCharBattlePower = p1.AllCharBattlePower;
			}
			if (p1.CurrChannelId != 0)
			{
				CurrChannelId = p1.CurrChannelId;
			}
			if (p1.GuildName.Length != 0)
			{
				GuildName = p1.GuildName;
			}
			if (p1.PeakArenaPlayOffRank != 0)
			{
				PeakArenaPlayOffRank = p1.PeakArenaPlayOffRank;
			}
			PeakArenaFlag_.Add(p1.PeakArenaFlag_);
			if (p1.EquipTitleId != 0)
			{
				EquipTitleId = p1.EquipTitleId;
			}
			CharacterShowSwitchStates_.Add(p1.CharacterShowSwitchStates_);
			if (p1.SBSectPlaqueStyleId != 0)
			{
				SBSectPlaqueStyleId = p1.SBSectPlaqueStyleId;
			}
			if (p1.BattleShowIcon != 0L)
			{
				BattleShowIcon = p1.BattleShowIcon;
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
				UserId = p1.ReadString();
				break;
			case 18u:
				Name = p1.ReadString();
				break;
			case 24u:
				Level = p1.ReadInt32();
				break;
			case 32u:
				Online = p1.ReadBool();
				break;
			case 40u:
				HeadIcon = p1.ReadInt64();
				break;
			case 48u:
				LogoutTime = p1.ReadInt64();
				break;
			case 64u:
				ChampionCharId = p1.ReadInt32();
				break;
			case 72u:
				AllCharBattlePower = p1.ReadInt32();
				break;
			case 80u:
				CurrChannelId = p1.ReadInt32();
				break;
			case 90u:
				GuildName = p1.ReadString();
				break;
			case 96u:
				PeakArenaPlayOffRank = p1.ReadInt32();
				break;
			case 200u:
			case 202u:
				PeakArenaFlag_.AddEntriesFrom(p1, _repeated_PeakArenaFlag_codec);
				break;
			case 208u:
				EquipTitleId = p1.ReadInt32();
				break;
			case 218u:
				CharacterShowSwitchStates_.AddEntriesFrom(p1, _repeated_CharacterShowSwitchStates_codec);
				break;
			case 224u:
				SBSectPlaqueStyleId = p1.ReadInt32();
				break;
			case 232u:
				BattleShowIcon = p1.ReadInt64();
				break;
			}
		}
	}
}
