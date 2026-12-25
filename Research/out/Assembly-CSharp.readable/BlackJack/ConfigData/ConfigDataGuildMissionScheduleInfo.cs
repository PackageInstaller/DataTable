using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildMissionScheduleInfo : IMessage<ConfigDataGuildMissionScheduleInfo>, IMessage, IEquatable<ConfigDataGuildMissionScheduleInfo>, IDeepCloneable<ConfigDataGuildMissionScheduleInfo>
{
	private static readonly MessageParser<ConfigDataGuildMissionScheduleInfo> _parser = new MessageParser<ConfigDataGuildMissionScheduleInfo>(() => new ConfigDataGuildMissionScheduleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WeekStartDayFieldNumber = 3;

	private int WeekStartDay_;

	public const int StartTimeFieldNumber = 4;

	private string StartTime_ = "";

	public const int TotalDurationFieldNumber = 5;

	private int TotalDuration_;

	public const int MissionGroupListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_MissionGroupList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> MissionGroupList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildMissionScheduleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildMissionScheduleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int TotalDuration
	{
		get
		{
			return TotalDuration_;
		}
		set
		{
			TotalDuration_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionGroupList => MissionGroupList_;

	[DebuggerNonUserCode]
	public ConfigDataGuildMissionScheduleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildMissionScheduleInfo(ConfigDataGuildMissionScheduleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		WeekStartDay_ = p1.WeekStartDay_;
		StartTime_ = p1.StartTime_;
		TotalDuration_ = p1.TotalDuration_;
		MissionGroupList_ = p1.MissionGroupList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildMissionScheduleInfo Clone()
	{
		return new ConfigDataGuildMissionScheduleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildMissionScheduleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildMissionScheduleInfo p1)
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
		if (WeekStartDay != p1.WeekStartDay)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (TotalDuration != p1.TotalDuration)
		{
			return false;
		}
		if (!MissionGroupList_.Equals(p1.MissionGroupList_))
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
		if (WeekStartDay != 0)
		{
			num ^= WeekStartDay.GetHashCode();
		}
		if (StartTime.Length != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (TotalDuration != 0)
		{
			num ^= TotalDuration.GetHashCode();
		}
		num ^= MissionGroupList_.GetHashCode();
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
		if (WeekStartDay != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(WeekStartDay);
		}
		if (StartTime.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(StartTime);
		}
		if (TotalDuration != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(TotalDuration);
		}
		MissionGroupList_.WriteTo(p1, _repeated_MissionGroupList_codec);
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
		if (WeekStartDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekStartDay);
		}
		if (StartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTime);
		}
		if (TotalDuration != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalDuration);
		}
		num += MissionGroupList_.CalculateSize(_repeated_MissionGroupList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildMissionScheduleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.WeekStartDay != 0)
		{
			WeekStartDay = p1.WeekStartDay;
		}
		if (p1.StartTime.Length != 0)
		{
			StartTime = p1.StartTime;
		}
		if (p1.TotalDuration != 0)
		{
			TotalDuration = p1.TotalDuration;
		}
		if (MissionGroupList_ == CommonFields.DefaultInts)
		{
			MissionGroupList_ = CommonFields.TempInts;
			MissionGroupList_.Add(p1.MissionGroupList_);
			if (MissionGroupList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionGroupList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionGroupList_.Add(p1.MissionGroupList_);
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
				WeekStartDay = p1.ReadInt32();
				break;
			case 34u:
				StartTime = string.Intern(p1.ReadString());
				break;
			case 40u:
				TotalDuration = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (MissionGroupList_ == CommonFields.DefaultInts)
				{
					MissionGroupList_ = CommonFields.TempInts;
					MissionGroupList_.AddEntriesFrom(p1, _repeated_MissionGroupList_codec);
					if (MissionGroupList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionGroupList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionGroupList_.AddEntriesFrom(p1, _repeated_MissionGroupList_codec);
				}
				break;
			}
		}
	}
}
