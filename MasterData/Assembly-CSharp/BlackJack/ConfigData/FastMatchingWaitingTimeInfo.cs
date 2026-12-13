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
	public FastMatchingWaitingTimeInfo(FastMatchingWaitingTimeInfo _1)
		: this()
	{
		WaitingTime_ = _1.WaitingTime_;
		Min_ = _1.Min_;
		Max_ = _1.Max_;
		Range_ = _1.Range_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FastMatchingWaitingTimeInfo Clone()
	{
		return new FastMatchingWaitingTimeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FastMatchingWaitingTimeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(FastMatchingWaitingTimeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (WaitingTime != _1.WaitingTime)
		{
			return false;
		}
		if (Min != _1.Min)
		{
			return false;
		}
		if (Max != _1.Max)
		{
			return false;
		}
		if (Range != _1.Range)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (WaitingTime != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(WaitingTime);
		}
		if (Min != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Min);
		}
		if (Max != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Max);
		}
		if (Range != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Range);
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
	public void MergeFrom(FastMatchingWaitingTimeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.WaitingTime != 0)
			{
				WaitingTime = _1.WaitingTime;
			}
			if (_1.Min != 0)
			{
				Min = _1.Min;
			}
			if (_1.Max != 0)
			{
				Max = _1.Max;
			}
			if (_1.Range != 0)
			{
				Range = _1.Range;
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
				WaitingTime = _1.ReadInt32();
				break;
			case 16u:
				Min = _1.ReadInt32();
				break;
			case 24u:
				Max = _1.ReadInt32();
				break;
			case 32u:
				Range = _1.ReadInt32();
				break;
			}
		}
	}
}
