using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_DsaPingServerList : IMessage<SC_DsaPingServerList>, IMessage, IEquatable<SC_DsaPingServerList>, IDeepCloneable<SC_DsaPingServerList>
{
	private static readonly MessageParser<SC_DsaPingServerList> _parser = new MessageParser<SC_DsaPingServerList>(() => new SC_DsaPingServerList());

	private UnknownFieldSet _unknownFields;

	public const int DsaServerListFieldNumber = 1;

	private static readonly FieldCodec<DsaServerList> _repeated_dsaServerList_codec = FieldCodec.ForMessage(10u, ProtoObject.DsaServerList.Parser);

	private readonly RepeatedField<DsaServerList> dsaServerList_ = new RepeatedField<DsaServerList>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_DsaPingServerList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattlePingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<DsaServerList> DsaServerList => dsaServerList_;

	[DebuggerNonUserCode]
	public SC_DsaPingServerList()
	{
	}

	[DebuggerNonUserCode]
	public SC_DsaPingServerList(SC_DsaPingServerList other)
		: this()
	{
		dsaServerList_ = other.dsaServerList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_DsaPingServerList Clone()
	{
		return new SC_DsaPingServerList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_DsaPingServerList);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_DsaPingServerList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!dsaServerList_.Equals(other.dsaServerList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= dsaServerList_.GetHashCode();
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
		dsaServerList_.WriteTo(output, _repeated_dsaServerList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += dsaServerList_.CalculateSize(_repeated_dsaServerList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_DsaPingServerList other)
	{
		if (other != null)
		{
			dsaServerList_.Add(other.dsaServerList_);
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
				dsaServerList_.AddEntriesFrom(input, _repeated_dsaServerList_codec);
			}
		}
	}
}
