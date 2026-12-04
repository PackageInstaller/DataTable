using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_UseTimeTreasureQuicken : IMessage<CS_UseTimeTreasureQuicken>, IMessage, IEquatable<CS_UseTimeTreasureQuicken>, IDeepCloneable<CS_UseTimeTreasureQuicken>
{
	private static readonly MessageParser<CS_UseTimeTreasureQuicken> _parser = new MessageParser<CS_UseTimeTreasureQuicken>(() => new CS_UseTimeTreasureQuicken());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int slotId_;

	public const int ItemMapFieldNumber = 2;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 18u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_UseTimeTreasureQuicken> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TreasureChestReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return slotId_;
		}
		set
		{
			slotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> ItemMap => itemMap_;

	[DebuggerNonUserCode]
	public CS_UseTimeTreasureQuicken()
	{
	}

	[DebuggerNonUserCode]
	public CS_UseTimeTreasureQuicken(CS_UseTimeTreasureQuicken other)
		: this()
	{
		slotId_ = other.slotId_;
		itemMap_ = other.itemMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_UseTimeTreasureQuicken Clone()
	{
		return new CS_UseTimeTreasureQuicken(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_UseTimeTreasureQuicken);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_UseTimeTreasureQuicken other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SlotId != other.SlotId)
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
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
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
		if (SlotId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SlotId);
		}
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_UseTimeTreasureQuicken other)
	{
		if (other != null)
		{
			if (other.SlotId != 0)
			{
				SlotId = other.SlotId;
			}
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
				SlotId = input.ReadInt32();
				break;
			case 18u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			}
		}
	}
}
