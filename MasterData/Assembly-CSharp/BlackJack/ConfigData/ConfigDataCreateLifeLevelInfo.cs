using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCreateLifeLevelInfo : IMessage<ConfigDataCreateLifeLevelInfo>, IMessage, IEquatable<ConfigDataCreateLifeLevelInfo>, IDeepCloneable<ConfigDataCreateLifeLevelInfo>
{
	public ConfigDataBattleSceneInfo m_battleInfo;

	public ConfigDataCreateLifeInfo m_createLifeInfo;

	private static readonly MessageParser<ConfigDataCreateLifeLevelInfo> _parser = new MessageParser<ConfigDataCreateLifeLevelInfo>(() => new ConfigDataCreateLifeLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int PreLevelFieldNumber = 4;

	private int PreLevel_;

	public const int EnergySuccessFieldNumber = 5;

	private int EnergySuccess_;

	public const int EnergyFailFieldNumber = 6;

	private int EnergyFail_;

	public const int TeamRetreatEnergyFieldNumber = 7;

	private int TeamRetreatEnergy_;

	public const int MonsterLevelFieldNumber = 8;

	private int MonsterLevel_;

	public const int HardDescFieldNumber = 9;

	private string HardDesc_ = "";

	public const int BattleSceneIdFieldNumber = 10;

	private int BattleSceneId_;

	public const int TeamBattleSceneIdFieldNumber = 11;

	private int TeamBattleSceneId_;

	public const int BuffFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_Buff_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> Buff_ = CommonFields.DefaultInts;

	public const int PlayerExpFieldNumber = 13;

	private int PlayerExp_;

	public const int CharExpFieldNumber = 14;

	private int CharExp_;

	public const int GoldFieldNumber = 15;

	private int Gold_;

	public const int DropIdFieldNumber = 16;

	private int DropId_;

	public const int DailyDropIdFieldNumber = 17;

	private int DailyDropId_;

	public const int FirstRewardDropIdFieldNumber = 18;

	private int FirstRewardDropId_;

	public const int TeamPlusDropIdFieldNumber = 19;

	private int TeamPlusDropId_;

	public const int SweepPlusDropIdFieldNumber = 20;

	private int SweepPlusDropId_;

	public const int NoviceSpeedRewardFieldNumber = 21;

	private int NoviceSpeedReward_;

	public const int StrategyFieldNumber = 22;

	private string Strategy_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCreateLifeLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCreateLifeLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PreLevel
	{
		get
		{
			return PreLevel_;
		}
		set
		{
			PreLevel_ = value;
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
	public int EnergyFail
	{
		get
		{
			return EnergyFail_;
		}
		set
		{
			EnergyFail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamRetreatEnergy
	{
		get
		{
			return TeamRetreatEnergy_;
		}
		set
		{
			TeamRetreatEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterLevel
	{
		get
		{
			return MonsterLevel_;
		}
		set
		{
			MonsterLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HardDesc
	{
		get
		{
			return HardDesc_;
		}
		set
		{
			HardDesc_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public int TeamBattleSceneId
	{
		get
		{
			return TeamBattleSceneId_;
		}
		set
		{
			TeamBattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Buff => Buff_;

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
	public int CharExp
	{
		get
		{
			return CharExp_;
		}
		set
		{
			CharExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Gold
	{
		get
		{
			return Gold_;
		}
		set
		{
			Gold_ = value;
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
	public int DailyDropId
	{
		get
		{
			return DailyDropId_;
		}
		set
		{
			DailyDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstRewardDropId
	{
		get
		{
			return FirstRewardDropId_;
		}
		set
		{
			FirstRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamPlusDropId
	{
		get
		{
			return TeamPlusDropId_;
		}
		set
		{
			TeamPlusDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepPlusDropId
	{
		get
		{
			return SweepPlusDropId_;
		}
		set
		{
			SweepPlusDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NoviceSpeedReward
	{
		get
		{
			return NoviceSpeedReward_;
		}
		set
		{
			NoviceSpeedReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Strategy
	{
		get
		{
			return Strategy_;
		}
		set
		{
			Strategy_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCreateLifeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCreateLifeLevelInfo(ConfigDataCreateLifeLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		PreLevel_ = _1.PreLevel_;
		EnergySuccess_ = _1.EnergySuccess_;
		EnergyFail_ = _1.EnergyFail_;
		TeamRetreatEnergy_ = _1.TeamRetreatEnergy_;
		MonsterLevel_ = _1.MonsterLevel_;
		HardDesc_ = _1.HardDesc_;
		BattleSceneId_ = _1.BattleSceneId_;
		TeamBattleSceneId_ = _1.TeamBattleSceneId_;
		Buff_ = _1.Buff_.Clone();
		PlayerExp_ = _1.PlayerExp_;
		CharExp_ = _1.CharExp_;
		Gold_ = _1.Gold_;
		DropId_ = _1.DropId_;
		DailyDropId_ = _1.DailyDropId_;
		FirstRewardDropId_ = _1.FirstRewardDropId_;
		TeamPlusDropId_ = _1.TeamPlusDropId_;
		SweepPlusDropId_ = _1.SweepPlusDropId_;
		NoviceSpeedReward_ = _1.NoviceSpeedReward_;
		Strategy_ = _1.Strategy_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCreateLifeLevelInfo Clone()
	{
		return new ConfigDataCreateLifeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCreateLifeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCreateLifeLevelInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (PreLevel != _1.PreLevel)
		{
			return false;
		}
		if (EnergySuccess != _1.EnergySuccess)
		{
			return false;
		}
		if (EnergyFail != _1.EnergyFail)
		{
			return false;
		}
		if (TeamRetreatEnergy != _1.TeamRetreatEnergy)
		{
			return false;
		}
		if (MonsterLevel != _1.MonsterLevel)
		{
			return false;
		}
		if (HardDesc != _1.HardDesc)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (TeamBattleSceneId != _1.TeamBattleSceneId)
		{
			return false;
		}
		if (!Buff_.Equals(_1.Buff_))
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (CharExp != _1.CharExp)
		{
			return false;
		}
		if (Gold != _1.Gold)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (DailyDropId != _1.DailyDropId)
		{
			return false;
		}
		if (FirstRewardDropId != _1.FirstRewardDropId)
		{
			return false;
		}
		if (TeamPlusDropId != _1.TeamPlusDropId)
		{
			return false;
		}
		if (SweepPlusDropId != _1.SweepPlusDropId)
		{
			return false;
		}
		if (NoviceSpeedReward != _1.NoviceSpeedReward)
		{
			return false;
		}
		if (Strategy != _1.Strategy)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (PreLevel != 0)
		{
			num ^= PreLevel.GetHashCode();
		}
		if (EnergySuccess != 0)
		{
			num ^= EnergySuccess.GetHashCode();
		}
		if (EnergyFail != 0)
		{
			num ^= EnergyFail.GetHashCode();
		}
		if (TeamRetreatEnergy != 0)
		{
			num ^= TeamRetreatEnergy.GetHashCode();
		}
		if (MonsterLevel != 0)
		{
			num ^= MonsterLevel.GetHashCode();
		}
		if (HardDesc.Length != 0)
		{
			num ^= HardDesc.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (TeamBattleSceneId != 0)
		{
			num ^= TeamBattleSceneId.GetHashCode();
		}
		num ^= Buff_.GetHashCode();
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (CharExp != 0)
		{
			num ^= CharExp.GetHashCode();
		}
		if (Gold != 0)
		{
			num ^= Gold.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (DailyDropId != 0)
		{
			num ^= DailyDropId.GetHashCode();
		}
		if (FirstRewardDropId != 0)
		{
			num ^= FirstRewardDropId.GetHashCode();
		}
		if (TeamPlusDropId != 0)
		{
			num ^= TeamPlusDropId.GetHashCode();
		}
		if (SweepPlusDropId != 0)
		{
			num ^= SweepPlusDropId.GetHashCode();
		}
		if (NoviceSpeedReward != 0)
		{
			num ^= NoviceSpeedReward.GetHashCode();
		}
		if (Strategy.Length != 0)
		{
			num ^= Strategy.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (PreLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PreLevel);
		}
		if (EnergySuccess != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(EnergyFail);
		}
		if (TeamRetreatEnergy != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(TeamRetreatEnergy);
		}
		if (MonsterLevel != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(MonsterLevel);
		}
		if (HardDesc.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(HardDesc);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(BattleSceneId);
		}
		if (TeamBattleSceneId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(TeamBattleSceneId);
		}
		Buff_.WriteTo(_1, _repeated_Buff_codec);
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(PlayerExp);
		}
		if (CharExp != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(CharExp);
		}
		if (Gold != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(Gold);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(DropId);
		}
		if (DailyDropId != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(DailyDropId);
		}
		if (FirstRewardDropId != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(FirstRewardDropId);
		}
		if (TeamPlusDropId != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(TeamPlusDropId);
		}
		if (SweepPlusDropId != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(SweepPlusDropId);
		}
		if (NoviceSpeedReward != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(NoviceSpeedReward);
		}
		if (Strategy.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(Strategy);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (PreLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreLevel);
		}
		if (EnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyFail);
		}
		if (TeamRetreatEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamRetreatEnergy);
		}
		if (MonsterLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterLevel);
		}
		if (HardDesc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HardDesc);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (TeamBattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamBattleSceneId);
		}
		num += Buff_.CalculateSize(_repeated_Buff_codec);
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (CharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExp);
		}
		if (Gold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Gold);
		}
		if (DropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (DailyDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DailyDropId);
		}
		if (FirstRewardDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstRewardDropId);
		}
		if (TeamPlusDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TeamPlusDropId);
		}
		if (SweepPlusDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SweepPlusDropId);
		}
		if (NoviceSpeedReward != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NoviceSpeedReward);
		}
		if (Strategy.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Strategy);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCreateLifeLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (_1.PreLevel != 0)
		{
			PreLevel = _1.PreLevel;
		}
		if (_1.EnergySuccess != 0)
		{
			EnergySuccess = _1.EnergySuccess;
		}
		if (_1.EnergyFail != 0)
		{
			EnergyFail = _1.EnergyFail;
		}
		if (_1.TeamRetreatEnergy != 0)
		{
			TeamRetreatEnergy = _1.TeamRetreatEnergy;
		}
		if (_1.MonsterLevel != 0)
		{
			MonsterLevel = _1.MonsterLevel;
		}
		if (_1.HardDesc.Length != 0)
		{
			HardDesc = _1.HardDesc;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.TeamBattleSceneId != 0)
		{
			TeamBattleSceneId = _1.TeamBattleSceneId;
		}
		if (Buff_ == CommonFields.DefaultInts)
		{
			Buff_ = CommonFields.TempInts;
			Buff_.Add(_1.Buff_);
			if (Buff_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Buff_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Buff_.Add(_1.Buff_);
		}
		if (_1.PlayerExp != 0)
		{
			PlayerExp = _1.PlayerExp;
		}
		if (_1.CharExp != 0)
		{
			CharExp = _1.CharExp;
		}
		if (_1.Gold != 0)
		{
			Gold = _1.Gold;
		}
		if (_1.DropId != 0)
		{
			DropId = _1.DropId;
		}
		if (_1.DailyDropId != 0)
		{
			DailyDropId = _1.DailyDropId;
		}
		if (_1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = _1.FirstRewardDropId;
		}
		if (_1.TeamPlusDropId != 0)
		{
			TeamPlusDropId = _1.TeamPlusDropId;
		}
		if (_1.SweepPlusDropId != 0)
		{
			SweepPlusDropId = _1.SweepPlusDropId;
		}
		if (_1.NoviceSpeedReward != 0)
		{
			NoviceSpeedReward = _1.NoviceSpeedReward;
		}
		if (_1.Strategy.Length != 0)
		{
			Strategy = _1.Strategy;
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
			case 26u:
				Name = string.Intern(_1.ReadString());
				break;
			case 32u:
				PreLevel = _1.ReadInt32();
				break;
			case 40u:
				EnergySuccess = _1.ReadInt32();
				break;
			case 48u:
				EnergyFail = _1.ReadInt32();
				break;
			case 56u:
				TeamRetreatEnergy = _1.ReadInt32();
				break;
			case 64u:
				MonsterLevel = _1.ReadInt32();
				break;
			case 74u:
				HardDesc = string.Intern(_1.ReadString());
				break;
			case 80u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 88u:
				TeamBattleSceneId = _1.ReadInt32();
				break;
			case 96u:
			case 98u:
				if (Buff_ == CommonFields.DefaultInts)
				{
					Buff_ = CommonFields.TempInts;
					Buff_.AddEntriesFrom(_1, _repeated_Buff_codec);
					if (Buff_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Buff_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Buff_.AddEntriesFrom(_1, _repeated_Buff_codec);
				}
				break;
			case 104u:
				PlayerExp = _1.ReadInt32();
				break;
			case 112u:
				CharExp = _1.ReadInt32();
				break;
			case 120u:
				Gold = _1.ReadInt32();
				break;
			case 128u:
				DropId = _1.ReadInt32();
				break;
			case 136u:
				DailyDropId = _1.ReadInt32();
				break;
			case 144u:
				FirstRewardDropId = _1.ReadInt32();
				break;
			case 152u:
				TeamPlusDropId = _1.ReadInt32();
				break;
			case 160u:
				SweepPlusDropId = _1.ReadInt32();
				break;
			case 168u:
				NoviceSpeedReward = _1.ReadInt32();
				break;
			case 178u:
				Strategy = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
