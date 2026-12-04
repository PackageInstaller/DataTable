using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ApplyDecoration : IMessage<CS_ApplyDecoration>, IMessage, IEquatable<CS_ApplyDecoration>, IDeepCloneable<CS_ApplyDecoration>
{
	private static readonly MessageParser<CS_ApplyDecoration> _parser = new MessageParser<CS_ApplyDecoration>(() => new CS_ApplyDecoration());

	private UnknownFieldSet _unknownFields;

	public const int DecorationIdFieldNumber = 1;

	private int decorationId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ApplyDecoration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DecorationReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DecorationId
	{
		get
		{
			return decorationId_;
		}
		set
		{
			decorationId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ApplyDecoration()
	{
	}

	[DebuggerNonUserCode]
	public CS_ApplyDecoration(CS_ApplyDecoration other)
		: this()
	{
		decorationId_ = other.decorationId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ApplyDecoration Clone()
	{
		return new CS_ApplyDecoration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ApplyDecoration);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ApplyDecoration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DecorationId != other.DecorationId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DecorationId != 0)
		{
			num ^= DecorationId.GetHashCode();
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
		if (DecorationId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(DecorationId);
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
		if (DecorationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecorationId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ApplyDecoration other)
	{
		if (other != null)
		{
			if (other.DecorationId != 0)
			{
				DecorationId = other.DecorationId;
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
				DecorationId = input.ReadInt32();
			}
		}
	}
}
