using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBossChallengeLevelInfo : IMessage<ConfigDataBossChallengeLevelInfo>, IMessage, IEquatable<ConfigDataBossChallengeLevelInfo>, IDeepCloneable<ConfigDataBossChallengeLevelInfo>
{
	private static readonly MessageParser<ConfigDataBossChallengeLevelInfo> _parser = new MessageParser<ConfigDataBossChallengeLevelInfo>(() => new ConfigDataBossChallengeLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIDFieldNumber = 3;

	private int BattleSceneID_;

	public const int BaseScoreFieldNumber = 4;

	private int BaseScore_;

	public const int BaseScoreParaFieldNumber = 5;

	private int BaseScorePara_;

	public const int LevelTypeFieldNumber = 6;

	private BossChallengeLevelType LevelType_;

	public const int LevelFieldNumber = 7;

	private int Level_;

	public const int RecommandPowerFieldNumber = 8;

	private int RecommandPower_;

	public const int FirstRewardDropIdFieldNumber = 9;

	private int FirstRewardDropId_;

	public const int DropIdFieldNumber = 10;

	private int DropId_;

	public const int UIFieldNumber = 11;

	private BossChallengeUI UI_;

	public const int DeforeDialogueIdFieldNumber = 12;

	private int DeforeDialogueId_;

	public const int AfterDialogueIdFieldNumber = 13;

	private int AfterDialogueId_;

	public const int StageFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_Stage_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> Stage_ = CommonFields.DefaultInts;

	public int EntryId { get; set; }

	public int NodeId { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBossChallengeLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBossChallengeLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BaseScore
	{
		get
		{
			return BaseScore_;
		}
		set
		{
			BaseScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BaseScorePara
	{
		get
		{
			return BaseScorePara_;
		}
		set
		{
			BaseScorePara_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BossChallengeLevelType LevelType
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
	public BossChallengeUI UI
	{
		get
		{
			return UI_;
		}
		set
		{
			UI_ = value;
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
	public RepeatedField<int> Stage => Stage_;

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeLevelInfo(ConfigDataBossChallengeLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneID_ = _1.BattleSceneID_;
		BaseScore_ = _1.BaseScore_;
		BaseScorePara_ = _1.BaseScorePara_;
		LevelType_ = _1.LevelType_;
		Level_ = _1.Level_;
		RecommandPower_ = _1.RecommandPower_;
		FirstRewardDropId_ = _1.FirstRewardDropId_;
		DropId_ = _1.DropId_;
		UI_ = _1.UI_;
		DeforeDialogueId_ = _1.DeforeDialogueId_;
		AfterDialogueId_ = _1.AfterDialogueId_;
		Stage_ = _1.Stage_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeLevelInfo Clone()
	{
		return new ConfigDataBossChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBossChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBossChallengeLevelInfo _1)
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
		if (BattleSceneID != _1.BattleSceneID)
		{
			return false;
		}
		if (BaseScore != _1.BaseScore)
		{
			return false;
		}
		if (BaseScorePara != _1.BaseScorePara)
		{
			return false;
		}
		if (LevelType != _1.LevelType)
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
		if (UI != _1.UI)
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
		if (!Stage_.Equals(_1.Stage_))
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
		if (BattleSceneID != 0)
		{
			num ^= BattleSceneID.GetHashCode();
		}
		if (BaseScore != 0)
		{
			num ^= BaseScore.GetHashCode();
		}
		if (BaseScorePara != 0)
		{
			num ^= BaseScorePara.GetHashCode();
		}
		if (LevelType != BossChallengeLevelType.BossChallengeLevelType_Easy)
		{
			num ^= LevelType.GetHashCode();
		}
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
		if (UI != BossChallengeUI.BossChallengeUI_Default)
		{
			num ^= UI.GetHashCode();
		}
		if (DeforeDialogueId != 0)
		{
			num ^= DeforeDialogueId.GetHashCode();
		}
		if (AfterDialogueId != 0)
		{
			num ^= AfterDialogueId.GetHashCode();
		}
		num ^= Stage_.GetHashCode();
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
		if (BattleSceneID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSceneID);
		}
		if (BaseScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BaseScore);
		}
		if (BaseScorePara != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BaseScorePara);
		}
		if (LevelType != BossChallengeLevelType.BossChallengeLevelType_Easy)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)LevelType);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Level);
		}
		if (RecommandPower != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(RecommandPower);
		}
		if (FirstRewardDropId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FirstRewardDropId);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DropId);
		}
		if (UI != BossChallengeUI.BossChallengeUI_Default)
		{
			_1.WriteRawTag(88);
			_1.WriteEnum((int)UI);
		}
		if (DeforeDialogueId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(DeforeDialogueId);
		}
		if (AfterDialogueId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(AfterDialogueId);
		}
		Stage_.WriteTo(_1, _repeated_Stage_codec);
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
		if (BattleSceneID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneID);
		}
		if (BaseScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseScore);
		}
		if (BaseScorePara != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseScorePara);
		}
		if (LevelType != BossChallengeLevelType.BossChallengeLevelType_Easy)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LevelType);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (RecommandPower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecommandPower);
		}
		if (FirstRewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstRewardDropId);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (UI != BossChallengeUI.BossChallengeUI_Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UI);
		}
		if (DeforeDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeforeDialogueId);
		}
		if (AfterDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfterDialogueId);
		}
		num += Stage_.CalculateSize(_repeated_Stage_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBossChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BattleSceneID != 0)
		{
			BattleSceneID = _1.BattleSceneID;
		}
		if (_1.BaseScore != 0)
		{
			BaseScore = _1.BaseScore;
		}
		if (_1.BaseScorePara != 0)
		{
			BaseScorePara = _1.BaseScorePara;
		}
		if (_1.LevelType != BossChallengeLevelType.BossChallengeLevelType_Easy)
		{
			LevelType = _1.LevelType;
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
		if (_1.UI != BossChallengeUI.BossChallengeUI_Default)
		{
			UI = _1.UI;
		}
		if (_1.DeforeDialogueId != 0)
		{
			DeforeDialogueId = _1.DeforeDialogueId;
		}
		if (_1.AfterDialogueId != 0)
		{
			AfterDialogueId = _1.AfterDialogueId;
		}
		if (Stage_ == CommonFields.DefaultInts)
		{
			Stage_ = CommonFields.TempInts;
			Stage_.Add(_1.Stage_);
			if (Stage_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Stage_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Stage_.Add(_1.Stage_);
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
				BattleSceneID = _1.ReadInt32();
				break;
			case 32u:
				BaseScore = _1.ReadInt32();
				break;
			case 40u:
				BaseScorePara = _1.ReadInt32();
				break;
			case 48u:
				LevelType_ = (BossChallengeLevelType)_1.ReadEnum();
				break;
			case 56u:
				Level = _1.ReadInt32();
				break;
			case 64u:
				RecommandPower = _1.ReadInt32();
				break;
			case 72u:
				FirstRewardDropId = _1.ReadInt32();
				break;
			case 80u:
				DropId = _1.ReadInt32();
				break;
			case 88u:
				UI_ = (BossChallengeUI)_1.ReadEnum();
				break;
			case 96u:
				DeforeDialogueId = _1.ReadInt32();
				break;
			case 104u:
				AfterDialogueId = _1.ReadInt32();
				break;
			case 112u:
			case 114u:
				if (Stage_ == CommonFields.DefaultInts)
				{
					Stage_ = CommonFields.TempInts;
					Stage_.AddEntriesFrom(_1, _repeated_Stage_codec);
					if (Stage_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Stage_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Stage_.AddEntriesFrom(_1, _repeated_Stage_codec);
				}
				break;
			}
		}
	}
}
