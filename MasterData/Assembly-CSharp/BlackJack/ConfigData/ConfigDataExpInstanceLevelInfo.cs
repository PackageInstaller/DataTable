using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataExpInstanceLevelInfo : IMessage<ConfigDataExpInstanceLevelInfo>, IMessage, IEquatable<ConfigDataExpInstanceLevelInfo>, IDeepCloneable<ConfigDataExpInstanceLevelInfo>
{
	private static readonly MessageParser<ConfigDataExpInstanceLevelInfo> _parser = new MessageParser<ConfigDataExpInstanceLevelInfo>(() => new ConfigDataExpInstanceLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int OpenPlayerLevelFieldNumber = 4;

	private int OpenPlayerLevel_;

	public const int EnergySuccessFieldNumber = 5;

	private int EnergySuccess_;

	public const int EnergyFailFieldNumber = 6;

	private int EnergyFail_;

	public const int TeamRetreatEnergyFieldNumber = 7;

	private int TeamRetreatEnergy_;

	public const int MonsterLevelFieldNumber = 8;

	private int MonsterLevel_;

	public const int BattleSceneIdFieldNumber = 9;

	private int BattleSceneId_;

	public const int TeamBattleSceneIdFieldNumber = 10;

	private int TeamBattleSceneId_;

	public const int BuffFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_Buff_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> Buff_ = CommonFields.DefaultInts;

	public const int PlayerExpFieldNumber = 12;

	private int PlayerExp_;

	public const int CharExpFieldNumber = 13;

	private int CharExp_;

	public const int DropIdFieldNumber = 14;

	private int DropId_;

	public const int DailyDropIdFieldNumber = 15;

	private int DailyDropId_;

	public const int FirstRewardDropIdFieldNumber = 16;

	private int FirstRewardDropId_;

	public const int TeamPlusDropIdFieldNumber = 17;

	private int TeamPlusDropId_;

	public const int SweepPlusDropIdFieldNumber = 18;

	private int SweepPlusDropId_;

	public const int NoviceSpeedRewardFieldNumber = 19;

	private int NoviceSpeedReward_;

	public const int StrategyFieldNumber = 20;

	private string Strategy_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataExpInstanceLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataExpInstanceLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int OpenPlayerLevel
	{
		get
		{
			return OpenPlayerLevel_;
		}
		set
		{
			OpenPlayerLevel_ = value;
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
	public ConfigDataExpInstanceLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataExpInstanceLevelInfo(ConfigDataExpInstanceLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		OpenPlayerLevel_ = _1.OpenPlayerLevel_;
		EnergySuccess_ = _1.EnergySuccess_;
		EnergyFail_ = _1.EnergyFail_;
		TeamRetreatEnergy_ = _1.TeamRetreatEnergy_;
		MonsterLevel_ = _1.MonsterLevel_;
		BattleSceneId_ = _1.BattleSceneId_;
		TeamBattleSceneId_ = _1.TeamBattleSceneId_;
		Buff_ = _1.Buff_.Clone();
		PlayerExp_ = _1.PlayerExp_;
		CharExp_ = _1.CharExp_;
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
	public ConfigDataExpInstanceLevelInfo Clone()
	{
		return new ConfigDataExpInstanceLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataExpInstanceLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExpInstanceLevelInfo _1)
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
		if (OpenPlayerLevel != _1.OpenPlayerLevel)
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
		if (OpenPlayerLevel != 0)
		{
			num ^= OpenPlayerLevel.GetHashCode();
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
		if (OpenPlayerLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(OpenPlayerLevel);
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
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(BattleSceneId);
		}
		if (TeamBattleSceneId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(TeamBattleSceneId);
		}
		Buff_.WriteTo(_1, _repeated_Buff_codec);
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(PlayerExp);
		}
		if (CharExp != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(CharExp);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(DropId);
		}
		if (DailyDropId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(DailyDropId);
		}
		if (FirstRewardDropId != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(FirstRewardDropId);
		}
		if (TeamPlusDropId != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(TeamPlusDropId);
		}
		if (SweepPlusDropId != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(SweepPlusDropId);
		}
		if (NoviceSpeedReward != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(NoviceSpeedReward);
		}
		if (Strategy.Length != 0)
		{
			_1.WriteRawTag(162, 1);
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
		if (OpenPlayerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpenPlayerLevel);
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
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (DailyDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyDropId);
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
	public void MergeFrom(ConfigDataExpInstanceLevelInfo _1)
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
		if (_1.OpenPlayerLevel != 0)
		{
			OpenPlayerLevel = _1.OpenPlayerLevel;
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
				OpenPlayerLevel = _1.ReadInt32();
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
			case 72u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 80u:
				TeamBattleSceneId = _1.ReadInt32();
				break;
			case 88u:
			case 90u:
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
			case 96u:
				PlayerExp = _1.ReadInt32();
				break;
			case 104u:
				CharExp = _1.ReadInt32();
				break;
			case 112u:
				DropId = _1.ReadInt32();
				break;
			case 120u:
				DailyDropId = _1.ReadInt32();
				break;
			case 128u:
				FirstRewardDropId = _1.ReadInt32();
				break;
			case 136u:
				TeamPlusDropId = _1.ReadInt32();
				break;
			case 144u:
				SweepPlusDropId = _1.ReadInt32();
				break;
			case 152u:
				NoviceSpeedReward = _1.ReadInt32();
				break;
			case 162u:
				Strategy = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
