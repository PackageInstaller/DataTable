using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_FunctionOpenTipped : IMessage<CS_FunctionOpenTipped>, IMessage, IEquatable<CS_FunctionOpenTipped>, IDeepCloneable<CS_FunctionOpenTipped>
{
	private static readonly MessageParser<CS_FunctionOpenTipped> _parser = new MessageParser<CS_FunctionOpenTipped>(() => new CS_FunctionOpenTipped());

	private UnknownFieldSet _unknownFields;

	public const int FFieldNumber = 1;

	private int f_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_FunctionOpenTipped> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FunctionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int F
	{
		get
		{
			return f_;
		}
		set
		{
			f_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_FunctionOpenTipped()
	{
	}

	[DebuggerNonUserCode]
	public CS_FunctionOpenTipped(CS_FunctionOpenTipped other)
		: this()
	{
		f_ = other.f_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_FunctionOpenTipped Clone()
	{
		return new CS_FunctionOpenTipped(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_FunctionOpenTipped);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_FunctionOpenTipped other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (F != other.F)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (F != 0)
		{
			num ^= F.GetHashCode();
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
		if (F != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(F);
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
		if (F != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(F);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_FunctionOpenTipped other)
	{
		if (other != null)
		{
			if (other.F != 0)
			{
				F = other.F;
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
				F = input.ReadInt32();
			}
		}
	}
}
