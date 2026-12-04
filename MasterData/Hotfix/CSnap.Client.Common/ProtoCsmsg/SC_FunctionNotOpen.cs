using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_FunctionNotOpen : IMessage<SC_FunctionNotOpen>, IMessage, IEquatable<SC_FunctionNotOpen>, IDeepCloneable<SC_FunctionNotOpen>
{
	private static readonly MessageParser<SC_FunctionNotOpen> _parser = new MessageParser<SC_FunctionNotOpen>(() => new SC_FunctionNotOpen());

	private UnknownFieldSet _unknownFields;

	public const int FFieldNumber = 1;

	private int f_;

	public const int MsgIdFieldNumber = 2;

	private uint msgId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_FunctionNotOpen> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FunctionReflection.Descriptor.MessageTypes.get_Item(1);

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
	public uint MsgId
	{
		get
		{
			return msgId_;
		}
		set
		{
			msgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_FunctionNotOpen()
	{
	}

	[DebuggerNonUserCode]
	public SC_FunctionNotOpen(SC_FunctionNotOpen other)
		: this()
	{
		f_ = other.f_;
		msgId_ = other.msgId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_FunctionNotOpen Clone()
	{
		return new SC_FunctionNotOpen(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_FunctionNotOpen);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_FunctionNotOpen other)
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
		if (MsgId != other.MsgId)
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
		if (MsgId != 0)
		{
			num ^= MsgId.GetHashCode();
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
		if (MsgId != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(MsgId);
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
		if (MsgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MsgId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_FunctionNotOpen other)
	{
		if (other != null)
		{
			if (other.F != 0)
			{
				F = other.F;
			}
			if (other.MsgId != 0)
			{
				MsgId = other.MsgId;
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
				F = input.ReadInt32();
				break;
			case 16u:
				MsgId = input.ReadUInt32();
				break;
			}
		}
	}
}
