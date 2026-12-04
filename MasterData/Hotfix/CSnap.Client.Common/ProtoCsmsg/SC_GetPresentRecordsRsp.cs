using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GetPresentRecordsRsp : IMessage<SC_GetPresentRecordsRsp>, IMessage, IEquatable<SC_GetPresentRecordsRsp>, IDeepCloneable<SC_GetPresentRecordsRsp>
{
	private static readonly MessageParser<SC_GetPresentRecordsRsp> _parser = new MessageParser<SC_GetPresentRecordsRsp>(() => new SC_GetPresentRecordsRsp());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int RecordsFieldNumber = 2;

	private static readonly FieldCodec<PresentCardRecord> _repeated_records_codec = FieldCodec.ForMessage(18u, PresentCardRecord.Parser);

	private readonly RepeatedField<PresentCardRecord> records_ = new RepeatedField<PresentCardRecord>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_GetPresentRecordsRsp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(4);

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
	public RepeatedField<PresentCardRecord> Records => records_;

	[DebuggerNonUserCode]
	public SC_GetPresentRecordsRsp()
	{
	}

	[DebuggerNonUserCode]
	public SC_GetPresentRecordsRsp(SC_GetPresentRecordsRsp other)
		: this()
	{
		errorCode_ = other.errorCode_;
		records_ = other.records_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GetPresentRecordsRsp Clone()
	{
		return new SC_GetPresentRecordsRsp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GetPresentRecordsRsp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GetPresentRecordsRsp other)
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
		if (!records_.Equals(other.records_))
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
		num ^= records_.GetHashCode();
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
		records_.WriteTo(output, _repeated_records_codec);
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
		num += records_.CalculateSize(_repeated_records_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GetPresentRecordsRsp other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			records_.Add(other.records_);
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
			case 18u:
				records_.AddEntriesFrom(input, _repeated_records_codec);
				break;
			}
		}
	}
}
