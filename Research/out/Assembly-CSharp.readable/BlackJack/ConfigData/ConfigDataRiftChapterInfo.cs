using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftChapterInfo : IMessage<ConfigDataRiftChapterInfo>, IMessage, IEquatable<ConfigDataRiftChapterInfo>, IDeepCloneable<ConfigDataRiftChapterInfo>
{
	public ConfigDataRiftChapterInfo RelatedRiftChapterInfo;

	public List<ConfigDataRiftSectionInfo> RiftSectionInfos;

	public ConfigDataRiftBookInfo RiftBookInfo;

	private static readonly MessageParser<ConfigDataRiftChapterInfo> _parser = new MessageParser<ConfigDataRiftChapterInfo>(() => new ConfigDataRiftChapterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockConditionsFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditions_ = CommonFields.DefaultConditionInfos;

	public const int OpenGMTFieldNumber = 4;

	private string OpenGMT_ = "";

	public const int HardFieldNumber = 5;

	private RiftChapterDifficult Hard_;

	public const int RelatedChapterFieldNumber = 6;

	private int RelatedChapter_;

	public const int RiftSectionIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_RiftSectionIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> RiftSectionIds_ = CommonFields.DefaultInts;

	public const int RewardNeedStarCountsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_RewardNeedStarCounts_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> RewardNeedStarCounts_ = CommonFields.DefaultInts;

	public const int RewardsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_Rewards_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> Rewards_ = CommonFields.DefaultInts;

	public const int ImageFieldNumber = 10;

	private string Image_ = "";

	public const int ChapterBGPrefabNameFieldNumber = 11;

	private string ChapterBGPrefabName_ = "";

	public const int ChapterMapPrefabNameFieldNumber = 12;

	private string ChapterMapPrefabName_ = "";

	public const int IsOpenedFieldNumber = 13;

	private bool IsOpened_;

	public const int ChapterIndexStrKeyFieldNumber = 14;

	private string ChapterIndexStrKey_ = "";

	public const int NameStrKeyFieldNumber = 15;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 16;

	private string DescStrKey_ = "";

	public DateTime ProgressOpenPoint { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftChapterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftChapterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public string OpenGMT
	{
		get
		{
			return OpenGMT_;
		}
		set
		{
			OpenGMT_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RiftChapterDifficult Hard
	{
		get
		{
			return Hard_;
		}
		set
		{
			Hard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RelatedChapter
	{
		get
		{
			return RelatedChapter_;
		}
		set
		{
			RelatedChapter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RiftSectionIds => RiftSectionIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardNeedStarCounts => RewardNeedStarCounts_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Rewards => Rewards_;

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
	public string ChapterBGPrefabName
	{
		get
		{
			return ChapterBGPrefabName_;
		}
		set
		{
			ChapterBGPrefabName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ChapterMapPrefabName
	{
		get
		{
			return ChapterMapPrefabName_;
		}
		set
		{
			ChapterMapPrefabName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsOpened
	{
		get
		{
			return IsOpened_;
		}
		set
		{
			IsOpened_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ChapterIndexStrKey
	{
		get
		{
			return ChapterIndexStrKey_;
		}
		set
		{
			ChapterIndexStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ChapterIndex => ConfigDataUtils._0024Shb(ChapterIndexStrKey);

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

	public string ChapterDesc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRiftChapterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftChapterInfo(ConfigDataRiftChapterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		OpenGMT_ = p1.OpenGMT_;
		Hard_ = p1.Hard_;
		RelatedChapter_ = p1.RelatedChapter_;
		RiftSectionIds_ = p1.RiftSectionIds_.Clone();
		RewardNeedStarCounts_ = p1.RewardNeedStarCounts_.Clone();
		Rewards_ = p1.Rewards_.Clone();
		Image_ = p1.Image_;
		ChapterBGPrefabName_ = p1.ChapterBGPrefabName_;
		ChapterMapPrefabName_ = p1.ChapterMapPrefabName_;
		IsOpened_ = p1.IsOpened_;
		ChapterIndexStrKey_ = p1.ChapterIndexStrKey_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftChapterInfo Clone()
	{
		return new ConfigDataRiftChapterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRiftChapterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftChapterInfo p1)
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
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
		{
			return false;
		}
		if (OpenGMT != p1.OpenGMT)
		{
			return false;
		}
		if (Hard != p1.Hard)
		{
			return false;
		}
		if (RelatedChapter != p1.RelatedChapter)
		{
			return false;
		}
		if (!RiftSectionIds_.Equals(p1.RiftSectionIds_))
		{
			return false;
		}
		if (!RewardNeedStarCounts_.Equals(p1.RewardNeedStarCounts_))
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (Image != p1.Image)
		{
			return false;
		}
		if (ChapterBGPrefabName != p1.ChapterBGPrefabName)
		{
			return false;
		}
		if (ChapterMapPrefabName != p1.ChapterMapPrefabName)
		{
			return false;
		}
		if (IsOpened != p1.IsOpened)
		{
			return false;
		}
		if (ChapterIndexStrKey != p1.ChapterIndexStrKey)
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
		num ^= UnlockConditions_.GetHashCode();
		if (OpenGMT.Length != 0)
		{
			num ^= OpenGMT.GetHashCode();
		}
		if (Hard != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			num ^= Hard.GetHashCode();
		}
		if (RelatedChapter != 0)
		{
			num ^= RelatedChapter.GetHashCode();
		}
		num ^= RiftSectionIds_.GetHashCode();
		num ^= RewardNeedStarCounts_.GetHashCode();
		num ^= Rewards_.GetHashCode();
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (ChapterBGPrefabName.Length != 0)
		{
			num ^= ChapterBGPrefabName.GetHashCode();
		}
		if (ChapterMapPrefabName.Length != 0)
		{
			num ^= ChapterMapPrefabName.GetHashCode();
		}
		if (IsOpened)
		{
			num ^= IsOpened.GetHashCode();
		}
		if (ChapterIndexStrKey.Length != 0)
		{
			num ^= ChapterIndexStrKey.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		if (OpenGMT.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(OpenGMT);
		}
		if (Hard != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)Hard);
		}
		if (RelatedChapter != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RelatedChapter);
		}
		RiftSectionIds_.WriteTo(p1, _repeated_RiftSectionIds_codec);
		RewardNeedStarCounts_.WriteTo(p1, _repeated_RewardNeedStarCounts_codec);
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (Image.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(Image);
		}
		if (ChapterBGPrefabName.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(ChapterBGPrefabName);
		}
		if (ChapterMapPrefabName.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(ChapterMapPrefabName);
		}
		if (IsOpened)
		{
			p1.WriteRawTag(104);
			p1.WriteBool(IsOpened);
		}
		if (ChapterIndexStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(ChapterIndexStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(DescStrKey);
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
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		if (OpenGMT.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OpenGMT);
		}
		if (Hard != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Hard);
		}
		if (RelatedChapter != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelatedChapter);
		}
		num += RiftSectionIds_.CalculateSize(_repeated_RiftSectionIds_codec);
		num += RewardNeedStarCounts_.CalculateSize(_repeated_RewardNeedStarCounts_codec);
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (ChapterBGPrefabName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChapterBGPrefabName);
		}
		if (ChapterMapPrefabName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChapterMapPrefabName);
		}
		if (IsOpened)
		{
			num += 2;
		}
		if (ChapterIndexStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChapterIndexStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRiftChapterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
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
		if (p1.OpenGMT.Length != 0)
		{
			OpenGMT = p1.OpenGMT;
		}
		if (p1.Hard != RiftChapterDifficult.RiftChapterDifficult_Normal)
		{
			Hard = p1.Hard;
		}
		if (p1.RelatedChapter != 0)
		{
			RelatedChapter = p1.RelatedChapter;
		}
		if (RiftSectionIds_ == CommonFields.DefaultInts)
		{
			RiftSectionIds_ = CommonFields.TempInts;
			RiftSectionIds_.Add(p1.RiftSectionIds_);
			if (RiftSectionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RiftSectionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RiftSectionIds_.Add(p1.RiftSectionIds_);
		}
		if (RewardNeedStarCounts_ == CommonFields.DefaultInts)
		{
			RewardNeedStarCounts_ = CommonFields.TempInts;
			RewardNeedStarCounts_.Add(p1.RewardNeedStarCounts_);
			if (RewardNeedStarCounts_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RewardNeedStarCounts_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RewardNeedStarCounts_.Add(p1.RewardNeedStarCounts_);
		}
		if (Rewards_ == CommonFields.DefaultInts)
		{
			Rewards_ = CommonFields.TempInts;
			Rewards_.Add(p1.Rewards_);
			if (Rewards_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Rewards_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Rewards_.Add(p1.Rewards_);
		}
		if (p1.Image.Length != 0)
		{
			Image = p1.Image;
		}
		if (p1.ChapterBGPrefabName.Length != 0)
		{
			ChapterBGPrefabName = p1.ChapterBGPrefabName;
		}
		if (p1.ChapterMapPrefabName.Length != 0)
		{
			ChapterMapPrefabName = p1.ChapterMapPrefabName;
		}
		if (p1.IsOpened)
		{
			IsOpened = p1.IsOpened;
		}
		if (p1.ChapterIndexStrKey.Length != 0)
		{
			ChapterIndexStrKey = p1.ChapterIndexStrKey;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
			case 26u:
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
			case 34u:
				OpenGMT = string.Intern(p1.ReadString());
				break;
			case 40u:
				Hard_ = (RiftChapterDifficult)p1.ReadEnum();
				break;
			case 48u:
				RelatedChapter = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (RiftSectionIds_ == CommonFields.DefaultInts)
				{
					RiftSectionIds_ = CommonFields.TempInts;
					RiftSectionIds_.AddEntriesFrom(p1, _repeated_RiftSectionIds_codec);
					if (RiftSectionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RiftSectionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RiftSectionIds_.AddEntriesFrom(p1, _repeated_RiftSectionIds_codec);
				}
				break;
			case 64u:
			case 66u:
				if (RewardNeedStarCounts_ == CommonFields.DefaultInts)
				{
					RewardNeedStarCounts_ = CommonFields.TempInts;
					RewardNeedStarCounts_.AddEntriesFrom(p1, _repeated_RewardNeedStarCounts_codec);
					if (RewardNeedStarCounts_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RewardNeedStarCounts_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RewardNeedStarCounts_.AddEntriesFrom(p1, _repeated_RewardNeedStarCounts_codec);
				}
				break;
			case 72u:
			case 74u:
				if (Rewards_ == CommonFields.DefaultInts)
				{
					Rewards_ = CommonFields.TempInts;
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
					if (Rewards_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Rewards_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				}
				break;
			case 82u:
				Image = string.Intern(p1.ReadString());
				break;
			case 90u:
				ChapterBGPrefabName = string.Intern(p1.ReadString());
				break;
			case 98u:
				ChapterMapPrefabName = string.Intern(p1.ReadString());
				break;
			case 104u:
				IsOpened = p1.ReadBool();
				break;
			case 114u:
				ChapterIndexStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
