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

	public string CondTip => ConfigDataUtils._0024kGb(CondTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateEventInfo(ConfigDataTearlessGateEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		EventType_ = _1.EventType_;
		Param1_ = _1.Param1_;
		Param2_ = _1.Param2_;
		Param3_ = _1.Param3_;
		SourceType_ = _1.SourceType_;
		IsAutoComplete_ = _1.IsAutoComplete_;
		NextEventId_ = _1.NextEventId_;
		ArrangeInfoList_ = _1.ArrangeInfoList_.Clone();
		PlaceCondInfoList_ = _1.PlaceCondInfoList_.Clone();
		CompleteCondInfoList_ = _1.CompleteCondInfoList_.Clone();
		PreDialogId_ = _1.PreDialogId_;
		PostDialogId_ = _1.PostDialogId_;
		IsDefaultReveal_ = _1.IsDefaultReveal_;
		EventIcon_ = _1.EventIcon_;
		EventImage_ = _1.EventImage_;
		EventState_ = _1.EventState_;
		EventIconScale_ = _1.EventIconScale_;
		IsKeyMonster_ = _1.IsKeyMonster_;
		CondTipStrKey_ = _1.CondTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateEventInfo Clone()
	{
		return new ConfigDataTearlessGateEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateEventInfo _1)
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
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (EventType != _1.EventType)
		{
			return false;
		}
		if (Param1 != _1.Param1)
		{
			return false;
		}
		if (Param2 != _1.Param2)
		{
			return false;
		}
		if (Param3 != _1.Param3)
		{
			return false;
		}
		if (SourceType != _1.SourceType)
		{
			return false;
		}
		if (IsAutoComplete != _1.IsAutoComplete)
		{
			return false;
		}
		if (NextEventId != _1.NextEventId)
		{
			return false;
		}
		if (!ArrangeInfoList_.Equals(_1.ArrangeInfoList_))
		{
			return false;
		}
		if (!PlaceCondInfoList_.Equals(_1.PlaceCondInfoList_))
		{
			return false;
		}
		if (!CompleteCondInfoList_.Equals(_1.CompleteCondInfoList_))
		{
			return false;
		}
		if (PreDialogId != _1.PreDialogId)
		{
			return false;
		}
		if (PostDialogId != _1.PostDialogId)
		{
			return false;
		}
		if (IsDefaultReveal != _1.IsDefaultReveal)
		{
			return false;
		}
		if (EventIcon != _1.EventIcon)
		{
			return false;
		}
		if (EventImage != _1.EventImage)
		{
			return false;
		}
		if (EventState != _1.EventState)
		{
			return false;
		}
		if (EventIconScale != _1.EventIconScale)
		{
			return false;
		}
		if (IsKeyMonster != _1.IsKeyMonster)
		{
			return false;
		}
		if (CondTipStrKey != _1.CondTipStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		if (EventType != TearlessGateEventType.TearlessGateEventType_Invalid)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)EventType);
		}
		if (Param1 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Param2);
		}
		if (Param3 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Param3);
		}
		if (SourceType != TearlessGateEventSourceType.TearlessGateEventSourceType_None)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)SourceType);
		}
		if (IsAutoComplete)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(IsAutoComplete);
		}
		if (NextEventId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(NextEventId);
		}
		ArrangeInfoList_.WriteTo(_1, _repeated_ArrangeInfoList_codec);
		PlaceCondInfoList_.WriteTo(_1, _repeated_PlaceCondInfoList_codec);
		CompleteCondInfoList_.WriteTo(_1, _repeated_CompleteCondInfoList_codec);
		if (PreDialogId != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(PreDialogId);
		}
		if (PostDialogId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(PostDialogId);
		}
		if (IsDefaultReveal)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteBool(IsDefaultReveal);
		}
		if (EventIcon.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(EventIcon);
		}
		if (EventImage.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(EventImage);
		}
		if (EventState.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(EventState);
		}
		if (EventIconScale != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(EventIconScale);
		}
		if (IsKeyMonster)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteBool(IsKeyMonster);
		}
		if (CondTipStrKey.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(CondTipStrKey);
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
	public void MergeFrom(ConfigDataTearlessGateEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (_1.EventType != TearlessGateEventType.TearlessGateEventType_Invalid)
		{
			EventType = _1.EventType;
		}
		if (_1.Param1 != 0)
		{
			Param1 = _1.Param1;
		}
		if (_1.Param2 != 0)
		{
			Param2 = _1.Param2;
		}
		if (_1.Param3 != 0)
		{
			Param3 = _1.Param3;
		}
		if (_1.SourceType != TearlessGateEventSourceType.TearlessGateEventSourceType_None)
		{
			SourceType = _1.SourceType;
		}
		if (_1.IsAutoComplete)
		{
			IsAutoComplete = _1.IsAutoComplete;
		}
		if (_1.NextEventId != 0)
		{
			NextEventId = _1.NextEventId;
		}
		if (ArrangeInfoList_ == CommonFields.DefaultArrangeInfos)
		{
			ArrangeInfoList_ = CommonFields.TempArrangeInfos;
			ArrangeInfoList_.Add(_1.ArrangeInfoList_);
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
			ArrangeInfoList_.Add(_1.ArrangeInfoList_);
		}
		if (PlaceCondInfoList_ == CommonFields.DefaultTearlessGateCondInfos)
		{
			PlaceCondInfoList_ = CommonFields.TempTearlessGateCondInfos;
			PlaceCondInfoList_.Add(_1.PlaceCondInfoList_);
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
			PlaceCondInfoList_.Add(_1.PlaceCondInfoList_);
		}
		if (CompleteCondInfoList_ == CommonFields.DefaultTearlessGateCondInfos)
		{
			CompleteCondInfoList_ = CommonFields.TempTearlessGateCondInfos;
			CompleteCondInfoList_.Add(_1.CompleteCondInfoList_);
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
			CompleteCondInfoList_.Add(_1.CompleteCondInfoList_);
		}
		if (_1.PreDialogId != 0)
		{
			PreDialogId = _1.PreDialogId;
		}
		if (_1.PostDialogId != 0)
		{
			PostDialogId = _1.PostDialogId;
		}
		if (_1.IsDefaultReveal)
		{
			IsDefaultReveal = _1.IsDefaultReveal;
		}
		if (_1.EventIcon.Length != 0)
		{
			EventIcon = _1.EventIcon;
		}
		if (_1.EventImage.Length != 0)
		{
			EventImage = _1.EventImage;
		}
		if (_1.EventState.Length != 0)
		{
			EventState = _1.EventState;
		}
		if (_1.EventIconScale != 0)
		{
			EventIconScale = _1.EventIconScale;
		}
		if (_1.IsKeyMonster)
		{
			IsKeyMonster = _1.IsKeyMonster;
		}
		if (_1.CondTipStrKey.Length != 0)
		{
			CondTipStrKey = _1.CondTipStrKey;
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
				VersionTag = _1.ReadInt32();
				break;
			case 32u:
				EventType_ = (TearlessGateEventType)_1.ReadEnum();
				break;
			case 40u:
				Param1 = _1.ReadInt32();
				break;
			case 48u:
				Param2 = _1.ReadInt32();
				break;
			case 56u:
				Param3 = _1.ReadInt32();
				break;
			case 64u:
				SourceType_ = (TearlessGateEventSourceType)_1.ReadEnum();
				break;
			case 72u:
				IsAutoComplete = _1.ReadBool();
				break;
			case 80u:
				NextEventId = _1.ReadInt32();
				break;
			case 90u:
				if (ArrangeInfoList_ == CommonFields.DefaultArrangeInfos)
				{
					ArrangeInfoList_ = CommonFields.TempArrangeInfos;
					ArrangeInfoList_.AddEntriesFrom(_1, _repeated_ArrangeInfoList_codec);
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
					ArrangeInfoList_.AddEntriesFrom(_1, _repeated_ArrangeInfoList_codec);
				}
				break;
			case 98u:
				if (PlaceCondInfoList_ == CommonFields.DefaultTearlessGateCondInfos)
				{
					PlaceCondInfoList_ = CommonFields.TempTearlessGateCondInfos;
					PlaceCondInfoList_.AddEntriesFrom(_1, _repeated_PlaceCondInfoList_codec);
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
					PlaceCondInfoList_.AddEntriesFrom(_1, _repeated_PlaceCondInfoList_codec);
				}
				break;
			case 106u:
				if (CompleteCondInfoList_ == CommonFields.DefaultTearlessGateCondInfos)
				{
					CompleteCondInfoList_ = CommonFields.TempTearlessGateCondInfos;
					CompleteCondInfoList_.AddEntriesFrom(_1, _repeated_CompleteCondInfoList_codec);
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
					CompleteCondInfoList_.AddEntriesFrom(_1, _repeated_CompleteCondInfoList_codec);
				}
				break;
			case 112u:
				PreDialogId = _1.ReadInt32();
				break;
			case 120u:
				PostDialogId = _1.ReadInt32();
				break;
			case 128u:
				IsDefaultReveal = _1.ReadBool();
				break;
			case 138u:
				EventIcon = string.Intern(_1.ReadString());
				break;
			case 146u:
				EventImage = string.Intern(_1.ReadString());
				break;
			case 154u:
				EventState = string.Intern(_1.ReadString());
				break;
			case 160u:
				EventIconScale = _1.ReadInt32();
				break;
			case 168u:
				IsKeyMonster = _1.ReadBool();
				break;
			case 178u:
				CondTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
