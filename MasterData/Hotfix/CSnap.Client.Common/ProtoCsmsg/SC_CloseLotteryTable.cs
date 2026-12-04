using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_CloseLotteryTable : IMessage<SC_CloseLotteryTable>, IMessage, IEquatable<SC_CloseLotteryTable>, IDeepCloneable<SC_CloseLotteryTable>
{
	private static readonly MessageParser<SC_CloseLotteryTable> _parser = new MessageParser<SC_CloseLotteryTable>(() => new SC_CloseLotteryTable());

	private UnknownFieldSet _unknownFields;

	public const int TableIdFieldNumber = 1;

	private int tableId_;

	public const int IsCloseFieldNumber = 2;

	private bool isClose_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_CloseLotteryTable> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TableId
	{
		get
		{
			return tableId_;
		}
		set
		{
			tableId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsClose
	{
		get
		{
			return isClose_;
		}
		set
		{
			isClose_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_CloseLotteryTable()
	{
	}

	[DebuggerNonUserCode]
	public SC_CloseLotteryTable(SC_CloseLotteryTable other)
		: this()
	{
		tableId_ = other.tableId_;
		isClose_ = other.isClose_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_CloseLotteryTable Clone()
	{
		return new SC_CloseLotteryTable(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_CloseLotteryTable);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_CloseLotteryTable other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TableId != other.TableId)
		{
			return false;
		}
		if (IsClose != other.IsClose)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TableId != 0)
		{
			num ^= TableId.GetHashCode();
		}
		if (IsClose)
		{
			num ^= IsClose.GetHashCode();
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
		if (TableId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TableId);
		}
		if (IsClose)
		{
			output.WriteRawTag(16);
			output.WriteBool(IsClose);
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
		if (TableId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TableId);
		}
		if (IsClose)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_CloseLotteryTable other)
	{
		if (other != null)
		{
			if (other.TableId != 0)
			{
				TableId = other.TableId;
			}
			if (other.IsClose)
			{
				IsClose = other.IsClose;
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
				TableId = input.ReadInt32();
				break;
			case 16u:
				IsClose = input.ReadBool();
				break;
			}
		}
	}
}
