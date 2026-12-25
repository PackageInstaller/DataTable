using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationBossBattleInfo : IMessage<ConfigDataGDTribulationBossBattleInfo>, IMessage, IEquatable<ConfigDataGDTribulationBossBattleInfo>, IDeepCloneable<ConfigDataGDTribulationBossBattleInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationBossBattleInfo> _parser = new MessageParser<ConfigDataGDTribulationBossBattleInfo>(() => new ConfigDataGDTribulationBossBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NormalBattleIDFieldNumber = 3;

	private int NormalBattleID_;

	public const int BossIconResPathFieldNumber = 4;

	private string BossIconResPath_ = "";

	public const int HardBattleIDFieldNumber = 5;

	private int HardBattleID_;

	public const int NormalScoreBaseFieldNumber = 6;

	private int NormalScoreBase_;

	public const int HardScoreBaseFieldNumber = 7;

	private int HardScoreBase_;

	public const int NormalBaseScoreParaFieldNumber = 8;

	private int NormalBaseScorePara_;

	public const int HardBaseScoreParaFieldNumber = 9;

	private int HardBaseScorePara_;

	public const int ParamateRoundFieldNumber = 10;

	private int ParamateRound_;

	public const int ParamateTurnFieldNumber = 11;

	private int ParamateTurn_;

	public const int ParamateTeamFieldNumber = 12;

	private int ParamateTeam_;

	public const int ParamateDeathFieldNumber = 13;

	private int ParamateDeath_;

	public const int ParamateSPHeroFieldNumber = 14;

	private int ParamateSPHero_;

	public const int BattleRecordNumFieldNumber = 15;

	private int BattleRecordNum_;

	public const int DeforeDialogueIdFieldNumber = 16;

	private int DeforeDialogueId_;

	public const int AfterDialogueIdFieldNumber = 17;

	private int AfterDialogueId_;

	public const int DummyNameFieldNumber = 18;

	private string DummyName_ = "";

	public const int BossResPathFieldNumber = 19;

	private string BossResPath_ = "";

	public const int CricleResPathFieldNumber = 20;

	private string CricleResPath_ = "";

	public const int BossActorSignFieldNumber = 21;

	private ActorSign BossActorSign_;

	public const int NameStrKeyFieldNumber = 22;

	private string NameStrKey_ = "";

	public const int BossNameStrKeyFieldNumber = 23;

	private string BossNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationBossBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationBossBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NormalBattleID
	{
		get
		{
			return NormalBattleID_;
		}
		set
		{
			NormalBattleID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BossIconResPath
	{
		get
		{
			return BossIconResPath_;
		}
		set
		{
			BossIconResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int HardBattleID
	{
		get
		{
			return HardBattleID_;
		}
		set
		{
			HardBattleID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalScoreBase
	{
		get
		{
			return NormalScoreBase_;
		}
		set
		{
			NormalScoreBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HardScoreBase
	{
		get
		{
			return HardScoreBase_;
		}
		set
		{
			HardScoreBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalBaseScorePara
	{
		get
		{
			return NormalBaseScorePara_;
		}
		set
		{
			NormalBaseScorePara_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HardBaseScorePara
	{
		get
		{
			return HardBaseScorePara_;
		}
		set
		{
			HardBaseScorePara_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ParamateRound
	{
		get
		{
			return ParamateRound_;
		}
		set
		{
			ParamateRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ParamateTurn
	{
		get
		{
			return ParamateTurn_;
		}
		set
		{
			ParamateTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ParamateTeam
	{
		get
		{
			return ParamateTeam_;
		}
		set
		{
			ParamateTeam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ParamateDeath
	{
		get
		{
			return ParamateDeath_;
		}
		set
		{
			ParamateDeath_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ParamateSPHero
	{
		get
		{
			return ParamateSPHero_;
		}
		set
		{
			ParamateSPHero_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleRecordNum
	{
		get
		{
			return BattleRecordNum_;
		}
		set
		{
			BattleRecordNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DeforeDialogueId
	{
		get
		{
			return DeforeDialogueId_;
		}
		set
		{
			DeforeDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AfterDialogueId
	{
		get
		{
			return AfterDialogueId_;
		}
		set
		{
			AfterDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DummyName
	{
		get
		{
			return DummyName_;
		}
		set
		{
			DummyName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BossResPath
	{
		get
		{
			return BossResPath_;
		}
		set
		{
			BossResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CricleResPath
	{
		get
		{
			return CricleResPath_;
		}
		set
		{
			CricleResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ActorSign BossActorSign
	{
		get
		{
			return BossActorSign_;
		}
		set
		{
			BossActorSign_ = value;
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
	public string BossNameStrKey
	{
		get
		{
			return BossNameStrKey_;
		}
		set
		{
			BossNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BossName => ConfigDataUtils._0024Shb(BossNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationBossBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationBossBattleInfo(ConfigDataGDTribulationBossBattleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NormalBattleID_ = p1.NormalBattleID_;
		BossIconResPath_ = p1.BossIconResPath_;
		HardBattleID_ = p1.HardBattleID_;
		NormalScoreBase_ = p1.NormalScoreBase_;
		HardScoreBase_ = p1.HardScoreBase_;
		NormalBaseScorePara_ = p1.NormalBaseScorePara_;
		HardBaseScorePara_ = p1.HardBaseScorePara_;
		ParamateRound_ = p1.ParamateRound_;
		ParamateTurn_ = p1.ParamateTurn_;
		ParamateTeam_ = p1.ParamateTeam_;
		ParamateDeath_ = p1.ParamateDeath_;
		ParamateSPHero_ = p1.ParamateSPHero_;
		BattleRecordNum_ = p1.BattleRecordNum_;
		DeforeDialogueId_ = p1.DeforeDialogueId_;
		AfterDialogueId_ = p1.AfterDialogueId_;
		DummyName_ = p1.DummyName_;
		BossResPath_ = p1.BossResPath_;
		CricleResPath_ = p1.CricleResPath_;
		BossActorSign_ = p1.BossActorSign_;
		NameStrKey_ = p1.NameStrKey_;
		BossNameStrKey_ = p1.BossNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationBossBattleInfo Clone()
	{
		return new ConfigDataGDTribulationBossBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationBossBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationBossBattleInfo p1)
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
		if (NormalBattleID != p1.NormalBattleID)
		{
			return false;
		}
		if (BossIconResPath != p1.BossIconResPath)
		{
			return false;
		}
		if (HardBattleID != p1.HardBattleID)
		{
			return false;
		}
		if (NormalScoreBase != p1.NormalScoreBase)
		{
			return false;
		}
		if (HardScoreBase != p1.HardScoreBase)
		{
			return false;
		}
		if (NormalBaseScorePara != p1.NormalBaseScorePara)
		{
			return false;
		}
		if (HardBaseScorePara != p1.HardBaseScorePara)
		{
			return false;
		}
		if (ParamateRound != p1.ParamateRound)
		{
			return false;
		}
		if (ParamateTurn != p1.ParamateTurn)
		{
			return false;
		}
		if (ParamateTeam != p1.ParamateTeam)
		{
			return false;
		}
		if (ParamateDeath != p1.ParamateDeath)
		{
			return false;
		}
		if (ParamateSPHero != p1.ParamateSPHero)
		{
			return false;
		}
		if (BattleRecordNum != p1.BattleRecordNum)
		{
			return false;
		}
		if (DeforeDialogueId != p1.DeforeDialogueId)
		{
			return false;
		}
		if (AfterDialogueId != p1.AfterDialogueId)
		{
			return false;
		}
		if (DummyName != p1.DummyName)
		{
			return false;
		}
		if (BossResPath != p1.BossResPath)
		{
			return false;
		}
		if (CricleResPath != p1.CricleResPath)
		{
			return false;
		}
		if (BossActorSign != p1.BossActorSign)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (BossNameStrKey != p1.BossNameStrKey)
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
		if (NormalBattleID != 0)
		{
			num ^= NormalBattleID.GetHashCode();
		}
		if (BossIconResPath.Length != 0)
		{
			num ^= BossIconResPath.GetHashCode();
		}
		if (HardBattleID != 0)
		{
			num ^= HardBattleID.GetHashCode();
		}
		if (NormalScoreBase != 0)
		{
			num ^= NormalScoreBase.GetHashCode();
		}
		if (HardScoreBase != 0)
		{
			num ^= HardScoreBase.GetHashCode();
		}
		if (NormalBaseScorePara != 0)
		{
			num ^= NormalBaseScorePara.GetHashCode();
		}
		if (HardBaseScorePara != 0)
		{
			num ^= HardBaseScorePara.GetHashCode();
		}
		if (ParamateRound != 0)
		{
			num ^= ParamateRound.GetHashCode();
		}
		if (ParamateTurn != 0)
		{
			num ^= ParamateTurn.GetHashCode();
		}
		if (ParamateTeam != 0)
		{
			num ^= ParamateTeam.GetHashCode();
		}
		if (ParamateDeath != 0)
		{
			num ^= ParamateDeath.GetHashCode();
		}
		if (ParamateSPHero != 0)
		{
			num ^= ParamateSPHero.GetHashCode();
		}
		if (BattleRecordNum != 0)
		{
			num ^= BattleRecordNum.GetHashCode();
		}
		if (DeforeDialogueId != 0)
		{
			num ^= DeforeDialogueId.GetHashCode();
		}
		if (AfterDialogueId != 0)
		{
			num ^= AfterDialogueId.GetHashCode();
		}
		if (DummyName.Length != 0)
		{
			num ^= DummyName.GetHashCode();
		}
		if (BossResPath.Length != 0)
		{
			num ^= BossResPath.GetHashCode();
		}
		if (CricleResPath.Length != 0)
		{
			num ^= CricleResPath.GetHashCode();
		}
		if (BossActorSign != ActorSign.ActorSign_Unknow)
		{
			num ^= BossActorSign.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (BossNameStrKey.Length != 0)
		{
			num ^= BossNameStrKey.GetHashCode();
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
		if (NormalBattleID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NormalBattleID);
		}
		if (BossIconResPath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(BossIconResPath);
		}
		if (HardBattleID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(HardBattleID);
		}
		if (NormalScoreBase != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(NormalScoreBase);
		}
		if (HardScoreBase != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(HardScoreBase);
		}
		if (NormalBaseScorePara != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(NormalBaseScorePara);
		}
		if (HardBaseScorePara != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(HardBaseScorePara);
		}
		if (ParamateRound != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(ParamateRound);
		}
		if (ParamateTurn != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(ParamateTurn);
		}
		if (ParamateTeam != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(ParamateTeam);
		}
		if (ParamateDeath != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(ParamateDeath);
		}
		if (ParamateSPHero != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(ParamateSPHero);
		}
		if (BattleRecordNum != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(BattleRecordNum);
		}
		if (DeforeDialogueId != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(DeforeDialogueId);
		}
		if (AfterDialogueId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(AfterDialogueId);
		}
		if (DummyName.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(DummyName);
		}
		if (BossResPath.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(BossResPath);
		}
		if (CricleResPath.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(CricleResPath);
		}
		if (BossActorSign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteEnum((int)BossActorSign);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(NameStrKey);
		}
		if (BossNameStrKey.Length != 0)
		{
			p1.WriteRawTag(186, 1);
			p1.WriteString(BossNameStrKey);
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
		if (NormalBattleID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalBattleID);
		}
		if (BossIconResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BossIconResPath);
		}
		if (HardBattleID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HardBattleID);
		}
		if (NormalScoreBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalScoreBase);
		}
		if (HardScoreBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HardScoreBase);
		}
		if (NormalBaseScorePara != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalBaseScorePara);
		}
		if (HardBaseScorePara != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HardBaseScorePara);
		}
		if (ParamateRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ParamateRound);
		}
		if (ParamateTurn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ParamateTurn);
		}
		if (ParamateTeam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ParamateTeam);
		}
		if (ParamateDeath != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ParamateDeath);
		}
		if (ParamateSPHero != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ParamateSPHero);
		}
		if (BattleRecordNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleRecordNum);
		}
		if (DeforeDialogueId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DeforeDialogueId);
		}
		if (AfterDialogueId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AfterDialogueId);
		}
		if (DummyName.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DummyName);
		}
		if (BossResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BossResPath);
		}
		if (CricleResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CricleResPath);
		}
		if (BossActorSign != ActorSign.ActorSign_Unknow)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)BossActorSign);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (BossNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BossNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationBossBattleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.NormalBattleID != 0)
			{
				NormalBattleID = p1.NormalBattleID;
			}
			if (p1.BossIconResPath.Length != 0)
			{
				BossIconResPath = p1.BossIconResPath;
			}
			if (p1.HardBattleID != 0)
			{
				HardBattleID = p1.HardBattleID;
			}
			if (p1.NormalScoreBase != 0)
			{
				NormalScoreBase = p1.NormalScoreBase;
			}
			if (p1.HardScoreBase != 0)
			{
				HardScoreBase = p1.HardScoreBase;
			}
			if (p1.NormalBaseScorePara != 0)
			{
				NormalBaseScorePara = p1.NormalBaseScorePara;
			}
			if (p1.HardBaseScorePara != 0)
			{
				HardBaseScorePara = p1.HardBaseScorePara;
			}
			if (p1.ParamateRound != 0)
			{
				ParamateRound = p1.ParamateRound;
			}
			if (p1.ParamateTurn != 0)
			{
				ParamateTurn = p1.ParamateTurn;
			}
			if (p1.ParamateTeam != 0)
			{
				ParamateTeam = p1.ParamateTeam;
			}
			if (p1.ParamateDeath != 0)
			{
				ParamateDeath = p1.ParamateDeath;
			}
			if (p1.ParamateSPHero != 0)
			{
				ParamateSPHero = p1.ParamateSPHero;
			}
			if (p1.BattleRecordNum != 0)
			{
				BattleRecordNum = p1.BattleRecordNum;
			}
			if (p1.DeforeDialogueId != 0)
			{
				DeforeDialogueId = p1.DeforeDialogueId;
			}
			if (p1.AfterDialogueId != 0)
			{
				AfterDialogueId = p1.AfterDialogueId;
			}
			if (p1.DummyName.Length != 0)
			{
				DummyName = p1.DummyName;
			}
			if (p1.BossResPath.Length != 0)
			{
				BossResPath = p1.BossResPath;
			}
			if (p1.CricleResPath.Length != 0)
			{
				CricleResPath = p1.CricleResPath;
			}
			if (p1.BossActorSign != ActorSign.ActorSign_Unknow)
			{
				BossActorSign = p1.BossActorSign;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.BossNameStrKey.Length != 0)
			{
				BossNameStrKey = p1.BossNameStrKey;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				NormalBattleID = p1.ReadInt32();
				break;
			case 34u:
				BossIconResPath = string.Intern(p1.ReadString());
				break;
			case 40u:
				HardBattleID = p1.ReadInt32();
				break;
			case 48u:
				NormalScoreBase = p1.ReadInt32();
				break;
			case 56u:
				HardScoreBase = p1.ReadInt32();
				break;
			case 64u:
				NormalBaseScorePara = p1.ReadInt32();
				break;
			case 72u:
				HardBaseScorePara = p1.ReadInt32();
				break;
			case 80u:
				ParamateRound = p1.ReadInt32();
				break;
			case 88u:
				ParamateTurn = p1.ReadInt32();
				break;
			case 96u:
				ParamateTeam = p1.ReadInt32();
				break;
			case 104u:
				ParamateDeath = p1.ReadInt32();
				break;
			case 112u:
				ParamateSPHero = p1.ReadInt32();
				break;
			case 120u:
				BattleRecordNum = p1.ReadInt32();
				break;
			case 128u:
				DeforeDialogueId = p1.ReadInt32();
				break;
			case 136u:
				AfterDialogueId = p1.ReadInt32();
				break;
			case 146u:
				DummyName = string.Intern(p1.ReadString());
				break;
			case 154u:
				BossResPath = string.Intern(p1.ReadString());
				break;
			case 162u:
				CricleResPath = string.Intern(p1.ReadString());
				break;
			case 168u:
				BossActorSign_ = (ActorSign)p1.ReadEnum();
				break;
			case 178u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 186u:
				BossNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
