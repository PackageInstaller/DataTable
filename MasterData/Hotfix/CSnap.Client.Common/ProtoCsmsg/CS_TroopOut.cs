using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_TroopOut : IMessage<CS_TroopOut>, IMessage, IEquatable<CS_TroopOut>, IDeepCloneable<CS_TroopOut>
{
	private static readonly MessageParser<CS_TroopOut> _parser = new MessageParser<CS_TroopOut>(() => new CS_TroopOut());

	private UnknownFieldSet _unknownFields;

	public const int TroopIndexFieldNumber = 1;

	private int troopIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_TroopOut> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TroopIndex
	{
		get
		{
			return troopIndex_;
		}
		set
		{
			troopIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_TroopOut()
	{
	}

	[DebuggerNonUserCode]
	public CS_TroopOut(CS_TroopOut other)
		: this()
	{
		troopIndex_ = other.troopIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_TroopOut Clone()
	{
		return new CS_TroopOut(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_TroopOut);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_TroopOut other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TroopIndex != other.TroopIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TroopIndex != 0)
		{
			num ^= TroopIndex.GetHashCode();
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
		if (TroopIndex != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TroopIndex);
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
		if (TroopIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TroopIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_TroopOut other)
	{
		if (other != null)
		{
			if (other.TroopIndex != 0)
			{
				TroopIndex = other.TroopIndex;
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
				TroopIndex = input.ReadInt32();
			}
		}
	}
}
