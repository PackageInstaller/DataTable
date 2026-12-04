using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ProgressLotteryTableReward : IMessage<CS_ProgressLotteryTableReward>, IMessage, IEquatable<CS_ProgressLotteryTableReward>, IDeepCloneable<CS_ProgressLotteryTableReward>
{
	private static readonly MessageParser<CS_ProgressLotteryTableReward> _parser = new MessageParser<CS_ProgressLotteryTableReward>(() => new CS_ProgressLotteryTableReward());

	private UnknownFieldSet _unknownFields;

	public const int TableIdFieldNumber = 1;

	private int tableId_;

	public const int ProgressIdListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_progressIdList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> progressIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_ProgressLotteryTableReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(11);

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
	public RepeatedField<int> ProgressIdList => progressIdList_;

	[DebuggerNonUserCode]
	public CS_ProgressLotteryTableReward()
	{
	}

	[DebuggerNonUserCode]
	public CS_ProgressLotteryTableReward(CS_ProgressLotteryTableReward other)
		: this()
	{
		tableId_ = other.tableId_;
		progressIdList_ = other.progressIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ProgressLotteryTableReward Clone()
	{
		return new CS_ProgressLotteryTableReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ProgressLotteryTableReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ProgressLotteryTableReward other)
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
		if (!progressIdList_.Equals(other.progressIdList_))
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
		num ^= progressIdList_.GetHashCode();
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
		progressIdList_.WriteTo(output, _repeated_progressIdList_codec);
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
		num += progressIdList_.CalculateSize(_repeated_progressIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ProgressLotteryTableReward other)
	{
		if (other != null)
		{
			if (other.TableId != 0)
			{
				TableId = other.TableId;
			}
			progressIdList_.Add(other.progressIdList_);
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
			case 18u:
				progressIdList_.AddEntriesFrom(input, _repeated_progressIdList_codec);
				break;
			}
		}
	}
}
