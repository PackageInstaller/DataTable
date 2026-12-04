using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyAllLotteryTable : IMessage<SC_NotifyAllLotteryTable>, IMessage, IEquatable<SC_NotifyAllLotteryTable>, IDeepCloneable<SC_NotifyAllLotteryTable>
{
	private static readonly MessageParser<SC_NotifyAllLotteryTable> _parser = new MessageParser<SC_NotifyAllLotteryTable>(() => new SC_NotifyAllLotteryTable());

	private UnknownFieldSet _unknownFields;

	public const int CloseTableIdListFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_closeTableIdList_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> closeTableIdList_ = new RepeatedField<int>();

	public const int IndexListMapFieldNumber = 2;

	private static readonly MapField<int, UserLotteryTable>.Codec _map_indexListMap_codec = new MapField<int, UserLotteryTable>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, UserLotteryTable.Parser), 18u);

	private readonly MapField<int, UserLotteryTable> indexListMap_ = new MapField<int, UserLotteryTable>();

	public const int GroupMapFieldNumber = 4;

	private static readonly MapField<int, UserLotteryTableGroup>.Codec _map_groupMap_codec = new MapField<int, UserLotteryTableGroup>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, UserLotteryTableGroup.Parser), 34u);

	private readonly MapField<int, UserLotteryTableGroup> groupMap_ = new MapField<int, UserLotteryTableGroup>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyAllLotteryTable> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LotteryTableReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> CloseTableIdList => closeTableIdList_;

	[DebuggerNonUserCode]
	public MapField<int, UserLotteryTable> IndexListMap => indexListMap_;

	[DebuggerNonUserCode]
	public MapField<int, UserLotteryTableGroup> GroupMap => groupMap_;

	[DebuggerNonUserCode]
	public SC_NotifyAllLotteryTable()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllLotteryTable(SC_NotifyAllLotteryTable other)
		: this()
	{
		closeTableIdList_ = other.closeTableIdList_.Clone();
		indexListMap_ = other.indexListMap_.Clone();
		groupMap_ = other.groupMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllLotteryTable Clone()
	{
		return new SC_NotifyAllLotteryTable(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyAllLotteryTable);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyAllLotteryTable other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!closeTableIdList_.Equals(other.closeTableIdList_))
		{
			return false;
		}
		if (!IndexListMap.Equals(other.IndexListMap))
		{
			return false;
		}
		if (!GroupMap.Equals(other.GroupMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= closeTableIdList_.GetHashCode();
		num ^= IndexListMap.GetHashCode();
		num ^= GroupMap.GetHashCode();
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
		closeTableIdList_.WriteTo(output, _repeated_closeTableIdList_codec);
		indexListMap_.WriteTo(output, _map_indexListMap_codec);
		groupMap_.WriteTo(output, _map_groupMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += closeTableIdList_.CalculateSize(_repeated_closeTableIdList_codec);
		num += indexListMap_.CalculateSize(_map_indexListMap_codec);
		num += groupMap_.CalculateSize(_map_groupMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyAllLotteryTable other)
	{
		if (other != null)
		{
			closeTableIdList_.Add(other.closeTableIdList_);
			indexListMap_.Add(other.indexListMap_);
			groupMap_.Add(other.groupMap_);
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
			case 10u:
				closeTableIdList_.AddEntriesFrom(input, _repeated_closeTableIdList_codec);
				break;
			case 18u:
				indexListMap_.AddEntriesFrom(input, _map_indexListMap_codec);
				break;
			case 34u:
				groupMap_.AddEntriesFrom(input, _map_groupMap_codec);
				break;
			}
		}
	}
}
