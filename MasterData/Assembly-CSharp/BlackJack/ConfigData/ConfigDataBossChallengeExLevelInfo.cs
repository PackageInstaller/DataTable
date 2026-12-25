using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBossChallengeExLevelInfo : IMessage<ConfigDataBossChallengeExLevelInfo>, IMessage, IEquatable<ConfigDataBossChallengeExLevelInfo>, IDeepCloneable<ConfigDataBossChallengeExLevelInfo>
{
	private static readonly MessageParser<ConfigDataBossChallengeExLevelInfo> _parser = new MessageParser<ConfigDataBossChallengeExLevelInfo>(() => new ConfigDataBossChallengeExLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RecommandPropertyFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_RecommandProperty_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> RecommandProperty_ = CommonFields.DefaultInts;

	public const int BattleSceneIDFieldNumber = 4;

	private int BattleSceneID_;

	public const int ShowMonsterIdFieldNumber = 5;

	private int ShowMonsterId_;

	public const int ShowMonsterPosFieldNumber = 6;

	private string ShowMonsterPos_ = "";

	public const int LoopStageFieldNumber = 7;

	private bool LoopStage_;

	public const int EnergySuccessFieldNumber = 8;

	private int EnergySuccess_;

	public const int PlayerExpFieldNumber = 9;

	private int PlayerExp_;

	public const int SweepDropIdFieldNumber = 10;

	private int SweepDropId_;

	public const int ShowMonsterPropImgFieldNumber = 11;

	private string ShowMonsterPropImg_ = "";

	public const int ShowLevelBgImgFieldNumber = 12;

	private string ShowLevelBgImg_ = "";

	public const int ActorSignIdFieldNumber = 13;

	private ActorSign ActorSignId_;

	public const int LevelTypeFieldNumber = 14;

	private BossChallengeExLevelType LevelType_;

	public const int LevelDifficultyFieldNumber = 15;

	private int LevelDifficulty_;

	public const int AffixIdListFieldNumber = 16;

	private static readonly FieldCodec<int> _repeated_AffixIdList_codec = FieldCodec.ForInt32(130u);

	private RepeatedField<int> AffixIdList_ = CommonFields.DefaultInts;

	public const int LevelFieldNumber = 17;

	private int Level_;

	public const int RecommandPowerFieldNumber = 18;

	private int RecommandPower_;

	public const int FirstRewardDropIdFieldNumber = 19;

	private int FirstRewardDropId_;

	public const int DropIdFieldNumber = 20;

	private int DropId_;

	public const int EnvironmentFieldNumber = 21;

	private string Environment_ = "";

	public const int NameStrKeyFieldNumber = 22;

	private string NameStrKey_ = "";

	public int EntryId { get; set; }

	public bool IsChallengeLevel { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBossChallengeExLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBossChallengeExLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> RecommandProperty => RecommandProperty_;

	[DebuggerNonUserCode]
	public int BattleSceneID
	{
		get
		{
			return BattleSceneID_;
		}
		set
		{
			BattleSceneID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShowMonsterId
	{
		get
		{
			return ShowMonsterId_;
		}
		set
		{
			ShowMonsterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ShowMonsterPos
	{
		get
		{
			return ShowMonsterPos_;
		}
		set
		{
			ShowMonsterPos_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool LoopStage
	{
		get
		{
			return LoopStage_;
		}
		set
		{
			LoopStage_ = value;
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
	public int SweepDropId
	{
		get
		{
			return SweepDropId_;
		}
		set
		{
			SweepDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ShowMonsterPropImg
	{
		get
		{
			return ShowMonsterPropImg_;
		}
		set
		{
			ShowMonsterPropImg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ShowLevelBgImg
	{
		get
		{
			return ShowLevelBgImg_;
		}
		set
		{
			ShowLevelBgImg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ActorSign ActorSignId
	{
		get
		{
			return ActorSignId_;
		}
		set
		{
			ActorSignId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BossChallengeExLevelType LevelType
	{
		get
		{
			return LevelType_;
		}
		set
		{
			LevelType_ = value;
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
	public RepeatedField<int> AffixIdList => AffixIdList_;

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
	public int RecommandPower
	{
		get
		{
			return RecommandPower_;
		}
		set
		{
			RecommandPower_ = value;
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
	public string Environment
	{
		get
		{
			return Environment_;
		}
		set
		{
			Environment_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataBossChallengeExLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeExLevelInfo(ConfigDataBossChallengeExLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RecommandProperty_ = p1.RecommandProperty_.Clone();
		BattleSceneID_ = p1.BattleSceneID_;
		ShowMonsterId_ = p1.ShowMonsterId_;
		ShowMonsterPos_ = p1.ShowMonsterPos_;
		LoopStage_ = p1.LoopStage_;
		EnergySuccess_ = p1.EnergySuccess_;
		PlayerExp_ = p1.PlayerExp_;
		SweepDropId_ = p1.SweepDropId_;
		ShowMonsterPropImg_ = p1.ShowMonsterPropImg_;
		ShowLevelBgImg_ = p1.ShowLevelBgImg_;
		ActorSignId_ = p1.ActorSignId_;
		LevelType_ = p1.LevelType_;
		LevelDifficulty_ = p1.LevelDifficulty_;
		AffixIdList_ = p1.AffixIdList_.Clone();
		Level_ = p1.Level_;
		RecommandPower_ = p1.RecommandPower_;
		FirstRewardDropId_ = p1.FirstRewardDropId_;
		DropId_ = p1.DropId_;
		Environment_ = p1.Environment_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeExLevelInfo Clone()
	{
		return new ConfigDataBossChallengeExLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBossChallengeExLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBossChallengeExLevelInfo p1)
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
		if (!RecommandProperty_.Equals(p1.RecommandProperty_))
		{
			return false;
		}
		if (BattleSceneID != p1.BattleSceneID)
		{
			return false;
		}
		if (ShowMonsterId != p1.ShowMonsterId)
		{
			return false;
		}
		if (ShowMonsterPos != p1.ShowMonsterPos)
		{
			return false;
		}
		if (LoopStage != p1.LoopStage)
		{
			return false;
		}
		if (EnergySuccess != p1.EnergySuccess)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (SweepDropId != p1.SweepDropId)
		{
			return false;
		}
		if (ShowMonsterPropImg != p1.ShowMonsterPropImg)
		{
			return false;
		}
		if (ShowLevelBgImg != p1.ShowLevelBgImg)
		{
			return false;
		}
		if (ActorSignId != p1.ActorSignId)
		{
			return false;
		}
		if (LevelType != p1.LevelType)
		{
			return false;
		}
		if (LevelDifficulty != p1.LevelDifficulty)
		{
			return false;
		}
		if (!AffixIdList_.Equals(p1.AffixIdList_))
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (RecommandPower != p1.RecommandPower)
		{
			return false;
		}
		if (FirstRewardDropId != p1.FirstRewardDropId)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (Environment != p1.Environment)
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
		num ^= RecommandProperty_.GetHashCode();
		if (BattleSceneID != 0)
		{
			num ^= BattleSceneID.GetHashCode();
		}
		if (ShowMonsterId != 0)
		{
			num ^= ShowMonsterId.GetHashCode();
		}
		if (ShowMonsterPos.Length != 0)
		{
			num ^= ShowMonsterPos.GetHashCode();
		}
		if (LoopStage)
		{
			num ^= LoopStage.GetHashCode();
		}
		if (EnergySuccess != 0)
		{
			num ^= EnergySuccess.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (SweepDropId != 0)
		{
			num ^= SweepDropId.GetHashCode();
		}
		if (ShowMonsterPropImg.Length != 0)
		{
			num ^= ShowMonsterPropImg.GetHashCode();
		}
		if (ShowLevelBgImg.Length != 0)
		{
			num ^= ShowLevelBgImg.GetHashCode();
		}
		if (ActorSignId != ActorSign.ActorSign_Unknow)
		{
			num ^= ActorSignId.GetHashCode();
		}
		if (LevelType != BossChallengeExLevelType.BossChallengeExLevelType_Easy)
		{
			num ^= LevelType.GetHashCode();
		}
		if (LevelDifficulty != 0)
		{
			num ^= LevelDifficulty.GetHashCode();
		}
		num ^= AffixIdList_.GetHashCode();
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (RecommandPower != 0)
		{
			num ^= RecommandPower.GetHashCode();
		}
		if (FirstRewardDropId != 0)
		{
			num ^= FirstRewardDropId.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (Environment.Length != 0)
		{
			num ^= Environment.GetHashCode();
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
		RecommandProperty_.WriteTo(p1, _repeated_RecommandProperty_codec);
		if (BattleSceneID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BattleSceneID);
		}
		if (ShowMonsterId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ShowMonsterId);
		}
		if (ShowMonsterPos.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(ShowMonsterPos);
		}
		if (LoopStage)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(LoopStage);
		}
		if (EnergySuccess != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(EnergySuccess);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(PlayerExp);
		}
		if (SweepDropId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(SweepDropId);
		}
		if (ShowMonsterPropImg.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(ShowMonsterPropImg);
		}
		if (ShowLevelBgImg.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(ShowLevelBgImg);
		}
		if (ActorSignId != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(104);
			p1.WriteEnum((int)ActorSignId);
		}
		if (LevelType != BossChallengeExLevelType.BossChallengeExLevelType_Easy)
		{
			p1.WriteRawTag(112);
			p1.WriteEnum((int)LevelType);
		}
		if (LevelDifficulty != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(LevelDifficulty);
		}
		AffixIdList_.WriteTo(p1, _repeated_AffixIdList_codec);
		if (Level != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(Level);
		}
		if (RecommandPower != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(RecommandPower);
		}
		if (FirstRewardDropId != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(FirstRewardDropId);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(DropId);
		}
		if (Environment.Length != 0)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteString(Environment);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 1);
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
		num += RecommandProperty_.CalculateSize(_repeated_RecommandProperty_codec);
		if (BattleSceneID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneID);
		}
		if (ShowMonsterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowMonsterId);
		}
		if (ShowMonsterPos.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowMonsterPos);
		}
		if (LoopStage)
		{
			num += 2;
		}
		if (EnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergySuccess);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (SweepDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepDropId);
		}
		if (ShowMonsterPropImg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowMonsterPropImg);
		}
		if (ShowLevelBgImg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowLevelBgImg);
		}
		if (ActorSignId != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActorSignId);
		}
		if (LevelType != BossChallengeExLevelType.BossChallengeExLevelType_Easy)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LevelType);
		}
		if (LevelDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelDifficulty);
		}
		num += AffixIdList_.CalculateSize(_repeated_AffixIdList_codec);
		if (Level != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (RecommandPower != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RecommandPower);
		}
		if (FirstRewardDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstRewardDropId);
		}
		if (DropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (Environment.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Environment);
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
	public void MergeFrom(ConfigDataBossChallengeExLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (RecommandProperty_ == CommonFields.DefaultInts)
		{
			RecommandProperty_ = CommonFields.TempInts;
			RecommandProperty_.Add(p1.RecommandProperty_);
			if (RecommandProperty_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RecommandProperty_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RecommandProperty_.Add(p1.RecommandProperty_);
		}
		if (p1.BattleSceneID != 0)
		{
			BattleSceneID = p1.BattleSceneID;
		}
		if (p1.ShowMonsterId != 0)
		{
			ShowMonsterId = p1.ShowMonsterId;
		}
		if (p1.ShowMonsterPos.Length != 0)
		{
			ShowMonsterPos = p1.ShowMonsterPos;
		}
		if (p1.LoopStage)
		{
			LoopStage = p1.LoopStage;
		}
		if (p1.EnergySuccess != 0)
		{
			EnergySuccess = p1.EnergySuccess;
		}
		if (p1.PlayerExp != 0)
		{
			PlayerExp = p1.PlayerExp;
		}
		if (p1.SweepDropId != 0)
		{
			SweepDropId = p1.SweepDropId;
		}
		if (p1.ShowMonsterPropImg.Length != 0)
		{
			ShowMonsterPropImg = p1.ShowMonsterPropImg;
		}
		if (p1.ShowLevelBgImg.Length != 0)
		{
			ShowLevelBgImg = p1.ShowLevelBgImg;
		}
		if (p1.ActorSignId != ActorSign.ActorSign_Unknow)
		{
			ActorSignId = p1.ActorSignId;
		}
		if (p1.LevelType != BossChallengeExLevelType.BossChallengeExLevelType_Easy)
		{
			LevelType = p1.LevelType;
		}
		if (p1.LevelDifficulty != 0)
		{
			LevelDifficulty = p1.LevelDifficulty;
		}
		if (AffixIdList_ == CommonFields.DefaultInts)
		{
			AffixIdList_ = CommonFields.TempInts;
			AffixIdList_.Add(p1.AffixIdList_);
			if (AffixIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AffixIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AffixIdList_.Add(p1.AffixIdList_);
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.RecommandPower != 0)
		{
			RecommandPower = p1.RecommandPower;
		}
		if (p1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = p1.FirstRewardDropId;
		}
		if (p1.DropId != 0)
		{
			DropId = p1.DropId;
		}
		if (p1.Environment.Length != 0)
		{
			Environment = p1.Environment;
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
			case 26u:
				if (RecommandProperty_ == CommonFields.DefaultInts)
				{
					RecommandProperty_ = CommonFields.TempInts;
					RecommandProperty_.AddEntriesFrom(p1, _repeated_RecommandProperty_codec);
					if (RecommandProperty_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RecommandProperty_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RecommandProperty_.AddEntriesFrom(p1, _repeated_RecommandProperty_codec);
				}
				break;
			case 32u:
				BattleSceneID = p1.ReadInt32();
				break;
			case 40u:
				ShowMonsterId = p1.ReadInt32();
				break;
			case 50u:
				ShowMonsterPos = string.Intern(p1.ReadString());
				break;
			case 56u:
				LoopStage = p1.ReadBool();
				break;
			case 64u:
				EnergySuccess = p1.ReadInt32();
				break;
			case 72u:
				PlayerExp = p1.ReadInt32();
				break;
			case 80u:
				SweepDropId = p1.ReadInt32();
				break;
			case 90u:
				ShowMonsterPropImg = string.Intern(p1.ReadString());
				break;
			case 98u:
				ShowLevelBgImg = string.Intern(p1.ReadString());
				break;
			case 104u:
				ActorSignId_ = (ActorSign)p1.ReadEnum();
				break;
			case 112u:
				LevelType_ = (BossChallengeExLevelType)p1.ReadEnum();
				break;
			case 120u:
				LevelDifficulty = p1.ReadInt32();
				break;
			case 128u:
			case 130u:
				if (AffixIdList_ == CommonFields.DefaultInts)
				{
					AffixIdList_ = CommonFields.TempInts;
					AffixIdList_.AddEntriesFrom(p1, _repeated_AffixIdList_codec);
					if (AffixIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AffixIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AffixIdList_.AddEntriesFrom(p1, _repeated_AffixIdList_codec);
				}
				break;
			case 136u:
				Level = p1.ReadInt32();
				break;
			case 144u:
				RecommandPower = p1.ReadInt32();
				break;
			case 152u:
				FirstRewardDropId = p1.ReadInt32();
				break;
			case 160u:
				DropId = p1.ReadInt32();
				break;
			case 170u:
				Environment = string.Intern(p1.ReadString());
				break;
			case 178u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
