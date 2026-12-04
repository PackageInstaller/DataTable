using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GachaBoxDrawItem : IMessage<SC_GachaBoxDrawItem>, IMessage, IEquatable<SC_GachaBoxDrawItem>, IDeepCloneable<SC_GachaBoxDrawItem>
{
	private static readonly MessageParser<SC_GachaBoxDrawItem> _parser = new MessageParser<SC_GachaBoxDrawItem>(() => new SC_GachaBoxDrawItem());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int ItemIdFieldNumber = 2;

	private int itemId_;

	public const int CountFieldNumber = 3;

	private int count_;

	public const int DrawResultsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_drawResults_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> drawResults_ = new RepeatedField<int>();

	public const int ItemMapFieldNumber = 5;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 42u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	public const int DrawCountFieldNumber = 6;

	private int drawCount_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GachaBoxDrawItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GachaBoxReflection.Descriptor.MessageTypes.get_Item(4);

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
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DrawResults => drawResults_;

	[DebuggerNonUserCode]
	public MapField<int, long> ItemMap => itemMap_;

	[DebuggerNonUserCode]
	public int DrawCount
	{
		get
		{
			return drawCount_;
		}
		set
		{
			drawCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_GachaBoxDrawItem()
	{
	}

	[DebuggerNonUserCode]
	public SC_GachaBoxDrawItem(SC_GachaBoxDrawItem other)
		: this()
	{
		errorCode_ = other.errorCode_;
		itemId_ = other.itemId_;
		count_ = other.count_;
		drawResults_ = other.drawResults_.Clone();
		itemMap_ = other.itemMap_.Clone();
		drawCount_ = other.drawCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GachaBoxDrawItem Clone()
	{
		return new SC_GachaBoxDrawItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GachaBoxDrawItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GachaBoxDrawItem other)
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
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (!drawResults_.Equals(other.drawResults_))
		{
			return false;
		}
		if (!ItemMap.Equals(other.ItemMap))
		{
			return false;
		}
		if (DrawCount != other.DrawCount)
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
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		num ^= drawResults_.GetHashCode();
		num ^= ItemMap.GetHashCode();
		if (DrawCount != 0)
		{
			num ^= DrawCount.GetHashCode();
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
		if (ItemId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Count);
		}
		drawResults_.WriteTo(output, _repeated_drawResults_codec);
		itemMap_.WriteTo(output, _map_itemMap_codec);
		if (DrawCount != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(DrawCount);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		num += drawResults_.CalculateSize(_repeated_drawResults_codec);
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (DrawCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DrawCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GachaBoxDrawItem other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			drawResults_.Add(other.drawResults_);
			itemMap_.Add(other.itemMap_);
			if (other.DrawCount != 0)
			{
				DrawCount = other.DrawCount;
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
				ItemId = input.ReadInt32();
				break;
			case 24u:
				Count = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				drawResults_.AddEntriesFrom(input, _repeated_drawResults_codec);
				break;
			case 42u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			case 48u:
				DrawCount = input.ReadInt32();
				break;
			}
		}
	}
}
