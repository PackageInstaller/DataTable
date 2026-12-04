using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_QueryUserCardInfoReq : IMessage<CS_QueryUserCardInfoReq>, IMessage, IEquatable<CS_QueryUserCardInfoReq>, IDeepCloneable<CS_QueryUserCardInfoReq>
{
	private static readonly MessageParser<CS_QueryUserCardInfoReq> _parser = new MessageParser<CS_QueryUserCardInfoReq>(() => new CS_QueryUserCardInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int UidsFieldNumber = 1;

	private static readonly FieldCodec<uint> _repeated_uids_codec = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> uids_ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_QueryUserCardInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<uint> Uids => uids_;

	[DebuggerNonUserCode]
	public CS_QueryUserCardInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public CS_QueryUserCardInfoReq(CS_QueryUserCardInfoReq other)
		: this()
	{
		uids_ = other.uids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_QueryUserCardInfoReq Clone()
	{
		return new CS_QueryUserCardInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_QueryUserCardInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_QueryUserCardInfoReq other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!uids_.Equals(other.uids_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= uids_.GetHashCode();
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
		uids_.WriteTo(output, _repeated_uids_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += uids_.CalculateSize(_repeated_uids_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_QueryUserCardInfoReq other)
	{
		if (other != null)
		{
			uids_.Add(other.uids_);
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
				uids_.AddEntriesFrom(input, _repeated_uids_codec);
			}
		}
	}
}
