using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftReviewSectionInfo : IMessage<ConfigDataRiftReviewSectionInfo>, IMessage, IEquatable<ConfigDataRiftReviewSectionInfo>, IDeepCloneable<ConfigDataRiftReviewSectionInfo>
{
	public int ActivityId;

	private static readonly MessageParser<ConfigDataRiftReviewSectionInfo> _parser = new MessageParser<ConfigDataRiftReviewSectionInfo>(() => new ConfigDataRiftReviewSectionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DifficultyFieldNumber = 3;

	private RiftChapterDifficult Difficulty_;

	public const int RiftLevelIdFieldNumber = 4;

	private int RiftLevelId_;

	public const int DialogBeforeIdFieldNumber = 5;

	private int DialogBeforeId_;

	public const int DialogAfterIdFieldNumber = 6;

	private int DialogAfterId_;

	public const int AchievementCompleteDialogAfterIdFieldNumber = 7;

	private int AchievementCompleteDialogAfterId_;

	public const int CutInVideoIdFieldNumber = 8;

	private int CutInVideoId_;

	public const int PreSectionIdFieldNumber = 9;

	private int PreSectionId_;

	public const int UnlockConditionsFieldNumber = 10;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(82u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditions_ = CommonFields.DefaultConditionInfos;

	public const int GroupSectionIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_GroupSectionIds_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> GroupSectionIds_ = CommonFields.DefaultInts;

	public const int AutoCompleteAchievementFieldNumber = 12;

	private static readonly FieldCodec<AchievementInfo> _repeated_AutoCompleteAchievement_codec = FieldCodec.ForMessage(98u, AchievementInfo.Parser);

	private RepeatedField<AchievementInfo> AutoCompleteAchievement_ = CommonFields.DefaultAchievementInfos;

	public const int ImageFieldNumber = 13;

	private string Image_ = "";

	public const int MapBgFieldNumber = 14;

	private string MapBg_ = "";

	public const int OpenDayFieldNumber = 15;

	private int OpenDay_;

	public const int MaxRewardFieldNumber = 16;

	private static readonly FieldCodec<RiftShowReward> _repeated_MaxReward_codec = FieldCodec.ForMessage(130u, RiftShowReward.Parser);

	private RepeatedField<RiftShowReward> MaxReward_ = CommonFields.DefaultRiftShowRewards;

	public const int NameStrKeyFieldNumber = 17;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 18;

	private string DescStrKey_ = "";

	public const int TipStrKeyFieldNumber = 19;

	private string TipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftReviewSectionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftReviewSectionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RiftChapterDifficult Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RiftLevelId
	{
		get
		{
			return RiftLevelId_;
		}
		set
		{
			RiftLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeId
	{
		get
		{
			return DialogBeforeId_;
		}
		set
		{
			DialogBeforeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogAfterId
	{
		get
		{
			return DialogAfterId_;
		}
		set
		{
			DialogAfterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AchievementCompleteDialogAfterId
	{
		get
		{
			return AchievementCompleteDialogAfterId_;
		}
		set
		{
			AchievementCompleteDialogAfterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CutInVideoId
	{
		get
		{
			return CutInVideoId_;
		}
		set
		{
			CutInVideoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreSectionId
	{
		get
		{
			return PreSectionId_;
		}
		set
		{
			PreSectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GroupSectionIds => GroupSectionIds_;

	[DebuggerNonUserCode]
	public RepeatedField<AchievementInfo> AutoCompleteAchievement => AutoCompleteAchievement_;

	[DebuggerNonUserCode]
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MapBg
	{
		get
		{
			return MapBg_;
		}
		set
		{
			MapBg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int OpenDay
	{
		get
		{
			return OpenDay_;
		}
		set
		{
			OpenDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<RiftShowReward> MaxReward => MaxReward_;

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

	public string SectionDesc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public string TipStrKey
	{
		get
		{
			return TipStrKey_;
		}
		set
		{
			TipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TipStr => ConfigDataUtils._0024Shb(TipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewSectionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewSectionInfo(ConfigDataRiftReviewSectionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Difficulty_ = p1.Difficulty_;
		RiftLevelId_ = p1.RiftLevelId_;
		DialogBeforeId_ = p1.DialogBeforeId_;
		DialogAfterId_ = p1.DialogAfterId_;
		AchievementCompleteDialogAfterId_ = p1.AchievementCompleteDialogAfterId_;
		CutInVideoId_ = p1.CutInVideoId_;
		PreSectionId_ = p1.PreSectionId_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		GroupSectionIds_ = p1.GroupSectionIds_.Clone();
		AutoCompleteAchievement_ = p1.AutoCompleteAchievement_.Clone();
		Image_ = p1.Image_;
		MapBg_ = p1.MapBg_;
		OpenDay_ = p1.OpenDay_;
		MaxReward_ = p1.MaxReward_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		TipStrKey_ = p1.TipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewSectionInfo Clone()
	{
		return new ConfigDataRiftReviewSectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRiftReviewSectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftReviewSectionInfo p1)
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
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (RiftLevelId != p1.RiftLevelId)
		{
			return false;
		}
		if (DialogBeforeId != p1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != p1.DialogAfterId)
		{
			return false;
		}
		if (AchievementCompleteDialogAfterId != p1.AchievementCompleteDialogAfterId)
		{
			return false;
		}
		if (CutInVideoId != p1.CutInVideoId)
		{
			return false;
		}
		if (PreSectionId != p1.PreSectionId)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
		{
			return false;
		}
		if (!GroupSectionIds_.Equals(p1.GroupSectionIds_))
		{
			return false;
		}
		if (!AutoCompleteAchievement_.Equals(p1.AutoCompleteAchievement_))
		{
			return false;
		}
		if (Image != p1.Image)
		{
			return false;
		}
		if (MapBg != p1.MapBg)
		{
			return false;
		}
		if (OpenDay != p1.OpenDay)
		{
			return false;
		}
		if (!MaxReward_.Equals(p1.MaxReward_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (TipStrKey != p1.TipStrKey)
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
		if (Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (RiftLevelId != 0)
		{
			num ^= RiftLevelId.GetHashCode();
		}
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		if (DialogAfterId != 0)
		{
			num ^= DialogAfterId.GetHashCode();
		}
		if (AchievementCompleteDialogAfterId != 0)
		{
			num ^= AchievementCompleteDialogAfterId.GetHashCode();
		}
		if (CutInVideoId != 0)
		{
			num ^= CutInVideoId.GetHashCode();
		}
		if (PreSectionId != 0)
		{
			num ^= PreSectionId.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		num ^= GroupSectionIds_.GetHashCode();
		num ^= AutoCompleteAchievement_.GetHashCode();
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (MapBg.Length != 0)
		{
			num ^= MapBg.GetHashCode();
		}
		if (OpenDay != 0)
		{
			num ^= OpenDay.GetHashCode();
		}
		num ^= MaxReward_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (TipStrKey.Length != 0)
		{
			num ^= TipStrKey.GetHashCode();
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
		if (Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Difficulty);
		}
		if (RiftLevelId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RiftLevelId);
		}
		if (DialogBeforeId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DialogAfterId);
		}
		if (AchievementCompleteDialogAfterId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(AchievementCompleteDialogAfterId);
		}
		if (CutInVideoId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CutInVideoId);
		}
		if (PreSectionId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(PreSectionId);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		GroupSectionIds_.WriteTo(p1, _repeated_GroupSectionIds_codec);
		AutoCompleteAchievement_.WriteTo(p1, _repeated_AutoCompleteAchievement_codec);
		if (Image.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(Image);
		}
		if (MapBg.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(MapBg);
		}
		if (OpenDay != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(OpenDay);
		}
		MaxReward_.WriteTo(p1, _repeated_MaxReward_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(DescStrKey);
		}
		if (TipStrKey.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(TipStrKey);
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
		if (Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Difficulty);
		}
		if (RiftLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RiftLevelId);
		}
		if (DialogBeforeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogAfterId);
		}
		if (AchievementCompleteDialogAfterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementCompleteDialogAfterId);
		}
		if (CutInVideoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CutInVideoId);
		}
		if (PreSectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreSectionId);
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		num += GroupSectionIds_.CalculateSize(_repeated_GroupSectionIds_codec);
		num += AutoCompleteAchievement_.CalculateSize(_repeated_AutoCompleteAchievement_codec);
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (MapBg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapBg);
		}
		if (OpenDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpenDay);
		}
		num += MaxReward_.CalculateSize(_repeated_MaxReward_codec);
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (TipStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRiftReviewSectionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			Difficulty = p1.Difficulty;
		}
		if (p1.RiftLevelId != 0)
		{
			RiftLevelId = p1.RiftLevelId;
		}
		if (p1.DialogBeforeId != 0)
		{
			DialogBeforeId = p1.DialogBeforeId;
		}
		if (p1.DialogAfterId != 0)
		{
			DialogAfterId = p1.DialogAfterId;
		}
		if (p1.AchievementCompleteDialogAfterId != 0)
		{
			AchievementCompleteDialogAfterId = p1.AchievementCompleteDialogAfterId;
		}
		if (p1.CutInVideoId != 0)
		{
			CutInVideoId = p1.CutInVideoId;
		}
		if (p1.PreSectionId != 0)
		{
			PreSectionId = p1.PreSectionId;
		}
		if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditions_ = CommonFields.TempConditionInfos;
			UnlockConditions_.Add(p1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConditions_.Add(p1.UnlockConditions_);
		}
		if (GroupSectionIds_ == CommonFields.DefaultInts)
		{
			GroupSectionIds_ = CommonFields.TempInts;
			GroupSectionIds_.Add(p1.GroupSectionIds_);
			if (GroupSectionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GroupSectionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GroupSectionIds_.Add(p1.GroupSectionIds_);
		}
		if (AutoCompleteAchievement_ == CommonFields.DefaultAchievementInfos)
		{
			AutoCompleteAchievement_ = CommonFields.TempAchievementInfos;
			AutoCompleteAchievement_.Add(p1.AutoCompleteAchievement_);
			if (AutoCompleteAchievement_.Count != 0)
			{
				CommonFields.TempAchievementInfos = new RepeatedField<AchievementInfo>();
			}
			else
			{
				AutoCompleteAchievement_ = CommonFields.DefaultAchievementInfos;
			}
		}
		else
		{
			AutoCompleteAchievement_.Add(p1.AutoCompleteAchievement_);
		}
		if (p1.Image.Length != 0)
		{
			Image = p1.Image;
		}
		if (p1.MapBg.Length != 0)
		{
			MapBg = p1.MapBg;
		}
		if (p1.OpenDay != 0)
		{
			OpenDay = p1.OpenDay;
		}
		if (MaxReward_ == CommonFields.DefaultRiftShowRewards)
		{
			MaxReward_ = CommonFields.TempRiftShowRewards;
			MaxReward_.Add(p1.MaxReward_);
			if (MaxReward_.Count != 0)
			{
				CommonFields.TempRiftShowRewards = new RepeatedField<RiftShowReward>();
			}
			else
			{
				MaxReward_ = CommonFields.DefaultRiftShowRewards;
			}
		}
		else
		{
			MaxReward_.Add(p1.MaxReward_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.TipStrKey.Length != 0)
		{
			TipStrKey = p1.TipStrKey;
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
				Difficulty_ = (RiftChapterDifficult)p1.ReadEnum();
				break;
			case 32u:
				RiftLevelId = p1.ReadInt32();
				break;
			case 40u:
				DialogBeforeId = p1.ReadInt32();
				break;
			case 48u:
				DialogAfterId = p1.ReadInt32();
				break;
			case 56u:
				AchievementCompleteDialogAfterId = p1.ReadInt32();
				break;
			case 64u:
				CutInVideoId = p1.ReadInt32();
				break;
			case 72u:
				PreSectionId = p1.ReadInt32();
				break;
			case 82u:
				if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditions_ = CommonFields.TempConditionInfos;
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
				}
				break;
			case 88u:
			case 90u:
				if (GroupSectionIds_ == CommonFields.DefaultInts)
				{
					GroupSectionIds_ = CommonFields.TempInts;
					GroupSectionIds_.AddEntriesFrom(p1, _repeated_GroupSectionIds_codec);
					if (GroupSectionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GroupSectionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GroupSectionIds_.AddEntriesFrom(p1, _repeated_GroupSectionIds_codec);
				}
				break;
			case 98u:
				if (AutoCompleteAchievement_ == CommonFields.DefaultAchievementInfos)
				{
					AutoCompleteAchievement_ = CommonFields.TempAchievementInfos;
					AutoCompleteAchievement_.AddEntriesFrom(p1, _repeated_AutoCompleteAchievement_codec);
					if (AutoCompleteAchievement_.Count != 0)
					{
						CommonFields.TempAchievementInfos = new RepeatedField<AchievementInfo>();
					}
					else
					{
						AutoCompleteAchievement_ = CommonFields.DefaultAchievementInfos;
					}
				}
				else
				{
					AutoCompleteAchievement_.AddEntriesFrom(p1, _repeated_AutoCompleteAchievement_codec);
				}
				break;
			case 106u:
				Image = string.Intern(p1.ReadString());
				break;
			case 114u:
				MapBg = string.Intern(p1.ReadString());
				break;
			case 120u:
				OpenDay = p1.ReadInt32();
				break;
			case 130u:
				if (MaxReward_ == CommonFields.DefaultRiftShowRewards)
				{
					MaxReward_ = CommonFields.TempRiftShowRewards;
					MaxReward_.AddEntriesFrom(p1, _repeated_MaxReward_codec);
					if (MaxReward_.Count != 0)
					{
						CommonFields.TempRiftShowRewards = new RepeatedField<RiftShowReward>();
					}
					else
					{
						MaxReward_ = CommonFields.DefaultRiftShowRewards;
					}
				}
				else
				{
					MaxReward_.AddEntriesFrom(p1, _repeated_MaxReward_codec);
				}
				break;
			case 138u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 146u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 154u:
				TipStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
