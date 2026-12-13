using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerEventInfo : IMessage<ConfigDataClimbTowerEventInfo>, IMessage, IEquatable<ConfigDataClimbTowerEventInfo>, IDeepCloneable<ConfigDataClimbTowerEventInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	private static readonly MessageParser<ConfigDataClimbTowerEventInfo> _parser = new MessageParser<ConfigDataClimbTowerEventInfo>(() => new ConfigDataClimbTowerEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventTypeFieldNumber = 3;

	private ClimbTowerEventType EventType_;

	public const int EventIdFieldNumber = 4;

	private int EventId_;

	public const int PostEventIdFieldNumber = 5;

	private int PostEventId_;

	public const int ChooseCondsFieldNumber = 6;

	private static readonly FieldCodec<ChooseCondInfo> _repeated_ChooseConds_codec = FieldCodec.ForMessage(50u, ChooseCondInfo.Parser);

	private RepeatedField<ChooseCondInfo> ChooseConds_ = CommonFields.DefaultChooseCondInfos;

	public const int IsHideWayPointFieldNumber = 7;

	private bool IsHideWayPoint_;

	public const int PopIconFieldNumber = 8;

	private string PopIcon_ = "";

	public const int WayPointEffectFieldNumber = 9;

	private ClimbTowerEventShow WayPointEffect_;

	public const int WayPointIconFieldNumber = 10;

	private string WayPointIcon_ = "";

	public const int HardMysteryShowFieldNumber = 11;

	private int HardMysteryShow_;

	public const int WayPointTitleStrKeyFieldNumber = 12;

	private string WayPointTitleStrKey_ = "";

	public const int WayPointTextStrKeyFieldNumber = 13;

	private string WayPointTextStrKey_ = "";

	public ConfigDataClimbTowerBattleEventInfo BattleConfig { get; set; }

	public ConfigDataClimbTowerTreaureBoxEventInfo TreaureBoxConfig { get; set; }

	public ConfigDataClimbTowerDialogEventInfo DialogConfig { get; set; }

	public ConfigDataClimbTowerTreasureCardStoreEventInfo TreasureCardStoreConfig { get; set; }

	public ConfigDataClimbTowerTreasureCardDropEventInfo TreasureCardDropConfig { get; set; }

	public ConfigDataClimbTowerChooseEventInfo ChooseConfig { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ClimbTowerEventType EventType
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
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PostEventId
	{
		get
		{
			return PostEventId_;
		}
		set
		{
			PostEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ChooseCondInfo> ChooseConds => ChooseConds_;

	[DebuggerNonUserCode]
	public bool IsHideWayPoint
	{
		get
		{
			return IsHideWayPoint_;
		}
		set
		{
			IsHideWayPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PopIcon
	{
		get
		{
			return PopIcon_;
		}
		set
		{
			PopIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerEventShow WayPointEffect
	{
		get
		{
			return WayPointEffect_;
		}
		set
		{
			WayPointEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WayPointIcon
	{
		get
		{
			return WayPointIcon_;
		}
		set
		{
			WayPointIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int HardMysteryShow
	{
		get
		{
			return HardMysteryShow_;
		}
		set
		{
			HardMysteryShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WayPointTitleStrKey
	{
		get
		{
			return WayPointTitleStrKey_;
		}
		set
		{
			WayPointTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string WayPointTitle => ConfigDataUtils._0024kGb(WayPointTitleStrKey);

	[DebuggerNonUserCode]
	public string WayPointTextStrKey
	{
		get
		{
			return WayPointTextStrKey_;
		}
		set
		{
			WayPointTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string WayPointText => ConfigDataUtils._0024kGb(WayPointTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerEventInfo(ConfigDataClimbTowerEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EventType_ = _1.EventType_;
		EventId_ = _1.EventId_;
		PostEventId_ = _1.PostEventId_;
		ChooseConds_ = _1.ChooseConds_.Clone();
		IsHideWayPoint_ = _1.IsHideWayPoint_;
		PopIcon_ = _1.PopIcon_;
		WayPointEffect_ = _1.WayPointEffect_;
		WayPointIcon_ = _1.WayPointIcon_;
		HardMysteryShow_ = _1.HardMysteryShow_;
		WayPointTitleStrKey_ = _1.WayPointTitleStrKey_;
		WayPointTextStrKey_ = _1.WayPointTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerEventInfo Clone()
	{
		return new ConfigDataClimbTowerEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerEventInfo _1)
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
		if (EventType != _1.EventType)
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (PostEventId != _1.PostEventId)
		{
			return false;
		}
		if (!ChooseConds_.Equals(_1.ChooseConds_))
		{
			return false;
		}
		if (IsHideWayPoint != _1.IsHideWayPoint)
		{
			return false;
		}
		if (PopIcon != _1.PopIcon)
		{
			return false;
		}
		if (WayPointEffect != _1.WayPointEffect)
		{
			return false;
		}
		if (WayPointIcon != _1.WayPointIcon)
		{
			return false;
		}
		if (HardMysteryShow != _1.HardMysteryShow)
		{
			return false;
		}
		if (WayPointTitleStrKey != _1.WayPointTitleStrKey)
		{
			return false;
		}
		if (WayPointTextStrKey != _1.WayPointTextStrKey)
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
		if (EventType != ClimbTowerEventType.ClimbTowerEventType_None)
		{
			num ^= EventType.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (PostEventId != 0)
		{
			num ^= PostEventId.GetHashCode();
		}
		num ^= ChooseConds_.GetHashCode();
		if (IsHideWayPoint)
		{
			num ^= IsHideWayPoint.GetHashCode();
		}
		if (PopIcon.Length != 0)
		{
			num ^= PopIcon.GetHashCode();
		}
		if (WayPointEffect != ClimbTowerEventShow.ClimbTowerEventShow_Unknow)
		{
			num ^= WayPointEffect.GetHashCode();
		}
		if (WayPointIcon.Length != 0)
		{
			num ^= WayPointIcon.GetHashCode();
		}
		if (HardMysteryShow != 0)
		{
			num ^= HardMysteryShow.GetHashCode();
		}
		if (WayPointTitleStrKey.Length != 0)
		{
			num ^= WayPointTitleStrKey.GetHashCode();
		}
		if (WayPointTextStrKey.Length != 0)
		{
			num ^= WayPointTextStrKey.GetHashCode();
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
		if (EventType != ClimbTowerEventType.ClimbTowerEventType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EventType);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EventId);
		}
		if (PostEventId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PostEventId);
		}
		ChooseConds_.WriteTo(_1, _repeated_ChooseConds_codec);
		if (IsHideWayPoint)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsHideWayPoint);
		}
		if (PopIcon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(PopIcon);
		}
		if (WayPointEffect != ClimbTowerEventShow.ClimbTowerEventShow_Unknow)
		{
			_1.WriteRawTag(72);
			_1.WriteEnum((int)WayPointEffect);
		}
		if (WayPointIcon.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(WayPointIcon);
		}
		if (HardMysteryShow != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(HardMysteryShow);
		}
		if (WayPointTitleStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(WayPointTitleStrKey);
		}
		if (WayPointTextStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(WayPointTextStrKey);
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
		if (EventType != ClimbTowerEventType.ClimbTowerEventType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (PostEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PostEventId);
		}
		num += ChooseConds_.CalculateSize(_repeated_ChooseConds_codec);
		if (IsHideWayPoint)
		{
			num += 2;
		}
		if (PopIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PopIcon);
		}
		if (WayPointEffect != ClimbTowerEventShow.ClimbTowerEventShow_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)WayPointEffect);
		}
		if (WayPointIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WayPointIcon);
		}
		if (HardMysteryShow != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HardMysteryShow);
		}
		if (WayPointTitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WayPointTitleStrKey);
		}
		if (WayPointTextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WayPointTextStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EventType != ClimbTowerEventType.ClimbTowerEventType_None)
		{
			EventType = _1.EventType;
		}
		if (_1.EventId != 0)
		{
			EventId = _1.EventId;
		}
		if (_1.PostEventId != 0)
		{
			PostEventId = _1.PostEventId;
		}
		if (ChooseConds_ == CommonFields.DefaultChooseCondInfos)
		{
			ChooseConds_ = CommonFields.TempChooseCondInfos;
			ChooseConds_.Add(_1.ChooseConds_);
			if (ChooseConds_.Count != 0)
			{
				CommonFields.TempChooseCondInfos = new RepeatedField<ChooseCondInfo>();
			}
			else
			{
				ChooseConds_ = CommonFields.DefaultChooseCondInfos;
			}
		}
		else
		{
			ChooseConds_.Add(_1.ChooseConds_);
		}
		if (_1.IsHideWayPoint)
		{
			IsHideWayPoint = _1.IsHideWayPoint;
		}
		if (_1.PopIcon.Length != 0)
		{
			PopIcon = _1.PopIcon;
		}
		if (_1.WayPointEffect != ClimbTowerEventShow.ClimbTowerEventShow_Unknow)
		{
			WayPointEffect = _1.WayPointEffect;
		}
		if (_1.WayPointIcon.Length != 0)
		{
			WayPointIcon = _1.WayPointIcon;
		}
		if (_1.HardMysteryShow != 0)
		{
			HardMysteryShow = _1.HardMysteryShow;
		}
		if (_1.WayPointTitleStrKey.Length != 0)
		{
			WayPointTitleStrKey = _1.WayPointTitleStrKey;
		}
		if (_1.WayPointTextStrKey.Length != 0)
		{
			WayPointTextStrKey = _1.WayPointTextStrKey;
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
				EventType_ = (ClimbTowerEventType)_1.ReadEnum();
				break;
			case 32u:
				EventId = _1.ReadInt32();
				break;
			case 40u:
				PostEventId = _1.ReadInt32();
				break;
			case 50u:
				if (ChooseConds_ == CommonFields.DefaultChooseCondInfos)
				{
					ChooseConds_ = CommonFields.TempChooseCondInfos;
					ChooseConds_.AddEntriesFrom(_1, _repeated_ChooseConds_codec);
					if (ChooseConds_.Count != 0)
					{
						CommonFields.TempChooseCondInfos = new RepeatedField<ChooseCondInfo>();
					}
					else
					{
						ChooseConds_ = CommonFields.DefaultChooseCondInfos;
					}
				}
				else
				{
					ChooseConds_.AddEntriesFrom(_1, _repeated_ChooseConds_codec);
				}
				break;
			case 56u:
				IsHideWayPoint = _1.ReadBool();
				break;
			case 66u:
				PopIcon = string.Intern(_1.ReadString());
				break;
			case 72u:
				WayPointEffect_ = (ClimbTowerEventShow)_1.ReadEnum();
				break;
			case 82u:
				WayPointIcon = string.Intern(_1.ReadString());
				break;
			case 88u:
				HardMysteryShow = _1.ReadInt32();
				break;
			case 98u:
				WayPointTitleStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				WayPointTextStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
