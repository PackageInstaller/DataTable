using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenBossChallengeInfo : IMessage<ConfigDataSouShenBossChallengeInfo>, IMessage, IEquatable<ConfigDataSouShenBossChallengeInfo>, IDeepCloneable<ConfigDataSouShenBossChallengeInfo>
{
	private static readonly MessageParser<ConfigDataSouShenBossChallengeInfo> _parser = new MessageParser<ConfigDataSouShenBossChallengeInfo>(() => new ConfigDataSouShenBossChallengeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ShowBossIdFieldNumber = 3;

	private int ShowBossId_;

	public const int BattleSceneIdFieldNumber = 4;

	private int BattleSceneId_;

	public const int DisplayUnlockCondsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_DisplayUnlockConds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> DisplayUnlockConds_ = CommonFields.DefaultInts;

	public const int UnlockConditionFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_UnlockCondition_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> UnlockCondition_ = CommonFields.DefaultInts;

	public const int DamageRewardsFieldNumber = 7;

	private static readonly FieldCodec<BossDamageRewardInfo> _repeated_DamageRewards_codec = FieldCodec.ForMessage(58u, BossDamageRewardInfo.Parser);

	private RepeatedField<BossDamageRewardInfo> DamageRewards_ = CommonFields.DefaultBossDamageRewardInfos;

	public const int DisplayAchievementsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_DisplayAchievements_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> DisplayAchievements_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int UnlockTipStrKeyFieldNumber = 10;

	private string UnlockTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenBossChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenBossChallengeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ShowBossId
	{
		get
		{
			return ShowBossId_;
		}
		set
		{
			ShowBossId_ = value;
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
	public RepeatedField<int> DisplayUnlockConds => DisplayUnlockConds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockCondition => UnlockCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<BossDamageRewardInfo> DamageRewards => DamageRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DisplayAchievements => DisplayAchievements_;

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
	public string UnlockTipStrKey
	{
		get
		{
			return UnlockTipStrKey_;
		}
		set
		{
			UnlockTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockTip => ConfigDataUtils._0024MGb(UnlockTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenBossChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenBossChallengeInfo(ConfigDataSouShenBossChallengeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ShowBossId_ = _1.ShowBossId_;
		BattleSceneId_ = _1.BattleSceneId_;
		DisplayUnlockConds_ = _1.DisplayUnlockConds_.Clone();
		UnlockCondition_ = _1.UnlockCondition_.Clone();
		DamageRewards_ = _1.DamageRewards_.Clone();
		DisplayAchievements_ = _1.DisplayAchievements_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		UnlockTipStrKey_ = _1.UnlockTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenBossChallengeInfo Clone()
	{
		return new ConfigDataSouShenBossChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenBossChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenBossChallengeInfo _1)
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
		if (ShowBossId != _1.ShowBossId)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (!DisplayUnlockConds_.Equals(_1.DisplayUnlockConds_))
		{
			return false;
		}
		if (!UnlockCondition_.Equals(_1.UnlockCondition_))
		{
			return false;
		}
		if (!DamageRewards_.Equals(_1.DamageRewards_))
		{
			return false;
		}
		if (!DisplayAchievements_.Equals(_1.DisplayAchievements_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (UnlockTipStrKey != _1.UnlockTipStrKey)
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
		if (ShowBossId != 0)
		{
			num ^= ShowBossId.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		num ^= DisplayUnlockConds_.GetHashCode();
		num ^= UnlockCondition_.GetHashCode();
		num ^= DamageRewards_.GetHashCode();
		num ^= DisplayAchievements_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (UnlockTipStrKey.Length != 0)
		{
			num ^= UnlockTipStrKey.GetHashCode();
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
		if (ShowBossId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ShowBossId);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BattleSceneId);
		}
		DisplayUnlockConds_.WriteTo(_1, _repeated_DisplayUnlockConds_codec);
		UnlockCondition_.WriteTo(_1, _repeated_UnlockCondition_codec);
		DamageRewards_.WriteTo(_1, _repeated_DamageRewards_codec);
		DisplayAchievements_.WriteTo(_1, _repeated_DisplayAchievements_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
		}
		if (UnlockTipStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(UnlockTipStrKey);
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
		if (ShowBossId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowBossId);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		num += DisplayUnlockConds_.CalculateSize(_repeated_DisplayUnlockConds_codec);
		num += UnlockCondition_.CalculateSize(_repeated_UnlockCondition_codec);
		num += DamageRewards_.CalculateSize(_repeated_DamageRewards_codec);
		num += DisplayAchievements_.CalculateSize(_repeated_DisplayAchievements_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (UnlockTipStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenBossChallengeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ShowBossId != 0)
		{
			ShowBossId = _1.ShowBossId;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (DisplayUnlockConds_ == CommonFields.DefaultInts)
		{
			DisplayUnlockConds_ = CommonFields.TempInts;
			DisplayUnlockConds_.Add(_1.DisplayUnlockConds_);
			if (DisplayUnlockConds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DisplayUnlockConds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DisplayUnlockConds_.Add(_1.DisplayUnlockConds_);
		}
		if (UnlockCondition_ == CommonFields.DefaultInts)
		{
			UnlockCondition_ = CommonFields.TempInts;
			UnlockCondition_.Add(_1.UnlockCondition_);
			if (UnlockCondition_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockCondition_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockCondition_.Add(_1.UnlockCondition_);
		}
		if (DamageRewards_ == CommonFields.DefaultBossDamageRewardInfos)
		{
			DamageRewards_ = CommonFields.TempBossDamageRewardInfos;
			DamageRewards_.Add(_1.DamageRewards_);
			if (DamageRewards_.Count != 0)
			{
				CommonFields.TempBossDamageRewardInfos = new RepeatedField<BossDamageRewardInfo>();
			}
			else
			{
				DamageRewards_ = CommonFields.DefaultBossDamageRewardInfos;
			}
		}
		else
		{
			DamageRewards_.Add(_1.DamageRewards_);
		}
		if (DisplayAchievements_ == CommonFields.DefaultInts)
		{
			DisplayAchievements_ = CommonFields.TempInts;
			DisplayAchievements_.Add(_1.DisplayAchievements_);
			if (DisplayAchievements_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DisplayAchievements_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DisplayAchievements_.Add(_1.DisplayAchievements_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.UnlockTipStrKey.Length != 0)
		{
			UnlockTipStrKey = _1.UnlockTipStrKey;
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
				ShowBossId = _1.ReadInt32();
				break;
			case 32u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (DisplayUnlockConds_ == CommonFields.DefaultInts)
				{
					DisplayUnlockConds_ = CommonFields.TempInts;
					DisplayUnlockConds_.AddEntriesFrom(_1, _repeated_DisplayUnlockConds_codec);
					if (DisplayUnlockConds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DisplayUnlockConds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DisplayUnlockConds_.AddEntriesFrom(_1, _repeated_DisplayUnlockConds_codec);
				}
				break;
			case 48u:
			case 50u:
				if (UnlockCondition_ == CommonFields.DefaultInts)
				{
					UnlockCondition_ = CommonFields.TempInts;
					UnlockCondition_.AddEntriesFrom(_1, _repeated_UnlockCondition_codec);
					if (UnlockCondition_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockCondition_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockCondition_.AddEntriesFrom(_1, _repeated_UnlockCondition_codec);
				}
				break;
			case 58u:
				if (DamageRewards_ == CommonFields.DefaultBossDamageRewardInfos)
				{
					DamageRewards_ = CommonFields.TempBossDamageRewardInfos;
					DamageRewards_.AddEntriesFrom(_1, _repeated_DamageRewards_codec);
					if (DamageRewards_.Count != 0)
					{
						CommonFields.TempBossDamageRewardInfos = new RepeatedField<BossDamageRewardInfo>();
					}
					else
					{
						DamageRewards_ = CommonFields.DefaultBossDamageRewardInfos;
					}
				}
				else
				{
					DamageRewards_.AddEntriesFrom(_1, _repeated_DamageRewards_codec);
				}
				break;
			case 64u:
			case 66u:
				if (DisplayAchievements_ == CommonFields.DefaultInts)
				{
					DisplayAchievements_ = CommonFields.TempInts;
					DisplayAchievements_.AddEntriesFrom(_1, _repeated_DisplayAchievements_codec);
					if (DisplayAchievements_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DisplayAchievements_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DisplayAchievements_.AddEntriesFrom(_1, _repeated_DisplayAchievements_codec);
				}
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				UnlockTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
