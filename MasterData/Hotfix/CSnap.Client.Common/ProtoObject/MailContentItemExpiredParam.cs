using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class MailContentItemExpiredParam : IMessage<MailContentItemExpiredParam>, IMessage, IEquatable<MailContentItemExpiredParam>, IDeepCloneable<MailContentItemExpiredParam>
{
	private static readonly MessageParser<MailContentItemExpiredParam> _parser = new MessageParser<MailContentItemExpiredParam>(() => new MailContentItemExpiredParam());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int itemId_;

	public const int ItemCountFieldNumber = 2;

	private int itemCount_;

	public const int TransItemsFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_transItems_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> transItems_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<MailContentItemExpiredParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int ItemCount
	{
		get
		{
			return itemCount_;
		}
		set
		{
			itemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> TransItems => transItems_;

	[DebuggerNonUserCode]
	public MailContentItemExpiredParam()
	{
	}

	[DebuggerNonUserCode]
	public MailContentItemExpiredParam(MailContentItemExpiredParam other)
		: this()
	{
		itemId_ = other.itemId_;
		itemCount_ = other.itemCount_;
		transItems_ = other.transItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailContentItemExpiredParam Clone()
	{
		return new MailContentItemExpiredParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailContentItemExpiredParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailContentItemExpiredParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (ItemCount != other.ItemCount)
		{
			return false;
		}
		if (!TransItems.Equals(other.TransItems))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (ItemCount != 0)
		{
			num ^= ItemCount.GetHashCode();
		}
		num ^= TransItems.GetHashCode();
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
		if (ItemId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ItemId);
		}
		if (ItemCount != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ItemCount);
		}
		transItems_.WriteTo(output, _map_transItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (ItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemCount);
		}
		num += transItems_.CalculateSize(_map_transItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailContentItemExpiredParam other)
	{
		if (other != null)
		{
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.ItemCount != 0)
			{
				ItemCount = other.ItemCount;
			}
			transItems_.Add(other.transItems_);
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
				ItemId = input.ReadInt32();
				break;
			case 16u:
				ItemCount = input.ReadInt32();
				break;
			case 26u:
				transItems_.AddEntriesFrom(input, _map_transItems_codec);
				break;
			}
		}
	}
}
