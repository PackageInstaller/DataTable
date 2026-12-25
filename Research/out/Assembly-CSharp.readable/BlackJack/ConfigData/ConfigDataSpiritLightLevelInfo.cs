using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSpiritLightLevelInfo : IMessage<ConfigDataSpiritLightLevelInfo>, IMessage, IEquatable<ConfigDataSpiritLightLevelInfo>, IDeepCloneable<ConfigDataSpiritLightLevelInfo>
{
	public ConfigDataBattleSceneInfo m_battleInfo;

	public ConfigDataSpiritLightInfo m_spiritLightInfo;

	private static readonly MessageParser<ConfigDataSpiritLightLevelInfo> _parser = new MessageParser<ConfigDataSpiritLightLevelInfo>(() => new ConfigDataSpiritLightLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PreLevelFieldNumber = 3;

	private int PreLevel_;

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

	public const int GoldFieldNumber = 14;

	private int Gold_;

	public const int DropIdFieldNumber = 15;

	private int DropId_;

	public const int DailyDropIdFieldNumber = 16;

	private int DailyDropId_;

	public const int FirstRewardDropIdFieldNumber = 17;

	private int FirstRewardDropId_;

	public const int TeamPlusDropIdFieldNumber = 18;

	private int TeamPlusDropId_;

	public const int SweepPlusDropIdFieldNumber = 19;

	private int SweepPlusDropId_;

	public const int NoviceSpeedRewardFieldNumber = 20;

	private int NoviceSpeedReward_;

	public const int IconFieldNumber = 21;

	private string Icon_ = "";

	public const int StrategyFieldNumber = 22;

	private string Strategy_ = "";

	public const int NameStrKeyFieldNumber = 23;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSpiritLightLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSpiritLightLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSpiritLightLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSpiritLightLevelInfo(ConfigDataSpiritLightLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PreLevel_ = p1.PreLevel_;
		OpenPlayerLevel_ = p1.OpenPlayerLevel_;
		EnergySuccess_ = p1.EnergySuccess_;
		EnergyFail_ = p1.EnergyFail_;
		TeamRetreatEnergy_ = p1.TeamRetreatEnergy_;
		MonsterLevel_ = p1.MonsterLevel_;
		BattleSceneId_ = p1.BattleSceneId_;
		TeamBattleSceneId_ = p1.TeamBattleSceneId_;
		Buff_ = p1.Buff_.Clone();
		PlayerExp_ = p1.PlayerExp_;
		CharExp_ = p1.CharExp_;
		Gold_ = p1.Gold_;
		DropId_ = p1.DropId_;
		DailyDropId_ = p1.DailyDropId_;
		FirstRewardDropId_ = p1.FirstRewardDropId_;
		TeamPlusDropId_ = p1.TeamPlusDropId_;
		SweepPlusDropId_ = p1.SweepPlusDropId_;
		NoviceSpeedReward_ = p1.NoviceSpeedReward_;
		Icon_ = p1.Icon_;
		Strategy_ = p1.Strategy_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpiritLightLevelInfo Clone()
	{
		return new ConfigDataSpiritLightLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSpiritLightLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpiritLightLevelInfo p1)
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
		if (PreLevel != p1.PreLevel)
		{
			return false;
		}
		if (OpenPlayerLevel != p1.OpenPlayerLevel)
		{
			return false;
		}
		if (EnergySuccess != p1.EnergySuccess)
		{
			return false;
		}
		if (EnergyFail != p1.EnergyFail)
		{
			return false;
		}
		if (TeamRetreatEnergy != p1.TeamRetreatEnergy)
		{
			return false;
		}
		if (MonsterLevel != p1.MonsterLevel)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (TeamBattleSceneId != p1.TeamBattleSceneId)
		{
			return false;
		}
		if (!Buff_.Equals(p1.Buff_))
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (CharExp != p1.CharExp)
		{
			return false;
		}
		if (Gold != p1.Gold)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (DailyDropId != p1.DailyDropId)
		{
			return false;
		}
		if (FirstRewardDropId != p1.FirstRewardDropId)
		{
			return false;
		}
		if (TeamPlusDropId != p1.TeamPlusDropId)
		{
			return false;
		}
		if (SweepPlusDropId != p1.SweepPlusDropId)
		{
			return false;
		}
		if (NoviceSpeedReward != p1.NoviceSpeedReward)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (Strategy != p1.Strategy)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (PreLevel != 0)
		{
			num ^= PreLevel.GetHashCode();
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
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (Strategy.Length != 0)
		{
			num ^= Strategy.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (PreLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PreLevel);
		}
		if (OpenPlayerLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(OpenPlayerLevel);
		}
		if (EnergySuccess != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EnergyFail);
		}
		if (TeamRetreatEnergy != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(TeamRetreatEnergy);
		}
		if (MonsterLevel != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(MonsterLevel);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(BattleSceneId);
		}
		if (TeamBattleSceneId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(TeamBattleSceneId);
		}
		Buff_.WriteTo(p1, _repeated_Buff_codec);
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(PlayerExp);
		}
		if (CharExp != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(CharExp);
		}
		if (Gold != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(Gold);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(DropId);
		}
		if (DailyDropId != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(DailyDropId);
		}
		if (FirstRewardDropId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(FirstRewardDropId);
		}
		if (TeamPlusDropId != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(TeamPlusDropId);
		}
		if (SweepPlusDropId != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(SweepPlusDropId);
		}
		if (NoviceSpeedReward != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(NoviceSpeedReward);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteString(Icon);
		}
		if (Strategy.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(Strategy);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(186, 1);
			p1.WriteString(NameStrKey);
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
		if (PreLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreLevel);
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
		if (Gold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Gold);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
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
		if (Icon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (Strategy.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Strategy);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSpiritLightLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PreLevel != 0)
		{
			PreLevel = p1.PreLevel;
		}
		if (p1.OpenPlayerLevel != 0)
		{
			OpenPlayerLevel = p1.OpenPlayerLevel;
		}
		if (p1.EnergySuccess != 0)
		{
			EnergySuccess = p1.EnergySuccess;
		}
		if (p1.EnergyFail != 0)
		{
			EnergyFail = p1.EnergyFail;
		}
		if (p1.TeamRetreatEnergy != 0)
		{
			TeamRetreatEnergy = p1.TeamRetreatEnergy;
		}
		if (p1.MonsterLevel != 0)
		{
			MonsterLevel = p1.MonsterLevel;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.TeamBattleSceneId != 0)
		{
			TeamBattleSceneId = p1.TeamBattleSceneId;
		}
		if (Buff_ == CommonFields.DefaultInts)
		{
			Buff_ = CommonFields.TempInts;
			Buff_.Add(p1.Buff_);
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
			Buff_.Add(p1.Buff_);
		}
		if (p1.PlayerExp != 0)
		{
			PlayerExp = p1.PlayerExp;
		}
		if (p1.CharExp != 0)
		{
			CharExp = p1.CharExp;
		}
		if (p1.Gold != 0)
		{
			Gold = p1.Gold;
		}
		if (p1.DropId != 0)
		{
			DropId = p1.DropId;
		}
		if (p1.DailyDropId != 0)
		{
			DailyDropId = p1.DailyDropId;
		}
		if (p1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = p1.FirstRewardDropId;
		}
		if (p1.TeamPlusDropId != 0)
		{
			TeamPlusDropId = p1.TeamPlusDropId;
		}
		if (p1.SweepPlusDropId != 0)
		{
			SweepPlusDropId = p1.SweepPlusDropId;
		}
		if (p1.NoviceSpeedReward != 0)
		{
			NoviceSpeedReward = p1.NoviceSpeedReward;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.Strategy.Length != 0)
		{
			Strategy = p1.Strategy;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				PreLevel = p1.ReadInt32();
				break;
			case 32u:
				OpenPlayerLevel = p1.ReadInt32();
				break;
			case 40u:
				EnergySuccess = p1.ReadInt32();
				break;
			case 48u:
				EnergyFail = p1.ReadInt32();
				break;
			case 56u:
				TeamRetreatEnergy = p1.ReadInt32();
				break;
			case 64u:
				MonsterLevel = p1.ReadInt32();
				break;
			case 72u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 80u:
				TeamBattleSceneId = p1.ReadInt32();
				break;
			case 88u:
			case 90u:
				if (Buff_ == CommonFields.DefaultInts)
				{
					Buff_ = CommonFields.TempInts;
					Buff_.AddEntriesFrom(p1, _repeated_Buff_codec);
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
					Buff_.AddEntriesFrom(p1, _repeated_Buff_codec);
				}
				break;
			case 96u:
				PlayerExp = p1.ReadInt32();
				break;
			case 104u:
				CharExp = p1.ReadInt32();
				break;
			case 112u:
				Gold = p1.ReadInt32();
				break;
			case 120u:
				DropId = p1.ReadInt32();
				break;
			case 128u:
				DailyDropId = p1.ReadInt32();
				break;
			case 136u:
				FirstRewardDropId = p1.ReadInt32();
				break;
			case 144u:
				TeamPlusDropId = p1.ReadInt32();
				break;
			case 152u:
				SweepPlusDropId = p1.ReadInt32();
				break;
			case 160u:
				NoviceSpeedReward = p1.ReadInt32();
				break;
			case 170u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 178u:
				Strategy = string.Intern(p1.ReadString());
				break;
			case 186u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
