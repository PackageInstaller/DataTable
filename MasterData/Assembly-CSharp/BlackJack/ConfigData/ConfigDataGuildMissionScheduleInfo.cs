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
	public ConfigDataGuildMissionScheduleInfo(ConfigDataGuildMissionScheduleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		WeekStartDay_ = _1.WeekStartDay_;
		StartTime_ = _1.StartTime_;
		TotalDuration_ = _1.TotalDuration_;
		MissionGroupList_ = _1.MissionGroupList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildMissionScheduleInfo Clone()
	{
		return new ConfigDataGuildMissionScheduleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildMissionScheduleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildMissionScheduleInfo _1)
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
		if (WeekStartDay != _1.WeekStartDay)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (TotalDuration != _1.TotalDuration)
		{
			return false;
		}
		if (!MissionGroupList_.Equals(_1.MissionGroupList_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (WeekStartDay != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WeekStartDay);
		}
		if (StartTime.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(StartTime);
		}
		if (TotalDuration != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TotalDuration);
		}
		MissionGroupList_.WriteTo(_1, _repeated_MissionGroupList_codec);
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
	public void MergeFrom(ConfigDataGuildMissionScheduleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.WeekStartDay != 0)
		{
			WeekStartDay = _1.WeekStartDay;
		}
		if (_1.StartTime.Length != 0)
		{
			StartTime = _1.StartTime;
		}
		if (_1.TotalDuration != 0)
		{
			TotalDuration = _1.TotalDuration;
		}
		if (MissionGroupList_ == CommonFields.DefaultInts)
		{
			MissionGroupList_ = CommonFields.TempInts;
			MissionGroupList_.Add(_1.MissionGroupList_);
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
			MissionGroupList_.Add(_1.MissionGroupList_);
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
				WeekStartDay = _1.ReadInt32();
				break;
			case 34u:
				StartTime = string.Intern(_1.ReadString());
				break;
			case 40u:
				TotalDuration = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (MissionGroupList_ == CommonFields.DefaultInts)
				{
					MissionGroupList_ = CommonFields.TempInts;
					MissionGroupList_.AddEntriesFrom(_1, _repeated_MissionGroupList_codec);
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
					MissionGroupList_.AddEntriesFrom(_1, _repeated_MissionGroupList_codec);
				}
				break;
			}
		}
	}
}
