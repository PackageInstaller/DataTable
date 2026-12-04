using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ExchangeRoomPos : IMessage<SC_ExchangeRoomPos>, IMessage, IEquatable<SC_ExchangeRoomPos>, IDeepCloneable<SC_ExchangeRoomPos>
{
	private static readonly MessageParser<SC_ExchangeRoomPos> _parser = new MessageParser<SC_ExchangeRoomPos>(() => new SC_ExchangeRoomPos());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int LaunchPosIndexFieldNumber = 2;

	private int launchPosIndex_;

	public const int TargetPosIndexFieldNumber = 3;

	private int targetPosIndex_;

	public const int TimeLimitFieldNumber = 4;

	private long timeLimit_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ExchangeRoomPos> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(20);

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
	public int LaunchPosIndex
	{
		get
		{
			return launchPosIndex_;
		}
		set
		{
			launchPosIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetPosIndex
	{
		get
		{
			return targetPosIndex_;
		}
		set
		{
			targetPosIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long TimeLimit
	{
		get
		{
			return timeLimit_;
		}
		set
		{
			timeLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_ExchangeRoomPos()
	{
	}

	[DebuggerNonUserCode]
	public SC_ExchangeRoomPos(SC_ExchangeRoomPos other)
		: this()
	{
		errorCode_ = other.errorCode_;
		launchPosIndex_ = other.launchPosIndex_;
		targetPosIndex_ = other.targetPosIndex_;
		timeLimit_ = other.timeLimit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ExchangeRoomPos Clone()
	{
		return new SC_ExchangeRoomPos(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ExchangeRoomPos);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ExchangeRoomPos other)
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
		if (LaunchPosIndex != other.LaunchPosIndex)
		{
			return false;
		}
		if (TargetPosIndex != other.TargetPosIndex)
		{
			return false;
		}
		if (TimeLimit != other.TimeLimit)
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
		if (LaunchPosIndex != 0)
		{
			num ^= LaunchPosIndex.GetHashCode();
		}
		if (TargetPosIndex != 0)
		{
			num ^= TargetPosIndex.GetHashCode();
		}
		if (TimeLimit != 0L)
		{
			num ^= TimeLimit.GetHashCode();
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
		if (LaunchPosIndex != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(LaunchPosIndex);
		}
		if (TargetPosIndex != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(TargetPosIndex);
		}
		if (TimeLimit != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(TimeLimit);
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
		if (LaunchPosIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LaunchPosIndex);
		}
		if (TargetPosIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetPosIndex);
		}
		if (TimeLimit != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TimeLimit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ExchangeRoomPos other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.LaunchPosIndex != 0)
			{
				LaunchPosIndex = other.LaunchPosIndex;
			}
			if (other.TargetPosIndex != 0)
			{
				TargetPosIndex = other.TargetPosIndex;
			}
			if (other.TimeLimit != 0L)
			{
				TimeLimit = other.TimeLimit;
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
				LaunchPosIndex = input.ReadInt32();
				break;
			case 24u:
				TargetPosIndex = input.ReadInt32();
				break;
			case 32u:
				TimeLimit = input.ReadInt64();
				break;
			}
		}
	}
}
