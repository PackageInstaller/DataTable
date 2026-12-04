using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserItem : IMessage<UserItem>, IMessage, IEquatable<UserItem>, IDeepCloneable<UserItem>
{
	private static readonly MessageParser<UserItem> _parser = new MessageParser<UserItem>(() => new UserItem());

	private UnknownFieldSet _unknownFields;

	public const int ItemFieldNumber = 1;

	private static readonly FieldCodec<Item> _repeated_item_codec = FieldCodec.ForMessage(10u, ProtoDb.Item.Parser);

	private readonly RepeatedField<Item> item_ = new RepeatedField<Item>();

	public const int HistoryCountFieldNumber = 2;

	private static readonly MapField<int, long>.Codec _map_historyCount_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 18u);

	private readonly MapField<int, long> historyCount_ = new MapField<int, long>();

	public const int LastWarnCapCheckFieldNumber = 3;

	private long lastWarnCapCheck_;

	public const int ItemIdWarnCapFieldNumber = 4;

	private static readonly MapField<int, long>.Codec _map_itemIdWarnCap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 34u);

	private readonly MapField<int, long> itemIdWarnCap_ = new MapField<int, long>();

	public const int ItemTypeWarnCapFieldNumber = 5;

	private static readonly MapField<int, long>.Codec _map_itemTypeWarnCap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 42u);

	private readonly MapField<int, long> itemTypeWarnCap_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<UserItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<Item> Item => item_;

	[DebuggerNonUserCode]
	public MapField<int, long> HistoryCount => historyCount_;

	[DebuggerNonUserCode]
	public long LastWarnCapCheck
	{
		get
		{
			return lastWarnCapCheck_;
		}
		set
		{
			lastWarnCapCheck_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> ItemIdWarnCap => itemIdWarnCap_;

	[DebuggerNonUserCode]
	public MapField<int, long> ItemTypeWarnCap => itemTypeWarnCap_;

	[DebuggerNonUserCode]
	public UserItem()
	{
	}

	[DebuggerNonUserCode]
	public UserItem(UserItem other)
		: this()
	{
		item_ = other.item_.Clone();
		historyCount_ = other.historyCount_.Clone();
		lastWarnCapCheck_ = other.lastWarnCapCheck_;
		itemIdWarnCap_ = other.itemIdWarnCap_.Clone();
		itemTypeWarnCap_ = other.itemTypeWarnCap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserItem Clone()
	{
		return new UserItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!item_.Equals(other.item_))
		{
			return false;
		}
		if (!HistoryCount.Equals(other.HistoryCount))
		{
			return false;
		}
		if (LastWarnCapCheck != other.LastWarnCapCheck)
		{
			return false;
		}
		if (!ItemIdWarnCap.Equals(other.ItemIdWarnCap))
		{
			return false;
		}
		if (!ItemTypeWarnCap.Equals(other.ItemTypeWarnCap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= item_.GetHashCode();
		num ^= HistoryCount.GetHashCode();
		if (LastWarnCapCheck != 0L)
		{
			num ^= LastWarnCapCheck.GetHashCode();
		}
		num ^= ItemIdWarnCap.GetHashCode();
		num ^= ItemTypeWarnCap.GetHashCode();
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
		item_.WriteTo(output, _repeated_item_codec);
		historyCount_.WriteTo(output, _map_historyCount_codec);
		if (LastWarnCapCheck != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(LastWarnCapCheck);
		}
		itemIdWarnCap_.WriteTo(output, _map_itemIdWarnCap_codec);
		itemTypeWarnCap_.WriteTo(output, _map_itemTypeWarnCap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += item_.CalculateSize(_repeated_item_codec);
		num += historyCount_.CalculateSize(_map_historyCount_codec);
		if (LastWarnCapCheck != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastWarnCapCheck);
		}
		num += itemIdWarnCap_.CalculateSize(_map_itemIdWarnCap_codec);
		num += itemTypeWarnCap_.CalculateSize(_map_itemTypeWarnCap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserItem other)
	{
		if (other != null)
		{
			item_.Add(other.item_);
			historyCount_.Add(other.historyCount_);
			if (other.LastWarnCapCheck != 0L)
			{
				LastWarnCapCheck = other.LastWarnCapCheck;
			}
			itemIdWarnCap_.Add(other.itemIdWarnCap_);
			itemTypeWarnCap_.Add(other.itemTypeWarnCap_);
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
				item_.AddEntriesFrom(input, _repeated_item_codec);
				break;
			case 18u:
				historyCount_.AddEntriesFrom(input, _map_historyCount_codec);
				break;
			case 24u:
				LastWarnCapCheck = input.ReadInt64();
				break;
			case 34u:
				itemIdWarnCap_.AddEntriesFrom(input, _map_itemIdWarnCap_codec);
				break;
			case 42u:
				itemTypeWarnCap_.AddEntriesFrom(input, _map_itemTypeWarnCap_codec);
				break;
			}
		}
	}
}
