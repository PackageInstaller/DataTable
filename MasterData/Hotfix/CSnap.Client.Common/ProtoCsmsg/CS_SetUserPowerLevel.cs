using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_SetUserPowerLevel : IMessage<CS_SetUserPowerLevel>, IMessage, IEquatable<CS_SetUserPowerLevel>, IDeepCloneable<CS_SetUserPowerLevel>
{
	private static readonly MessageParser<CS_SetUserPowerLevel> _parser = new MessageParser<CS_SetUserPowerLevel>(() => new CS_SetUserPowerLevel());

	private UnknownFieldSet _unknownFields;

	public const int PowerLevelFieldNumber = 1;

	private int powerLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_SetUserPowerLevel> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(47);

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
	public CS_SetUserPowerLevel()
	{
	}

	[DebuggerNonUserCode]
	public CS_SetUserPowerLevel(CS_SetUserPowerLevel other)
		: this()
	{
		powerLevel_ = other.powerLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_SetUserPowerLevel Clone()
	{
		return new CS_SetUserPowerLevel(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_SetUserPowerLevel);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_SetUserPowerLevel other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_SetUserPowerLevel other)
	{
		if (other != null)
		{
			if (other.PowerLevel != 0)
			{
				PowerLevel = other.PowerLevel;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				PowerLevel = input.ReadInt32();
			}
		}
	}
}
