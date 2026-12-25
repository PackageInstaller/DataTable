using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMoziContent : IMessage<ConfigDataMoziContent>, IMessage, IEquatable<ConfigDataMoziContent>, IDeepCloneable<ConfigDataMoziContent>
{
	public List<ConfigDataMoziBattleSectionInfo> StoryBattleInfos = new List<ConfigDataMoziBattleSectionInfo>();

	public List<ConfigDataMoziBossRecommendCharacterInfo> RecommendChars = new List<ConfigDataMoziBossRecommendCharacterInfo>();

	private static readonly MessageParser<ConfigDataMoziContent> _parser = new MessageParser<ConfigDataMoziContent>(() => new ConfigDataMoziContent());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private MoziType Type_;

	public const int ActivityIdFieldNumber = 4;

	private int ActivityId_;

	public const int LevelStartIdFieldNumber = 5;

	private int LevelStartId_;

	public const int DailyTimesFieldNumber = 6;

	private int DailyTimes_;

	public const int BossUnlockFieldNumber = 7;

	private int BossUnlock_;

	public const int DialogBeforeActivityFieldNumber = 8;

	private int DialogBeforeActivity_;

	public const int DialogBeforeActivity2FieldNumber = 9;

	private int DialogBeforeActivity2_;

	public const int VideoFieldNumber = 10;

	private int Video_;

	public const int SpineFieldNumber = 11;

	private int Spine_;

	public const int BGMFieldNumber = 12;

	private string BGM_ = "";

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	public const int MoziBattleSectionUnlockDescStrKeyFieldNumber = 14;

	private string MoziBattleSectionUnlockDescStrKey_ = "";

	public const int MoziBossUnlockDescStrKeyFieldNumber = 15;

	private string MoziBossUnlockDescStrKey_ = "";

	public const int CoreTitleStrKeyFieldNumber = 16;

	private string CoreTitleStrKey_ = "";

	public const int SkillTitleStrKeyFieldNumber = 17;

	private string SkillTitleStrKey_ = "";

	public const int MissionRewardTipStrKeyFieldNumber = 18;

	private string MissionRewardTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMoziContent> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMoziContentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MoziType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelStartId
	{
		get
		{
			return LevelStartId_;
		}
		set
		{
			LevelStartId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyTimes
	{
		get
		{
			return DailyTimes_;
		}
		set
		{
			DailyTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossUnlock
	{
		get
		{
			return BossUnlock_;
		}
		set
		{
			BossUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeActivity
	{
		get
		{
			return DialogBeforeActivity_;
		}
		set
		{
			DialogBeforeActivity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeActivity2
	{
		get
		{
			return DialogBeforeActivity2_;
		}
		set
		{
			DialogBeforeActivity2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Video
	{
		get
		{
			return Video_;
		}
		set
		{
			Video_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Spine
	{
		get
		{
			return Spine_;
		}
		set
		{
			Spine_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BGM
	{
		get
		{
			return BGM_;
		}
		set
		{
			BGM_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string MoziBattleSectionUnlockDescStrKey
	{
		get
		{
			return MoziBattleSectionUnlockDescStrKey_;
		}
		set
		{
			MoziBattleSectionUnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MoziBattleSectionUnlockDesc => ConfigDataUtils._0024Shb(MoziBattleSectionUnlockDescStrKey);

	[DebuggerNonUserCode]
	public string MoziBossUnlockDescStrKey
	{
		get
		{
			return MoziBossUnlockDescStrKey_;
		}
		set
		{
			MoziBossUnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MoziBossUnlockDesc => ConfigDataUtils._0024Shb(MoziBossUnlockDescStrKey);

	[DebuggerNonUserCode]
	public string CoreTitleStrKey
	{
		get
		{
			return CoreTitleStrKey_;
		}
		set
		{
			CoreTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CoreTitle => ConfigDataUtils._0024Shb(CoreTitleStrKey);

	[DebuggerNonUserCode]
	public string SkillTitleStrKey
	{
		get
		{
			return SkillTitleStrKey_;
		}
		set
		{
			SkillTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SkillTitle => ConfigDataUtils._0024Shb(SkillTitleStrKey);

	[DebuggerNonUserCode]
	public string MissionRewardTipStrKey
	{
		get
		{
			return MissionRewardTipStrKey_;
		}
		set
		{
			MissionRewardTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MissionRewardTip => ConfigDataUtils._0024Shb(MissionRewardTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMoziContent()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziContent(ConfigDataMoziContent p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		ActivityId_ = p1.ActivityId_;
		LevelStartId_ = p1.LevelStartId_;
		DailyTimes_ = p1.DailyTimes_;
		BossUnlock_ = p1.BossUnlock_;
		DialogBeforeActivity_ = p1.DialogBeforeActivity_;
		DialogBeforeActivity2_ = p1.DialogBeforeActivity2_;
		Video_ = p1.Video_;
		Spine_ = p1.Spine_;
		BGM_ = p1.BGM_;
		NameStrKey_ = p1.NameStrKey_;
		MoziBattleSectionUnlockDescStrKey_ = p1.MoziBattleSectionUnlockDescStrKey_;
		MoziBossUnlockDescStrKey_ = p1.MoziBossUnlockDescStrKey_;
		CoreTitleStrKey_ = p1.CoreTitleStrKey_;
		SkillTitleStrKey_ = p1.SkillTitleStrKey_;
		MissionRewardTipStrKey_ = p1.MissionRewardTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziContent Clone()
	{
		return new ConfigDataMoziContent(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMoziContent);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziContent p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (LevelStartId != p1.LevelStartId)
		{
			return false;
		}
		if (DailyTimes != p1.DailyTimes)
		{
			return false;
		}
		if (BossUnlock != p1.BossUnlock)
		{
			return false;
		}
		if (DialogBeforeActivity != p1.DialogBeforeActivity)
		{
			return false;
		}
		if (DialogBeforeActivity2 != p1.DialogBeforeActivity2)
		{
			return false;
		}
		if (Video != p1.Video)
		{
			return false;
		}
		if (Spine != p1.Spine)
		{
			return false;
		}
		if (BGM != p1.BGM)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (MoziBattleSectionUnlockDescStrKey != p1.MoziBattleSectionUnlockDescStrKey)
		{
			return false;
		}
		if (MoziBossUnlockDescStrKey != p1.MoziBossUnlockDescStrKey)
		{
			return false;
		}
		if (CoreTitleStrKey != p1.CoreTitleStrKey)
		{
			return false;
		}
		if (SkillTitleStrKey != p1.SkillTitleStrKey)
		{
			return false;
		}
		if (MissionRewardTipStrKey != p1.MissionRewardTipStrKey)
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
		if (Type != MoziType.MoziType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (LevelStartId != 0)
		{
			num ^= LevelStartId.GetHashCode();
		}
		if (DailyTimes != 0)
		{
			num ^= DailyTimes.GetHashCode();
		}
		if (BossUnlock != 0)
		{
			num ^= BossUnlock.GetHashCode();
		}
		if (DialogBeforeActivity != 0)
		{
			num ^= DialogBeforeActivity.GetHashCode();
		}
		if (DialogBeforeActivity2 != 0)
		{
			num ^= DialogBeforeActivity2.GetHashCode();
		}
		if (Video != 0)
		{
			num ^= Video.GetHashCode();
		}
		if (Spine != 0)
		{
			num ^= Spine.GetHashCode();
		}
		if (BGM.Length != 0)
		{
			num ^= BGM.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (MoziBattleSectionUnlockDescStrKey.Length != 0)
		{
			num ^= MoziBattleSectionUnlockDescStrKey.GetHashCode();
		}
		if (MoziBossUnlockDescStrKey.Length != 0)
		{
			num ^= MoziBossUnlockDescStrKey.GetHashCode();
		}
		if (CoreTitleStrKey.Length != 0)
		{
			num ^= CoreTitleStrKey.GetHashCode();
		}
		if (SkillTitleStrKey.Length != 0)
		{
			num ^= SkillTitleStrKey.GetHashCode();
		}
		if (MissionRewardTipStrKey.Length != 0)
		{
			num ^= MissionRewardTipStrKey.GetHashCode();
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
		if (Type != MoziType.MoziType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ActivityId);
		}
		if (LevelStartId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LevelStartId);
		}
		if (DailyTimes != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DailyTimes);
		}
		if (BossUnlock != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BossUnlock);
		}
		if (DialogBeforeActivity != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DialogBeforeActivity);
		}
		if (DialogBeforeActivity2 != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(DialogBeforeActivity2);
		}
		if (Video != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Video);
		}
		if (Spine != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Spine);
		}
		if (BGM.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(BGM);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameStrKey);
		}
		if (MoziBattleSectionUnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(MoziBattleSectionUnlockDescStrKey);
		}
		if (MoziBossUnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(MoziBossUnlockDescStrKey);
		}
		if (CoreTitleStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(CoreTitleStrKey);
		}
		if (SkillTitleStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(SkillTitleStrKey);
		}
		if (MissionRewardTipStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(MissionRewardTipStrKey);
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
		if (Type != MoziType.MoziType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (LevelStartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelStartId);
		}
		if (DailyTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyTimes);
		}
		if (BossUnlock != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossUnlock);
		}
		if (DialogBeforeActivity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeActivity);
		}
		if (DialogBeforeActivity2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeActivity2);
		}
		if (Video != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Video);
		}
		if (Spine != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Spine);
		}
		if (BGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGM);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (MoziBattleSectionUnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MoziBattleSectionUnlockDescStrKey);
		}
		if (MoziBossUnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MoziBossUnlockDescStrKey);
		}
		if (CoreTitleStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CoreTitleStrKey);
		}
		if (SkillTitleStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SkillTitleStrKey);
		}
		if (MissionRewardTipStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MissionRewardTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoziContent p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Type != MoziType.MoziType_Unknow)
			{
				Type = p1.Type;
			}
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.LevelStartId != 0)
			{
				LevelStartId = p1.LevelStartId;
			}
			if (p1.DailyTimes != 0)
			{
				DailyTimes = p1.DailyTimes;
			}
			if (p1.BossUnlock != 0)
			{
				BossUnlock = p1.BossUnlock;
			}
			if (p1.DialogBeforeActivity != 0)
			{
				DialogBeforeActivity = p1.DialogBeforeActivity;
			}
			if (p1.DialogBeforeActivity2 != 0)
			{
				DialogBeforeActivity2 = p1.DialogBeforeActivity2;
			}
			if (p1.Video != 0)
			{
				Video = p1.Video;
			}
			if (p1.Spine != 0)
			{
				Spine = p1.Spine;
			}
			if (p1.BGM.Length != 0)
			{
				BGM = p1.BGM;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.MoziBattleSectionUnlockDescStrKey.Length != 0)
			{
				MoziBattleSectionUnlockDescStrKey = p1.MoziBattleSectionUnlockDescStrKey;
			}
			if (p1.MoziBossUnlockDescStrKey.Length != 0)
			{
				MoziBossUnlockDescStrKey = p1.MoziBossUnlockDescStrKey;
			}
			if (p1.CoreTitleStrKey.Length != 0)
			{
				CoreTitleStrKey = p1.CoreTitleStrKey;
			}
			if (p1.SkillTitleStrKey.Length != 0)
			{
				SkillTitleStrKey = p1.SkillTitleStrKey;
			}
			if (p1.MissionRewardTipStrKey.Length != 0)
			{
				MissionRewardTipStrKey = p1.MissionRewardTipStrKey;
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
				Type_ = (MoziType)p1.ReadEnum();
				break;
			case 32u:
				ActivityId = p1.ReadInt32();
				break;
			case 40u:
				LevelStartId = p1.ReadInt32();
				break;
			case 48u:
				DailyTimes = p1.ReadInt32();
				break;
			case 56u:
				BossUnlock = p1.ReadInt32();
				break;
			case 64u:
				DialogBeforeActivity = p1.ReadInt32();
				break;
			case 72u:
				DialogBeforeActivity2 = p1.ReadInt32();
				break;
			case 80u:
				Video = p1.ReadInt32();
				break;
			case 88u:
				Spine = p1.ReadInt32();
				break;
			case 98u:
				BGM = string.Intern(p1.ReadString());
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				MoziBattleSectionUnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				MoziBossUnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				CoreTitleStrKey = string.Intern(p1.ReadString());
				break;
			case 138u:
				SkillTitleStrKey = string.Intern(p1.ReadString());
				break;
			case 146u:
				MissionRewardTipStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
