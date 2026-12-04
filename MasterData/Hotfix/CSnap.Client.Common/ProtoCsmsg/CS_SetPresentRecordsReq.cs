using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_SetPresentRecordsReq : IMessage<CS_SetPresentRecordsReq>, IMessage, IEquatable<CS_SetPresentRecordsReq>, IDeepCloneable<CS_SetPresentRecordsReq>
{
	private static readonly MessageParser<CS_SetPresentRecordsReq> _parser = new MessageParser<CS_SetPresentRecordsReq>(() => new CS_SetPresentRecordsReq());

	private UnknownFieldSet _unknownFields;

	public const int IndexsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_indexs_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> indexs_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_SetPresentRecordsReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> Indexs => indexs_;

	[DebuggerNonUserCode]
	public CS_SetPresentRecordsReq()
	{
	}

	[DebuggerNonUserCode]
	public CS_SetPresentRecordsReq(CS_SetPresentRecordsReq other)
		: this()
	{
		indexs_ = other.indexs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_SetPresentRecordsReq Clone()
	{
		return new CS_SetPresentRecordsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_SetPresentRecordsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_SetPresentRecordsReq other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		num += indexs_.CalculateSize(_repeated_indexs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_SetPresentRecordsReq other)
	{
		if (other != null)
		{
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
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				indexs_.AddEntriesFrom(input, _repeated_indexs_codec);
			}
		}
	}
}
