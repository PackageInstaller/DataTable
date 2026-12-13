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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeExLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeExLevelInfo(ConfigDataBossChallengeExLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RecommandProperty_ = _1.RecommandProperty_.Clone();
		BattleSceneID_ = _1.BattleSceneID_;
		ShowMonsterId_ = _1.ShowMonsterId_;
		ShowMonsterPos_ = _1.ShowMonsterPos_;
		LoopStage_ = _1.LoopStage_;
		EnergySuccess_ = _1.EnergySuccess_;
		PlayerExp_ = _1.PlayerExp_;
		SweepDropId_ = _1.SweepDropId_;
		ShowMonsterPropImg_ = _1.ShowMonsterPropImg_;
		ShowLevelBgImg_ = _1.ShowLevelBgImg_;
		ActorSignId_ = _1.ActorSignId_;
		LevelType_ = _1.LevelType_;
		LevelDifficulty_ = _1.LevelDifficulty_;
		AffixIdList_ = _1.AffixIdList_.Clone();
		Level_ = _1.Level_;
		RecommandPower_ = _1.RecommandPower_;
		FirstRewardDropId_ = _1.FirstRewardDropId_;
		DropId_ = _1.DropId_;
		Environment_ = _1.Environment_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeExLevelInfo Clone()
	{
		return new ConfigDataBossChallengeExLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBossChallengeExLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBossChallengeExLevelInfo _1)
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
		if (!RecommandProperty_.Equals(_1.RecommandProperty_))
		{
			return false;
		}
		if (BattleSceneID != _1.BattleSceneID)
		{
			return false;
		}
		if (ShowMonsterId != _1.ShowMonsterId)
		{
			return false;
		}
		if (ShowMonsterPos != _1.ShowMonsterPos)
		{
			return false;
		}
		if (LoopStage != _1.LoopStage)
		{
			return false;
		}
		if (EnergySuccess != _1.EnergySuccess)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (SweepDropId != _1.SweepDropId)
		{
			return false;
		}
		if (ShowMonsterPropImg != _1.ShowMonsterPropImg)
		{
			return false;
		}
		if (ShowLevelBgImg != _1.ShowLevelBgImg)
		{
			return false;
		}
		if (ActorSignId != _1.ActorSignId)
		{
			return false;
		}
		if (LevelType != _1.LevelType)
		{
			return false;
		}
		if (LevelDifficulty != _1.LevelDifficulty)
		{
			return false;
		}
		if (!AffixIdList_.Equals(_1.AffixIdList_))
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (RecommandPower != _1.RecommandPower)
		{
			return false;
		}
		if (FirstRewardDropId != _1.FirstRewardDropId)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (Environment != _1.Environment)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		RecommandProperty_.WriteTo(_1, _repeated_RecommandProperty_codec);
		if (BattleSceneID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BattleSceneID);
		}
		if (ShowMonsterId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ShowMonsterId);
		}
		if (ShowMonsterPos.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(ShowMonsterPos);
		}
		if (LoopStage)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(LoopStage);
		}
		if (EnergySuccess != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(EnergySuccess);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(PlayerExp);
		}
		if (SweepDropId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(SweepDropId);
		}
		if (ShowMonsterPropImg.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(ShowMonsterPropImg);
		}
		if (ShowLevelBgImg.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(ShowLevelBgImg);
		}
		if (ActorSignId != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(104);
			_1.WriteEnum((int)ActorSignId);
		}
		if (LevelType != BossChallengeExLevelType.BossChallengeExLevelType_Easy)
		{
			_1.WriteRawTag(112);
			_1.WriteEnum((int)LevelType);
		}
		if (LevelDifficulty != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(LevelDifficulty);
		}
		AffixIdList_.WriteTo(_1, _repeated_AffixIdList_codec);
		if (Level != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(Level);
		}
		if (RecommandPower != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(RecommandPower);
		}
		if (FirstRewardDropId != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(FirstRewardDropId);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(DropId);
		}
		if (Environment.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(Environment);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataBossChallengeExLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (RecommandProperty_ == CommonFields.DefaultInts)
		{
			RecommandProperty_ = CommonFields.TempInts;
			RecommandProperty_.Add(_1.RecommandProperty_);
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
			RecommandProperty_.Add(_1.RecommandProperty_);
		}
		if (_1.BattleSceneID != 0)
		{
			BattleSceneID = _1.BattleSceneID;
		}
		if (_1.ShowMonsterId != 0)
		{
			ShowMonsterId = _1.ShowMonsterId;
		}
		if (_1.ShowMonsterPos.Length != 0)
		{
			ShowMonsterPos = _1.ShowMonsterPos;
		}
		if (_1.LoopStage)
		{
			LoopStage = _1.LoopStage;
		}
		if (_1.EnergySuccess != 0)
		{
			EnergySuccess = _1.EnergySuccess;
		}
		if (_1.PlayerExp != 0)
		{
			PlayerExp = _1.PlayerExp;
		}
		if (_1.SweepDropId != 0)
		{
			SweepDropId = _1.SweepDropId;
		}
		if (_1.ShowMonsterPropImg.Length != 0)
		{
			ShowMonsterPropImg = _1.ShowMonsterPropImg;
		}
		if (_1.ShowLevelBgImg.Length != 0)
		{
			ShowLevelBgImg = _1.ShowLevelBgImg;
		}
		if (_1.ActorSignId != ActorSign.ActorSign_Unknow)
		{
			ActorSignId = _1.ActorSignId;
		}
		if (_1.LevelType != BossChallengeExLevelType.BossChallengeExLevelType_Easy)
		{
			LevelType = _1.LevelType;
		}
		if (_1.LevelDifficulty != 0)
		{
			LevelDifficulty = _1.LevelDifficulty;
		}
		if (AffixIdList_ == CommonFields.DefaultInts)
		{
			AffixIdList_ = CommonFields.TempInts;
			AffixIdList_.Add(_1.AffixIdList_);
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
			AffixIdList_.Add(_1.AffixIdList_);
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.RecommandPower != 0)
		{
			RecommandPower = _1.RecommandPower;
		}
		if (_1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = _1.FirstRewardDropId;
		}
		if (_1.DropId != 0)
		{
			DropId = _1.DropId;
		}
		if (_1.Environment.Length != 0)
		{
			Environment = _1.Environment;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
			case 26u:
				if (RecommandProperty_ == CommonFields.DefaultInts)
				{
					RecommandProperty_ = CommonFields.TempInts;
					RecommandProperty_.AddEntriesFrom(_1, _repeated_RecommandProperty_codec);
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
					RecommandProperty_.AddEntriesFrom(_1, _repeated_RecommandProperty_codec);
				}
				break;
			case 32u:
				BattleSceneID = _1.ReadInt32();
				break;
			case 40u:
				ShowMonsterId = _1.ReadInt32();
				break;
			case 50u:
				ShowMonsterPos = string.Intern(_1.ReadString());
				break;
			case 56u:
				LoopStage = _1.ReadBool();
				break;
			case 64u:
				EnergySuccess = _1.ReadInt32();
				break;
			case 72u:
				PlayerExp = _1.ReadInt32();
				break;
			case 80u:
				SweepDropId = _1.ReadInt32();
				break;
			case 90u:
				ShowMonsterPropImg = string.Intern(_1.ReadString());
				break;
			case 98u:
				ShowLevelBgImg = string.Intern(_1.ReadString());
				break;
			case 104u:
				ActorSignId_ = (ActorSign)_1.ReadEnum();
				break;
			case 112u:
				LevelType_ = (BossChallengeExLevelType)_1.ReadEnum();
				break;
			case 120u:
				LevelDifficulty = _1.ReadInt32();
				break;
			case 128u:
			case 130u:
				if (AffixIdList_ == CommonFields.DefaultInts)
				{
					AffixIdList_ = CommonFields.TempInts;
					AffixIdList_.AddEntriesFrom(_1, _repeated_AffixIdList_codec);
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
					AffixIdList_.AddEntriesFrom(_1, _repeated_AffixIdList_codec);
				}
				break;
			case 136u:
				Level = _1.ReadInt32();
				break;
			case 144u:
				RecommandPower = _1.ReadInt32();
				break;
			case 152u:
				FirstRewardDropId = _1.ReadInt32();
				break;
			case 160u:
				DropId = _1.ReadInt32();
				break;
			case 170u:
				Environment = string.Intern(_1.ReadString());
				break;
			case 178u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
