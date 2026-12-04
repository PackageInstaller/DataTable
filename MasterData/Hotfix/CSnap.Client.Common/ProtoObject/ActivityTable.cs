using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ActivityTable : IMessage<ActivityTable>, IMessage, IEquatable<ActivityTable>, IDeepCloneable<ActivityTable>
{
	private static readonly MessageParser<ActivityTable> _parser = new MessageParser<ActivityTable>(() => new ActivityTable());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int EntranceFieldNumber = 5;

	private int entrance_;

	public const int OrderFieldNumber = 6;

	private int order_;

	public const int VersionFieldNumber = 7;

	private int version_;

	public const int ChannelFieldNumber = 8;

	private int channel_;

	public const int ConditionFieldNumber = 9;

	private static readonly FieldCodec<ActivityCondition> _repeated_condition_codec = FieldCodec.ForMessage(74u, ActivityCondition.Parser);

	private readonly RepeatedField<ActivityCondition> condition_ = new RepeatedField<ActivityCondition>();

	public const int IsCloseFieldNumber = 10;

	private bool isClose_;

	public const int TimeTypeFieldNumber = 11;

	private int timeType_;

	public const int StartTimeFieldNumber = 12;

	private long startTime_;

	public const int EndTimeFieldNumber = 13;

	private long endTime_;

	public const int DelayEndTimeFieldNumber = 14;

	private long delayEndTime_;

	public const int CreateNDayFieldNumber = 15;

	private int createNDay_;

	public const int DuringFieldNumber = 16;

	private int during_;

	public const int ActivityPlayFieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_activityPlay_codec = FieldCodec.ForInt32(138u);

	private readonly RepeatedField<int> activityPlay_ = new RepeatedField<int>();

	public const int AbTestFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_abTest_codec = FieldCodec.ForInt32(146u);

	private readonly RepeatedField<int> abTest_ = new RepeatedField<int>();

	public const int ExtraParamsFieldNumber = 19;

	private static readonly FieldCodec<string> _repeated_extraParams_codec = FieldCodec.ForString(154u);

	private readonly RepeatedField<string> extraParams_ = new RepeatedField<string>();

	public const int IconFieldNumber = 20;

	private int icon_;

	public const int TitleIdFieldNumber = 21;

	private int titleId_;

	public const int SubTitleIdFieldNumber = 22;

	private int subTitleId_;

	public const int ContentIdFieldNumber = 23;

	private int contentId_;

	public const int HintIdFieldNumber = 24;

	private int hintId_;

	public const int FatherFieldNumber = 25;

	private int father_;

	public const int OpenTipsFieldNumber = 26;

	private bool openTips_;

	public const int OpenIconFieldNumber = 27;

	private int openIcon_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityTable> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Entrance
	{
		get
		{
			return entrance_;
		}
		set
		{
			entrance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Order
	{
		get
		{
			return order_;
		}
		set
		{
			order_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Channel
	{
		get
		{
			return channel_;
		}
		set
		{
			channel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActivityCondition> Condition => condition_;

	[DebuggerNonUserCode]
	public bool IsClose
	{
		get
		{
			return isClose_;
		}
		set
		{
			isClose_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TimeType
	{
		get
		{
			return timeType_;
		}
		set
		{
			timeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long DelayEndTime
	{
		get
		{
			return delayEndTime_;
		}
		set
		{
			delayEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CreateNDay
	{
		get
		{
			return createNDay_;
		}
		set
		{
			createNDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int During
	{
		get
		{
			return during_;
		}
		set
		{
			during_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ActivityPlay => activityPlay_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AbTest => abTest_;

	[DebuggerNonUserCode]
	public RepeatedField<string> ExtraParams => extraParams_;

	[DebuggerNonUserCode]
	public int Icon
	{
		get
		{
			return icon_;
		}
		set
		{
			icon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TitleId
	{
		get
		{
			return titleId_;
		}
		set
		{
			titleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SubTitleId
	{
		get
		{
			return subTitleId_;
		}
		set
		{
			subTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ContentId
	{
		get
		{
			return contentId_;
		}
		set
		{
			contentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HintId
	{
		get
		{
			return hintId_;
		}
		set
		{
			hintId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Father
	{
		get
		{
			return father_;
		}
		set
		{
			father_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OpenTips
	{
		get
		{
			return openTips_;
		}
		set
		{
			openTips_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OpenIcon
	{
		get
		{
			return openIcon_;
		}
		set
		{
			openIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityTable()
	{
	}

	[DebuggerNonUserCode]
	public ActivityTable(ActivityTable other)
		: this()
	{
		activityId_ = other.activityId_;
		entrance_ = other.entrance_;
		order_ = other.order_;
		version_ = other.version_;
		channel_ = other.channel_;
		condition_ = other.condition_.Clone();
		isClose_ = other.isClose_;
		timeType_ = other.timeType_;
		startTime_ = other.startTime_;
		endTime_ = other.endTime_;
		delayEndTime_ = other.delayEndTime_;
		createNDay_ = other.createNDay_;
		during_ = other.during_;
		activityPlay_ = other.activityPlay_.Clone();
		abTest_ = other.abTest_.Clone();
		extraParams_ = other.extraParams_.Clone();
		icon_ = other.icon_;
		titleId_ = other.titleId_;
		subTitleId_ = other.subTitleId_;
		contentId_ = other.contentId_;
		hintId_ = other.hintId_;
		father_ = other.father_;
		openTips_ = other.openTips_;
		openIcon_ = other.openIcon_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityTable Clone()
	{
		return new ActivityTable(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityTable);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityTable other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (Entrance != other.Entrance)
		{
			return false;
		}
		if (Order != other.Order)
		{
			return false;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (Channel != other.Channel)
		{
			return false;
		}
		if (!condition_.Equals(other.condition_))
		{
			return false;
		}
		if (IsClose != other.IsClose)
		{
			return false;
		}
		if (TimeType != other.TimeType)
		{
			return false;
		}
		if (StartTime != other.StartTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (DelayEndTime != other.DelayEndTime)
		{
			return false;
		}
		if (CreateNDay != other.CreateNDay)
		{
			return false;
		}
		if (During != other.During)
		{
			return false;
		}
		if (!activityPlay_.Equals(other.activityPlay_))
		{
			return false;
		}
		if (!abTest_.Equals(other.abTest_))
		{
			return false;
		}
		if (!extraParams_.Equals(other.extraParams_))
		{
			return false;
		}
		if (Icon != other.Icon)
		{
			return false;
		}
		if (TitleId != other.TitleId)
		{
			return false;
		}
		if (SubTitleId != other.SubTitleId)
		{
			return false;
		}
		if (ContentId != other.ContentId)
		{
			return false;
		}
		if (HintId != other.HintId)
		{
			return false;
		}
		if (Father != other.Father)
		{
			return false;
		}
		if (OpenTips != other.OpenTips)
		{
			return false;
		}
		if (OpenIcon != other.OpenIcon)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (Entrance != 0)
		{
			num ^= Entrance.GetHashCode();
		}
		if (Order != 0)
		{
			num ^= Order.GetHashCode();
		}
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (Channel != 0)
		{
			num ^= Channel.GetHashCode();
		}
		num ^= condition_.GetHashCode();
		if (IsClose)
		{
			num ^= IsClose.GetHashCode();
		}
		if (TimeType != 0)
		{
			num ^= TimeType.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (DelayEndTime != 0L)
		{
			num ^= DelayEndTime.GetHashCode();
		}
		if (CreateNDay != 0)
		{
			num ^= CreateNDay.GetHashCode();
		}
		if (During != 0)
		{
			num ^= During.GetHashCode();
		}
		num ^= activityPlay_.GetHashCode();
		num ^= abTest_.GetHashCode();
		num ^= extraParams_.GetHashCode();
		if (Icon != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (TitleId != 0)
		{
			num ^= TitleId.GetHashCode();
		}
		if (SubTitleId != 0)
		{
			num ^= SubTitleId.GetHashCode();
		}
		if (ContentId != 0)
		{
			num ^= ContentId.GetHashCode();
		}
		if (HintId != 0)
		{
			num ^= HintId.GetHashCode();
		}
		if (Father != 0)
		{
			num ^= Father.GetHashCode();
		}
		if (OpenTips)
		{
			num ^= OpenTips.GetHashCode();
		}
		if (OpenIcon != 0)
		{
			num ^= OpenIcon.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (ActivityId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ActivityId);
		}
		if (Entrance != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(Entrance);
		}
		if (Order != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(Order);
		}
		if (Version != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(Version);
		}
		if (Channel != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(Channel);
		}
		condition_.WriteTo(output, _repeated_condition_codec);
		if (IsClose)
		{
			output.WriteRawTag(80);
			output.WriteBool(IsClose);
		}
		if (TimeType != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(TimeType);
		}
		if (StartTime != 0L)
		{
			output.WriteRawTag(96);
			output.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag(104);
			output.WriteInt64(EndTime);
		}
		if (DelayEndTime != 0L)
		{
			output.WriteRawTag(112);
			output.WriteInt64(DelayEndTime);
		}
		if (CreateNDay != 0)
		{
			output.WriteRawTag(120);
			output.WriteInt32(CreateNDay);
		}
		if (During != 0)
		{
			output.WriteRawTag(128, 1);
			output.WriteInt32(During);
		}
		activityPlay_.WriteTo(output, _repeated_activityPlay_codec);
		abTest_.WriteTo(output, _repeated_abTest_codec);
		extraParams_.WriteTo(output, _repeated_extraParams_codec);
		if (Icon != 0)
		{
			output.WriteRawTag(160, 1);
			output.WriteInt32(Icon);
		}
		if (TitleId != 0)
		{
			output.WriteRawTag(168, 1);
			output.WriteInt32(TitleId);
		}
		if (SubTitleId != 0)
		{
			output.WriteRawTag(176, 1);
			output.WriteInt32(SubTitleId);
		}
		if (ContentId != 0)
		{
			output.WriteRawTag(184, 1);
			output.WriteInt32(ContentId);
		}
		if (HintId != 0)
		{
			output.WriteRawTag(192, 1);
			output.WriteInt32(HintId);
		}
		if (Father != 0)
		{
			output.WriteRawTag(200, 1);
			output.WriteInt32(Father);
		}
		if (OpenTips)
		{
			output.WriteRawTag(208, 1);
			output.WriteBool(OpenTips);
		}
		if (OpenIcon != 0)
		{
			output.WriteRawTag(216, 1);
			output.WriteInt32(OpenIcon);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (Entrance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Entrance);
		}
		if (Order != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Order);
		}
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (Channel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Channel);
		}
		num += condition_.CalculateSize(_repeated_condition_codec);
		if (IsClose)
		{
			num += 2;
		}
		if (TimeType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeType);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (DelayEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DelayEndTime);
		}
		if (CreateNDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CreateNDay);
		}
		if (During != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(During);
		}
		num += activityPlay_.CalculateSize(_repeated_activityPlay_codec);
		num += abTest_.CalculateSize(_repeated_abTest_codec);
		num += extraParams_.CalculateSize(_repeated_extraParams_codec);
		if (Icon != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Icon);
		}
		if (TitleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TitleId);
		}
		if (SubTitleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SubTitleId);
		}
		if (ContentId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ContentId);
		}
		if (HintId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HintId);
		}
		if (Father != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Father);
		}
		if (OpenTips)
		{
			num += 3;
		}
		if (OpenIcon != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OpenIcon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityTable other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.Entrance != 0)
			{
				Entrance = other.Entrance;
			}
			if (other.Order != 0)
			{
				Order = other.Order;
			}
			if (other.Version != 0)
			{
				Version = other.Version;
			}
			if (other.Channel != 0)
			{
				Channel = other.Channel;
			}
			condition_.Add(other.condition_);
			if (other.IsClose)
			{
				IsClose = other.IsClose;
			}
			if (other.TimeType != 0)
			{
				TimeType = other.TimeType;
			}
			if (other.StartTime != 0L)
			{
				StartTime = other.StartTime;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.DelayEndTime != 0L)
			{
				DelayEndTime = other.DelayEndTime;
			}
			if (other.CreateNDay != 0)
			{
				CreateNDay = other.CreateNDay;
			}
			if (other.During != 0)
			{
				During = other.During;
			}
			activityPlay_.Add(other.activityPlay_);
			abTest_.Add(other.abTest_);
			extraParams_.Add(other.extraParams_);
			if (other.Icon != 0)
			{
				Icon = other.Icon;
			}
			if (other.TitleId != 0)
			{
				TitleId = other.TitleId;
			}
			if (other.SubTitleId != 0)
			{
				SubTitleId = other.SubTitleId;
			}
			if (other.ContentId != 0)
			{
				ContentId = other.ContentId;
			}
			if (other.HintId != 0)
			{
				HintId = other.HintId;
			}
			if (other.Father != 0)
			{
				Father = other.Father;
			}
			if (other.OpenTips)
			{
				OpenTips = other.OpenTips;
			}
			if (other.OpenIcon != 0)
			{
				OpenIcon = other.OpenIcon;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ActivityId = input.ReadInt32();
				break;
			case 40u:
				Entrance = input.ReadInt32();
				break;
			case 48u:
				Order = input.ReadInt32();
				break;
			case 56u:
				Version = input.ReadInt32();
				break;
			case 64u:
				Channel = input.ReadInt32();
				break;
			case 74u:
				condition_.AddEntriesFrom(input, _repeated_condition_codec);
				break;
			case 80u:
				IsClose = input.ReadBool();
				break;
			case 88u:
				TimeType = input.ReadInt32();
				break;
			case 96u:
				StartTime = input.ReadInt64();
				break;
			case 104u:
				EndTime = input.ReadInt64();
				break;
			case 112u:
				DelayEndTime = input.ReadInt64();
				break;
			case 120u:
				CreateNDay = input.ReadInt32();
				break;
			case 128u:
				During = input.ReadInt32();
				break;
			case 136u:
			case 138u:
				activityPlay_.AddEntriesFrom(input, _repeated_activityPlay_codec);
				break;
			case 144u:
			case 146u:
				abTest_.AddEntriesFrom(input, _repeated_abTest_codec);
				break;
			case 154u:
				extraParams_.AddEntriesFrom(input, _repeated_extraParams_codec);
				break;
			case 160u:
				Icon = input.ReadInt32();
				break;
			case 168u:
				TitleId = input.ReadInt32();
				break;
			case 176u:
				SubTitleId = input.ReadInt32();
				break;
			case 184u:
				ContentId = input.ReadInt32();
				break;
			case 192u:
				HintId = input.ReadInt32();
				break;
			case 200u:
				Father = input.ReadInt32();
				break;
			case 208u:
				OpenTips = input.ReadBool();
				break;
			case 216u:
				OpenIcon = input.ReadInt32();
				break;
			}
		}
	}
}
