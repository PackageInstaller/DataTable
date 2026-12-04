using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_DrawLotteryTable : IMessage<CS_DrawLotteryTable>, IMessage, IEquatable<CS_DrawLotteryTable>, IDeepCloneable<CS_DrawLotteryTable>
{
	private static readonly MessageParser<CS_DrawLotteryTable> _parser = new MessageParser<CS_DrawLotteryTable>(() => new CS_DrawLotteryTable());

	private UnknownFieldSet _unknownFields;

	public const int TableIdFieldNumber = 1;

	private int tableId_;

	public const int IsTenDrawFieldNumber = 2;

	private bool isTenDraw_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_DrawLotteryTable> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(2);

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
	public bool IsTenDraw
	{
		get
		{
			return isTenDraw_;
		}
		set
		{
			isTenDraw_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_DrawLotteryTable()
	{
	}

	[DebuggerNonUserCode]
	public CS_DrawLotteryTable(CS_DrawLotteryTable other)
		: this()
	{
		tableId_ = other.tableId_;
		isTenDraw_ = other.isTenDraw_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_DrawLotteryTable Clone()
	{
		return new CS_DrawLotteryTable(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_DrawLotteryTable);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_DrawLotteryTable other)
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
		if (IsTenDraw != other.IsTenDraw)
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
		if (IsTenDraw)
		{
			num ^= IsTenDraw.GetHashCode();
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
		if (IsTenDraw)
		{
			output.WriteRawTag(16);
			output.WriteBool(IsTenDraw);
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
		if (IsTenDraw)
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
	public void MergeFrom(CS_DrawLotteryTable other)
	{
		if (other != null)
		{
			if (other.TableId != 0)
			{
				TableId = other.TableId;
			}
			if (other.IsTenDraw)
			{
				IsTenDraw = other.IsTenDraw;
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
				IsTenDraw = input.ReadBool();
				break;
			}
		}
	}
}
