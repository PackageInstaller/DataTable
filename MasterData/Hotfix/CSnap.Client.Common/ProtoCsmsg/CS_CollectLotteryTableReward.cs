using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_CollectLotteryTableReward : IMessage<CS_CollectLotteryTableReward>, IMessage, IEquatable<CS_CollectLotteryTableReward>, IDeepCloneable<CS_CollectLotteryTableReward>
{
	private static readonly MessageParser<CS_CollectLotteryTableReward> _parser = new MessageParser<CS_CollectLotteryTableReward>(() => new CS_CollectLotteryTableReward());

	private UnknownFieldSet _unknownFields;

	public const int TableIdFieldNumber = 1;

	private int tableId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_CollectLotteryTableReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(9);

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
	public CS_CollectLotteryTableReward()
	{
	}

	[DebuggerNonUserCode]
	public CS_CollectLotteryTableReward(CS_CollectLotteryTableReward other)
		: this()
	{
		tableId_ = other.tableId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_CollectLotteryTableReward Clone()
	{
		return new CS_CollectLotteryTableReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_CollectLotteryTableReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_CollectLotteryTableReward other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_CollectLotteryTableReward other)
	{
		if (other != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				TableId = input.ReadInt32();
			}
		}
	}
}
