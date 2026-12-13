using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleAchievementInfo : IMessage<ConfigDataBattleAchievementInfo>, IMessage, IEquatable<ConfigDataBattleAchievementInfo>, IDeepCloneable<ConfigDataBattleAchievementInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	public ConfigDataBattleAchievementCondition AchievementCondition;

	public int NewHardAssistId;

	private static readonly MessageParser<ConfigDataBattleAchievementInfo> _parser = new MessageParser<ConfigDataBattleAchievementInfo>(() => new ConfigDataBattleAchievementInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AchievementConditionIdFieldNumber = 3;

	private int AchievementConditionId_;

	public const int RewardFieldNumber = 4;

	private int Reward_;

	public const int IsHideFieldNumber = 5;

	private bool IsHide_;

	public const int BattleRewardFieldNumber = 6;

	private static readonly FieldCodec<BattleRewardInfo> _repeated_BattleReward_codec = FieldCodec.ForMessage(50u, BattleRewardInfo.Parser);

	private RepeatedField<BattleRewardInfo> BattleReward_ = CommonFields.DefaultBattleRewardInfos;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleAchievementInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleAchievementInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int AchievementConditionId
	{
		get
		{
			return AchievementConditionId_;
		}
		set
		{
			AchievementConditionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsHide
	{
		get
		{
			return IsHide_;
		}
		set
		{
			IsHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<BattleRewardInfo> BattleReward => BattleReward_;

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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleAchievementInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAchievementInfo(ConfigDataBattleAchievementInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AchievementConditionId_ = _1.AchievementConditionId_;
		Reward_ = _1.Reward_;
		IsHide_ = _1.IsHide_;
		BattleReward_ = _1.BattleReward_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAchievementInfo Clone()
	{
		return new ConfigDataBattleAchievementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleAchievementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleAchievementInfo _1)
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
		if (AchievementConditionId != _1.AchievementConditionId)
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (IsHide != _1.IsHide)
		{
			return false;
		}
		if (!BattleReward_.Equals(_1.BattleReward_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (AchievementConditionId != 0)
		{
			num ^= AchievementConditionId.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (IsHide)
		{
			num ^= IsHide.GetHashCode();
		}
		num ^= BattleReward_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (AchievementConditionId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AchievementConditionId);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Reward);
		}
		if (IsHide)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsHide);
		}
		BattleReward_.WriteTo(_1, _repeated_BattleReward_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescStrKey);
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
		if (AchievementConditionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementConditionId);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (IsHide)
		{
			num += 2;
		}
		num += BattleReward_.CalculateSize(_repeated_BattleReward_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleAchievementInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.AchievementConditionId != 0)
		{
			AchievementConditionId = _1.AchievementConditionId;
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (_1.IsHide)
		{
			IsHide = _1.IsHide;
		}
		if (BattleReward_ == CommonFields.DefaultBattleRewardInfos)
		{
			BattleReward_ = CommonFields.TempBattleRewardInfos;
			BattleReward_.Add(_1.BattleReward_);
			if (BattleReward_.Count != 0)
			{
				CommonFields.TempBattleRewardInfos = new RepeatedField<BattleRewardInfo>();
			}
			else
			{
				BattleReward_ = CommonFields.DefaultBattleRewardInfos;
			}
		}
		else
		{
			BattleReward_.Add(_1.BattleReward_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				AchievementConditionId = _1.ReadInt32();
				break;
			case 32u:
				Reward = _1.ReadInt32();
				break;
			case 40u:
				IsHide = _1.ReadBool();
				break;
			case 50u:
				if (BattleReward_ == CommonFields.DefaultBattleRewardInfos)
				{
					BattleReward_ = CommonFields.TempBattleRewardInfos;
					BattleReward_.AddEntriesFrom(_1, _repeated_BattleReward_codec);
					if (BattleReward_.Count != 0)
					{
						CommonFields.TempBattleRewardInfos = new RepeatedField<BattleRewardInfo>();
					}
					else
					{
						BattleReward_ = CommonFields.DefaultBattleRewardInfos;
					}
				}
				else
				{
					BattleReward_.AddEntriesFrom(_1, _repeated_BattleReward_codec);
				}
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
