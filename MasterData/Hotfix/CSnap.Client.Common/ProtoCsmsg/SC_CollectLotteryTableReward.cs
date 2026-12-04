using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_CollectLotteryTableReward : IMessage<SC_CollectLotteryTableReward>, IMessage, IEquatable<SC_CollectLotteryTableReward>, IDeepCloneable<SC_CollectLotteryTableReward>
{
	private static readonly MessageParser<SC_CollectLotteryTableReward> _parser = new MessageParser<SC_CollectLotteryTableReward>(() => new SC_CollectLotteryTableReward());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int TableIdFieldNumber = 2;

	private int tableId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_CollectLotteryTableReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(10);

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
	public SC_CollectLotteryTableReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_CollectLotteryTableReward(SC_CollectLotteryTableReward other)
		: this()
	{
		errorCode_ = other.errorCode_;
		tableId_ = other.tableId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_CollectLotteryTableReward Clone()
	{
		return new SC_CollectLotteryTableReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_CollectLotteryTableReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_CollectLotteryTableReward other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_CollectLotteryTableReward other)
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
			}
		}
	}
}
