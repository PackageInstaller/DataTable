using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWayPointChapterInfo : IMessage<ConfigDataWayPointChapterInfo>, IMessage, IEquatable<ConfigDataWayPointChapterInfo>, IDeepCloneable<ConfigDataWayPointChapterInfo>
{
	public List<ConfigDataWayPointEventInfo> Events = new List<ConfigDataWayPointEventInfo>();

	public HashSet<ConfigDataWayPointInfo> WayPoints = new HashSet<ConfigDataWayPointInfo>();

	private static readonly MessageParser<ConfigDataWayPointChapterInfo> _parser = new MessageParser<ConfigDataWayPointChapterInfo>(() => new ConfigDataWayPointChapterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NextFieldNumber = 3;

	private int Next_;

	public const int StartEventIdFieldNumber = 4;

	private int StartEventId_;

	public const int EndEventiIdFieldNumber = 5;

	private int EndEventiId_;

	public const int KeyEventIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_KeyEventIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> KeyEventIds_ = CommonFields.DefaultInts;

	public const int OpenConditionFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_OpenCondition_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> OpenCondition_ = CommonFields.DefaultConditionInfos;

	public const int CompleteConditionFieldNumber = 8;

	private static readonly FieldCodec<ConditionInfo> _repeated_CompleteCondition_codec = FieldCodec.ForMessage(66u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> CompleteCondition_ = CommonFields.DefaultConditionInfos;

	public const int RewardFieldNumber = 9;

	private int Reward_;

	public const int WorldMapIDFieldNumber = 10;

	private int WorldMapID_;

	public const int BackgroundMusicFieldNumber = 11;

	private string BackgroundMusic_ = "";

	public const int RegionResFieldNumber = 12;

	private string RegionRes_ = "";

	public const int ChapterIcon1FieldNumber = 13;

	private string ChapterIcon1_ = "";

	public const int ChapterIcon2FieldNumber = 14;

	private string ChapterIcon2_ = "";

	public const int ChapterIcon3FieldNumber = 15;

	private string ChapterIcon3_ = "";

	public const int ChapterIcon4FieldNumber = 16;

	private string ChapterIcon4_ = "";

	public const int LookAtWayPointFieldNumber = 17;

	private int LookAtWayPoint_;

	public const int IsHideInCampDiaryFieldNumber = 18;

	private bool IsHideInCampDiary_;

	public const int NameStrKeyFieldNumber = 19;

	private string NameStrKey_ = "";

	public const int ChapterIndexStrKeyFieldNumber = 20;

	private string ChapterIndexStrKey_ = "";

	public const int DescStrKeyFieldNumber = 21;

	private string DescStrKey_ = "";

	public const int DetailDescStrKeyFieldNumber = 22;

	private string DetailDescStrKey_ = "";

	public const int EndDescStrKeyFieldNumber = 23;

	private string EndDescStrKey_ = "";

	public const int PeotryStrKeyFieldNumber = 24;

	private string PeotryStrKey_ = "";

	public ConfigDataWayPointChapterInfo PreChapter { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWayPointChapterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWayPointChapterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Next
	{
		get
		{
			return Next_;
		}
		set
		{
			Next_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartEventId
	{
		get
		{
			return StartEventId_;
		}
		set
		{
			StartEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndEventiId
	{
		get
		{
			return EndEventiId_;
		}
		set
		{
			EndEventiId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> KeyEventIds => KeyEventIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> OpenCondition => OpenCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> CompleteCondition => CompleteCondition_;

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
	public int WorldMapID
	{
		get
		{
			return WorldMapID_;
		}
		set
		{
			WorldMapID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BackgroundMusic
	{
		get
		{
			return BackgroundMusic_;
		}
		set
		{
			BackgroundMusic_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RegionRes
	{
		get
		{
			return RegionRes_;
		}
		set
		{
			RegionRes_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ChapterIcon1
	{
		get
		{
			return ChapterIcon1_;
		}
		set
		{
			ChapterIcon1_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ChapterIcon2
	{
		get
		{
			return ChapterIcon2_;
		}
		set
		{
			ChapterIcon2_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ChapterIcon3
	{
		get
		{
			return ChapterIcon3_;
		}
		set
		{
			ChapterIcon3_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ChapterIcon4
	{
		get
		{
			return ChapterIcon4_;
		}
		set
		{
			ChapterIcon4_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int LookAtWayPoint
	{
		get
		{
			return LookAtWayPoint_;
		}
		set
		{
			LookAtWayPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsHideInCampDiary
	{
		get
		{
			return IsHideInCampDiary_;
		}
		set
		{
			IsHideInCampDiary_ = value;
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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public string DetailDescStrKey
	{
		get
		{
			return DetailDescStrKey_;
		}
		set
		{
			DetailDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DetailDesc => ConfigDataUtils._0024Shb(DetailDescStrKey);

	[DebuggerNonUserCode]
	public string EndDescStrKey
	{
		get
		{
			return EndDescStrKey_;
		}
		set
		{
			EndDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EndDesc => ConfigDataUtils._0024Shb(EndDescStrKey);

	[DebuggerNonUserCode]
	public string PeotryStrKey
	{
		get
		{
			return PeotryStrKey_;
		}
		set
		{
			PeotryStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Peotry => ConfigDataUtils._0024Shb(PeotryStrKey);

	public bool IsContainWayPoint(int p1)
	{
		return WayPoints.Any((ConfigDataWayPointInfo configDataWayPointInfo) => configDataWayPointInfo.ID == p1);
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointChapterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointChapterInfo(ConfigDataWayPointChapterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Next_ = p1.Next_;
		StartEventId_ = p1.StartEventId_;
		EndEventiId_ = p1.EndEventiId_;
		KeyEventIds_ = p1.KeyEventIds_.Clone();
		OpenCondition_ = p1.OpenCondition_.Clone();
		CompleteCondition_ = p1.CompleteCondition_.Clone();
		Reward_ = p1.Reward_;
		WorldMapID_ = p1.WorldMapID_;
		BackgroundMusic_ = p1.BackgroundMusic_;
		RegionRes_ = p1.RegionRes_;
		ChapterIcon1_ = p1.ChapterIcon1_;
		ChapterIcon2_ = p1.ChapterIcon2_;
		ChapterIcon3_ = p1.ChapterIcon3_;
		ChapterIcon4_ = p1.ChapterIcon4_;
		LookAtWayPoint_ = p1.LookAtWayPoint_;
		IsHideInCampDiary_ = p1.IsHideInCampDiary_;
		NameStrKey_ = p1.NameStrKey_;
		ChapterIndexStrKey_ = p1.ChapterIndexStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		DetailDescStrKey_ = p1.DetailDescStrKey_;
		EndDescStrKey_ = p1.EndDescStrKey_;
		PeotryStrKey_ = p1.PeotryStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointChapterInfo Clone()
	{
		return new ConfigDataWayPointChapterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWayPointChapterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWayPointChapterInfo p1)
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
		if (Next != p1.Next)
		{
			return false;
		}
		if (StartEventId != p1.StartEventId)
		{
			return false;
		}
		if (EndEventiId != p1.EndEventiId)
		{
			return false;
		}
		if (!KeyEventIds_.Equals(p1.KeyEventIds_))
		{
			return false;
		}
		if (!OpenCondition_.Equals(p1.OpenCondition_))
		{
			return false;
		}
		if (!CompleteCondition_.Equals(p1.CompleteCondition_))
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (WorldMapID != p1.WorldMapID)
		{
			return false;
		}
		if (BackgroundMusic != p1.BackgroundMusic)
		{
			return false;
		}
		if (RegionRes != p1.RegionRes)
		{
			return false;
		}
		if (ChapterIcon1 != p1.ChapterIcon1)
		{
			return false;
		}
		if (ChapterIcon2 != p1.ChapterIcon2)
		{
			return false;
		}
		if (ChapterIcon3 != p1.ChapterIcon3)
		{
			return false;
		}
		if (ChapterIcon4 != p1.ChapterIcon4)
		{
			return false;
		}
		if (LookAtWayPoint != p1.LookAtWayPoint)
		{
			return false;
		}
		if (IsHideInCampDiary != p1.IsHideInCampDiary)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (ChapterIndexStrKey != p1.ChapterIndexStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (DetailDescStrKey != p1.DetailDescStrKey)
		{
			return false;
		}
		if (EndDescStrKey != p1.EndDescStrKey)
		{
			return false;
		}
		if (PeotryStrKey != p1.PeotryStrKey)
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
		if (Next != 0)
		{
			num ^= Next.GetHashCode();
		}
		if (StartEventId != 0)
		{
			num ^= StartEventId.GetHashCode();
		}
		if (EndEventiId != 0)
		{
			num ^= EndEventiId.GetHashCode();
		}
		num ^= KeyEventIds_.GetHashCode();
		num ^= OpenCondition_.GetHashCode();
		num ^= CompleteCondition_.GetHashCode();
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (WorldMapID != 0)
		{
			num ^= WorldMapID.GetHashCode();
		}
		if (BackgroundMusic.Length != 0)
		{
			num ^= BackgroundMusic.GetHashCode();
		}
		if (RegionRes.Length != 0)
		{
			num ^= RegionRes.GetHashCode();
		}
		if (ChapterIcon1.Length != 0)
		{
			num ^= ChapterIcon1.GetHashCode();
		}
		if (ChapterIcon2.Length != 0)
		{
			num ^= ChapterIcon2.GetHashCode();
		}
		if (ChapterIcon3.Length != 0)
		{
			num ^= ChapterIcon3.GetHashCode();
		}
		if (ChapterIcon4.Length != 0)
		{
			num ^= ChapterIcon4.GetHashCode();
		}
		if (LookAtWayPoint != 0)
		{
			num ^= LookAtWayPoint.GetHashCode();
		}
		if (IsHideInCampDiary)
		{
			num ^= IsHideInCampDiary.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (ChapterIndexStrKey.Length != 0)
		{
			num ^= ChapterIndexStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (DetailDescStrKey.Length != 0)
		{
			num ^= DetailDescStrKey.GetHashCode();
		}
		if (EndDescStrKey.Length != 0)
		{
			num ^= EndDescStrKey.GetHashCode();
		}
		if (PeotryStrKey.Length != 0)
		{
			num ^= PeotryStrKey.GetHashCode();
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
		if (Next != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Next);
		}
		if (StartEventId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StartEventId);
		}
		if (EndEventiId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EndEventiId);
		}
		KeyEventIds_.WriteTo(p1, _repeated_KeyEventIds_codec);
		OpenCondition_.WriteTo(p1, _repeated_OpenCondition_codec);
		CompleteCondition_.WriteTo(p1, _repeated_CompleteCondition_codec);
		if (Reward != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Reward);
		}
		if (WorldMapID != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(WorldMapID);
		}
		if (BackgroundMusic.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(BackgroundMusic);
		}
		if (RegionRes.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(RegionRes);
		}
		if (ChapterIcon1.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(ChapterIcon1);
		}
		if (ChapterIcon2.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(ChapterIcon2);
		}
		if (ChapterIcon3.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(ChapterIcon3);
		}
		if (ChapterIcon4.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(ChapterIcon4);
		}
		if (LookAtWayPoint != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(LookAtWayPoint);
		}
		if (IsHideInCampDiary)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteBool(IsHideInCampDiary);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(NameStrKey);
		}
		if (ChapterIndexStrKey.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(ChapterIndexStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteString(DescStrKey);
		}
		if (DetailDescStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(DetailDescStrKey);
		}
		if (EndDescStrKey.Length != 0)
		{
			p1.WriteRawTag(186, 1);
			p1.WriteString(EndDescStrKey);
		}
		if (PeotryStrKey.Length != 0)
		{
			p1.WriteRawTag(194, 1);
			p1.WriteString(PeotryStrKey);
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
		if (Next != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Next);
		}
		if (StartEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartEventId);
		}
		if (EndEventiId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndEventiId);
		}
		num += KeyEventIds_.CalculateSize(_repeated_KeyEventIds_codec);
		num += OpenCondition_.CalculateSize(_repeated_OpenCondition_codec);
		num += CompleteCondition_.CalculateSize(_repeated_CompleteCondition_codec);
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (WorldMapID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldMapID);
		}
		if (BackgroundMusic.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BackgroundMusic);
		}
		if (RegionRes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RegionRes);
		}
		if (ChapterIcon1.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChapterIcon1);
		}
		if (ChapterIcon2.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChapterIcon2);
		}
		if (ChapterIcon3.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChapterIcon3);
		}
		if (ChapterIcon4.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ChapterIcon4);
		}
		if (LookAtWayPoint != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LookAtWayPoint);
		}
		if (IsHideInCampDiary)
		{
			num += 3;
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (ChapterIndexStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ChapterIndexStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (DetailDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DetailDescStrKey);
		}
		if (EndDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EndDescStrKey);
		}
		if (PeotryStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PeotryStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWayPointChapterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Next != 0)
		{
			Next = p1.Next;
		}
		if (p1.StartEventId != 0)
		{
			StartEventId = p1.StartEventId;
		}
		if (p1.EndEventiId != 0)
		{
			EndEventiId = p1.EndEventiId;
		}
		if (KeyEventIds_ == CommonFields.DefaultInts)
		{
			KeyEventIds_ = CommonFields.TempInts;
			KeyEventIds_.Add(p1.KeyEventIds_);
			if (KeyEventIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				KeyEventIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			KeyEventIds_.Add(p1.KeyEventIds_);
		}
		if (OpenCondition_ == CommonFields.DefaultConditionInfos)
		{
			OpenCondition_ = CommonFields.TempConditionInfos;
			OpenCondition_.Add(p1.OpenCondition_);
			if (OpenCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				OpenCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			OpenCondition_.Add(p1.OpenCondition_);
		}
		if (CompleteCondition_ == CommonFields.DefaultConditionInfos)
		{
			CompleteCondition_ = CommonFields.TempConditionInfos;
			CompleteCondition_.Add(p1.CompleteCondition_);
			if (CompleteCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				CompleteCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			CompleteCondition_.Add(p1.CompleteCondition_);
		}
		if (p1.Reward != 0)
		{
			Reward = p1.Reward;
		}
		if (p1.WorldMapID != 0)
		{
			WorldMapID = p1.WorldMapID;
		}
		if (p1.BackgroundMusic.Length != 0)
		{
			BackgroundMusic = p1.BackgroundMusic;
		}
		if (p1.RegionRes.Length != 0)
		{
			RegionRes = p1.RegionRes;
		}
		if (p1.ChapterIcon1.Length != 0)
		{
			ChapterIcon1 = p1.ChapterIcon1;
		}
		if (p1.ChapterIcon2.Length != 0)
		{
			ChapterIcon2 = p1.ChapterIcon2;
		}
		if (p1.ChapterIcon3.Length != 0)
		{
			ChapterIcon3 = p1.ChapterIcon3;
		}
		if (p1.ChapterIcon4.Length != 0)
		{
			ChapterIcon4 = p1.ChapterIcon4;
		}
		if (p1.LookAtWayPoint != 0)
		{
			LookAtWayPoint = p1.LookAtWayPoint;
		}
		if (p1.IsHideInCampDiary)
		{
			IsHideInCampDiary = p1.IsHideInCampDiary;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.ChapterIndexStrKey.Length != 0)
		{
			ChapterIndexStrKey = p1.ChapterIndexStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.DetailDescStrKey.Length != 0)
		{
			DetailDescStrKey = p1.DetailDescStrKey;
		}
		if (p1.EndDescStrKey.Length != 0)
		{
			EndDescStrKey = p1.EndDescStrKey;
		}
		if (p1.PeotryStrKey.Length != 0)
		{
			PeotryStrKey = p1.PeotryStrKey;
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
				Next = p1.ReadInt32();
				break;
			case 32u:
				StartEventId = p1.ReadInt32();
				break;
			case 40u:
				EndEventiId = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (KeyEventIds_ == CommonFields.DefaultInts)
				{
					KeyEventIds_ = CommonFields.TempInts;
					KeyEventIds_.AddEntriesFrom(p1, _repeated_KeyEventIds_codec);
					if (KeyEventIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						KeyEventIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					KeyEventIds_.AddEntriesFrom(p1, _repeated_KeyEventIds_codec);
				}
				break;
			case 58u:
				if (OpenCondition_ == CommonFields.DefaultConditionInfos)
				{
					OpenCondition_ = CommonFields.TempConditionInfos;
					OpenCondition_.AddEntriesFrom(p1, _repeated_OpenCondition_codec);
					if (OpenCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						OpenCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					OpenCondition_.AddEntriesFrom(p1, _repeated_OpenCondition_codec);
				}
				break;
			case 66u:
				if (CompleteCondition_ == CommonFields.DefaultConditionInfos)
				{
					CompleteCondition_ = CommonFields.TempConditionInfos;
					CompleteCondition_.AddEntriesFrom(p1, _repeated_CompleteCondition_codec);
					if (CompleteCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						CompleteCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					CompleteCondition_.AddEntriesFrom(p1, _repeated_CompleteCondition_codec);
				}
				break;
			case 72u:
				Reward = p1.ReadInt32();
				break;
			case 80u:
				WorldMapID = p1.ReadInt32();
				break;
			case 90u:
				BackgroundMusic = string.Intern(p1.ReadString());
				break;
			case 98u:
				RegionRes = string.Intern(p1.ReadString());
				break;
			case 106u:
				ChapterIcon1 = string.Intern(p1.ReadString());
				break;
			case 114u:
				ChapterIcon2 = string.Intern(p1.ReadString());
				break;
			case 122u:
				ChapterIcon3 = string.Intern(p1.ReadString());
				break;
			case 130u:
				ChapterIcon4 = string.Intern(p1.ReadString());
				break;
			case 136u:
				LookAtWayPoint = p1.ReadInt32();
				break;
			case 144u:
				IsHideInCampDiary = p1.ReadBool();
				break;
			case 154u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 162u:
				ChapterIndexStrKey = string.Intern(p1.ReadString());
				break;
			case 170u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 178u:
				DetailDescStrKey = string.Intern(p1.ReadString());
				break;
			case 186u:
				EndDescStrKey = string.Intern(p1.ReadString());
				break;
			case 194u:
				PeotryStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
