using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ItemUse : IMessage<SC_ItemUse>, IMessage, IEquatable<SC_ItemUse>, IDeepCloneable<SC_ItemUse>
{
	private static readonly MessageParser<SC_ItemUse> _parser = new MessageParser<SC_ItemUse>(() => new SC_ItemUse());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int UseItemIdFieldNumber = 2;

	private int useItemId_;

	public const int GainItemsFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_gainItems_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> gainItems_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_ItemUse> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int UseItemId
	{
		get
		{
			return useItemId_;
		}
		set
		{
			useItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> GainItems => gainItems_;

	[DebuggerNonUserCode]
	public SC_ItemUse()
	{
	}

	[DebuggerNonUserCode]
	public SC_ItemUse(SC_ItemUse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		useItemId_ = other.useItemId_;
		gainItems_ = other.gainItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ItemUse Clone()
	{
		return new SC_ItemUse(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ItemUse);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ItemUse other)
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
		if (UseItemId != other.UseItemId)
		{
			return false;
		}
		if (!GainItems.Equals(other.GainItems))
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
		if (UseItemId != 0)
		{
			num ^= UseItemId.GetHashCode();
		}
		num ^= GainItems.GetHashCode();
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
		if (UseItemId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(UseItemId);
		}
		gainItems_.WriteTo(output, _map_gainItems_codec);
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
		if (UseItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseItemId);
		}
		num += gainItems_.CalculateSize(_map_gainItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ItemUse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.UseItemId != 0)
			{
				UseItemId = other.UseItemId;
			}
			gainItems_.Add(other.gainItems_);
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
				UseItemId = input.ReadInt32();
				break;
			case 26u:
				gainItems_.AddEntriesFrom(input, _map_gainItems_codec);
				break;
			}
		}
	}
}
