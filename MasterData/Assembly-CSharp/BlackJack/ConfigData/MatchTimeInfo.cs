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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(146);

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
	public MatchTimeInfo(MatchTimeInfo _1)
		: this()
	{
		BeginWeekDay_ = _1.BeginWeekDay_;
		BeginTime_ = _1.BeginTime_;
		EndWeekDay_ = _1.EndWeekDay_;
		EndTime_ = _1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MatchTimeInfo Clone()
	{
		return new MatchTimeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MatchTimeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MatchTimeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BeginWeekDay != _1.BeginWeekDay)
		{
			return false;
		}
		if (BeginTime != _1.BeginTime)
		{
			return false;
		}
		if (EndWeekDay != _1.EndWeekDay)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BeginWeekDay != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BeginWeekDay);
		}
		if (BeginTime != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BeginTime);
		}
		if (EndWeekDay != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EndWeekDay);
		}
		if (EndTime != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EndTime);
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
	public void MergeFrom(MatchTimeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.BeginWeekDay != 0)
			{
				BeginWeekDay = _1.BeginWeekDay;
			}
			if (_1.BeginTime != 0)
			{
				BeginTime = _1.BeginTime;
			}
			if (_1.EndWeekDay != 0)
			{
				EndWeekDay = _1.EndWeekDay;
			}
			if (_1.EndTime != 0)
			{
				EndTime = _1.EndTime;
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
			case 8u:
				BeginWeekDay = _1.ReadInt32();
				break;
			case 16u:
				BeginTime = _1.ReadInt32();
				break;
			case 24u:
				EndWeekDay = _1.ReadInt32();
				break;
			case 32u:
				EndTime = _1.ReadInt32();
				break;
			}
		}
	}
}
