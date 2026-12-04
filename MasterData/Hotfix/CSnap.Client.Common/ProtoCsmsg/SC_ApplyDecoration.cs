using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ApplyDecoration : IMessage<SC_ApplyDecoration>, IMessage, IEquatable<SC_ApplyDecoration>, IDeepCloneable<SC_ApplyDecoration>
{
	private static readonly MessageParser<SC_ApplyDecoration> _parser = new MessageParser<SC_ApplyDecoration>(() => new SC_ApplyDecoration());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int DecorationIdFieldNumber = 2;

	private int decorationId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ApplyDecoration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DecorationReflection.Descriptor.MessageTypes.get_Item(3);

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
	public SC_ApplyDecoration()
	{
	}

	[DebuggerNonUserCode]
	public SC_ApplyDecoration(SC_ApplyDecoration other)
		: this()
	{
		errorCode_ = other.errorCode_;
		decorationId_ = other.decorationId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ApplyDecoration Clone()
	{
		return new SC_ApplyDecoration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ApplyDecoration);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ApplyDecoration other)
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (DecorationId != 0)
		{
			output.WriteRawTag(16);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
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
	public void MergeFrom(SC_ApplyDecoration other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				DecorationId = input.ReadInt32();
				break;
			}
		}
	}
}
