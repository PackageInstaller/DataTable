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
	public ConfigDataGuildActivityScheduleInfo(ConfigDataGuildActivityScheduleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityType_ = _1.ActivityType_;
		WeekStartDay_ = _1.WeekStartDay_;
		StartTime_ = _1.StartTime_;
		EndDay_ = _1.EndDay_;
		EndTime_ = _1.EndTime_;
		ActivityId_ = _1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildActivityScheduleInfo Clone()
	{
		return new ConfigDataGuildActivityScheduleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildActivityScheduleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildActivityScheduleInfo _1)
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
		if (ActivityType != _1.ActivityType)
		{
			return false;
		}
		if (WeekStartDay != _1.WeekStartDay)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndDay != _1.EndDay)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ActivityType != GuildActivityType.GuildActivityType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ActivityType);
		}
		if (WeekStartDay != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(WeekStartDay);
		}
		if (StartTime.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(StartTime);
		}
		if (EndDay != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(EndDay);
		}
		if (EndTime.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(EndTime);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ActivityId);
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
	public void MergeFrom(ConfigDataGuildActivityScheduleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ActivityType != GuildActivityType.GuildActivityType_Unknow)
			{
				ActivityType = _1.ActivityType;
			}
			if (_1.WeekStartDay != 0)
			{
				WeekStartDay = _1.WeekStartDay;
			}
			if (_1.StartTime.Length != 0)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndDay != 0)
			{
				EndDay = _1.EndDay;
			}
			if (_1.EndTime.Length != 0)
			{
				EndTime = _1.EndTime;
			}
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				ActivityType_ = (GuildActivityType)_1.ReadEnum();
				break;
			case 32u:
				WeekStartDay = _1.ReadInt32();
				break;
			case 42u:
				StartTime = string.Intern(_1.ReadString());
				break;
			case 48u:
				EndDay = _1.ReadInt32();
				break;
			case 58u:
				EndTime = string.Intern(_1.ReadString());
				break;
			case 64u:
				ActivityId = _1.ReadInt32();
				break;
			}
		}
	}
}
