using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SpringFestivalPrayerMissionAcceptNtf : IMessage<SpringFestivalPrayerMissionAcceptNtf>, IMessage, IEquatable<SpringFestivalPrayerMissionAcceptNtf>, IDeepCloneable<SpringFestivalPrayerMissionAcceptNtf>
{
	private static readonly MessageParser<SpringFestivalPrayerMissionAcceptNtf> _parser = new MessageParser<SpringFestivalPrayerMissionAcceptNtf>(() => new SpringFestivalPrayerMissionAcceptNtf());

	private UnknownFieldSet _unknownFields;

	public const int DayFieldNumber = 1;

	private int Day_;

	public const int MissionIdFieldNumber = 2;

	private int MissionId_;

	[DebuggerNonUserCode]
	public static MessageParser<SpringFestivalPrayerMissionAcceptNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Day
	{
		get
		{
			return Day_;
		}
		set
		{
			Day_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MissionId
	{
		get
		{
			return MissionId_;
		}
		set
		{
			MissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SpringFestivalPrayerMissionAcceptNtf()
	{
	}

	[DebuggerNonUserCode]
	public SpringFestivalPrayerMissionAcceptNtf(SpringFestivalPrayerMissionAcceptNtf p1)
		: this()
	{
		Day_ = p1.Day_;
		MissionId_ = p1.MissionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SpringFestivalPrayerMissionAcceptNtf Clone()
	{
		return new SpringFestivalPrayerMissionAcceptNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SpringFestivalPrayerMissionAcceptNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SpringFestivalPrayerMissionAcceptNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Day != p1.Day)
		{
			return false;
		}
		if (MissionId != p1.MissionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Day != 0)
		{
			num ^= Day.GetHashCode();
		}
		if (MissionId != 0)
		{
			num ^= MissionId.GetHashCode();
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
		if (Day != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Day);
		}
		if (MissionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MissionId);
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
		if (Day != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Day);
		}
		if (MissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SpringFestivalPrayerMissionAcceptNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Day != 0)
			{
				Day = p1.Day;
			}
			if (p1.MissionId != 0)
			{
				MissionId = p1.MissionId;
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
			case 8u:
				Day = p1.ReadInt32();
				break;
			case 16u:
				MissionId = p1.ReadInt32();
				break;
			}
		}
	}
}
