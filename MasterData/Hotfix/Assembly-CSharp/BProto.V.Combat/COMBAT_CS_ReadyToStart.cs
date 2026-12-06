using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class COMBAT_CS_ReadyToStart : IMessage<COMBAT_CS_ReadyToStart>, IMessage, IEquatable<COMBAT_CS_ReadyToStart>, IDeepCloneable<COMBAT_CS_ReadyToStart>
{
	private static readonly MessageParser<COMBAT_CS_ReadyToStart> _parser = new MessageParser<COMBAT_CS_ReadyToStart>(() => new COMBAT_CS_ReadyToStart());

	private UnknownFieldSet _unknownFields;

	public const int StartFieldNumber = 1;

	private bool start_;

	[DebuggerNonUserCode]
	public static MessageParser<COMBAT_CS_ReadyToStart> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool Start
	{
		get
		{
			return start_;
		}
		set
		{
			start_ = value;
		}
	}

	[DebuggerNonUserCode]
	public COMBAT_CS_ReadyToStart()
	{
	}

	[DebuggerNonUserCode]
	public COMBAT_CS_ReadyToStart(COMBAT_CS_ReadyToStart other)
		: this()
	{
		start_ = other.start_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public COMBAT_CS_ReadyToStart Clone()
	{
		return new COMBAT_CS_ReadyToStart(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as COMBAT_CS_ReadyToStart);
	}

	[DebuggerNonUserCode]
	public bool Equals(COMBAT_CS_ReadyToStart other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Start != other.Start)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Start)
		{
			num ^= Start.GetHashCode();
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
		if (Start)
		{
			output.WriteRawTag(8);
			output.WriteBool(Start);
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
		if (Start)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(COMBAT_CS_ReadyToStart other)
	{
		if (other != null)
		{
			if (other.Start)
			{
				Start = other.Start;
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
				Start = input.ReadBool();
			}
		}
	}
}
