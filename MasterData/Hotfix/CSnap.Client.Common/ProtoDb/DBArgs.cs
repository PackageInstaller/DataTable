using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class DBArgs : IMessage<DBArgs>, IMessage, IEquatable<DBArgs>, IDeepCloneable<DBArgs>
{
	private static readonly MessageParser<DBArgs> _parser = new MessageParser<DBArgs>(() => new DBArgs());

	private UnknownFieldSet _unknownFields;

	public const int ArgsTypeFieldNumber = 1;

	private DB_ARGS_TYPE argsType_;

	public const int ArgsFieldNumber = 2;

	private ByteString args_ = ByteString.Empty;

	[DebuggerNonUserCode]
	public static MessageParser<DBArgs> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DbReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public DB_ARGS_TYPE ArgsType
	{
		get
		{
			return argsType_;
		}
		set
		{
			argsType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ByteString Args
	{
		get
		{
			return args_;
		}
		set
		{
			args_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public DBArgs()
	{
	}

	[DebuggerNonUserCode]
	public DBArgs(DBArgs other)
		: this()
	{
		argsType_ = other.argsType_;
		args_ = other.args_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public DBArgs Clone()
	{
		return new DBArgs(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as DBArgs);
	}

	[DebuggerNonUserCode]
	public bool Equals(DBArgs other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ArgsType != other.ArgsType)
		{
			return false;
		}
		if (Args != other.Args)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ArgsType != DB_ARGS_TYPE.DATNone)
		{
			num ^= ArgsType.GetHashCode();
		}
		if (Args.Length != 0)
		{
			num ^= Args.GetHashCode();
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
		if (ArgsType != DB_ARGS_TYPE.DATNone)
		{
			output.WriteRawTag(8);
			output.WriteEnum((int)ArgsType);
		}
		if (Args.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteBytes(Args);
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
		if (ArgsType != DB_ARGS_TYPE.DATNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ArgsType);
		}
		if (Args.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(Args);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DBArgs other)
	{
		if (other != null)
		{
			if (other.ArgsType != DB_ARGS_TYPE.DATNone)
			{
				ArgsType = other.ArgsType;
			}
			if (other.Args.Length != 0)
			{
				Args = other.Args;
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
				ArgsType = (DB_ARGS_TYPE)input.ReadEnum();
				break;
			case 18u:
				Args = input.ReadBytes();
				break;
			}
		}
	}
}
