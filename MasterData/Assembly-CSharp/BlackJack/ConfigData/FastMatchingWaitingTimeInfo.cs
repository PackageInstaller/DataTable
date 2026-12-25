using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class FastMatchingWaitingTimeInfo : IMessage<FastMatchingWaitingTimeInfo>, IMessage, IEquatable<FastMatchingWaitingTimeInfo>, IDeepCloneable<FastMatchingWaitingTimeInfo>
{
	private static readonly MessageParser<FastMatchingWaitingTimeInfo> _parser = new MessageParser<FastMatchingWaitingTimeInfo>(() => new FastMatchingWaitingTimeInfo());

	private UnknownFieldSet _unknownFields;

	public const int WaitingTimeFieldNumber = 1;

	private int WaitingTime_;

	public const int MinFieldNumber = 2;

	private int Min_;

	public const int MaxFieldNumber = 3;

	private int Max_;

	public const int RangeFieldNumber = 4;

	private int Range_;

	[DebuggerNonUserCode]
	public static MessageParser<FastMatchingWaitingTimeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(94);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int WaitingTime
	{
		get
		{
			return WaitingTime_;
		}
		set
		{
			WaitingTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Min
	{
		get
		{
			return Min_;
		}
		set
		{
			Min_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Max
	{
		get
		{
			return Max_;
		}
		set
		{
			Max_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Range
	{
		get
		{
			return Range_;
		}
		set
		{
			Range_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FastMatchingWaitingTimeInfo()
	{
	}

	[DebuggerNonUserCode]
	public FastMatchingWaitingTimeInfo(FastMatchingWaitingTimeInfo p1)
		: this()
	{
		WaitingTime_ = p1.WaitingTime_;
		Min_ = p1.Min_;
		Max_ = p1.Max_;
		Range_ = p1.Range_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FastMatchingWaitingTimeInfo Clone()
	{
		return new FastMatchingWaitingTimeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FastMatchingWaitingTimeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(FastMatchingWaitingTimeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (WaitingTime != p1.WaitingTime)
		{
			return false;
		}
		if (Min != p1.Min)
		{
			return false;
		}
		if (Max != p1.Max)
		{
			return false;
		}
		if (Range != p1.Range)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (WaitingTime != 0)
		{
			num ^= WaitingTime.GetHashCode();
		}
		if (Min != 0)
		{
			num ^= Min.GetHashCode();
		}
		if (Max != 0)
		{
			num ^= Max.GetHashCode();
		}
		if (Range != 0)
		{
			num ^= Range.GetHashCode();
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
		if (WaitingTime != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(WaitingTime);
		}
		if (Min != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Min);
		}
		if (Max != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Max);
		}
		if (Range != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Range);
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
		if (WaitingTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaitingTime);
		}
		if (Min != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Min);
		}
		if (Max != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Max);
		}
		if (Range != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Range);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FastMatchingWaitingTimeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.WaitingTime != 0)
			{
				WaitingTime = p1.WaitingTime;
			}
			if (p1.Min != 0)
			{
				Min = p1.Min;
			}
			if (p1.Max != 0)
			{
				Max = p1.Max;
			}
			if (p1.Range != 0)
			{
				Range = p1.Range;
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
				WaitingTime = p1.ReadInt32();
				break;
			case 16u:
				Min = p1.ReadInt32();
				break;
			case 24u:
				Max = p1.ReadInt32();
				break;
			case 32u:
				Range = p1.ReadInt32();
				break;
			}
		}
	}
}
