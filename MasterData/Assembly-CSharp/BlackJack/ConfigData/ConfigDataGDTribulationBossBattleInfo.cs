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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string BossName => ConfigDataUtils._0024MGb(BossNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationBossBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationBossBattleInfo(ConfigDataGDTribulationBossBattleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NormalBattleID_ = _1.NormalBattleID_;
		BossIconResPath_ = _1.BossIconResPath_;
		HardBattleID_ = _1.HardBattleID_;
		NormalScoreBase_ = _1.NormalScoreBase_;
		HardScoreBase_ = _1.HardScoreBase_;
		NormalBaseScorePara_ = _1.NormalBaseScorePara_;
		HardBaseScorePara_ = _1.HardBaseScorePara_;
		ParamateRound_ = _1.ParamateRound_;
		ParamateTurn_ = _1.ParamateTurn_;
		ParamateTeam_ = _1.ParamateTeam_;
		ParamateDeath_ = _1.ParamateDeath_;
		ParamateSPHero_ = _1.ParamateSPHero_;
		BattleRecordNum_ = _1.BattleRecordNum_;
		DeforeDialogueId_ = _1.DeforeDialogueId_;
		AfterDialogueId_ = _1.AfterDialogueId_;
		DummyName_ = _1.DummyName_;
		BossResPath_ = _1.BossResPath_;
		CricleResPath_ = _1.CricleResPath_;
		BossActorSign_ = _1.BossActorSign_;
		NameStrKey_ = _1.NameStrKey_;
		BossNameStrKey_ = _1.BossNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationBossBattleInfo Clone()
	{
		return new ConfigDataGDTribulationBossBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationBossBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationBossBattleInfo _1)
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
		if (NormalBattleID != _1.NormalBattleID)
		{
			return false;
		}
		if (BossIconResPath != _1.BossIconResPath)
		{
			return false;
		}
		if (HardBattleID != _1.HardBattleID)
		{
			return false;
		}
		if (NormalScoreBase != _1.NormalScoreBase)
		{
			return false;
		}
		if (HardScoreBase != _1.HardScoreBase)
		{
			return false;
		}
		if (NormalBaseScorePara != _1.NormalBaseScorePara)
		{
			return false;
		}
		if (HardBaseScorePara != _1.HardBaseScorePara)
		{
			return false;
		}
		if (ParamateRound != _1.ParamateRound)
		{
			return false;
		}
		if (ParamateTurn != _1.ParamateTurn)
		{
			return false;
		}
		if (ParamateTeam != _1.ParamateTeam)
		{
			return false;
		}
		if (ParamateDeath != _1.ParamateDeath)
		{
			return false;
		}
		if (ParamateSPHero != _1.ParamateSPHero)
		{
			return false;
		}
		if (BattleRecordNum != _1.BattleRecordNum)
		{
			return false;
		}
		if (DeforeDialogueId != _1.DeforeDialogueId)
		{
			return false;
		}
		if (AfterDialogueId != _1.AfterDialogueId)
		{
			return false;
		}
		if (DummyName != _1.DummyName)
		{
			return false;
		}
		if (BossResPath != _1.BossResPath)
		{
			return false;
		}
		if (CricleResPath != _1.CricleResPath)
		{
			return false;
		}
		if (BossActorSign != _1.BossActorSign)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (BossNameStrKey != _1.BossNameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (NormalBattleID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NormalBattleID);
		}
		if (BossIconResPath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(BossIconResPath);
		}
		if (HardBattleID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(HardBattleID);
		}
		if (NormalScoreBase != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NormalScoreBase);
		}
		if (HardScoreBase != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(HardScoreBase);
		}
		if (NormalBaseScorePara != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(NormalBaseScorePara);
		}
		if (HardBaseScorePara != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(HardBaseScorePara);
		}
		if (ParamateRound != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(ParamateRound);
		}
		if (ParamateTurn != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(ParamateTurn);
		}
		if (ParamateTeam != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(ParamateTeam);
		}
		if (ParamateDeath != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(ParamateDeath);
		}
		if (ParamateSPHero != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(ParamateSPHero);
		}
		if (BattleRecordNum != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(BattleRecordNum);
		}
		if (DeforeDialogueId != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(DeforeDialogueId);
		}
		if (AfterDialogueId != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(AfterDialogueId);
		}
		if (DummyName.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(DummyName);
		}
		if (BossResPath.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(BossResPath);
		}
		if (CricleResPath.Length != 0)
		{
			_1.WriteRawTag(162, 1);
			_1.WriteString(CricleResPath);
		}
		if (BossActorSign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteEnum((int)BossActorSign);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(NameStrKey);
		}
		if (BossNameStrKey.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(BossNameStrKey);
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
	public void MergeFrom(ConfigDataGDTribulationBossBattleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.NormalBattleID != 0)
			{
				NormalBattleID = _1.NormalBattleID;
			}
			if (_1.BossIconResPath.Length != 0)
			{
				BossIconResPath = _1.BossIconResPath;
			}
			if (_1.HardBattleID != 0)
			{
				HardBattleID = _1.HardBattleID;
			}
			if (_1.NormalScoreBase != 0)
			{
				NormalScoreBase = _1.NormalScoreBase;
			}
			if (_1.HardScoreBase != 0)
			{
				HardScoreBase = _1.HardScoreBase;
			}
			if (_1.NormalBaseScorePara != 0)
			{
				NormalBaseScorePara = _1.NormalBaseScorePara;
			}
			if (_1.HardBaseScorePara != 0)
			{
				HardBaseScorePara = _1.HardBaseScorePara;
			}
			if (_1.ParamateRound != 0)
			{
				ParamateRound = _1.ParamateRound;
			}
			if (_1.ParamateTurn != 0)
			{
				ParamateTurn = _1.ParamateTurn;
			}
			if (_1.ParamateTeam != 0)
			{
				ParamateTeam = _1.ParamateTeam;
			}
			if (_1.ParamateDeath != 0)
			{
				ParamateDeath = _1.ParamateDeath;
			}
			if (_1.ParamateSPHero != 0)
			{
				ParamateSPHero = _1.ParamateSPHero;
			}
			if (_1.BattleRecordNum != 0)
			{
				BattleRecordNum = _1.BattleRecordNum;
			}
			if (_1.DeforeDialogueId != 0)
			{
				DeforeDialogueId = _1.DeforeDialogueId;
			}
			if (_1.AfterDialogueId != 0)
			{
				AfterDialogueId = _1.AfterDialogueId;
			}
			if (_1.DummyName.Length != 0)
			{
				DummyName = _1.DummyName;
			}
			if (_1.BossResPath.Length != 0)
			{
				BossResPath = _1.BossResPath;
			}
			if (_1.CricleResPath.Length != 0)
			{
				CricleResPath = _1.CricleResPath;
			}
			if (_1.BossActorSign != ActorSign.ActorSign_Unknow)
			{
				BossActorSign = _1.BossActorSign;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.BossNameStrKey.Length != 0)
			{
				BossNameStrKey = _1.BossNameStrKey;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				NormalBattleID = _1.ReadInt32();
				break;
			case 34u:
				BossIconResPath = string.Intern(_1.ReadString());
				break;
			case 40u:
				HardBattleID = _1.ReadInt32();
				break;
			case 48u:
				NormalScoreBase = _1.ReadInt32();
				break;
			case 56u:
				HardScoreBase = _1.ReadInt32();
				break;
			case 64u:
				NormalBaseScorePara = _1.ReadInt32();
				break;
			case 72u:
				HardBaseScorePara = _1.ReadInt32();
				break;
			case 80u:
				ParamateRound = _1.ReadInt32();
				break;
			case 88u:
				ParamateTurn = _1.ReadInt32();
				break;
			case 96u:
				ParamateTeam = _1.ReadInt32();
				break;
			case 104u:
				ParamateDeath = _1.ReadInt32();
				break;
			case 112u:
				ParamateSPHero = _1.ReadInt32();
				break;
			case 120u:
				BattleRecordNum = _1.ReadInt32();
				break;
			case 128u:
				DeforeDialogueId = _1.ReadInt32();
				break;
			case 136u:
				AfterDialogueId = _1.ReadInt32();
				break;
			case 146u:
				DummyName = string.Intern(_1.ReadString());
				break;
			case 154u:
				BossResPath = string.Intern(_1.ReadString());
				break;
			case 162u:
				CricleResPath = string.Intern(_1.ReadString());
				break;
			case 168u:
				BossActorSign_ = (ActorSign)_1.ReadEnum();
				break;
			case 178u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 186u:
				BossNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
