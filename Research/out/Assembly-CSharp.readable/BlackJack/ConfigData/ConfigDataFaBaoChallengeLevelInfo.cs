using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoChallengeLevelInfo : IMessage<ConfigDataFaBaoChallengeLevelInfo>, IMessage, IEquatable<ConfigDataFaBaoChallengeLevelInfo>, IDeepCloneable<ConfigDataFaBaoChallengeLevelInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoChallengeLevelInfo> _parser = new MessageParser<ConfigDataFaBaoChallengeLevelInfo>(() => new ConfigDataFaBaoChallengeLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelDifficultyFieldNumber = 3;

	private int LevelDifficulty_;

	public const int LevelNumberFieldNumber = 4;

	private int LevelNumber_;

	public const int UnlockDayFieldNumber = 5;

	private int UnlockDay_;

	public const int FaBaoIdFieldNumber = 6;

	private int FaBaoId_;

	public const int FaBaoLevelFieldNumber = 7;

	private int FaBaoLevel_;

	public const int BattleSceneIdFieldNumber = 8;

	private int BattleSceneId_;

	public const int FirstEnergySuccessFieldNumber = 9;

	private int FirstEnergySuccess_;

	public const int EnergySuccessFieldNumber = 10;

	private int EnergySuccess_;

	public const int FirstCharacterExpRewardFieldNumber = 11;

	private int FirstCharacterExpReward_;

	public const int CharacterExpRewardFieldNumber = 12;

	private int CharacterExpReward_;

	public const int FirstPlayerExpFieldNumber = 13;

	private int FirstPlayerExp_;

	public const int PlayerExpFieldNumber = 14;

	private int PlayerExp_;

	public const int MonstersFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_Monsters_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> Monsters_ = CommonFields.DefaultInts;

	public const int MonsterSkillsFieldNumber = 16;

	private static readonly FieldCodec<int> _repeated_MonsterSkills_codec = FieldCodec.ForInt32(130u);

	private RepeatedField<int> MonsterSkills_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 17;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoChallengeLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoChallengeLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LevelDifficulty
	{
		get
		{
			return LevelDifficulty_;
		}
		set
		{
			LevelDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelNumber
	{
		get
		{
			return LevelNumber_;
		}
		set
		{
			LevelNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockDay
	{
		get
		{
			return UnlockDay_;
		}
		set
		{
			UnlockDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoId
	{
		get
		{
			return FaBaoId_;
		}
		set
		{
			FaBaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoLevel
	{
		get
		{
			return FaBaoLevel_;
		}
		set
		{
			FaBaoLevel_ = value;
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
	public int FirstEnergySuccess
	{
		get
		{
			return FirstEnergySuccess_;
		}
		set
		{
			FirstEnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergySuccess
	{
		get
		{
			return EnergySuccess_;
		}
		set
		{
			EnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstCharacterExpReward
	{
		get
		{
			return FirstCharacterExpReward_;
		}
		set
		{
			FirstCharacterExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterExpReward
	{
		get
		{
			return CharacterExpReward_;
		}
		set
		{
			CharacterExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstPlayerExp
	{
		get
		{
			return FirstPlayerExp_;
		}
		set
		{
			FirstPlayerExp_ = value;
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
	public RepeatedField<int> Monsters => Monsters_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MonsterSkills => MonsterSkills_;

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeLevelInfo(ConfigDataFaBaoChallengeLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelDifficulty_ = p1.LevelDifficulty_;
		LevelNumber_ = p1.LevelNumber_;
		UnlockDay_ = p1.UnlockDay_;
		FaBaoId_ = p1.FaBaoId_;
		FaBaoLevel_ = p1.FaBaoLevel_;
		BattleSceneId_ = p1.BattleSceneId_;
		FirstEnergySuccess_ = p1.FirstEnergySuccess_;
		EnergySuccess_ = p1.EnergySuccess_;
		FirstCharacterExpReward_ = p1.FirstCharacterExpReward_;
		CharacterExpReward_ = p1.CharacterExpReward_;
		FirstPlayerExp_ = p1.FirstPlayerExp_;
		PlayerExp_ = p1.PlayerExp_;
		Monsters_ = p1.Monsters_.Clone();
		MonsterSkills_ = p1.MonsterSkills_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeLevelInfo Clone()
	{
		return new ConfigDataFaBaoChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoChallengeLevelInfo p1)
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
		if (LevelDifficulty != p1.LevelDifficulty)
		{
			return false;
		}
		if (LevelNumber != p1.LevelNumber)
		{
			return false;
		}
		if (UnlockDay != p1.UnlockDay)
		{
			return false;
		}
		if (FaBaoId != p1.FaBaoId)
		{
			return false;
		}
		if (FaBaoLevel != p1.FaBaoLevel)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (FirstEnergySuccess != p1.FirstEnergySuccess)
		{
			return false;
		}
		if (EnergySuccess != p1.EnergySuccess)
		{
			return false;
		}
		if (FirstCharacterExpReward != p1.FirstCharacterExpReward)
		{
			return false;
		}
		if (CharacterExpReward != p1.CharacterExpReward)
		{
			return false;
		}
		if (FirstPlayerExp != p1.FirstPlayerExp)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (!Monsters_.Equals(p1.Monsters_))
		{
			return false;
		}
		if (!MonsterSkills_.Equals(p1.MonsterSkills_))
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (LevelDifficulty != 0)
		{
			num ^= LevelDifficulty.GetHashCode();
		}
		if (LevelNumber != 0)
		{
			num ^= LevelNumber.GetHashCode();
		}
		if (UnlockDay != 0)
		{
			num ^= UnlockDay.GetHashCode();
		}
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
		}
		if (FaBaoLevel != 0)
		{
			num ^= FaBaoLevel.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (FirstEnergySuccess != 0)
		{
			num ^= FirstEnergySuccess.GetHashCode();
		}
		if (EnergySuccess != 0)
		{
			num ^= EnergySuccess.GetHashCode();
		}
		if (FirstCharacterExpReward != 0)
		{
			num ^= FirstCharacterExpReward.GetHashCode();
		}
		if (CharacterExpReward != 0)
		{
			num ^= CharacterExpReward.GetHashCode();
		}
		if (FirstPlayerExp != 0)
		{
			num ^= FirstPlayerExp.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		num ^= Monsters_.GetHashCode();
		num ^= MonsterSkills_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (LevelDifficulty != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelDifficulty);
		}
		if (LevelNumber != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LevelNumber);
		}
		if (UnlockDay != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(UnlockDay);
		}
		if (FaBaoId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FaBaoId);
		}
		if (FaBaoLevel != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FaBaoLevel);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattleSceneId);
		}
		if (FirstEnergySuccess != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(EnergySuccess);
		}
		if (FirstCharacterExpReward != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(CharacterExpReward);
		}
		if (FirstPlayerExp != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(FirstPlayerExp);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(PlayerExp);
		}
		Monsters_.WriteTo(p1, _repeated_Monsters_codec);
		MonsterSkills_.WriteTo(p1, _repeated_MonsterSkills_codec);
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(DescStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (LevelDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelDifficulty);
		}
		if (LevelNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelNumber);
		}
		if (UnlockDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockDay);
		}
		if (FaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoId);
		}
		if (FaBaoLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoLevel);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (FirstEnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergySuccess);
		}
		if (FirstCharacterExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExpReward);
		}
		if (FirstPlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPlayerExp);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		num += Monsters_.CalculateSize(_repeated_Monsters_codec);
		num += MonsterSkills_.CalculateSize(_repeated_MonsterSkills_codec);
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoChallengeLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LevelDifficulty != 0)
		{
			LevelDifficulty = p1.LevelDifficulty;
		}
		if (p1.LevelNumber != 0)
		{
			LevelNumber = p1.LevelNumber;
		}
		if (p1.UnlockDay != 0)
		{
			UnlockDay = p1.UnlockDay;
		}
		if (p1.FaBaoId != 0)
		{
			FaBaoId = p1.FaBaoId;
		}
		if (p1.FaBaoLevel != 0)
		{
			FaBaoLevel = p1.FaBaoLevel;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = p1.FirstEnergySuccess;
		}
		if (p1.EnergySuccess != 0)
		{
			EnergySuccess = p1.EnergySuccess;
		}
		if (p1.FirstCharacterExpReward != 0)
		{
			FirstCharacterExpReward = p1.FirstCharacterExpReward;
		}
		if (p1.CharacterExpReward != 0)
		{
			CharacterExpReward = p1.CharacterExpReward;
		}
		if (p1.FirstPlayerExp != 0)
		{
			FirstPlayerExp = p1.FirstPlayerExp;
		}
		if (p1.PlayerExp != 0)
		{
			PlayerExp = p1.PlayerExp;
		}
		if (Monsters_ == CommonFields.DefaultInts)
		{
			Monsters_ = CommonFields.TempInts;
			Monsters_.Add(p1.Monsters_);
			if (Monsters_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Monsters_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Monsters_.Add(p1.Monsters_);
		}
		if (MonsterSkills_ == CommonFields.DefaultInts)
		{
			MonsterSkills_ = CommonFields.TempInts;
			MonsterSkills_.Add(p1.MonsterSkills_);
			if (MonsterSkills_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MonsterSkills_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MonsterSkills_.Add(p1.MonsterSkills_);
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				LevelDifficulty = p1.ReadInt32();
				break;
			case 32u:
				LevelNumber = p1.ReadInt32();
				break;
			case 40u:
				UnlockDay = p1.ReadInt32();
				break;
			case 48u:
				FaBaoId = p1.ReadInt32();
				break;
			case 56u:
				FaBaoLevel = p1.ReadInt32();
				break;
			case 64u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 72u:
				FirstEnergySuccess = p1.ReadInt32();
				break;
			case 80u:
				EnergySuccess = p1.ReadInt32();
				break;
			case 88u:
				FirstCharacterExpReward = p1.ReadInt32();
				break;
			case 96u:
				CharacterExpReward = p1.ReadInt32();
				break;
			case 104u:
				FirstPlayerExp = p1.ReadInt32();
				break;
			case 112u:
				PlayerExp = p1.ReadInt32();
				break;
			case 120u:
			case 122u:
				if (Monsters_ == CommonFields.DefaultInts)
				{
					Monsters_ = CommonFields.TempInts;
					Monsters_.AddEntriesFrom(p1, _repeated_Monsters_codec);
					if (Monsters_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Monsters_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Monsters_.AddEntriesFrom(p1, _repeated_Monsters_codec);
				}
				break;
			case 128u:
			case 130u:
				if (MonsterSkills_ == CommonFields.DefaultInts)
				{
					MonsterSkills_ = CommonFields.TempInts;
					MonsterSkills_.AddEntriesFrom(p1, _repeated_MonsterSkills_codec);
					if (MonsterSkills_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MonsterSkills_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MonsterSkills_.AddEntriesFrom(p1, _repeated_MonsterSkills_codec);
				}
				break;
			case 138u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
