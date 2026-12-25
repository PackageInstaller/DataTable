using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class MatchTimeInfo : IMessage<MatchTimeInfo>, IMessage, IEquatable<MatchTimeInfo>, IDeepCloneable<MatchTimeInfo>
{
	private static readonly MessageParser<MatchTimeInfo> _parser = new MessageParser<MatchTimeInfo>(() => new MatchTimeInfo());

	private UnknownFieldSet _unknownFields;

	public const int BeginWeekDayFieldNumber = 1;

	private int BeginWeekDay_;

	public const int BeginTimeFieldNumber = 2;

	private int BeginTime_;

	public const int EndWeekDayFieldNumber = 3;

	private int EndWeekDay_;

	public const int EndTimeFieldNumber = 4;

	private int EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<MatchTimeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(149);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BeginWeekDay
	{
		get
		{
			return BeginWeekDay_;
		}
		set
		{
			BeginWeekDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BeginTime
	{
		get
		{
			return BeginTime_;
		}
		set
		{
			BeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndWeekDay
	{
		get
		{
			return EndWeekDay_;
		}
		set
		{
			EndWeekDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MatchTimeInfo()
	{
	}

	[DebuggerNonUserCode]
	public MatchTimeInfo(MatchTimeInfo p1)
		: this()
	{
		BeginWeekDay_ = p1.BeginWeekDay_;
		BeginTime_ = p1.BeginTime_;
		EndWeekDay_ = p1.EndWeekDay_;
		EndTime_ = p1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MatchTimeInfo Clone()
	{
		return new MatchTimeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MatchTimeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MatchTimeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BeginWeekDay != p1.BeginWeekDay)
		{
			return false;
		}
		if (BeginTime != p1.BeginTime)
		{
			return false;
		}
		if (EndWeekDay != p1.EndWeekDay)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BeginWeekDay != 0)
		{
			num ^= BeginWeekDay.GetHashCode();
		}
		if (BeginTime != 0)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndWeekDay != 0)
		{
			num ^= EndWeekDay.GetHashCode();
		}
		if (EndTime != 0)
		{
			num ^= EndTime.GetHashCode();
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
		if (BeginWeekDay != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BeginWeekDay);
		}
		if (BeginTime != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BeginTime);
		}
		if (EndWeekDay != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EndWeekDay);
		}
		if (EndTime != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EndTime);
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
		if (BeginWeekDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeginWeekDay);
		}
		if (BeginTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeginTime);
		}
		if (EndWeekDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndWeekDay);
		}
		if (EndTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MatchTimeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.BeginWeekDay != 0)
			{
				BeginWeekDay = p1.BeginWeekDay;
			}
			if (p1.BeginTime != 0)
			{
				BeginTime = p1.BeginTime;
			}
			if (p1.EndWeekDay != 0)
			{
				EndWeekDay = p1.EndWeekDay;
			}
			if (p1.EndTime != 0)
			{
				EndTime = p1.EndTime;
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
				BeginWeekDay = p1.ReadInt32();
				break;
			case 16u:
				BeginTime = p1.ReadInt32();
				break;
			case 24u:
				EndWeekDay = p1.ReadInt32();
				break;
			case 32u:
				EndTime = p1.ReadInt32();
				break;
			}
		}
	}
}
