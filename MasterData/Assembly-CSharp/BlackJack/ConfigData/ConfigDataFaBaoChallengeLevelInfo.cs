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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeLevelInfo(ConfigDataFaBaoChallengeLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelDifficulty_ = _1.LevelDifficulty_;
		LevelNumber_ = _1.LevelNumber_;
		UnlockDay_ = _1.UnlockDay_;
		FaBaoId_ = _1.FaBaoId_;
		FaBaoLevel_ = _1.FaBaoLevel_;
		BattleSceneId_ = _1.BattleSceneId_;
		FirstEnergySuccess_ = _1.FirstEnergySuccess_;
		EnergySuccess_ = _1.EnergySuccess_;
		FirstCharacterExpReward_ = _1.FirstCharacterExpReward_;
		CharacterExpReward_ = _1.CharacterExpReward_;
		FirstPlayerExp_ = _1.FirstPlayerExp_;
		PlayerExp_ = _1.PlayerExp_;
		Monsters_ = _1.Monsters_.Clone();
		MonsterSkills_ = _1.MonsterSkills_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeLevelInfo Clone()
	{
		return new ConfigDataFaBaoChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (LevelDifficulty != _1.LevelDifficulty)
		{
			return false;
		}
		if (LevelNumber != _1.LevelNumber)
		{
			return false;
		}
		if (UnlockDay != _1.UnlockDay)
		{
			return false;
		}
		if (FaBaoId != _1.FaBaoId)
		{
			return false;
		}
		if (FaBaoLevel != _1.FaBaoLevel)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (FirstEnergySuccess != _1.FirstEnergySuccess)
		{
			return false;
		}
		if (EnergySuccess != _1.EnergySuccess)
		{
			return false;
		}
		if (FirstCharacterExpReward != _1.FirstCharacterExpReward)
		{
			return false;
		}
		if (CharacterExpReward != _1.CharacterExpReward)
		{
			return false;
		}
		if (FirstPlayerExp != _1.FirstPlayerExp)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (!Monsters_.Equals(_1.Monsters_))
		{
			return false;
		}
		if (!MonsterSkills_.Equals(_1.MonsterSkills_))
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LevelDifficulty != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelDifficulty);
		}
		if (LevelNumber != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LevelNumber);
		}
		if (UnlockDay != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UnlockDay);
		}
		if (FaBaoId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FaBaoId);
		}
		if (FaBaoLevel != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FaBaoLevel);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BattleSceneId);
		}
		if (FirstEnergySuccess != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(EnergySuccess);
		}
		if (FirstCharacterExpReward != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(CharacterExpReward);
		}
		if (FirstPlayerExp != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(FirstPlayerExp);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(PlayerExp);
		}
		Monsters_.WriteTo(_1, _repeated_Monsters_codec);
		MonsterSkills_.WriteTo(_1, _repeated_MonsterSkills_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataFaBaoChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LevelDifficulty != 0)
		{
			LevelDifficulty = _1.LevelDifficulty;
		}
		if (_1.LevelNumber != 0)
		{
			LevelNumber = _1.LevelNumber;
		}
		if (_1.UnlockDay != 0)
		{
			UnlockDay = _1.UnlockDay;
		}
		if (_1.FaBaoId != 0)
		{
			FaBaoId = _1.FaBaoId;
		}
		if (_1.FaBaoLevel != 0)
		{
			FaBaoLevel = _1.FaBaoLevel;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = _1.FirstEnergySuccess;
		}
		if (_1.EnergySuccess != 0)
		{
			EnergySuccess = _1.EnergySuccess;
		}
		if (_1.FirstCharacterExpReward != 0)
		{
			FirstCharacterExpReward = _1.FirstCharacterExpReward;
		}
		if (_1.CharacterExpReward != 0)
		{
			CharacterExpReward = _1.CharacterExpReward;
		}
		if (_1.FirstPlayerExp != 0)
		{
			FirstPlayerExp = _1.FirstPlayerExp;
		}
		if (_1.PlayerExp != 0)
		{
			PlayerExp = _1.PlayerExp;
		}
		if (Monsters_ == CommonFields.DefaultInts)
		{
			Monsters_ = CommonFields.TempInts;
			Monsters_.Add(_1.Monsters_);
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
			Monsters_.Add(_1.Monsters_);
		}
		if (MonsterSkills_ == CommonFields.DefaultInts)
		{
			MonsterSkills_ = CommonFields.TempInts;
			MonsterSkills_.Add(_1.MonsterSkills_);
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
			MonsterSkills_.Add(_1.MonsterSkills_);
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				LevelDifficulty = _1.ReadInt32();
				break;
			case 32u:
				LevelNumber = _1.ReadInt32();
				break;
			case 40u:
				UnlockDay = _1.ReadInt32();
				break;
			case 48u:
				FaBaoId = _1.ReadInt32();
				break;
			case 56u:
				FaBaoLevel = _1.ReadInt32();
				break;
			case 64u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 72u:
				FirstEnergySuccess = _1.ReadInt32();
				break;
			case 80u:
				EnergySuccess = _1.ReadInt32();
				break;
			case 88u:
				FirstCharacterExpReward = _1.ReadInt32();
				break;
			case 96u:
				CharacterExpReward = _1.ReadInt32();
				break;
			case 104u:
				FirstPlayerExp = _1.ReadInt32();
				break;
			case 112u:
				PlayerExp = _1.ReadInt32();
				break;
			case 120u:
			case 122u:
				if (Monsters_ == CommonFields.DefaultInts)
				{
					Monsters_ = CommonFields.TempInts;
					Monsters_.AddEntriesFrom(_1, _repeated_Monsters_codec);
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
					Monsters_.AddEntriesFrom(_1, _repeated_Monsters_codec);
				}
				break;
			case 128u:
			case 130u:
				if (MonsterSkills_ == CommonFields.DefaultInts)
				{
					MonsterSkills_ = CommonFields.TempInts;
					MonsterSkills_.AddEntriesFrom(_1, _repeated_MonsterSkills_codec);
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
					MonsterSkills_.AddEntriesFrom(_1, _repeated_MonsterSkills_codec);
				}
				break;
			case 138u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
