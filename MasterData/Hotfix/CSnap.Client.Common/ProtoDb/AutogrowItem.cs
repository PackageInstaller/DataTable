using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class AutogrowItem : IMessage<AutogrowItem>, IMessage, IEquatable<AutogrowItem>, IDeepCloneable<AutogrowItem>
{
	private static readonly MessageParser<AutogrowItem> _parser = new MessageParser<AutogrowItem>(() => new AutogrowItem());

	private UnknownFieldSet _unknownFields;

	public const int LastGrowTimeFieldNumber = 1;

	private long lastGrowTime_;

	public const int LastGrowModTimeFieldNumber = 2;

	private long lastGrowModTime_;

	public const int IntervalGrowNumFieldNumber = 3;

	private int intervalGrowNum_;

	public const int MaxCountFieldNumber = 4;

	private long maxCount_;

	[DebuggerNonUserCode]
	public static MessageParser<AutogrowItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long LastGrowTime
	{
		get
		{
			return lastGrowTime_;
		}
		set
		{
			lastGrowTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastGrowModTime
	{
		get
		{
			return lastGrowModTime_;
		}
		set
		{
			lastGrowModTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IntervalGrowNum
	{
		get
		{
			return intervalGrowNum_;
		}
		set
		{
			intervalGrowNum_ = value;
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
	public AutogrowItem()
	{
	}

	[DebuggerNonUserCode]
	public AutogrowItem(AutogrowItem other)
		: this()
	{
		lastGrowTime_ = other.lastGrowTime_;
		lastGrowModTime_ = other.lastGrowModTime_;
		intervalGrowNum_ = other.intervalGrowNum_;
		maxCount_ = other.maxCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public AutogrowItem Clone()
	{
		return new AutogrowItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as AutogrowItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(AutogrowItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LastGrowTime != other.LastGrowTime)
		{
			return false;
		}
		if (LastGrowModTime != other.LastGrowModTime)
		{
			return false;
		}
		if (IntervalGrowNum != other.IntervalGrowNum)
		{
			return false;
		}
		if (MaxCount != other.MaxCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LastGrowTime != 0L)
		{
			num ^= LastGrowTime.GetHashCode();
		}
		if (LastGrowModTime != 0L)
		{
			num ^= LastGrowModTime.GetHashCode();
		}
		if (IntervalGrowNum != 0)
		{
			num ^= IntervalGrowNum.GetHashCode();
		}
		if (MaxCount != 0L)
		{
			num ^= MaxCount.GetHashCode();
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
		if (LastGrowTime != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(LastGrowTime);
		}
		if (LastGrowModTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(LastGrowModTime);
		}
		if (IntervalGrowNum != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(IntervalGrowNum);
		}
		if (MaxCount != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(MaxCount);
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
		if (LastGrowTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastGrowTime);
		}
		if (LastGrowModTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastGrowModTime);
		}
		if (IntervalGrowNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IntervalGrowNum);
		}
		if (MaxCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MaxCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AutogrowItem other)
	{
		if (other != null)
		{
			if (other.LastGrowTime != 0L)
			{
				LastGrowTime = other.LastGrowTime;
			}
			if (other.LastGrowModTime != 0L)
			{
				LastGrowModTime = other.LastGrowModTime;
			}
			if (other.IntervalGrowNum != 0)
			{
				IntervalGrowNum = other.IntervalGrowNum;
			}
			if (other.MaxCount != 0L)
			{
				MaxCount = other.MaxCount;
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
				LastGrowTime = input.ReadInt64();
				break;
			case 16u:
				LastGrowModTime = input.ReadInt64();
				break;
			case 24u:
				IntervalGrowNum = input.ReadInt32();
				break;
			case 32u:
				MaxCount = input.ReadInt64();
				break;
			}
		}
	}
}
