using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class GachaBox : IMessage<GachaBox>, IMessage, IEquatable<GachaBox>, IDeepCloneable<GachaBox>
{
	private static readonly MessageParser<GachaBox> _parser = new MessageParser<GachaBox>(() => new GachaBox());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int DrawPoolIndexListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_drawPoolIndexList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> drawPoolIndexList_ = new RepeatedField<int>();

	public const int DrawCountFieldNumber = 3;

	private int drawCount_;

	[DebuggerNonUserCode]
	public static MessageParser<GachaBox> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GachaBoxReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<int> DrawPoolIndexList => drawPoolIndexList_;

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
	public GachaBox()
	{
	}

	[DebuggerNonUserCode]
	public GachaBox(GachaBox other)
		: this()
	{
		id_ = other.id_;
		drawPoolIndexList_ = other.drawPoolIndexList_.Clone();
		drawCount_ = other.drawCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public GachaBox Clone()
	{
		return new GachaBox(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as GachaBox);
	}

	[DebuggerNonUserCode]
	public bool Equals(GachaBox other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (!drawPoolIndexList_.Equals(other.drawPoolIndexList_))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= drawPoolIndexList_.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Id);
		}
		drawPoolIndexList_.WriteTo(output, _repeated_drawPoolIndexList_codec);
		if (DrawCount != 0)
		{
			output.WriteRawTag(24);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += drawPoolIndexList_.CalculateSize(_repeated_drawPoolIndexList_codec);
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
	public void MergeFrom(GachaBox other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			drawPoolIndexList_.Add(other.drawPoolIndexList_);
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
				Id = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				drawPoolIndexList_.AddEntriesFrom(input, _repeated_drawPoolIndexList_codec);
				break;
			case 24u:
				DrawCount = input.ReadInt32();
				break;
			}
		}
	}
}
