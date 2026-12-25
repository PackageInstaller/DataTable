using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftSectionInfo : IMessage<ConfigDataRiftSectionInfo>, IMessage, IEquatable<ConfigDataRiftSectionInfo>, IDeepCloneable<ConfigDataRiftSectionInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	public ConfigDataRiftLevelInfo RiftLevelInfo;

	public ConfigDataRiftChapterInfo ChapterInfo;

	private static readonly MessageParser<ConfigDataRiftSectionInfo> _parser = new MessageParser<ConfigDataRiftSectionInfo>(() => new ConfigDataRiftSectionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int SectionContentTypeFieldNumber = 4;

	private RiftSectionContentType SectionContentType_;

	public const int SectionBehavieTypeFieldNumber = 5;

	private RiftSectionBehavieType SectionBehavieType_;

	public const int RiftLevelIdFieldNumber = 6;

	private int RiftLevelId_;

	public const int DialogBeforeIdFieldNumber = 7;

	private int DialogBeforeId_;

	public const int DialogBeforeId2FieldNumber = 8;

	private int DialogBeforeId2_;

	public const int DialogAfterIdFieldNumber = 9;

	private int DialogAfterId_;

	public const int DialogIdFieldNumber = 10;

	private int DialogId_;

	public const int CutInVideoIdFieldNumber = 11;

	private int CutInVideoId_;

	public const int PreSectionIdFieldNumber = 12;

	private int PreSectionId_;

	public const int UnlockConditionsFieldNumber = 13;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(106u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditions_ = CommonFields.DefaultConditionInfos;

	public const int FirstPlayerExpRewardFieldNumber = 14;

	private int FirstPlayerExpReward_;

	public const int PlayerExpRewardFieldNumber = 15;

	private int PlayerExpReward_;

	public const int FirstRewardDropIdFieldNumber = 16;

	private int FirstRewardDropId_;

	public const int OperationalActivityDropIDFieldNumber = 17;

	private int OperationalActivityDropID_;

	public const int ImageFieldNumber = 18;

	private string Image_ = "";

	public const int SectionMapNameFieldNumber = 19;

	private string SectionMapName_ = "";

	public const int StrategyFieldNumber = 20;

	private string Strategy_ = "";

	public const int SortIdFieldNumber = 21;

	private int SortId_;

	public const int NameStrKeyFieldNumber = 22;

	private string NameStrKey_ = "";

	public const int NameNumStrKeyFieldNumber = 23;

	private string NameNumStrKey_ = "";

	public const int DescStrKeyFieldNumber = 24;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftSectionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftSectionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RiftSectionContentType SectionContentType
	{
		get
		{
			return SectionContentType_;
		}
		set
		{
			SectionContentType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RiftSectionBehavieType SectionBehavieType
	{
		get
		{
			return SectionBehavieType_;
		}
		set
		{
			SectionBehavieType_ = value;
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
	public int DialogBeforeId2
	{
		get
		{
			return DialogBeforeId2_;
		}
		set
		{
			DialogBeforeId2_ = value;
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
	public int DialogId
	{
		get
		{
			return DialogId_;
		}
		set
		{
			DialogId_ = value;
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
	public int FirstPlayerExpReward
	{
		get
		{
			return FirstPlayerExpReward_;
		}
		set
		{
			FirstPlayerExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExpReward
	{
		get
		{
			return PlayerExpReward_;
		}
		set
		{
			PlayerExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstRewardDropId
	{
		get
		{
			return FirstRewardDropId_;
		}
		set
		{
			FirstRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OperationalActivityDropID
	{
		get
		{
			return OperationalActivityDropID_;
		}
		set
		{
			OperationalActivityDropID_ = value;
		}
	}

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
	public string SectionMapName
	{
		get
		{
			return SectionMapName_;
		}
		set
		{
			SectionMapName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Strategy
	{
		get
		{
			return Strategy_;
		}
		set
		{
			Strategy_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SortId
	{
		get
		{
			return SortId_;
		}
		set
		{
			SortId_ = value;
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
	public string NameNumStrKey
	{
		get
		{
			return NameNumStrKey_;
		}
		set
		{
			NameNumStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string NameNum => ConfigDataUtils._0024Shb(NameNumStrKey);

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

	public bool IsSupportMercenary()
	{
		if (RiftLevelInfo == null)
		{
			return false;
		}
		return RiftLevelInfo.YongIds.Count > 0;
	}

	public IEnumerable<int> GetMercenaryIds()
	{
		if (RiftLevelInfo == null)
		{
			yield break;
		}
		foreach (int yongId in RiftLevelInfo.YongIds)
		{
			yield return yongId;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftSectionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftSectionInfo(ConfigDataRiftSectionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		SectionContentType_ = p1.SectionContentType_;
		SectionBehavieType_ = p1.SectionBehavieType_;
		RiftLevelId_ = p1.RiftLevelId_;
		DialogBeforeId_ = p1.DialogBeforeId_;
		DialogBeforeId2_ = p1.DialogBeforeId2_;
		DialogAfterId_ = p1.DialogAfterId_;
		DialogId_ = p1.DialogId_;
		CutInVideoId_ = p1.CutInVideoId_;
		PreSectionId_ = p1.PreSectionId_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		FirstPlayerExpReward_ = p1.FirstPlayerExpReward_;
		PlayerExpReward_ = p1.PlayerExpReward_;
		FirstRewardDropId_ = p1.FirstRewardDropId_;
		OperationalActivityDropID_ = p1.OperationalActivityDropID_;
		Image_ = p1.Image_;
		SectionMapName_ = p1.SectionMapName_;
		Strategy_ = p1.Strategy_;
		SortId_ = p1.SortId_;
		NameStrKey_ = p1.NameStrKey_;
		NameNumStrKey_ = p1.NameNumStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftSectionInfo Clone()
	{
		return new ConfigDataRiftSectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRiftSectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftSectionInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (SectionContentType != p1.SectionContentType)
		{
			return false;
		}
		if (SectionBehavieType != p1.SectionBehavieType)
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
		if (DialogBeforeId2 != p1.DialogBeforeId2)
		{
			return false;
		}
		if (DialogAfterId != p1.DialogAfterId)
		{
			return false;
		}
		if (DialogId != p1.DialogId)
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
		if (FirstPlayerExpReward != p1.FirstPlayerExpReward)
		{
			return false;
		}
		if (PlayerExpReward != p1.PlayerExpReward)
		{
			return false;
		}
		if (FirstRewardDropId != p1.FirstRewardDropId)
		{
			return false;
		}
		if (OperationalActivityDropID != p1.OperationalActivityDropID)
		{
			return false;
		}
		if (Image != p1.Image)
		{
			return false;
		}
		if (SectionMapName != p1.SectionMapName)
		{
			return false;
		}
		if (Strategy != p1.Strategy)
		{
			return false;
		}
		if (SortId != p1.SortId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (NameNumStrKey != p1.NameNumStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (SectionContentType != RiftSectionContentType.RiftSectionContentType_None)
		{
			num ^= SectionContentType.GetHashCode();
		}
		if (SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_None)
		{
			num ^= SectionBehavieType.GetHashCode();
		}
		if (RiftLevelId != 0)
		{
			num ^= RiftLevelId.GetHashCode();
		}
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		if (DialogBeforeId2 != 0)
		{
			num ^= DialogBeforeId2.GetHashCode();
		}
		if (DialogAfterId != 0)
		{
			num ^= DialogAfterId.GetHashCode();
		}
		if (DialogId != 0)
		{
			num ^= DialogId.GetHashCode();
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
		if (FirstPlayerExpReward != 0)
		{
			num ^= FirstPlayerExpReward.GetHashCode();
		}
		if (PlayerExpReward != 0)
		{
			num ^= PlayerExpReward.GetHashCode();
		}
		if (FirstRewardDropId != 0)
		{
			num ^= FirstRewardDropId.GetHashCode();
		}
		if (OperationalActivityDropID != 0)
		{
			num ^= OperationalActivityDropID.GetHashCode();
		}
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (SectionMapName.Length != 0)
		{
			num ^= SectionMapName.GetHashCode();
		}
		if (Strategy.Length != 0)
		{
			num ^= Strategy.GetHashCode();
		}
		if (SortId != 0)
		{
			num ^= SortId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (NameNumStrKey.Length != 0)
		{
			num ^= NameNumStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (SectionContentType != RiftSectionContentType.RiftSectionContentType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)SectionContentType);
		}
		if (SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)SectionBehavieType);
		}
		if (RiftLevelId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RiftLevelId);
		}
		if (DialogBeforeId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DialogBeforeId);
		}
		if (DialogBeforeId2 != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DialogBeforeId2);
		}
		if (DialogAfterId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(DialogAfterId);
		}
		if (DialogId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(DialogId);
		}
		if (CutInVideoId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(CutInVideoId);
		}
		if (PreSectionId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(PreSectionId);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		if (FirstPlayerExpReward != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(FirstPlayerExpReward);
		}
		if (PlayerExpReward != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(PlayerExpReward);
		}
		if (FirstRewardDropId != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(FirstRewardDropId);
		}
		if (OperationalActivityDropID != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(OperationalActivityDropID);
		}
		if (Image.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(Image);
		}
		if (SectionMapName.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(SectionMapName);
		}
		if (Strategy.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(Strategy);
		}
		if (SortId != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(SortId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(NameStrKey);
		}
		if (NameNumStrKey.Length != 0)
		{
			p1.WriteRawTag(186, 1);
			p1.WriteString(NameNumStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(194, 1);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (SectionContentType != RiftSectionContentType.RiftSectionContentType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SectionContentType);
		}
		if (SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SectionBehavieType);
		}
		if (RiftLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RiftLevelId);
		}
		if (DialogBeforeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		if (DialogBeforeId2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeId2);
		}
		if (DialogAfterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogAfterId);
		}
		if (DialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogId);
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
		if (FirstPlayerExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPlayerExpReward);
		}
		if (PlayerExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExpReward);
		}
		if (FirstRewardDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstRewardDropId);
		}
		if (OperationalActivityDropID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OperationalActivityDropID);
		}
		if (Image.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (SectionMapName.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SectionMapName);
		}
		if (Strategy.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Strategy);
		}
		if (SortId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SortId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (NameNumStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameNumStrKey);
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
	public void MergeFrom(ConfigDataRiftSectionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.SectionContentType != RiftSectionContentType.RiftSectionContentType_None)
		{
			SectionContentType = p1.SectionContentType;
		}
		if (p1.SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_None)
		{
			SectionBehavieType = p1.SectionBehavieType;
		}
		if (p1.RiftLevelId != 0)
		{
			RiftLevelId = p1.RiftLevelId;
		}
		if (p1.DialogBeforeId != 0)
		{
			DialogBeforeId = p1.DialogBeforeId;
		}
		if (p1.DialogBeforeId2 != 0)
		{
			DialogBeforeId2 = p1.DialogBeforeId2;
		}
		if (p1.DialogAfterId != 0)
		{
			DialogAfterId = p1.DialogAfterId;
		}
		if (p1.DialogId != 0)
		{
			DialogId = p1.DialogId;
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
		if (p1.FirstPlayerExpReward != 0)
		{
			FirstPlayerExpReward = p1.FirstPlayerExpReward;
		}
		if (p1.PlayerExpReward != 0)
		{
			PlayerExpReward = p1.PlayerExpReward;
		}
		if (p1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = p1.FirstRewardDropId;
		}
		if (p1.OperationalActivityDropID != 0)
		{
			OperationalActivityDropID = p1.OperationalActivityDropID;
		}
		if (p1.Image.Length != 0)
		{
			Image = p1.Image;
		}
		if (p1.SectionMapName.Length != 0)
		{
			SectionMapName = p1.SectionMapName;
		}
		if (p1.Strategy.Length != 0)
		{
			Strategy = p1.Strategy;
		}
		if (p1.SortId != 0)
		{
			SortId = p1.SortId;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.NameNumStrKey.Length != 0)
		{
			NameNumStrKey = p1.NameNumStrKey;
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
			case 24u:
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				SectionContentType_ = (RiftSectionContentType)p1.ReadEnum();
				break;
			case 40u:
				SectionBehavieType_ = (RiftSectionBehavieType)p1.ReadEnum();
				break;
			case 48u:
				RiftLevelId = p1.ReadInt32();
				break;
			case 56u:
				DialogBeforeId = p1.ReadInt32();
				break;
			case 64u:
				DialogBeforeId2 = p1.ReadInt32();
				break;
			case 72u:
				DialogAfterId = p1.ReadInt32();
				break;
			case 80u:
				DialogId = p1.ReadInt32();
				break;
			case 88u:
				CutInVideoId = p1.ReadInt32();
				break;
			case 96u:
				PreSectionId = p1.ReadInt32();
				break;
			case 106u:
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
			case 112u:
				FirstPlayerExpReward = p1.ReadInt32();
				break;
			case 120u:
				PlayerExpReward = p1.ReadInt32();
				break;
			case 128u:
				FirstRewardDropId = p1.ReadInt32();
				break;
			case 136u:
				OperationalActivityDropID = p1.ReadInt32();
				break;
			case 146u:
				Image = string.Intern(p1.ReadString());
				break;
			case 154u:
				SectionMapName = string.Intern(p1.ReadString());
				break;
			case 162u:
				Strategy = string.Intern(p1.ReadString());
				break;
			case 168u:
				SortId = p1.ReadInt32();
				break;
			case 178u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 186u:
				NameNumStrKey = string.Intern(p1.ReadString());
				break;
			case 194u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
