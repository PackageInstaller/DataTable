using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_SetTreasureSlotStartTime : IMessage<SC_SetTreasureSlotStartTime>, IMessage, IEquatable<SC_SetTreasureSlotStartTime>, IDeepCloneable<SC_SetTreasureSlotStartTime>
{
	private static readonly MessageParser<SC_SetTreasureSlotStartTime> _parser = new MessageParser<SC_SetTreasureSlotStartTime>(() => new SC_SetTreasureSlotStartTime());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int SlotIdFieldNumber = 2;

	private int slotId_;

	public const int StartTimeFieldNumber = 3;

	private long startTime_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_SetTreasureSlotStartTime> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TreasureChestReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return slotId_;
		}
		set
		{
			slotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_SetTreasureSlotStartTime()
	{
	}

	[DebuggerNonUserCode]
	public SC_SetTreasureSlotStartTime(SC_SetTreasureSlotStartTime other)
		: this()
	{
		errorCode_ = other.errorCode_;
		slotId_ = other.slotId_;
		startTime_ = other.startTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SetTreasureSlotStartTime Clone()
	{
		return new SC_SetTreasureSlotStartTime(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SetTreasureSlotStartTime);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SetTreasureSlotStartTime other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (SlotId != other.SlotId)
		{
			return false;
		}
		if (StartTime != other.StartTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (SlotId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(SlotId);
		}
		if (StartTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(StartTime);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_SetTreasureSlotStartTime other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.SlotId != 0)
			{
				SlotId = other.SlotId;
			}
			if (other.StartTime != 0L)
			{
				StartTime = other.StartTime;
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
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				SlotId = input.ReadInt32();
				break;
			case 24u:
				StartTime = input.ReadInt64();
				break;
			}
		}
	}
}
