using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyLotteryTable : IMessage<SC_NotifyLotteryTable>, IMessage, IEquatable<SC_NotifyLotteryTable>, IDeepCloneable<SC_NotifyLotteryTable>
{
	private static readonly MessageParser<SC_NotifyLotteryTable> _parser = new MessageParser<SC_NotifyLotteryTable>(() => new SC_NotifyLotteryTable());

	private UnknownFieldSet _unknownFields;

	public const int TableIdFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_tableId_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> tableId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyLotteryTable> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> TableId => tableId_;

	[DebuggerNonUserCode]
	public SC_NotifyLotteryTable()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyLotteryTable(SC_NotifyLotteryTable other)
		: this()
	{
		tableId_ = other.tableId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyLotteryTable Clone()
	{
		return new SC_NotifyLotteryTable(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyLotteryTable);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyLotteryTable other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!tableId_.Equals(other.tableId_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= tableId_.GetHashCode();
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
		tableId_.WriteTo(output, _repeated_tableId_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += tableId_.CalculateSize(_repeated_tableId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyLotteryTable other)
	{
		if (other != null)
		{
			tableId_.Add(other.tableId_);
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
				tableId_.AddEntriesFrom(input, _repeated_tableId_codec);
			}
		}
	}
}
