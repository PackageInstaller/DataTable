using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouBossChallengeInfo : IMessage<ConfigDataXiyouBossChallengeInfo>, IMessage, IEquatable<ConfigDataXiyouBossChallengeInfo>, IDeepCloneable<ConfigDataXiyouBossChallengeInfo>
{
	private static readonly MessageParser<ConfigDataXiyouBossChallengeInfo> _parser = new MessageParser<ConfigDataXiyouBossChallengeInfo>(() => new ConfigDataXiyouBossChallengeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ShowBossIdFieldNumber = 3;

	private int ShowBossId_;

	public const int BattleSceneIdFieldNumber = 4;

	private int BattleSceneId_;

	public const int UnlockDaysFieldNumber = 5;

	private int UnlockDays_;

	public const int DamageRewardsFieldNumber = 6;

	private static readonly FieldCodec<DamageRewardInfo> _repeated_DamageRewards_codec = FieldCodec.ForMessage(50u, DamageRewardInfo.Parser);

	private RepeatedField<DamageRewardInfo> DamageRewards_ = CommonFields.DefaultDamageRewardInfos;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int UnlockTipStrKeyFieldNumber = 8;

	private string UnlockTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouBossChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouBossChallengeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockDays
	{
		get
		{
			return UnlockDays_;
		}
		set
		{
			UnlockDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DamageRewardInfo> DamageRewards => DamageRewards_;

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
	public ConfigDataXiyouBossChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouBossChallengeInfo(ConfigDataXiyouBossChallengeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ShowBossId_ = _1.ShowBossId_;
		BattleSceneId_ = _1.BattleSceneId_;
		UnlockDays_ = _1.UnlockDays_;
		DamageRewards_ = _1.DamageRewards_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		UnlockTipStrKey_ = _1.UnlockTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouBossChallengeInfo Clone()
	{
		return new ConfigDataXiyouBossChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouBossChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouBossChallengeInfo _1)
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
		if (UnlockDays != _1.UnlockDays)
		{
			return false;
		}
		if (!DamageRewards_.Equals(_1.DamageRewards_))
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
		if (UnlockDays != 0)
		{
			num ^= UnlockDays.GetHashCode();
		}
		num ^= DamageRewards_.GetHashCode();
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
		if (UnlockDays != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UnlockDays);
		}
		DamageRewards_.WriteTo(_1, _repeated_DamageRewards_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (UnlockTipStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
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
		if (UnlockDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockDays);
		}
		num += DamageRewards_.CalculateSize(_repeated_DamageRewards_codec);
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
	public void MergeFrom(ConfigDataXiyouBossChallengeInfo _1)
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
		if (_1.UnlockDays != 0)
		{
			UnlockDays = _1.UnlockDays;
		}
		if (DamageRewards_ == CommonFields.DefaultDamageRewardInfos)
		{
			DamageRewards_ = CommonFields.TempDamageRewardInfos;
			DamageRewards_.Add(_1.DamageRewards_);
			if (DamageRewards_.Count != 0)
			{
				CommonFields.TempDamageRewardInfos = new RepeatedField<DamageRewardInfo>();
			}
			else
			{
				DamageRewards_ = CommonFields.DefaultDamageRewardInfos;
			}
		}
		else
		{
			DamageRewards_.Add(_1.DamageRewards_);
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
				UnlockDays = _1.ReadInt32();
				break;
			case 50u:
				if (DamageRewards_ == CommonFields.DefaultDamageRewardInfos)
				{
					DamageRewards_ = CommonFields.TempDamageRewardInfos;
					DamageRewards_.AddEntriesFrom(_1, _repeated_DamageRewards_codec);
					if (DamageRewards_.Count != 0)
					{
						CommonFields.TempDamageRewardInfos = new RepeatedField<DamageRewardInfo>();
					}
					else
					{
						DamageRewards_ = CommonFields.DefaultDamageRewardInfos;
					}
				}
				else
				{
					DamageRewards_.AddEntriesFrom(_1, _repeated_DamageRewards_codec);
				}
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				UnlockTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
