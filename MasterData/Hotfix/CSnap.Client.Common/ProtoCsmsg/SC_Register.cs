using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_Register : IMessage<SC_Register>, IMessage, IEquatable<SC_Register>, IDeepCloneable<SC_Register>
{
	private static readonly MessageParser<SC_Register> _parser = new MessageParser<SC_Register>(() => new SC_Register());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int ServerOpenTsFieldNumber = 2;

	private long serverOpenTs_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_Register> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginReflection.Descriptor.MessageTypes.get_Item(1);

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
	public long ServerOpenTs
	{
		get
		{
			return serverOpenTs_;
		}
		set
		{
			serverOpenTs_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_Register()
	{
	}

	[DebuggerNonUserCode]
	public SC_Register(SC_Register other)
		: this()
	{
		errorCode_ = other.errorCode_;
		serverOpenTs_ = other.serverOpenTs_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_Register Clone()
	{
		return new SC_Register(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_Register);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_Register other)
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
		if (ServerOpenTs != other.ServerOpenTs)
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
		if (ServerOpenTs != 0L)
		{
			num ^= ServerOpenTs.GetHashCode();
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
		if (ServerOpenTs != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(ServerOpenTs);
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
		if (ServerOpenTs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ServerOpenTs);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_Register other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.ServerOpenTs != 0L)
			{
				ServerOpenTs = other.ServerOpenTs;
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
				ServerOpenTs = input.ReadInt64();
				break;
			}
		}
	}
}
