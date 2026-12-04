using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GachaBoxDraw : IMessage<SC_GachaBoxDraw>, IMessage, IEquatable<SC_GachaBoxDraw>, IDeepCloneable<SC_GachaBoxDraw>
{
	private static readonly MessageParser<SC_GachaBoxDraw> _parser = new MessageParser<SC_GachaBoxDraw>(() => new SC_GachaBoxDraw());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int IdFieldNumber = 2;

	private int id_;

	public const int DrawResultsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_drawResults_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> drawResults_ = new RepeatedField<int>();

	public const int ItemMapFieldNumber = 4;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 34u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	public const int DrawCountFieldNumber = 5;

	private int drawCount_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GachaBoxDraw> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GachaBoxReflection.Descriptor.MessageTypes.get_Item(2);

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
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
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
	public SC_GachaBoxDraw()
	{
	}

	[DebuggerNonUserCode]
	public SC_GachaBoxDraw(SC_GachaBoxDraw other)
		: this()
	{
		errorCode_ = other.errorCode_;
		id_ = other.id_;
		drawResults_ = other.drawResults_.Clone();
		itemMap_ = other.itemMap_.Clone();
		drawCount_ = other.drawCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GachaBoxDraw Clone()
	{
		return new SC_GachaBoxDraw(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GachaBoxDraw);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GachaBoxDraw other)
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
		if (Id != other.Id)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Id);
		}
		drawResults_.WriteTo(output, _repeated_drawResults_codec);
		itemMap_.WriteTo(output, _map_itemMap_codec);
		if (DrawCount != 0)
		{
			output.WriteRawTag(40);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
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
	public void MergeFrom(SC_GachaBoxDraw other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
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
				Id = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				drawResults_.AddEntriesFrom(input, _repeated_drawResults_codec);
				break;
			case 34u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			case 40u:
				DrawCount = input.ReadInt32();
				break;
			}
		}
	}
}
