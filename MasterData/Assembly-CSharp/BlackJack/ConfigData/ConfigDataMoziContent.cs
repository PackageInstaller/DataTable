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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string MoziBattleSectionUnlockDesc => ConfigDataUtils._0024MGb(MoziBattleSectionUnlockDescStrKey);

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

	public string MoziBossUnlockDesc => ConfigDataUtils._0024MGb(MoziBossUnlockDescStrKey);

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

	public string CoreTitle => ConfigDataUtils._0024MGb(CoreTitleStrKey);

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

	public string SkillTitle => ConfigDataUtils._0024MGb(SkillTitleStrKey);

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

	public string MissionRewardTip => ConfigDataUtils._0024MGb(MissionRewardTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMoziContent()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziContent(ConfigDataMoziContent _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		ActivityId_ = _1.ActivityId_;
		LevelStartId_ = _1.LevelStartId_;
		DailyTimes_ = _1.DailyTimes_;
		BossUnlock_ = _1.BossUnlock_;
		DialogBeforeActivity_ = _1.DialogBeforeActivity_;
		DialogBeforeActivity2_ = _1.DialogBeforeActivity2_;
		Video_ = _1.Video_;
		Spine_ = _1.Spine_;
		BGM_ = _1.BGM_;
		NameStrKey_ = _1.NameStrKey_;
		MoziBattleSectionUnlockDescStrKey_ = _1.MoziBattleSectionUnlockDescStrKey_;
		MoziBossUnlockDescStrKey_ = _1.MoziBossUnlockDescStrKey_;
		CoreTitleStrKey_ = _1.CoreTitleStrKey_;
		SkillTitleStrKey_ = _1.SkillTitleStrKey_;
		MissionRewardTipStrKey_ = _1.MissionRewardTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziContent Clone()
	{
		return new ConfigDataMoziContent(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMoziContent);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziContent _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (LevelStartId != _1.LevelStartId)
		{
			return false;
		}
		if (DailyTimes != _1.DailyTimes)
		{
			return false;
		}
		if (BossUnlock != _1.BossUnlock)
		{
			return false;
		}
		if (DialogBeforeActivity != _1.DialogBeforeActivity)
		{
			return false;
		}
		if (DialogBeforeActivity2 != _1.DialogBeforeActivity2)
		{
			return false;
		}
		if (Video != _1.Video)
		{
			return false;
		}
		if (Spine != _1.Spine)
		{
			return false;
		}
		if (BGM != _1.BGM)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (MoziBattleSectionUnlockDescStrKey != _1.MoziBattleSectionUnlockDescStrKey)
		{
			return false;
		}
		if (MoziBossUnlockDescStrKey != _1.MoziBossUnlockDescStrKey)
		{
			return false;
		}
		if (CoreTitleStrKey != _1.CoreTitleStrKey)
		{
			return false;
		}
		if (SkillTitleStrKey != _1.SkillTitleStrKey)
		{
			return false;
		}
		if (MissionRewardTipStrKey != _1.MissionRewardTipStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Type != MoziType.MoziType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ActivityId);
		}
		if (LevelStartId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(LevelStartId);
		}
		if (DailyTimes != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DailyTimes);
		}
		if (BossUnlock != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BossUnlock);
		}
		if (DialogBeforeActivity != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(DialogBeforeActivity);
		}
		if (DialogBeforeActivity2 != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(DialogBeforeActivity2);
		}
		if (Video != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Video);
		}
		if (Spine != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Spine);
		}
		if (BGM.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(BGM);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameStrKey);
		}
		if (MoziBattleSectionUnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(MoziBattleSectionUnlockDescStrKey);
		}
		if (MoziBossUnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(MoziBossUnlockDescStrKey);
		}
		if (CoreTitleStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(CoreTitleStrKey);
		}
		if (SkillTitleStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(SkillTitleStrKey);
		}
		if (MissionRewardTipStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(MissionRewardTipStrKey);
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
	public void MergeFrom(ConfigDataMoziContent _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Type != MoziType.MoziType_Unknow)
			{
				Type = _1.Type;
			}
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.LevelStartId != 0)
			{
				LevelStartId = _1.LevelStartId;
			}
			if (_1.DailyTimes != 0)
			{
				DailyTimes = _1.DailyTimes;
			}
			if (_1.BossUnlock != 0)
			{
				BossUnlock = _1.BossUnlock;
			}
			if (_1.DialogBeforeActivity != 0)
			{
				DialogBeforeActivity = _1.DialogBeforeActivity;
			}
			if (_1.DialogBeforeActivity2 != 0)
			{
				DialogBeforeActivity2 = _1.DialogBeforeActivity2;
			}
			if (_1.Video != 0)
			{
				Video = _1.Video;
			}
			if (_1.Spine != 0)
			{
				Spine = _1.Spine;
			}
			if (_1.BGM.Length != 0)
			{
				BGM = _1.BGM;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.MoziBattleSectionUnlockDescStrKey.Length != 0)
			{
				MoziBattleSectionUnlockDescStrKey = _1.MoziBattleSectionUnlockDescStrKey;
			}
			if (_1.MoziBossUnlockDescStrKey.Length != 0)
			{
				MoziBossUnlockDescStrKey = _1.MoziBossUnlockDescStrKey;
			}
			if (_1.CoreTitleStrKey.Length != 0)
			{
				CoreTitleStrKey = _1.CoreTitleStrKey;
			}
			if (_1.SkillTitleStrKey.Length != 0)
			{
				SkillTitleStrKey = _1.SkillTitleStrKey;
			}
			if (_1.MissionRewardTipStrKey.Length != 0)
			{
				MissionRewardTipStrKey = _1.MissionRewardTipStrKey;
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
				Type_ = (MoziType)_1.ReadEnum();
				break;
			case 32u:
				ActivityId = _1.ReadInt32();
				break;
			case 40u:
				LevelStartId = _1.ReadInt32();
				break;
			case 48u:
				DailyTimes = _1.ReadInt32();
				break;
			case 56u:
				BossUnlock = _1.ReadInt32();
				break;
			case 64u:
				DialogBeforeActivity = _1.ReadInt32();
				break;
			case 72u:
				DialogBeforeActivity2 = _1.ReadInt32();
				break;
			case 80u:
				Video = _1.ReadInt32();
				break;
			case 88u:
				Spine = _1.ReadInt32();
				break;
			case 98u:
				BGM = string.Intern(_1.ReadString());
				break;
			case 106u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				MoziBattleSectionUnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				MoziBossUnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				CoreTitleStrKey = string.Intern(_1.ReadString());
				break;
			case 138u:
				SkillTitleStrKey = string.Intern(_1.ReadString());
				break;
			case 146u:
				MissionRewardTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
