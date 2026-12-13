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

	public string SectionDesc => ConfigDataUtils._0024kGb(DescStrKey);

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

	public string TipStr => ConfigDataUtils._0024kGb(TipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewSectionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewSectionInfo(ConfigDataRiftReviewSectionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Difficulty_ = _1.Difficulty_;
		RiftLevelId_ = _1.RiftLevelId_;
		DialogBeforeId_ = _1.DialogBeforeId_;
		DialogAfterId_ = _1.DialogAfterId_;
		AchievementCompleteDialogAfterId_ = _1.AchievementCompleteDialogAfterId_;
		CutInVideoId_ = _1.CutInVideoId_;
		PreSectionId_ = _1.PreSectionId_;
		UnlockConditions_ = _1.UnlockConditions_.Clone();
		GroupSectionIds_ = _1.GroupSectionIds_.Clone();
		AutoCompleteAchievement_ = _1.AutoCompleteAchievement_.Clone();
		Image_ = _1.Image_;
		MapBg_ = _1.MapBg_;
		OpenDay_ = _1.OpenDay_;
		MaxReward_ = _1.MaxReward_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		TipStrKey_ = _1.TipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewSectionInfo Clone()
	{
		return new ConfigDataRiftReviewSectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRiftReviewSectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftReviewSectionInfo _1)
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
		if (Difficulty != _1.Difficulty)
		{
			return false;
		}
		if (RiftLevelId != _1.RiftLevelId)
		{
			return false;
		}
		if (DialogBeforeId != _1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != _1.DialogAfterId)
		{
			return false;
		}
		if (AchievementCompleteDialogAfterId != _1.AchievementCompleteDialogAfterId)
		{
			return false;
		}
		if (CutInVideoId != _1.CutInVideoId)
		{
			return false;
		}
		if (PreSectionId != _1.PreSectionId)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(_1.UnlockConditions_))
		{
			return false;
		}
		if (!GroupSectionIds_.Equals(_1.GroupSectionIds_))
		{
			return false;
		}
		if (!AutoCompleteAchievement_.Equals(_1.AutoCompleteAchievement_))
		{
			return false;
		}
		if (Image != _1.Image)
		{
			return false;
		}
		if (MapBg != _1.MapBg)
		{
			return false;
		}
		if (OpenDay != _1.OpenDay)
		{
			return false;
		}
		if (!MaxReward_.Equals(_1.MaxReward_))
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
		if (TipStrKey != _1.TipStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Difficulty);
		}
		if (RiftLevelId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RiftLevelId);
		}
		if (DialogBeforeId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DialogAfterId);
		}
		if (AchievementCompleteDialogAfterId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(AchievementCompleteDialogAfterId);
		}
		if (CutInVideoId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CutInVideoId);
		}
		if (PreSectionId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(PreSectionId);
		}
		UnlockConditions_.WriteTo(_1, _repeated_UnlockConditions_codec);
		GroupSectionIds_.WriteTo(_1, _repeated_GroupSectionIds_codec);
		AutoCompleteAchievement_.WriteTo(_1, _repeated_AutoCompleteAchievement_codec);
		if (Image.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(Image);
		}
		if (MapBg.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(MapBg);
		}
		if (OpenDay != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(OpenDay);
		}
		MaxReward_.WriteTo(_1, _repeated_MaxReward_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(DescStrKey);
		}
		if (TipStrKey.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(TipStrKey);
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
	public void MergeFrom(ConfigDataRiftReviewSectionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Difficulty != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			Difficulty = _1.Difficulty;
		}
		if (_1.RiftLevelId != 0)
		{
			RiftLevelId = _1.RiftLevelId;
		}
		if (_1.DialogBeforeId != 0)
		{
			DialogBeforeId = _1.DialogBeforeId;
		}
		if (_1.DialogAfterId != 0)
		{
			DialogAfterId = _1.DialogAfterId;
		}
		if (_1.AchievementCompleteDialogAfterId != 0)
		{
			AchievementCompleteDialogAfterId = _1.AchievementCompleteDialogAfterId;
		}
		if (_1.CutInVideoId != 0)
		{
			CutInVideoId = _1.CutInVideoId;
		}
		if (_1.PreSectionId != 0)
		{
			PreSectionId = _1.PreSectionId;
		}
		if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditions_ = CommonFields.TempConditionInfos;
			UnlockConditions_.Add(_1.UnlockConditions_);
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
			UnlockConditions_.Add(_1.UnlockConditions_);
		}
		if (GroupSectionIds_ == CommonFields.DefaultInts)
		{
			GroupSectionIds_ = CommonFields.TempInts;
			GroupSectionIds_.Add(_1.GroupSectionIds_);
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
			GroupSectionIds_.Add(_1.GroupSectionIds_);
		}
		if (AutoCompleteAchievement_ == CommonFields.DefaultAchievementInfos)
		{
			AutoCompleteAchievement_ = CommonFields.TempAchievementInfos;
			AutoCompleteAchievement_.Add(_1.AutoCompleteAchievement_);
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
			AutoCompleteAchievement_.Add(_1.AutoCompleteAchievement_);
		}
		if (_1.Image.Length != 0)
		{
			Image = _1.Image;
		}
		if (_1.MapBg.Length != 0)
		{
			MapBg = _1.MapBg;
		}
		if (_1.OpenDay != 0)
		{
			OpenDay = _1.OpenDay;
		}
		if (MaxReward_ == CommonFields.DefaultRiftShowRewards)
		{
			MaxReward_ = CommonFields.TempRiftShowRewards;
			MaxReward_.Add(_1.MaxReward_);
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
			MaxReward_.Add(_1.MaxReward_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.TipStrKey.Length != 0)
		{
			TipStrKey = _1.TipStrKey;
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
				Difficulty_ = (RiftChapterDifficult)_1.ReadEnum();
				break;
			case 32u:
				RiftLevelId = _1.ReadInt32();
				break;
			case 40u:
				DialogBeforeId = _1.ReadInt32();
				break;
			case 48u:
				DialogAfterId = _1.ReadInt32();
				break;
			case 56u:
				AchievementCompleteDialogAfterId = _1.ReadInt32();
				break;
			case 64u:
				CutInVideoId = _1.ReadInt32();
				break;
			case 72u:
				PreSectionId = _1.ReadInt32();
				break;
			case 82u:
				if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditions_ = CommonFields.TempConditionInfos;
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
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
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
				}
				break;
			case 88u:
			case 90u:
				if (GroupSectionIds_ == CommonFields.DefaultInts)
				{
					GroupSectionIds_ = CommonFields.TempInts;
					GroupSectionIds_.AddEntriesFrom(_1, _repeated_GroupSectionIds_codec);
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
					GroupSectionIds_.AddEntriesFrom(_1, _repeated_GroupSectionIds_codec);
				}
				break;
			case 98u:
				if (AutoCompleteAchievement_ == CommonFields.DefaultAchievementInfos)
				{
					AutoCompleteAchievement_ = CommonFields.TempAchievementInfos;
					AutoCompleteAchievement_.AddEntriesFrom(_1, _repeated_AutoCompleteAchievement_codec);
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
					AutoCompleteAchievement_.AddEntriesFrom(_1, _repeated_AutoCompleteAchievement_codec);
				}
				break;
			case 106u:
				Image = string.Intern(_1.ReadString());
				break;
			case 114u:
				MapBg = string.Intern(_1.ReadString());
				break;
			case 120u:
				OpenDay = _1.ReadInt32();
				break;
			case 130u:
				if (MaxReward_ == CommonFields.DefaultRiftShowRewards)
				{
					MaxReward_ = CommonFields.TempRiftShowRewards;
					MaxReward_.AddEntriesFrom(_1, _repeated_MaxReward_codec);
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
					MaxReward_.AddEntriesFrom(_1, _repeated_MaxReward_codec);
				}
				break;
			case 138u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 146u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 154u:
				TipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
