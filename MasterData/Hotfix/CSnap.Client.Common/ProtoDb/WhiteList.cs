using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class WhiteList : IMessage<WhiteList>, IMessage, IEquatable<WhiteList>, IDeepCloneable<WhiteList>
{
	private static readonly MessageParser<WhiteList> _parser = new MessageParser<WhiteList>(() => new WhiteList());

	private UnknownFieldSet _unknownFields;

	public const int IpRangesFieldNumber = 1;

	private static readonly MapField<ulong, IpRange>.Codec _map_ipRanges_codec = new MapField<ulong, IpRange>.Codec(FieldCodec.ForUInt64(8u), FieldCodec.ForMessage(18u, IpRange.Parser), 10u);

	private readonly MapField<ulong, IpRange> ipRanges_ = new MapField<ulong, IpRange>();

	public const int AccountsFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_accounts_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> accounts_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<WhiteList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<ulong, IpRange> IpRanges => ipRanges_;

	[DebuggerNonUserCode]
	public RepeatedField<string> Accounts => accounts_;

	[DebuggerNonUserCode]
	public WhiteList()
	{
	}

	[DebuggerNonUserCode]
	public WhiteList(WhiteList other)
		: this()
	{
		ipRanges_ = other.ipRanges_.Clone();
		accounts_ = other.accounts_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public WhiteList Clone()
	{
		return new WhiteList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as WhiteList);
	}

	[DebuggerNonUserCode]
	public bool Equals(WhiteList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!IpRanges.Equals(other.IpRanges))
		{
			return false;
		}
		if (!accounts_.Equals(other.accounts_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IpRanges.GetHashCode();
		num ^= accounts_.GetHashCode();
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
		ipRanges_.WriteTo(output, _map_ipRanges_codec);
		accounts_.WriteTo(output, _repeated_accounts_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ipRanges_.CalculateSize(_map_ipRanges_codec);
		num += accounts_.CalculateSize(_repeated_accounts_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WhiteList other)
	{
		if (other != null)
		{
			ipRanges_.Add(other.ipRanges_);
			accounts_.Add(other.accounts_);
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
			case 10u:
				ipRanges_.AddEntriesFrom(input, _map_ipRanges_codec);
				break;
			case 18u:
				accounts_.AddEntriesFrom(input, _repeated_accounts_codec);
				break;
			}
		}
	}
}
