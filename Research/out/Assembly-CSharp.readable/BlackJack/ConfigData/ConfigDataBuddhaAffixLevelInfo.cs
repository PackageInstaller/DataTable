using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBuddhaAffixLevelInfo : IMessage<ConfigDataBuddhaAffixLevelInfo>, IMessage, IEquatable<ConfigDataBuddhaAffixLevelInfo>, IDeepCloneable<ConfigDataBuddhaAffixLevelInfo>
{
	private static readonly MessageParser<ConfigDataBuddhaAffixLevelInfo> _parser = new MessageParser<ConfigDataBuddhaAffixLevelInfo>(() => new ConfigDataBuddhaAffixLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupFieldNumber = 3;

	private int Group_;

	public const int CopyBattleTypeFieldNumber = 4;

	private OldRegionCopyBattleType CopyBattleType_;

	public const int LevelFieldNumber = 5;

	private int Level_;

	public const int MinLevelFieldNumber = 6;

	private int MinLevel_;

	public const int MaxLevelFieldNumber = 7;

	private int MaxLevel_;

	public const int UnlockMaxScoreFieldNumber = 8;

	private int UnlockMaxScore_;

	public const int OurAffixIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_OurAffixIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> OurAffixIds_ = CommonFields.DefaultInts;

	public const int SelectSupportAffixMaxCountFieldNumber = 10;

	private int SelectSupportAffixMaxCount_;

	public const int EnemyAffixIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_EnemyAffixIds_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> EnemyAffixIds_ = CommonFields.DefaultInts;

	public const int ScoreMaxFieldNumber = 12;

	private int ScoreMax_;

	public const int BattleSceneIdFieldNumber = 13;

	private int BattleSceneId_;

	public const int ScoreRewardIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_ScoreRewardIds_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> ScoreRewardIds_ = CommonFields.DefaultInts;

	public const int EnergyFieldNumber = 15;

	private int Energy_;

	public const int PlayerExpFieldNumber = 16;

	private int PlayerExp_;

	public const int CharacterExpFieldNumber = 17;

	private int CharacterExp_;

	public const int DropIdFieldNumber = 18;

	private int DropId_;

	public const int DifficultyScoreBattleAssistIdsFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_DifficultyScoreBattleAssistIds_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> DifficultyScoreBattleAssistIds_ = CommonFields.DefaultInts;

	public int BuddhaId { get; set; }

	public BattleType BattleType { get; set; }

	public BuddhaLevelType LevelType { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBuddhaAffixLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBuddhaAffixLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OldRegionCopyBattleType CopyBattleType
	{
		get
		{
			return CopyBattleType_;
		}
		set
		{
			CopyBattleType_ = value;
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
	public int MinLevel
	{
		get
		{
			return MinLevel_;
		}
		set
		{
			MinLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxLevel
	{
		get
		{
			return MaxLevel_;
		}
		set
		{
			MaxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockMaxScore
	{
		get
		{
			return UnlockMaxScore_;
		}
		set
		{
			UnlockMaxScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OurAffixIds => OurAffixIds_;

	[DebuggerNonUserCode]
	public int SelectSupportAffixMaxCount
	{
		get
		{
			return SelectSupportAffixMaxCount_;
		}
		set
		{
			SelectSupportAffixMaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EnemyAffixIds => EnemyAffixIds_;

	[DebuggerNonUserCode]
	public int ScoreMax
	{
		get
		{
			return ScoreMax_;
		}
		set
		{
			ScoreMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ScoreRewardIds => ScoreRewardIds_;

	[DebuggerNonUserCode]
	public int Energy
	{
		get
		{
			return Energy_;
		}
		set
		{
			Energy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterExp
	{
		get
		{
			return CharacterExp_;
		}
		set
		{
			CharacterExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DifficultyScoreBattleAssistIds => DifficultyScoreBattleAssistIds_;

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixLevelInfo(ConfigDataBuddhaAffixLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Group_ = p1.Group_;
		CopyBattleType_ = p1.CopyBattleType_;
		Level_ = p1.Level_;
		MinLevel_ = p1.MinLevel_;
		MaxLevel_ = p1.MaxLevel_;
		UnlockMaxScore_ = p1.UnlockMaxScore_;
		OurAffixIds_ = p1.OurAffixIds_.Clone();
		SelectSupportAffixMaxCount_ = p1.SelectSupportAffixMaxCount_;
		EnemyAffixIds_ = p1.EnemyAffixIds_.Clone();
		ScoreMax_ = p1.ScoreMax_;
		BattleSceneId_ = p1.BattleSceneId_;
		ScoreRewardIds_ = p1.ScoreRewardIds_.Clone();
		Energy_ = p1.Energy_;
		PlayerExp_ = p1.PlayerExp_;
		CharacterExp_ = p1.CharacterExp_;
		DropId_ = p1.DropId_;
		DifficultyScoreBattleAssistIds_ = p1.DifficultyScoreBattleAssistIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixLevelInfo Clone()
	{
		return new ConfigDataBuddhaAffixLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBuddhaAffixLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaAffixLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (Group != p1.Group)
		{
			return false;
		}
		if (CopyBattleType != p1.CopyBattleType)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (MinLevel != p1.MinLevel)
		{
			return false;
		}
		if (MaxLevel != p1.MaxLevel)
		{
			return false;
		}
		if (UnlockMaxScore != p1.UnlockMaxScore)
		{
			return false;
		}
		if (!OurAffixIds_.Equals(p1.OurAffixIds_))
		{
			return false;
		}
		if (SelectSupportAffixMaxCount != p1.SelectSupportAffixMaxCount)
		{
			return false;
		}
		if (!EnemyAffixIds_.Equals(p1.EnemyAffixIds_))
		{
			return false;
		}
		if (ScoreMax != p1.ScoreMax)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (!ScoreRewardIds_.Equals(p1.ScoreRewardIds_))
		{
			return false;
		}
		if (Energy != p1.Energy)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (CharacterExp != p1.CharacterExp)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (!DifficultyScoreBattleAssistIds_.Equals(p1.DifficultyScoreBattleAssistIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (CopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			num ^= CopyBattleType.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (MinLevel != 0)
		{
			num ^= MinLevel.GetHashCode();
		}
		if (MaxLevel != 0)
		{
			num ^= MaxLevel.GetHashCode();
		}
		if (UnlockMaxScore != 0)
		{
			num ^= UnlockMaxScore.GetHashCode();
		}
		num ^= OurAffixIds_.GetHashCode();
		if (SelectSupportAffixMaxCount != 0)
		{
			num ^= SelectSupportAffixMaxCount.GetHashCode();
		}
		num ^= EnemyAffixIds_.GetHashCode();
		if (ScoreMax != 0)
		{
			num ^= ScoreMax.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		num ^= ScoreRewardIds_.GetHashCode();
		if (Energy != 0)
		{
			num ^= Energy.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (CharacterExp != 0)
		{
			num ^= CharacterExp.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		num ^= DifficultyScoreBattleAssistIds_.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Group);
		}
		if (CopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)CopyBattleType);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Level);
		}
		if (MinLevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MinLevel);
		}
		if (MaxLevel != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MaxLevel);
		}
		if (UnlockMaxScore != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(UnlockMaxScore);
		}
		OurAffixIds_.WriteTo(p1, _repeated_OurAffixIds_codec);
		if (SelectSupportAffixMaxCount != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(SelectSupportAffixMaxCount);
		}
		EnemyAffixIds_.WriteTo(p1, _repeated_EnemyAffixIds_codec);
		if (ScoreMax != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(ScoreMax);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(BattleSceneId);
		}
		ScoreRewardIds_.WriteTo(p1, _repeated_ScoreRewardIds_codec);
		if (Energy != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(Energy);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(PlayerExp);
		}
		if (CharacterExp != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(CharacterExp);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(DropId);
		}
		DifficultyScoreBattleAssistIds_.WriteTo(p1, _repeated_DifficultyScoreBattleAssistIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (CopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CopyBattleType);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (MinLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinLevel);
		}
		if (MaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLevel);
		}
		if (UnlockMaxScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockMaxScore);
		}
		num += OurAffixIds_.CalculateSize(_repeated_OurAffixIds_codec);
		if (SelectSupportAffixMaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectSupportAffixMaxCount);
		}
		num += EnemyAffixIds_.CalculateSize(_repeated_EnemyAffixIds_codec);
		if (ScoreMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreMax);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		num += ScoreRewardIds_.CalculateSize(_repeated_ScoreRewardIds_codec);
		if (Energy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Energy);
		}
		if (PlayerExp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (CharacterExp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharacterExp);
		}
		if (DropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		num += DifficultyScoreBattleAssistIds_.CalculateSize(_repeated_DifficultyScoreBattleAssistIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBuddhaAffixLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Group != 0)
		{
			Group = p1.Group;
		}
		if (p1.CopyBattleType != OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			CopyBattleType = p1.CopyBattleType;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.MinLevel != 0)
		{
			MinLevel = p1.MinLevel;
		}
		if (p1.MaxLevel != 0)
		{
			MaxLevel = p1.MaxLevel;
		}
		if (p1.UnlockMaxScore != 0)
		{
			UnlockMaxScore = p1.UnlockMaxScore;
		}
		if (OurAffixIds_ == CommonFields.DefaultInts)
		{
			OurAffixIds_ = CommonFields.TempInts;
			OurAffixIds_.Add(p1.OurAffixIds_);
			if (OurAffixIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OurAffixIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OurAffixIds_.Add(p1.OurAffixIds_);
		}
		if (p1.SelectSupportAffixMaxCount != 0)
		{
			SelectSupportAffixMaxCount = p1.SelectSupportAffixMaxCount;
		}
		if (EnemyAffixIds_ == CommonFields.DefaultInts)
		{
			EnemyAffixIds_ = CommonFields.TempInts;
			EnemyAffixIds_.Add(p1.EnemyAffixIds_);
			if (EnemyAffixIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EnemyAffixIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EnemyAffixIds_.Add(p1.EnemyAffixIds_);
		}
		if (p1.ScoreMax != 0)
		{
			ScoreMax = p1.ScoreMax;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (ScoreRewardIds_ == CommonFields.DefaultInts)
		{
			ScoreRewardIds_ = CommonFields.TempInts;
			ScoreRewardIds_.Add(p1.ScoreRewardIds_);
			if (ScoreRewardIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ScoreRewardIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ScoreRewardIds_.Add(p1.ScoreRewardIds_);
		}
		if (p1.Energy != 0)
		{
			Energy = p1.Energy;
		}
		if (p1.PlayerExp != 0)
		{
			PlayerExp = p1.PlayerExp;
		}
		if (p1.CharacterExp != 0)
		{
			CharacterExp = p1.CharacterExp;
		}
		if (p1.DropId != 0)
		{
			DropId = p1.DropId;
		}
		if (DifficultyScoreBattleAssistIds_ == CommonFields.DefaultInts)
		{
			DifficultyScoreBattleAssistIds_ = CommonFields.TempInts;
			DifficultyScoreBattleAssistIds_.Add(p1.DifficultyScoreBattleAssistIds_);
			if (DifficultyScoreBattleAssistIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DifficultyScoreBattleAssistIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DifficultyScoreBattleAssistIds_.Add(p1.DifficultyScoreBattleAssistIds_);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				Group = p1.ReadInt32();
				break;
			case 32u:
				CopyBattleType_ = (OldRegionCopyBattleType)p1.ReadEnum();
				break;
			case 40u:
				Level = p1.ReadInt32();
				break;
			case 48u:
				MinLevel = p1.ReadInt32();
				break;
			case 56u:
				MaxLevel = p1.ReadInt32();
				break;
			case 64u:
				UnlockMaxScore = p1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (OurAffixIds_ == CommonFields.DefaultInts)
				{
					OurAffixIds_ = CommonFields.TempInts;
					OurAffixIds_.AddEntriesFrom(p1, _repeated_OurAffixIds_codec);
					if (OurAffixIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OurAffixIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OurAffixIds_.AddEntriesFrom(p1, _repeated_OurAffixIds_codec);
				}
				break;
			case 80u:
				SelectSupportAffixMaxCount = p1.ReadInt32();
				break;
			case 88u:
			case 90u:
				if (EnemyAffixIds_ == CommonFields.DefaultInts)
				{
					EnemyAffixIds_ = CommonFields.TempInts;
					EnemyAffixIds_.AddEntriesFrom(p1, _repeated_EnemyAffixIds_codec);
					if (EnemyAffixIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EnemyAffixIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EnemyAffixIds_.AddEntriesFrom(p1, _repeated_EnemyAffixIds_codec);
				}
				break;
			case 96u:
				ScoreMax = p1.ReadInt32();
				break;
			case 104u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 112u:
			case 114u:
				if (ScoreRewardIds_ == CommonFields.DefaultInts)
				{
					ScoreRewardIds_ = CommonFields.TempInts;
					ScoreRewardIds_.AddEntriesFrom(p1, _repeated_ScoreRewardIds_codec);
					if (ScoreRewardIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ScoreRewardIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ScoreRewardIds_.AddEntriesFrom(p1, _repeated_ScoreRewardIds_codec);
				}
				break;
			case 120u:
				Energy = p1.ReadInt32();
				break;
			case 128u:
				PlayerExp = p1.ReadInt32();
				break;
			case 136u:
				CharacterExp = p1.ReadInt32();
				break;
			case 144u:
				DropId = p1.ReadInt32();
				break;
			case 152u:
			case 154u:
				if (DifficultyScoreBattleAssistIds_ == CommonFields.DefaultInts)
				{
					DifficultyScoreBattleAssistIds_ = CommonFields.TempInts;
					DifficultyScoreBattleAssistIds_.AddEntriesFrom(p1, _repeated_DifficultyScoreBattleAssistIds_codec);
					if (DifficultyScoreBattleAssistIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DifficultyScoreBattleAssistIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DifficultyScoreBattleAssistIds_.AddEntriesFrom(p1, _repeated_DifficultyScoreBattleAssistIds_codec);
				}
				break;
			}
		}
	}
}
