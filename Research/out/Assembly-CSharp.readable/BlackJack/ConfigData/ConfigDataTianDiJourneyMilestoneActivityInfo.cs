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
	public ConfigDataTianDiJourneyMilestoneActivityInfo(ConfigDataTianDiJourneyMilestoneActivityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Repeat_ = p1.Repeat_;
		OnlyShowOpen_ = p1.OnlyShowOpen_;
		BossChallengeId_ = p1.BossChallengeId_;
		BossChallengeExId_ = p1.BossChallengeExId_;
		ActivityProgress_ = p1.ActivityProgress_;
		ActivityPoints_ = p1.ActivityPoints_;
		ActivityRank_ = p1.ActivityRank_;
		ActivityModel_ = p1.ActivityModel_;
		DefultTime_ = p1.DefultTime_;
		ItemIcon_ = p1.ItemIcon_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiJourneyMilestoneActivityInfo Clone()
	{
		return new ConfigDataTianDiJourneyMilestoneActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianDiJourneyMilestoneActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiJourneyMilestoneActivityInfo p1)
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
		if (Repeat != p1.Repeat)
		{
			return false;
		}
		if (OnlyShowOpen != p1.OnlyShowOpen)
		{
			return false;
		}
		if (BossChallengeId != p1.BossChallengeId)
		{
			return false;
		}
		if (BossChallengeExId != p1.BossChallengeExId)
		{
			return false;
		}
		if (ActivityProgress != p1.ActivityProgress)
		{
			return false;
		}
		if (ActivityPoints != p1.ActivityPoints)
		{
			return false;
		}
		if (ActivityRank != p1.ActivityRank)
		{
			return false;
		}
		if (ActivityModel != p1.ActivityModel)
		{
			return false;
		}
		if (DefultTime != p1.DefultTime)
		{
			return false;
		}
		if (ItemIcon != p1.ItemIcon)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Repeat)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(Repeat);
		}
		if (OnlyShowOpen)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(OnlyShowOpen);
		}
		if (BossChallengeId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BossChallengeId);
		}
		if (BossChallengeExId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BossChallengeExId);
		}
		if (ActivityProgress)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(ActivityProgress);
		}
		if (ActivityPoints)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(ActivityPoints);
		}
		if (ActivityRank)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(ActivityRank);
		}
		if (ActivityModel)
		{
			p1.WriteRawTag(80);
			p1.WriteBool(ActivityModel);
		}
		if (DefultTime.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(DefultTime);
		}
		if (ItemIcon.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(ItemIcon);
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
	public void MergeFrom(ConfigDataTianDiJourneyMilestoneActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Repeat)
			{
				Repeat = p1.Repeat;
			}
			if (p1.OnlyShowOpen)
			{
				OnlyShowOpen = p1.OnlyShowOpen;
			}
			if (p1.BossChallengeId != 0)
			{
				BossChallengeId = p1.BossChallengeId;
			}
			if (p1.BossChallengeExId != 0)
			{
				BossChallengeExId = p1.BossChallengeExId;
			}
			if (p1.ActivityProgress)
			{
				ActivityProgress = p1.ActivityProgress;
			}
			if (p1.ActivityPoints)
			{
				ActivityPoints = p1.ActivityPoints;
			}
			if (p1.ActivityRank)
			{
				ActivityRank = p1.ActivityRank;
			}
			if (p1.ActivityModel)
			{
				ActivityModel = p1.ActivityModel;
			}
			if (p1.DefultTime.Length != 0)
			{
				DefultTime = p1.DefultTime;
			}
			if (p1.ItemIcon.Length != 0)
			{
				ItemIcon = p1.ItemIcon;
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
				Repeat = p1.ReadBool();
				break;
			case 32u:
				OnlyShowOpen = p1.ReadBool();
				break;
			case 40u:
				BossChallengeId = p1.ReadInt32();
				break;
			case 48u:
				BossChallengeExId = p1.ReadInt32();
				break;
			case 56u:
				ActivityProgress = p1.ReadBool();
				break;
			case 64u:
				ActivityPoints = p1.ReadBool();
				break;
			case 72u:
				ActivityRank = p1.ReadBool();
				break;
			case 80u:
				ActivityModel = p1.ReadBool();
				break;
			case 90u:
				DefultTime = string.Intern(p1.ReadString());
				break;
			case 98u:
				ItemIcon = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
