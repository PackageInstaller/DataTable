using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_DrawLotteryTable : IMessage<SC_DrawLotteryTable>, IMessage, IEquatable<SC_DrawLotteryTable>, IDeepCloneable<SC_DrawLotteryTable>
{
	private static readonly MessageParser<SC_DrawLotteryTable> _parser = new MessageParser<SC_DrawLotteryTable>(() => new SC_DrawLotteryTable());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int TableIdFieldNumber = 2;

	private int tableId_;

	public const int IndexListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_indexList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> indexList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_DrawLotteryTable> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(3);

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
	public RepeatedField<int> IndexList => indexList_;

	[DebuggerNonUserCode]
	public SC_DrawLotteryTable()
	{
	}

	[DebuggerNonUserCode]
	public SC_DrawLotteryTable(SC_DrawLotteryTable other)
		: this()
	{
		errorCode_ = other.errorCode_;
		tableId_ = other.tableId_;
		indexList_ = other.indexList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_DrawLotteryTable Clone()
	{
		return new SC_DrawLotteryTable(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_DrawLotteryTable);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_DrawLotteryTable other)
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
		if (TableId != other.TableId)
		{
			return false;
		}
		if (!indexList_.Equals(other.indexList_))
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
		if (TableId != 0)
		{
			num ^= TableId.GetHashCode();
		}
		num ^= indexList_.GetHashCode();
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
		if (TableId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(TableId);
		}
		indexList_.WriteTo(output, _repeated_indexList_codec);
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
		if (TableId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TableId);
		}
		num += indexList_.CalculateSize(_repeated_indexList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_DrawLotteryTable other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.TableId != 0)
			{
				TableId = other.TableId;
			}
			indexList_.Add(other.indexList_);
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
			case 16u:
				TableId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				indexList_.AddEntriesFrom(input, _repeated_indexList_codec);
				break;
			}
		}
	}
}
