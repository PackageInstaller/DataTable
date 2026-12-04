using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_SetPresentRecordsRsp : IMessage<SC_SetPresentRecordsRsp>, IMessage, IEquatable<SC_SetPresentRecordsRsp>, IDeepCloneable<SC_SetPresentRecordsRsp>
{
	private static readonly MessageParser<SC_SetPresentRecordsRsp> _parser = new MessageParser<SC_SetPresentRecordsRsp>(() => new SC_SetPresentRecordsRsp());

	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 1;

	private int errCode_;

	public const int IndexsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_indexs_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> indexs_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_SetPresentRecordsRsp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Indexs => indexs_;

	[DebuggerNonUserCode]
	public SC_SetPresentRecordsRsp()
	{
	}

	[DebuggerNonUserCode]
	public SC_SetPresentRecordsRsp(SC_SetPresentRecordsRsp other)
		: this()
	{
		errCode_ = other.errCode_;
		indexs_ = other.indexs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SetPresentRecordsRsp Clone()
	{
		return new SC_SetPresentRecordsRsp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SetPresentRecordsRsp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SetPresentRecordsRsp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (!indexs_.Equals(other.indexs_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrCode != 0)
		{
			num ^= ErrCode.GetHashCode();
		}
		num ^= indexs_.GetHashCode();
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
		if (ErrCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrCode);
		}
		indexs_.WriteTo(output, _repeated_indexs_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ErrCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrCode);
		}
		num += indexs_.CalculateSize(_repeated_indexs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_SetPresentRecordsRsp other)
	{
		if (other != null)
		{
			if (other.ErrCode != 0)
			{
				ErrCode = other.ErrCode;
			}
			indexs_.Add(other.indexs_);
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
				ErrCode = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				indexs_.AddEntriesFrom(input, _repeated_indexs_codec);
				break;
			}
		}
	}
}
