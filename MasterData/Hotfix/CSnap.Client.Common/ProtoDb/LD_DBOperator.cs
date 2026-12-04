using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class LD_DBOperator : IMessage<LD_DBOperator>, IMessage, IEquatable<LD_DBOperator>, IDeepCloneable<LD_DBOperator>
{
	private static readonly MessageParser<LD_DBOperator> _parser = new MessageParser<LD_DBOperator>(() => new LD_DBOperator());

	private UnknownFieldSet _unknownFields;

	public const int FcIdFieldNumber = 1;

	private ulong fcId_;

	public const int SqlFieldNumber = 2;

	private string sql_ = "";

	public const int OpFieldNumber = 3;

	private DB_OPERATOR op_;

	public const int ArgsFieldNumber = 4;

	private static readonly FieldCodec<DBArgs> _repeated_args_codec = FieldCodec.ForMessage(34u, DBArgs.Parser);

	private readonly RepeatedField<DBArgs> args_ = new RepeatedField<DBArgs>();

	public const int ModIdFieldNumber = 5;

	private ulong modId_;

	[DebuggerNonUserCode]
	public static MessageParser<LD_DBOperator> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DbReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong FcId
	{
		get
		{
			return fcId_;
		}
		set
		{
			fcId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Sql
	{
		get
		{
			return sql_;
		}
		set
		{
			sql_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public DB_OPERATOR Op
	{
		get
		{
			return op_;
		}
		set
		{
			op_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DBArgs> Args => args_;

	[DebuggerNonUserCode]
	public ulong ModId
	{
		get
		{
			return modId_;
		}
		set
		{
			modId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LD_DBOperator()
	{
	}

	[DebuggerNonUserCode]
	public LD_DBOperator(LD_DBOperator other)
		: this()
	{
		fcId_ = other.fcId_;
		sql_ = other.sql_;
		op_ = other.op_;
		args_ = other.args_.Clone();
		modId_ = other.modId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public LD_DBOperator Clone()
	{
		return new LD_DBOperator(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as LD_DBOperator);
	}

	[DebuggerNonUserCode]
	public bool Equals(LD_DBOperator other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FcId != other.FcId)
		{
			return false;
		}
		if (Sql != other.Sql)
		{
			return false;
		}
		if (Op != other.Op)
		{
			return false;
		}
		if (!args_.Equals(other.args_))
		{
			return false;
		}
		if (ModId != other.ModId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FcId != 0L)
		{
			num ^= FcId.GetHashCode();
		}
		if (Sql.Length != 0)
		{
			num ^= Sql.GetHashCode();
		}
		if (Op != DB_OPERATOR.DbOpNone)
		{
			num ^= Op.GetHashCode();
		}
		num ^= args_.GetHashCode();
		if (ModId != 0L)
		{
			num ^= ModId.GetHashCode();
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
		if (FcId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(FcId);
		}
		if (Sql.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Sql);
		}
		if (Op != DB_OPERATOR.DbOpNone)
		{
			output.WriteRawTag(24);
			output.WriteEnum((int)Op);
		}
		args_.WriteTo(output, _repeated_args_codec);
		if (ModId != 0L)
		{
			output.WriteRawTag(40);
			output.WriteUInt64(ModId);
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
		if (FcId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(FcId);
		}
		if (Sql.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Sql);
		}
		if (Op != DB_OPERATOR.DbOpNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Op);
		}
		num += args_.CalculateSize(_repeated_args_codec);
		if (ModId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ModId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LD_DBOperator other)
	{
		if (other != null)
		{
			if (other.FcId != 0L)
			{
				FcId = other.FcId;
			}
			if (other.Sql.Length != 0)
			{
				Sql = other.Sql;
			}
			if (other.Op != DB_OPERATOR.DbOpNone)
			{
				Op = other.Op;
			}
			args_.Add(other.args_);
			if (other.ModId != 0L)
			{
				ModId = other.ModId;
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
				FcId = input.ReadUInt64();
				break;
			case 18u:
				Sql = input.ReadString();
				break;
			case 24u:
				Op = (DB_OPERATOR)input.ReadEnum();
				break;
			case 34u:
				args_.AddEntriesFrom(input, _repeated_args_codec);
				break;
			case 40u:
				ModId = input.ReadUInt64();
				break;
			}
		}
	}
}
