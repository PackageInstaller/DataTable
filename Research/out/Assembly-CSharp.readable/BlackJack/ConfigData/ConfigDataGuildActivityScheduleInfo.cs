using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildActivityScheduleInfo : IMessage<ConfigDataGuildActivityScheduleInfo>, IMessage, IEquatable<ConfigDataGuildActivityScheduleInfo>, IDeepCloneable<ConfigDataGuildActivityScheduleInfo>
{
	private static readonly MessageParser<ConfigDataGuildActivityScheduleInfo> _parser = new MessageParser<ConfigDataGuildActivityScheduleInfo>(() => new ConfigDataGuildActivityScheduleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityTypeFieldNumber = 3;

	private GuildActivityType ActivityType_;

	public const int WeekStartDayFieldNumber = 4;

	private int WeekStartDay_;

	public const int StartTimeFieldNumber = 5;

	private string StartTime_ = "";

	public const int EndDayFieldNumber = 6;

	private int EndDay_;

	public const int EndTimeFieldNumber = 7;

	private string EndTime_ = "";

	public const int ActivityIdFieldNumber = 8;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildActivityScheduleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildActivityScheduleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GuildActivityType ActivityType
	{
		get
		{
			return ActivityType_;
		}
		set
		{
			ActivityType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeekStartDay
	{
		get
		{
			return WeekStartDay_;
		}
		set
		{
			WeekStartDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EndDay
	{
		get
		{
			return EndDay_;
		}
		set
		{
			EndDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataGuildActivityScheduleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildActivityScheduleInfo(ConfigDataGuildActivityScheduleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityType_ = p1.ActivityType_;
		WeekStartDay_ = p1.WeekStartDay_;
		StartTime_ = p1.StartTime_;
		EndDay_ = p1.EndDay_;
		EndTime_ = p1.EndTime_;
		ActivityId_ = p1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildActivityScheduleInfo Clone()
	{
		return new ConfigDataGuildActivityScheduleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildActivityScheduleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildActivityScheduleInfo p1)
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
		if (ActivityType != p1.ActivityType)
		{
			return false;
		}
		if (WeekStartDay != p1.WeekStartDay)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndDay != p1.EndDay)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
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
		if (ActivityType != GuildActivityType.GuildActivityType_Unknow)
		{
			num ^= ActivityType.GetHashCode();
		}
		if (WeekStartDay != 0)
		{
			num ^= WeekStartDay.GetHashCode();
		}
		if (StartTime.Length != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndDay != 0)
		{
			num ^= EndDay.GetHashCode();
		}
		if (EndTime.Length != 0)
		{
			num ^= EndTime.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (ActivityType != GuildActivityType.GuildActivityType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ActivityType);
		}
		if (WeekStartDay != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(WeekStartDay);
		}
		if (StartTime.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(StartTime);
		}
		if (EndDay != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EndDay);
		}
		if (EndTime.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(EndTime);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ActivityId);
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
		if (ActivityType != GuildActivityType.GuildActivityType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityType);
		}
		if (WeekStartDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekStartDay);
		}
		if (StartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTime);
		}
		if (EndDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndDay);
		}
		if (EndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndTime);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildActivityScheduleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ActivityType != GuildActivityType.GuildActivityType_Unknow)
			{
				ActivityType = p1.ActivityType;
			}
			if (p1.WeekStartDay != 0)
			{
				WeekStartDay = p1.WeekStartDay;
			}
			if (p1.StartTime.Length != 0)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndDay != 0)
			{
				EndDay = p1.EndDay;
			}
			if (p1.EndTime.Length != 0)
			{
				EndTime = p1.EndTime;
			}
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				ActivityType_ = (GuildActivityType)p1.ReadEnum();
				break;
			case 32u:
				WeekStartDay = p1.ReadInt32();
				break;
			case 42u:
				StartTime = string.Intern(p1.ReadString());
				break;
			case 48u:
				EndDay = p1.ReadInt32();
				break;
			case 58u:
				EndTime = string.Intern(p1.ReadString());
				break;
			case 64u:
				ActivityId = p1.ReadInt32();
				break;
			}
		}
	}
}
