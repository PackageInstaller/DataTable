using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class DL_DBOperator : IMessage<DL_DBOperator>, IMessage, IEquatable<DL_DBOperator>, IDeepCloneable<DL_DBOperator>
{
	private static readonly MessageParser<DL_DBOperator> _parser = new MessageParser<DL_DBOperator>(() => new DL_DBOperator());

	private UnknownFieldSet _unknownFields;

	public const int FcIdFieldNumber = 1;

	private ulong fcId_;

	public const int DataFieldNumber = 2;

	private static readonly FieldCodec<DBData> _repeated_data_codec = FieldCodec.ForMessage(18u, DBData.Parser);

	private readonly RepeatedField<DBData> data_ = new RepeatedField<DBData>();

	public const int ErrMsgFieldNumber = 3;

	private string errMsg_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<DL_DBOperator> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DbReflection.Descriptor.MessageTypes.get_Item(3);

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
	public RepeatedField<DBData> Data => data_;

	[DebuggerNonUserCode]
	public string ErrMsg
	{
		get
		{
			return errMsg_;
		}
		set
		{
			errMsg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public DL_DBOperator()
	{
	}

	[DebuggerNonUserCode]
	public DL_DBOperator(DL_DBOperator other)
		: this()
	{
		fcId_ = other.fcId_;
		data_ = other.data_.Clone();
		errMsg_ = other.errMsg_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public DL_DBOperator Clone()
	{
		return new DL_DBOperator(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as DL_DBOperator);
	}

	[DebuggerNonUserCode]
	public bool Equals(DL_DBOperator other)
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
		if (!data_.Equals(other.data_))
		{
			return false;
		}
		if (ErrMsg != other.ErrMsg)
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
		num ^= data_.GetHashCode();
		if (ErrMsg.Length != 0)
		{
			num ^= ErrMsg.GetHashCode();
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
		data_.WriteTo(output, _repeated_data_codec);
		if (ErrMsg.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(ErrMsg);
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
		num += data_.CalculateSize(_repeated_data_codec);
		if (ErrMsg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ErrMsg);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DL_DBOperator other)
	{
		if (other != null)
		{
			if (other.FcId != 0L)
			{
				FcId = other.FcId;
			}
			data_.Add(other.data_);
			if (other.ErrMsg.Length != 0)
			{
				ErrMsg = other.ErrMsg;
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
				data_.AddEntriesFrom(input, _repeated_data_codec);
				break;
			case 26u:
				ErrMsg = input.ReadString();
				break;
			}
		}
	}
}
