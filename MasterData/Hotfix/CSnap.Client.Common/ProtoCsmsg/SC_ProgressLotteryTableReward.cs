using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ProgressLotteryTableReward : IMessage<SC_ProgressLotteryTableReward>, IMessage, IEquatable<SC_ProgressLotteryTableReward>, IDeepCloneable<SC_ProgressLotteryTableReward>
{
	private static readonly MessageParser<SC_ProgressLotteryTableReward> _parser = new MessageParser<SC_ProgressLotteryTableReward>(() => new SC_ProgressLotteryTableReward());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int TableIdFieldNumber = 2;

	private int tableId_;

	public const int ProgressIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_progressIdList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> progressIdList_ = new RepeatedField<int>();

	public const int ItemMapFieldNumber = 4;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 34u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_ProgressLotteryTableReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(12);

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
	public RepeatedField<int> ProgressIdList => progressIdList_;

	[DebuggerNonUserCode]
	public MapField<int, long> ItemMap => itemMap_;

	[DebuggerNonUserCode]
	public SC_ProgressLotteryTableReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_ProgressLotteryTableReward(SC_ProgressLotteryTableReward other)
		: this()
	{
		errorCode_ = other.errorCode_;
		tableId_ = other.tableId_;
		progressIdList_ = other.progressIdList_.Clone();
		itemMap_ = other.itemMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ProgressLotteryTableReward Clone()
	{
		return new SC_ProgressLotteryTableReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ProgressLotteryTableReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ProgressLotteryTableReward other)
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
		if (!progressIdList_.Equals(other.progressIdList_))
		{
			return false;
		}
		if (!ItemMap.Equals(other.ItemMap))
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
		num ^= progressIdList_.GetHashCode();
		num ^= ItemMap.GetHashCode();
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
		progressIdList_.WriteTo(output, _repeated_progressIdList_codec);
		itemMap_.WriteTo(output, _map_itemMap_codec);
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
		num += progressIdList_.CalculateSize(_repeated_progressIdList_codec);
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ProgressLotteryTableReward other)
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
			progressIdList_.Add(other.progressIdList_);
			itemMap_.Add(other.itemMap_);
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
				progressIdList_.AddEntriesFrom(input, _repeated_progressIdList_codec);
				break;
			case 34u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			}
		}
	}
}
