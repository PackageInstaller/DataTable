using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ActivityBpLoginInfo : IMessage<SC_ActivityBpLoginInfo>, IMessage, IEquatable<SC_ActivityBpLoginInfo>, IDeepCloneable<SC_ActivityBpLoginInfo>
{
	private static readonly MessageParser<SC_ActivityBpLoginInfo> _parser = new MessageParser<SC_ActivityBpLoginInfo>(() => new SC_ActivityBpLoginInfo());

	private UnknownFieldSet _unknownFields;

	public const int BpInfosFieldNumber = 1;

	private static readonly FieldCodec<ActivityBpInfos> _repeated_bpInfos_codec = FieldCodec.ForMessage(10u, ActivityBpInfos.Parser);

	private readonly RepeatedField<ActivityBpInfos> bpInfos_ = new RepeatedField<ActivityBpInfos>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_ActivityBpLoginInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityBpReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ActivityBpInfos> BpInfos => bpInfos_;

	[DebuggerNonUserCode]
	public SC_ActivityBpLoginInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_ActivityBpLoginInfo(SC_ActivityBpLoginInfo other)
		: this()
	{
		bpInfos_ = other.bpInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ActivityBpLoginInfo Clone()
	{
		return new SC_ActivityBpLoginInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ActivityBpLoginInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ActivityBpLoginInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!bpInfos_.Equals(other.bpInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= bpInfos_.GetHashCode();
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
		bpInfos_.WriteTo(output, _repeated_bpInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += bpInfos_.CalculateSize(_repeated_bpInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ActivityBpLoginInfo other)
	{
		if (other != null)
		{
			bpInfos_.Add(other.bpInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				bpInfos_.AddEntriesFrom(input, _repeated_bpInfos_codec);
			}
		}
	}
}
