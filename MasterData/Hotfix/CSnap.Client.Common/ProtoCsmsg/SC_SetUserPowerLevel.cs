using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_SetUserPowerLevel : IMessage<SC_SetUserPowerLevel>, IMessage, IEquatable<SC_SetUserPowerLevel>, IDeepCloneable<SC_SetUserPowerLevel>
{
	private static readonly MessageParser<SC_SetUserPowerLevel> _parser = new MessageParser<SC_SetUserPowerLevel>(() => new SC_SetUserPowerLevel());

	private UnknownFieldSet _unknownFields;

	public const int PowerLevelFieldNumber = 1;

	private int powerLevel_;

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_SetUserPowerLevel> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PowerLevel
	{
		get
		{
			return powerLevel_;
		}
		set
		{
			powerLevel_ = value;
		}
	}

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
	public SC_SetUserPowerLevel()
	{
	}

	[DebuggerNonUserCode]
	public SC_SetUserPowerLevel(SC_SetUserPowerLevel other)
		: this()
	{
		powerLevel_ = other.powerLevel_;
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SetUserPowerLevel Clone()
	{
		return new SC_SetUserPowerLevel(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SetUserPowerLevel);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SetUserPowerLevel other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PowerLevel != other.PowerLevel)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PowerLevel != 0)
		{
			num ^= PowerLevel.GetHashCode();
		}
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (PowerLevel != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(PowerLevel);
		}
		if (ErrorCode != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ErrorCode);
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
		if (PowerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PowerLevel);
		}
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_SetUserPowerLevel other)
	{
		if (other != null)
		{
			if (other.PowerLevel != 0)
			{
				PowerLevel = other.PowerLevel;
			}
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				PowerLevel = input.ReadInt32();
				break;
			case 16u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
