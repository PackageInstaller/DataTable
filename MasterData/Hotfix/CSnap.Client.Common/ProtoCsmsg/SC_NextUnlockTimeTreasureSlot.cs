using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NextUnlockTimeTreasureSlot : IMessage<SC_NextUnlockTimeTreasureSlot>, IMessage, IEquatable<SC_NextUnlockTimeTreasureSlot>, IDeepCloneable<SC_NextUnlockTimeTreasureSlot>
{
	private static readonly MessageParser<SC_NextUnlockTimeTreasureSlot> _parser = new MessageParser<SC_NextUnlockTimeTreasureSlot>(() => new SC_NextUnlockTimeTreasureSlot());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int UnlockChestIdQueueFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_unlockChestIdQueue_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> unlockChestIdQueue_ = new RepeatedField<int>();

	public const int StartTimeFieldNumber = 3;

	private long startTime_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NextUnlockTimeTreasureSlot> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TreasureChestReflection.Descriptor.MessageTypes.get_Item(14);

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
	public RepeatedField<int> UnlockChestIdQueue => unlockChestIdQueue_;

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
	public SC_NextUnlockTimeTreasureSlot()
	{
	}

	[DebuggerNonUserCode]
	public SC_NextUnlockTimeTreasureSlot(SC_NextUnlockTimeTreasureSlot other)
		: this()
	{
		errorCode_ = other.errorCode_;
		unlockChestIdQueue_ = other.unlockChestIdQueue_.Clone();
		startTime_ = other.startTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NextUnlockTimeTreasureSlot Clone()
	{
		return new SC_NextUnlockTimeTreasureSlot(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NextUnlockTimeTreasureSlot);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NextUnlockTimeTreasureSlot other)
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
		if (!unlockChestIdQueue_.Equals(other.unlockChestIdQueue_))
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
		num ^= unlockChestIdQueue_.GetHashCode();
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
		unlockChestIdQueue_.WriteTo(output, _repeated_unlockChestIdQueue_codec);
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
		num += unlockChestIdQueue_.CalculateSize(_repeated_unlockChestIdQueue_codec);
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
	public void MergeFrom(SC_NextUnlockTimeTreasureSlot other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			unlockChestIdQueue_.Add(other.unlockChestIdQueue_);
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
			case 18u:
				unlockChestIdQueue_.AddEntriesFrom(input, _repeated_unlockChestIdQueue_codec);
				break;
			case 24u:
				StartTime = input.ReadInt64();
				break;
			}
		}
	}
}
