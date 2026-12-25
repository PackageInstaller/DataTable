using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataArrestWarrantLevelInfo : IMessage<ConfigDataArrestWarrantLevelInfo>, IMessage, IEquatable<ConfigDataArrestWarrantLevelInfo>, IDeepCloneable<ConfigDataArrestWarrantLevelInfo>
{
	public List<ConfigDataBanditInfo> m_banditInfos;

	public ConfigDataBattleSceneInfo m_battleInfo;

	private static readonly MessageParser<ConfigDataArrestWarrantLevelInfo> _parser = new MessageParser<ConfigDataArrestWarrantLevelInfo>(() => new ConfigDataArrestWarrantLevelInfo());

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

	public const int TicketCostFieldNumber = 7;

	private int TicketCost_;

	public const int BattleSceneIdFieldNumber = 8;

	private int BattleSceneId_;

	public const int MonsterLevelFieldNumber = 9;

	private int MonsterLevel_;

	public const int PlayerExpFieldNumber = 10;

	private int PlayerExp_;

	public const int CharExpFieldNumber = 11;

	private int CharExp_;

	public const int Bandits_IDFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_Bandits_ID_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> Bandits_ID_ = CommonFields.DefaultInts;

	public const int FullMoneyFieldNumber = 13;

	private int FullMoney_;

	public const int IconFieldNumber = 14;

	private string Icon_ = "";

	public const int NoviceSpeedRewardFieldNumber = 15;

	private int NoviceSpeedReward_;

	public const int StrategyStrKeyFieldNumber = 16;

	private string StrategyStrKey_ = "";

	public const int OfficerNameStrKeyFieldNumber = 17;

	private string OfficerNameStrKey_ = "";

	public const int TargetNameStrKeyFieldNumber = 18;

	private string TargetNameStrKey_ = "";

	public const int TitleNameStrKeyFieldNumber = 19;

	private string TitleNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataArrestWarrantLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataArrestWarrantLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int TicketCost
	{
		get
		{
			return TicketCost_;
		}
		set
		{
			TicketCost_ = value;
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
	public RepeatedField<int> Bandits_ID => Bandits_ID_;

	[DebuggerNonUserCode]
	public int FullMoney
	{
		get
		{
			return FullMoney_;
		}
		set
		{
			FullMoney_ = value;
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
	public string StrategyStrKey
	{
		get
		{
			return StrategyStrKey_;
		}
		set
		{
			StrategyStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Strategy => ConfigDataUtils._0024Shb(StrategyStrKey);

	[DebuggerNonUserCode]
	public string OfficerNameStrKey
	{
		get
		{
			return OfficerNameStrKey_;
		}
		set
		{
			OfficerNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string OfficerName => ConfigDataUtils._0024Shb(OfficerNameStrKey);

	[DebuggerNonUserCode]
	public string TargetNameStrKey
	{
		get
		{
			return TargetNameStrKey_;
		}
		set
		{
			TargetNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TargetName => ConfigDataUtils._0024Shb(TargetNameStrKey);

	[DebuggerNonUserCode]
	public string TitleNameStrKey
	{
		get
		{
			return TitleNameStrKey_;
		}
		set
		{
			TitleNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TitleName => ConfigDataUtils._0024Shb(TitleNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataArrestWarrantLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArrestWarrantLevelInfo(ConfigDataArrestWarrantLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		OpenPlayerLevel_ = p1.OpenPlayerLevel_;
		EnergySuccess_ = p1.EnergySuccess_;
		EnergyFail_ = p1.EnergyFail_;
		TicketCost_ = p1.TicketCost_;
		BattleSceneId_ = p1.BattleSceneId_;
		MonsterLevel_ = p1.MonsterLevel_;
		PlayerExp_ = p1.PlayerExp_;
		CharExp_ = p1.CharExp_;
		Bandits_ID_ = p1.Bandits_ID_.Clone();
		FullMoney_ = p1.FullMoney_;
		Icon_ = p1.Icon_;
		NoviceSpeedReward_ = p1.NoviceSpeedReward_;
		StrategyStrKey_ = p1.StrategyStrKey_;
		OfficerNameStrKey_ = p1.OfficerNameStrKey_;
		TargetNameStrKey_ = p1.TargetNameStrKey_;
		TitleNameStrKey_ = p1.TitleNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArrestWarrantLevelInfo Clone()
	{
		return new ConfigDataArrestWarrantLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataArrestWarrantLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArrestWarrantLevelInfo p1)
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
		if (Name != p1.Name)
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
		if (TicketCost != p1.TicketCost)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (MonsterLevel != p1.MonsterLevel)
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
		if (!Bandits_ID_.Equals(p1.Bandits_ID_))
		{
			return false;
		}
		if (FullMoney != p1.FullMoney)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (NoviceSpeedReward != p1.NoviceSpeedReward)
		{
			return false;
		}
		if (StrategyStrKey != p1.StrategyStrKey)
		{
			return false;
		}
		if (OfficerNameStrKey != p1.OfficerNameStrKey)
		{
			return false;
		}
		if (TargetNameStrKey != p1.TargetNameStrKey)
		{
			return false;
		}
		if (TitleNameStrKey != p1.TitleNameStrKey)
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
		if (TicketCost != 0)
		{
			num ^= TicketCost.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (MonsterLevel != 0)
		{
			num ^= MonsterLevel.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (CharExp != 0)
		{
			num ^= CharExp.GetHashCode();
		}
		num ^= Bandits_ID_.GetHashCode();
		if (FullMoney != 0)
		{
			num ^= FullMoney.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (NoviceSpeedReward != 0)
		{
			num ^= NoviceSpeedReward.GetHashCode();
		}
		if (StrategyStrKey.Length != 0)
		{
			num ^= StrategyStrKey.GetHashCode();
		}
		if (OfficerNameStrKey.Length != 0)
		{
			num ^= OfficerNameStrKey.GetHashCode();
		}
		if (TargetNameStrKey.Length != 0)
		{
			num ^= TargetNameStrKey.GetHashCode();
		}
		if (TitleNameStrKey.Length != 0)
		{
			num ^= TitleNameStrKey.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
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
		if (TicketCost != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(TicketCost);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattleSceneId);
		}
		if (MonsterLevel != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(MonsterLevel);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(PlayerExp);
		}
		if (CharExp != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(CharExp);
		}
		Bandits_ID_.WriteTo(p1, _repeated_Bandits_ID_codec);
		if (FullMoney != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(FullMoney);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(Icon);
		}
		if (NoviceSpeedReward != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(NoviceSpeedReward);
		}
		if (StrategyStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(StrategyStrKey);
		}
		if (OfficerNameStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(OfficerNameStrKey);
		}
		if (TargetNameStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(TargetNameStrKey);
		}
		if (TitleNameStrKey.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(TitleNameStrKey);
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
		if (TicketCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TicketCost);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (MonsterLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterLevel);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (CharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExp);
		}
		num += Bandits_ID_.CalculateSize(_repeated_Bandits_ID_codec);
		if (FullMoney != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FullMoney);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (NoviceSpeedReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NoviceSpeedReward);
		}
		if (StrategyStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(StrategyStrKey);
		}
		if (OfficerNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(OfficerNameStrKey);
		}
		if (TargetNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TargetNameStrKey);
		}
		if (TitleNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TitleNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataArrestWarrantLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Name.Length != 0)
		{
			Name = p1.Name;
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
		if (p1.TicketCost != 0)
		{
			TicketCost = p1.TicketCost;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.MonsterLevel != 0)
		{
			MonsterLevel = p1.MonsterLevel;
		}
		if (p1.PlayerExp != 0)
		{
			PlayerExp = p1.PlayerExp;
		}
		if (p1.CharExp != 0)
		{
			CharExp = p1.CharExp;
		}
		if (Bandits_ID_ == CommonFields.DefaultInts)
		{
			Bandits_ID_ = CommonFields.TempInts;
			Bandits_ID_.Add(p1.Bandits_ID_);
			if (Bandits_ID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Bandits_ID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Bandits_ID_.Add(p1.Bandits_ID_);
		}
		if (p1.FullMoney != 0)
		{
			FullMoney = p1.FullMoney;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.NoviceSpeedReward != 0)
		{
			NoviceSpeedReward = p1.NoviceSpeedReward;
		}
		if (p1.StrategyStrKey.Length != 0)
		{
			StrategyStrKey = p1.StrategyStrKey;
		}
		if (p1.OfficerNameStrKey.Length != 0)
		{
			OfficerNameStrKey = p1.OfficerNameStrKey;
		}
		if (p1.TargetNameStrKey.Length != 0)
		{
			TargetNameStrKey = p1.TargetNameStrKey;
		}
		if (p1.TitleNameStrKey.Length != 0)
		{
			TitleNameStrKey = p1.TitleNameStrKey;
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
			case 26u:
				Name = string.Intern(p1.ReadString());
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
				TicketCost = p1.ReadInt32();
				break;
			case 64u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 72u:
				MonsterLevel = p1.ReadInt32();
				break;
			case 80u:
				PlayerExp = p1.ReadInt32();
				break;
			case 88u:
				CharExp = p1.ReadInt32();
				break;
			case 96u:
			case 98u:
				if (Bandits_ID_ == CommonFields.DefaultInts)
				{
					Bandits_ID_ = CommonFields.TempInts;
					Bandits_ID_.AddEntriesFrom(p1, _repeated_Bandits_ID_codec);
					if (Bandits_ID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Bandits_ID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Bandits_ID_.AddEntriesFrom(p1, _repeated_Bandits_ID_codec);
				}
				break;
			case 104u:
				FullMoney = p1.ReadInt32();
				break;
			case 114u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 120u:
				NoviceSpeedReward = p1.ReadInt32();
				break;
			case 130u:
				StrategyStrKey = string.Intern(p1.ReadString());
				break;
			case 138u:
				OfficerNameStrKey = string.Intern(p1.ReadString());
				break;
			case 146u:
				TargetNameStrKey = string.Intern(p1.ReadString());
				break;
			case 154u:
				TitleNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
