using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateEventInfo : IMessage<ConfigDataTearlessGateEventInfo>, IMessage, IEquatable<ConfigDataTearlessGateEventInfo>, IDeepCloneable<ConfigDataTearlessGateEventInfo>
{
	public List<ArrangeInfo> ExtraArrangeInfoList = new List<ArrangeInfo>();

	private static readonly MessageParser<ConfigDataTearlessGateEventInfo> _parser = new MessageParser<ConfigDataTearlessGateEventInfo>(() => new ConfigDataTearlessGateEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int EventTypeFieldNumber = 4;

	private TearlessGateEventType EventType_;

	public const int Param1FieldNumber = 5;

	private int Param1_;

	public const int Param2FieldNumber = 6;

	private int Param2_;

	public const int Param3FieldNumber = 7;

	private int Param3_;

	public const int SourceTypeFieldNumber = 8;

	private TearlessGateEventSourceType SourceType_;

	public const int IsAutoCompleteFieldNumber = 9;

	private bool IsAutoComplete_;

	public const int NextEventIdFieldNumber = 10;

	private int NextEventId_;

	public const int ArrangeInfoListFieldNumber = 11;

	private static readonly FieldCodec<ArrangeInfo> _repeated_ArrangeInfoList_codec = FieldCodec.ForMessage(90u, ArrangeInfo.Parser);

	private RepeatedField<ArrangeInfo> ArrangeInfoList_ = CommonFields.DefaultArrangeInfos;

	public const int PlaceCondInfoListFieldNumber = 12;

	private static readonly FieldCodec<TearlessGateCondInfo> _repeated_PlaceCondInfoList_codec = FieldCodec.ForMessage(98u, TearlessGateCondInfo.Parser);

	private RepeatedField<TearlessGateCondInfo> PlaceCondInfoList_ = CommonFields.DefaultTearlessGateCondInfos;

	public const int CompleteCondInfoListFieldNumber = 13;

	private static readonly FieldCodec<TearlessGateCondInfo> _repeated_CompleteCondInfoList_codec = FieldCodec.ForMessage(106u, TearlessGateCondInfo.Parser);

	private RepeatedField<TearlessGateCondInfo> CompleteCondInfoList_ = CommonFields.DefaultTearlessGateCondInfos;

	public const int PreDialogIdFieldNumber = 14;

	private int PreDialogId_;

	public const int PostDialogIdFieldNumber = 15;

	private int PostDialogId_;

	public const int IsDefaultRevealFieldNumber = 16;

	private bool IsDefaultReveal_;

	public const int EventIconFieldNumber = 17;

	private string EventIcon_ = "";

	public const int EventImageFieldNumber = 18;

	private string EventImage_ = "";

	public const int EventStateFieldNumber = 19;

	private string EventState_ = "";

	public const int EventIconScaleFieldNumber = 20;

	private int EventIconScale_;

	public const int IsKeyMonsterFieldNumber = 21;

	private bool IsKeyMonster_;

	public const int CondTipStrKeyFieldNumber = 22;

	private string CondTipStrKey_ = "";

	public ConfigDataTearlessGateDestinationEventInfo DestinationEventInfo { get; set; }

	public ConfigDataTearlessGateChooseEventInfo ChooseEventInfo { get; set; }

	public ConfigDataTearlessGateBattleEventInfo BattleEventInfo { get; set; }

	public ConfigDataTearlessGateChainEventInfo ChainEventInfo { get; set; }

	public ConfigDataTearlessGateChangeItemRarityPoolInfo ChangeItemRarityPoolInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TearlessGateEventType EventType
	{
		get
		{
			return EventType_;
		}
		set
		{
			EventType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param3
	{
		get
		{
			return Param3_;
		}
		set
		{
			Param3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TearlessGateEventSourceType SourceType
	{
		get
		{
			return SourceType_;
		}
		set
		{
			SourceType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAutoComplete
	{
		get
		{
			return IsAutoComplete_;
		}
		set
		{
			IsAutoComplete_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NextEventId
	{
		get
		{
			return NextEventId_;
		}
		set
		{
			NextEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ArrangeInfo> ArrangeInfoList => ArrangeInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<TearlessGateCondInfo> PlaceCondInfoList => PlaceCondInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<TearlessGateCondInfo> CompleteCondInfoList => CompleteCondInfoList_;

	[DebuggerNonUserCode]
	public int PreDialogId
	{
		get
		{
			return PreDialogId_;
		}
		set
		{
			PreDialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PostDialogId
	{
		get
		{
			return PostDialogId_;
		}
		set
		{
			PostDialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsDefaultReveal
	{
		get
		{
			return IsDefaultReveal_;
		}
		set
		{
			IsDefaultReveal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EventIcon
	{
		get
		{
			return EventIcon_;
		}
		set
		{
			EventIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EventImage
	{
		get
		{
			return EventImage_;
		}
		set
		{
			EventImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EventState
	{
		get
		{
			return EventState_;
		}
		set
		{
			EventState_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EventIconScale
	{
		get
		{
			return EventIconScale_;
		}
		set
		{
			EventIconScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsKeyMonster
	{
		get
		{
			return IsKeyMonster_;
		}
		set
		{
			IsKeyMonster_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string CondTipStrKey
	{
		get
		{
			return CondTipStrKey_;
		}
		set
		{
			CondTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CondTip => ConfigDataUtils._0024Shb(CondTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateEventInfo(ConfigDataTearlessGateEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		EventType_ = p1.EventType_;
		Param1_ = p1.Param1_;
		Param2_ = p1.Param2_;
		Param3_ = p1.Param3_;
		SourceType_ = p1.SourceType_;
		IsAutoComplete_ = p1.IsAutoComplete_;
		NextEventId_ = p1.NextEventId_;
		ArrangeInfoList_ = p1.ArrangeInfoList_.Clone();
		PlaceCondInfoList_ = p1.PlaceCondInfoList_.Clone();
		CompleteCondInfoList_ = p1.CompleteCondInfoList_.Clone();
		PreDialogId_ = p1.PreDialogId_;
		PostDialogId_ = p1.PostDialogId_;
		IsDefaultReveal_ = p1.IsDefaultReveal_;
		EventIcon_ = p1.EventIcon_;
		EventImage_ = p1.EventImage_;
		EventState_ = p1.EventState_;
		EventIconScale_ = p1.EventIconScale_;
		IsKeyMonster_ = p1.IsKeyMonster_;
		CondTipStrKey_ = p1.CondTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateEventInfo Clone()
	{
		return new ConfigDataTearlessGateEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateEventInfo p1)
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
		if (EventType != p1.EventType)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (Param2 != p1.Param2)
		{
			return false;
		}
		if (Param3 != p1.Param3)
		{
			return false;
		}
		if (SourceType != p1.SourceType)
		{
			return false;
		}
		if (IsAutoComplete != p1.IsAutoComplete)
		{
			return false;
		}
		if (NextEventId != p1.NextEventId)
		{
			return false;
		}
		if (!ArrangeInfoList_.Equals(p1.ArrangeInfoList_))
		{
			return false;
		}
		if (!PlaceCondInfoList_.Equals(p1.PlaceCondInfoList_))
		{
			return false;
		}
		if (!CompleteCondInfoList_.Equals(p1.CompleteCondInfoList_))
		{
			return false;
		}
		if (PreDialogId != p1.PreDialogId)
		{
			return false;
		}
		if (PostDialogId != p1.PostDialogId)
		{
			return false;
		}
		if (IsDefaultReveal != p1.IsDefaultReveal)
		{
			return false;
		}
		if (EventIcon != p1.EventIcon)
		{
			return false;
		}
		if (EventImage != p1.EventImage)
		{
			return false;
		}
		if (EventState != p1.EventState)
		{
			return false;
		}
		if (EventIconScale != p1.EventIconScale)
		{
			return false;
		}
		if (IsKeyMonster != p1.IsKeyMonster)
		{
			return false;
		}
		if (CondTipStrKey != p1.CondTipStrKey)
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
		if (EventType != TearlessGateEventType.TearlessGateEventType_Invalid)
		{
			num ^= EventType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2 != 0)
		{
			num ^= Param2.GetHashCode();
		}
		if (Param3 != 0)
		{
			num ^= Param3.GetHashCode();
		}
		if (SourceType != TearlessGateEventSourceType.TearlessGateEventSourceType_None)
		{
			num ^= SourceType.GetHashCode();
		}
		if (IsAutoComplete)
		{
			num ^= IsAutoComplete.GetHashCode();
		}
		if (NextEventId != 0)
		{
			num ^= NextEventId.GetHashCode();
		}
		num ^= ArrangeInfoList_.GetHashCode();
		num ^= PlaceCondInfoList_.GetHashCode();
		num ^= CompleteCondInfoList_.GetHashCode();
		if (PreDialogId != 0)
		{
			num ^= PreDialogId.GetHashCode();
		}
		if (PostDialogId != 0)
		{
			num ^= PostDialogId.GetHashCode();
		}
		if (IsDefaultReveal)
		{
			num ^= IsDefaultReveal.GetHashCode();
		}
		if (EventIcon.Length != 0)
		{
			num ^= EventIcon.GetHashCode();
		}
		if (EventImage.Length != 0)
		{
			num ^= EventImage.GetHashCode();
		}
		if (EventState.Length != 0)
		{
			num ^= EventState.GetHashCode();
		}
		if (EventIconScale != 0)
		{
			num ^= EventIconScale.GetHashCode();
		}
		if (IsKeyMonster)
		{
			num ^= IsKeyMonster.GetHashCode();
		}
		if (CondTipStrKey.Length != 0)
		{
			num ^= CondTipStrKey.GetHashCode();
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
		if (EventType != TearlessGateEventType.TearlessGateEventType_Invalid)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)EventType);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Param2);
		}
		if (Param3 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Param3);
		}
		if (SourceType != TearlessGateEventSourceType.TearlessGateEventSourceType_None)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)SourceType);
		}
		if (IsAutoComplete)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(IsAutoComplete);
		}
		if (NextEventId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(NextEventId);
		}
		ArrangeInfoList_.WriteTo(p1, _repeated_ArrangeInfoList_codec);
		PlaceCondInfoList_.WriteTo(p1, _repeated_PlaceCondInfoList_codec);
		CompleteCondInfoList_.WriteTo(p1, _repeated_CompleteCondInfoList_codec);
		if (PreDialogId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(PreDialogId);
		}
		if (PostDialogId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(PostDialogId);
		}
		if (IsDefaultReveal)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteBool(IsDefaultReveal);
		}
		if (EventIcon.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(EventIcon);
		}
		if (EventImage.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(EventImage);
		}
		if (EventState.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(EventState);
		}
		if (EventIconScale != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(EventIconScale);
		}
		if (IsKeyMonster)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteBool(IsKeyMonster);
		}
		if (CondTipStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(CondTipStrKey);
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
		if (EventType != TearlessGateEventType.TearlessGateEventType_Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (Param2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param2);
		}
		if (Param3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param3);
		}
		if (SourceType != TearlessGateEventSourceType.TearlessGateEventSourceType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SourceType);
		}
		if (IsAutoComplete)
		{
			num += 2;
		}
		if (NextEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextEventId);
		}
		num += ArrangeInfoList_.CalculateSize(_repeated_ArrangeInfoList_codec);
		num += PlaceCondInfoList_.CalculateSize(_repeated_PlaceCondInfoList_codec);
		num += CompleteCondInfoList_.CalculateSize(_repeated_CompleteCondInfoList_codec);
		if (PreDialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreDialogId);
		}
		if (PostDialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PostDialogId);
		}
		if (IsDefaultReveal)
		{
			num += 3;
		}
		if (EventIcon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EventIcon);
		}
		if (EventImage.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EventImage);
		}
		if (EventState.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EventState);
		}
		if (EventIconScale != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EventIconScale);
		}
		if (IsKeyMonster)
		{
			num += 3;
		}
		if (CondTipStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CondTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateEventInfo p1)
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
		if (p1.EventType != TearlessGateEventType.TearlessGateEventType_Invalid)
		{
			EventType = p1.EventType;
		}
		if (p1.Param1 != 0)
		{
			Param1 = p1.Param1;
		}
		if (p1.Param2 != 0)
		{
			Param2 = p1.Param2;
		}
		if (p1.Param3 != 0)
		{
			Param3 = p1.Param3;
		}
		if (p1.SourceType != TearlessGateEventSourceType.TearlessGateEventSourceType_None)
		{
			SourceType = p1.SourceType;
		}
		if (p1.IsAutoComplete)
		{
			IsAutoComplete = p1.IsAutoComplete;
		}
		if (p1.NextEventId != 0)
		{
			NextEventId = p1.NextEventId;
		}
		if (ArrangeInfoList_ == CommonFields.DefaultArrangeInfos)
		{
			ArrangeInfoList_ = CommonFields.TempArrangeInfos;
			ArrangeInfoList_.Add(p1.ArrangeInfoList_);
			if (ArrangeInfoList_.Count != 0)
			{
				CommonFields.TempArrangeInfos = new RepeatedField<ArrangeInfo>();
			}
			else
			{
				ArrangeInfoList_ = CommonFields.DefaultArrangeInfos;
			}
		}
		else
		{
			ArrangeInfoList_.Add(p1.ArrangeInfoList_);
		}
		if (PlaceCondInfoList_ == CommonFields.DefaultTearlessGateCondInfos)
		{
			PlaceCondInfoList_ = CommonFields.TempTearlessGateCondInfos;
			PlaceCondInfoList_.Add(p1.PlaceCondInfoList_);
			if (PlaceCondInfoList_.Count != 0)
			{
				CommonFields.TempTearlessGateCondInfos = new RepeatedField<TearlessGateCondInfo>();
			}
			else
			{
				PlaceCondInfoList_ = CommonFields.DefaultTearlessGateCondInfos;
			}
		}
		else
		{
			PlaceCondInfoList_.Add(p1.PlaceCondInfoList_);
		}
		if (CompleteCondInfoList_ == CommonFields.DefaultTearlessGateCondInfos)
		{
			CompleteCondInfoList_ = CommonFields.TempTearlessGateCondInfos;
			CompleteCondInfoList_.Add(p1.CompleteCondInfoList_);
			if (CompleteCondInfoList_.Count != 0)
			{
				CommonFields.TempTearlessGateCondInfos = new RepeatedField<TearlessGateCondInfo>();
			}
			else
			{
				CompleteCondInfoList_ = CommonFields.DefaultTearlessGateCondInfos;
			}
		}
		else
		{
			CompleteCondInfoList_.Add(p1.CompleteCondInfoList_);
		}
		if (p1.PreDialogId != 0)
		{
			PreDialogId = p1.PreDialogId;
		}
		if (p1.PostDialogId != 0)
		{
			PostDialogId = p1.PostDialogId;
		}
		if (p1.IsDefaultReveal)
		{
			IsDefaultReveal = p1.IsDefaultReveal;
		}
		if (p1.EventIcon.Length != 0)
		{
			EventIcon = p1.EventIcon;
		}
		if (p1.EventImage.Length != 0)
		{
			EventImage = p1.EventImage;
		}
		if (p1.EventState.Length != 0)
		{
			EventState = p1.EventState;
		}
		if (p1.EventIconScale != 0)
		{
			EventIconScale = p1.EventIconScale;
		}
		if (p1.IsKeyMonster)
		{
			IsKeyMonster = p1.IsKeyMonster;
		}
		if (p1.CondTipStrKey.Length != 0)
		{
			CondTipStrKey = p1.CondTipStrKey;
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
				EventType_ = (TearlessGateEventType)p1.ReadEnum();
				break;
			case 40u:
				Param1 = p1.ReadInt32();
				break;
			case 48u:
				Param2 = p1.ReadInt32();
				break;
			case 56u:
				Param3 = p1.ReadInt32();
				break;
			case 64u:
				SourceType_ = (TearlessGateEventSourceType)p1.ReadEnum();
				break;
			case 72u:
				IsAutoComplete = p1.ReadBool();
				break;
			case 80u:
				NextEventId = p1.ReadInt32();
				break;
			case 90u:
				if (ArrangeInfoList_ == CommonFields.DefaultArrangeInfos)
				{
					ArrangeInfoList_ = CommonFields.TempArrangeInfos;
					ArrangeInfoList_.AddEntriesFrom(p1, _repeated_ArrangeInfoList_codec);
					if (ArrangeInfoList_.Count != 0)
					{
						CommonFields.TempArrangeInfos = new RepeatedField<ArrangeInfo>();
					}
					else
					{
						ArrangeInfoList_ = CommonFields.DefaultArrangeInfos;
					}
				}
				else
				{
					ArrangeInfoList_.AddEntriesFrom(p1, _repeated_ArrangeInfoList_codec);
				}
				break;
			case 98u:
				if (PlaceCondInfoList_ == CommonFields.DefaultTearlessGateCondInfos)
				{
					PlaceCondInfoList_ = CommonFields.TempTearlessGateCondInfos;
					PlaceCondInfoList_.AddEntriesFrom(p1, _repeated_PlaceCondInfoList_codec);
					if (PlaceCondInfoList_.Count != 0)
					{
						CommonFields.TempTearlessGateCondInfos = new RepeatedField<TearlessGateCondInfo>();
					}
					else
					{
						PlaceCondInfoList_ = CommonFields.DefaultTearlessGateCondInfos;
					}
				}
				else
				{
					PlaceCondInfoList_.AddEntriesFrom(p1, _repeated_PlaceCondInfoList_codec);
				}
				break;
			case 106u:
				if (CompleteCondInfoList_ == CommonFields.DefaultTearlessGateCondInfos)
				{
					CompleteCondInfoList_ = CommonFields.TempTearlessGateCondInfos;
					CompleteCondInfoList_.AddEntriesFrom(p1, _repeated_CompleteCondInfoList_codec);
					if (CompleteCondInfoList_.Count != 0)
					{
						CommonFields.TempTearlessGateCondInfos = new RepeatedField<TearlessGateCondInfo>();
					}
					else
					{
						CompleteCondInfoList_ = CommonFields.DefaultTearlessGateCondInfos;
					}
				}
				else
				{
					CompleteCondInfoList_.AddEntriesFrom(p1, _repeated_CompleteCondInfoList_codec);
				}
				break;
			case 112u:
				PreDialogId = p1.ReadInt32();
				break;
			case 120u:
				PostDialogId = p1.ReadInt32();
				break;
			case 128u:
				IsDefaultReveal = p1.ReadBool();
				break;
			case 138u:
				EventIcon = string.Intern(p1.ReadString());
				break;
			case 146u:
				EventImage = string.Intern(p1.ReadString());
				break;
			case 154u:
				EventState = string.Intern(p1.ReadString());
				break;
			case 160u:
				EventIconScale = p1.ReadInt32();
				break;
			case 168u:
				IsKeyMonster = p1.ReadBool();
				break;
			case 178u:
				CondTipStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
