using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiJourneyMilestoneActivityInfo : IMessage<ConfigDataTianDiJourneyMilestoneActivityInfo>, IMessage, IEquatable<ConfigDataTianDiJourneyMilestoneActivityInfo>, IDeepCloneable<ConfigDataTianDiJourneyMilestoneActivityInfo>
{
	private static readonly MessageParser<ConfigDataTianDiJourneyMilestoneActivityInfo> _parser = new MessageParser<ConfigDataTianDiJourneyMilestoneActivityInfo>(() => new ConfigDataTianDiJourneyMilestoneActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RepeatFieldNumber = 3;

	private bool Repeat_;

	public const int OnlyShowOpenFieldNumber = 4;

	private bool OnlyShowOpen_;

	public const int BossChallengeIdFieldNumber = 5;

	private int BossChallengeId_;

	public const int BossChallengeExIdFieldNumber = 6;

	private int BossChallengeExId_;

	public const int ActivityProgressFieldNumber = 7;

	private bool ActivityProgress_;

	public const int ActivityPointsFieldNumber = 8;

	private bool ActivityPoints_;

	public const int ActivityRankFieldNumber = 9;

	private bool ActivityRank_;

	public const int ActivityModelFieldNumber = 10;

	private bool ActivityModel_;

	public const int DefultTimeFieldNumber = 11;

	private string DefultTime_ = "";

	public const int ItemIconFieldNumber = 12;

	private string ItemIcon_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiJourneyMilestoneActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiJourneyMilestoneActivityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool Repeat
	{
		get
		{
			return Repeat_;
		}
		set
		{
			Repeat_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OnlyShowOpen
	{
		get
		{
			return OnlyShowOpen_;
		}
		set
		{
			OnlyShowOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossChallengeId
	{
		get
		{
			return BossChallengeId_;
		}
		set
		{
			BossChallengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossChallengeExId
	{
		get
		{
			return BossChallengeExId_;
		}
		set
		{
			BossChallengeExId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ActivityProgress
	{
		get
		{
			return ActivityProgress_;
		}
		set
		{
			ActivityProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ActivityPoints
	{
		get
		{
			return ActivityPoints_;
		}
		set
		{
			ActivityPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ActivityRank
	{
		get
		{
			return ActivityRank_;
		}
		set
		{
			ActivityRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ActivityModel
	{
		get
		{
			return ActivityModel_;
		}
		set
		{
			ActivityModel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DefultTime
	{
		get
		{
			return DefultTime_;
		}
		set
		{
			DefultTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ItemIcon
	{
		get
		{
			return ItemIcon_;
		}
		set
		{
			ItemIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneActivityInfo(ConfigDataTianDiJourneyMilestoneActivityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Repeat_ = _1.Repeat_;
		OnlyShowOpen_ = _1.OnlyShowOpen_;
		BossChallengeId_ = _1.BossChallengeId_;
		BossChallengeExId_ = _1.BossChallengeExId_;
		ActivityProgress_ = _1.ActivityProgress_;
		ActivityPoints_ = _1.ActivityPoints_;
		ActivityRank_ = _1.ActivityRank_;
		ActivityModel_ = _1.ActivityModel_;
		DefultTime_ = _1.DefultTime_;
		ItemIcon_ = _1.ItemIcon_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneActivityInfo Clone()
	{
		return new ConfigDataTianDiJourneyMilestoneActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianDiJourneyMilestoneActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiJourneyMilestoneActivityInfo _1)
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
		if (Repeat != _1.Repeat)
		{
			return false;
		}
		if (OnlyShowOpen != _1.OnlyShowOpen)
		{
			return false;
		}
		if (BossChallengeId != _1.BossChallengeId)
		{
			return false;
		}
		if (BossChallengeExId != _1.BossChallengeExId)
		{
			return false;
		}
		if (ActivityProgress != _1.ActivityProgress)
		{
			return false;
		}
		if (ActivityPoints != _1.ActivityPoints)
		{
			return false;
		}
		if (ActivityRank != _1.ActivityRank)
		{
			return false;
		}
		if (ActivityModel != _1.ActivityModel)
		{
			return false;
		}
		if (DefultTime != _1.DefultTime)
		{
			return false;
		}
		if (ItemIcon != _1.ItemIcon)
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
		if (Repeat)
		{
			num ^= Repeat.GetHashCode();
		}
		if (OnlyShowOpen)
		{
			num ^= OnlyShowOpen.GetHashCode();
		}
		if (BossChallengeId != 0)
		{
			num ^= BossChallengeId.GetHashCode();
		}
		if (BossChallengeExId != 0)
		{
			num ^= BossChallengeExId.GetHashCode();
		}
		if (ActivityProgress)
		{
			num ^= ActivityProgress.GetHashCode();
		}
		if (ActivityPoints)
		{
			num ^= ActivityPoints.GetHashCode();
		}
		if (ActivityRank)
		{
			num ^= ActivityRank.GetHashCode();
		}
		if (ActivityModel)
		{
			num ^= ActivityModel.GetHashCode();
		}
		if (DefultTime.Length != 0)
		{
			num ^= DefultTime.GetHashCode();
		}
		if (ItemIcon.Length != 0)
		{
			num ^= ItemIcon.GetHashCode();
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
		if (Repeat)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(Repeat);
		}
		if (OnlyShowOpen)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(OnlyShowOpen);
		}
		if (BossChallengeId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BossChallengeId);
		}
		if (BossChallengeExId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BossChallengeExId);
		}
		if (ActivityProgress)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(ActivityProgress);
		}
		if (ActivityPoints)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(ActivityPoints);
		}
		if (ActivityRank)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(ActivityRank);
		}
		if (ActivityModel)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(ActivityModel);
		}
		if (DefultTime.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(DefultTime);
		}
		if (ItemIcon.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(ItemIcon);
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
		if (Repeat)
		{
			num += 2;
		}
		if (OnlyShowOpen)
		{
			num += 2;
		}
		if (BossChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossChallengeId);
		}
		if (BossChallengeExId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossChallengeExId);
		}
		if (ActivityProgress)
		{
			num += 2;
		}
		if (ActivityPoints)
		{
			num += 2;
		}
		if (ActivityRank)
		{
			num += 2;
		}
		if (ActivityModel)
		{
			num += 2;
		}
		if (DefultTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefultTime);
		}
		if (ItemIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ItemIcon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianDiJourneyMilestoneActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Repeat)
			{
				Repeat = _1.Repeat;
			}
			if (_1.OnlyShowOpen)
			{
				OnlyShowOpen = _1.OnlyShowOpen;
			}
			if (_1.BossChallengeId != 0)
			{
				BossChallengeId = _1.BossChallengeId;
			}
			if (_1.BossChallengeExId != 0)
			{
				BossChallengeExId = _1.BossChallengeExId;
			}
			if (_1.ActivityProgress)
			{
				ActivityProgress = _1.ActivityProgress;
			}
			if (_1.ActivityPoints)
			{
				ActivityPoints = _1.ActivityPoints;
			}
			if (_1.ActivityRank)
			{
				ActivityRank = _1.ActivityRank;
			}
			if (_1.ActivityModel)
			{
				ActivityModel = _1.ActivityModel;
			}
			if (_1.DefultTime.Length != 0)
			{
				DefultTime = _1.DefultTime;
			}
			if (_1.ItemIcon.Length != 0)
			{
				ItemIcon = _1.ItemIcon;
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
				Repeat = _1.ReadBool();
				break;
			case 32u:
				OnlyShowOpen = _1.ReadBool();
				break;
			case 40u:
				BossChallengeId = _1.ReadInt32();
				break;
			case 48u:
				BossChallengeExId = _1.ReadInt32();
				break;
			case 56u:
				ActivityProgress = _1.ReadBool();
				break;
			case 64u:
				ActivityPoints = _1.ReadBool();
				break;
			case 72u:
				ActivityRank = _1.ReadBool();
				break;
			case 80u:
				ActivityModel = _1.ReadBool();
				break;
			case 90u:
				DefultTime = string.Intern(_1.ReadString());
				break;
			case 98u:
				ItemIcon = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
