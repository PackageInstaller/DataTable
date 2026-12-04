using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class AutogrowItemData : IMessage<AutogrowItemData>, IMessage, IEquatable<AutogrowItemData>, IDeepCloneable<AutogrowItemData>
{
	private static readonly MessageParser<AutogrowItemData> _parser = new MessageParser<AutogrowItemData>(() => new AutogrowItemData());

	private UnknownFieldSet _unknownFields;

	public const int LastIncreaseTimeFieldNumber = 1;

	private long lastIncreaseTime_;

	public const int LastIncreaseModTimeFieldNumber = 2;

	private long lastIncreaseModTime_;

	public const int MaxCountFieldNumber = 3;

	private long maxCount_;

	public const int TotalIntervalFieldNumber = 4;

	private int totalInterval_;

	public const int TotalIntervalGrowCountFieldNumber = 5;

	private int totalIntervalGrowCount_;

	public const int IntervalMinGrowNumFieldNumber = 6;

	private int intervalMinGrowNum_;

	[DebuggerNonUserCode]
	public static MessageParser<AutogrowItemData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long LastIncreaseTime
	{
		get
		{
			return lastIncreaseTime_;
		}
		set
		{
			lastIncreaseTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastIncreaseModTime
	{
		get
		{
			return lastIncreaseModTime_;
		}
		set
		{
			lastIncreaseModTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long MaxCount
	{
		get
		{
			return maxCount_;
		}
		set
		{
			maxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalInterval
	{
		get
		{
			return totalInterval_;
		}
		set
		{
			totalInterval_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalIntervalGrowCount
	{
		get
		{
			return totalIntervalGrowCount_;
		}
		set
		{
			totalIntervalGrowCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IntervalMinGrowNum
	{
		get
		{
			return intervalMinGrowNum_;
		}
		set
		{
			intervalMinGrowNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AutogrowItemData()
	{
	}

	[DebuggerNonUserCode]
	public AutogrowItemData(AutogrowItemData other)
		: this()
	{
		lastIncreaseTime_ = other.lastIncreaseTime_;
		lastIncreaseModTime_ = other.lastIncreaseModTime_;
		maxCount_ = other.maxCount_;
		totalInterval_ = other.totalInterval_;
		totalIntervalGrowCount_ = other.totalIntervalGrowCount_;
		intervalMinGrowNum_ = other.intervalMinGrowNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public AutogrowItemData Clone()
	{
		return new AutogrowItemData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as AutogrowItemData);
	}

	[DebuggerNonUserCode]
	public bool Equals(AutogrowItemData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LastIncreaseTime != other.LastIncreaseTime)
		{
			return false;
		}
		if (LastIncreaseModTime != other.LastIncreaseModTime)
		{
			return false;
		}
		if (MaxCount != other.MaxCount)
		{
			return false;
		}
		if (TotalInterval != other.TotalInterval)
		{
			return false;
		}
		if (TotalIntervalGrowCount != other.TotalIntervalGrowCount)
		{
			return false;
		}
		if (IntervalMinGrowNum != other.IntervalMinGrowNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LastIncreaseTime != 0L)
		{
			num ^= LastIncreaseTime.GetHashCode();
		}
		if (LastIncreaseModTime != 0L)
		{
			num ^= LastIncreaseModTime.GetHashCode();
		}
		if (MaxCount != 0L)
		{
			num ^= MaxCount.GetHashCode();
		}
		if (TotalInterval != 0)
		{
			num ^= TotalInterval.GetHashCode();
		}
		if (TotalIntervalGrowCount != 0)
		{
			num ^= TotalIntervalGrowCount.GetHashCode();
		}
		if (IntervalMinGrowNum != 0)
		{
			num ^= IntervalMinGrowNum.GetHashCode();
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
		if (LastIncreaseTime != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(LastIncreaseTime);
		}
		if (LastIncreaseModTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(LastIncreaseModTime);
		}
		if (MaxCount != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(MaxCount);
		}
		if (TotalInterval != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(TotalInterval);
		}
		if (TotalIntervalGrowCount != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(TotalIntervalGrowCount);
		}
		if (IntervalMinGrowNum != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(IntervalMinGrowNum);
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
		if (LastIncreaseTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastIncreaseTime);
		}
		if (LastIncreaseModTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastIncreaseModTime);
		}
		if (MaxCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MaxCount);
		}
		if (TotalInterval != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalInterval);
		}
		if (TotalIntervalGrowCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalIntervalGrowCount);
		}
		if (IntervalMinGrowNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IntervalMinGrowNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AutogrowItemData other)
	{
		if (other != null)
		{
			if (other.LastIncreaseTime != 0L)
			{
				LastIncreaseTime = other.LastIncreaseTime;
			}
			if (other.LastIncreaseModTime != 0L)
			{
				LastIncreaseModTime = other.LastIncreaseModTime;
			}
			if (other.MaxCount != 0L)
			{
				MaxCount = other.MaxCount;
			}
			if (other.TotalInterval != 0)
			{
				TotalInterval = other.TotalInterval;
			}
			if (other.TotalIntervalGrowCount != 0)
			{
				TotalIntervalGrowCount = other.TotalIntervalGrowCount;
			}
			if (other.IntervalMinGrowNum != 0)
			{
				IntervalMinGrowNum = other.IntervalMinGrowNum;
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
				LastIncreaseTime = input.ReadInt64();
				break;
			case 16u:
				LastIncreaseModTime = input.ReadInt64();
				break;
			case 24u:
				MaxCount = input.ReadInt64();
				break;
			case 32u:
				TotalInterval = input.ReadInt32();
				break;
			case 40u:
				TotalIntervalGrowCount = input.ReadInt32();
				break;
			case 48u:
				IntervalMinGrowNum = input.ReadInt32();
				break;
			}
		}
	}
}
