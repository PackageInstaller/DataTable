using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BehaviorDesigner.Runtime;

public sealed class FieldSerializationData : IMessage<FieldSerializationData>, IMessage, IEquatable<FieldSerializationData>, IDeepCloneable<FieldSerializationData>
{
	public byte[] byteDataArray;

	private static readonly MessageParser<FieldSerializationData> _parser = new MessageParser<FieldSerializationData>(() => new FieldSerializationData());

	private UnknownFieldSet _unknownFields;

	public const int TypeNameFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_typeName_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> typeName_ = new RepeatedField<string>();

	public const int FieldNameHashFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_fieldNameHash_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> fieldNameHash_ = new RepeatedField<int>();

	public const int StartIndexFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_startIndex_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> startIndex_ = new RepeatedField<int>();

	public const int DataPositionFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_dataPosition_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> dataPosition_ = new RepeatedField<int>();

	public const int ByteDataFieldNumber = 5;

	private ByteString byteData_ = ByteString.Empty;

	[DebuggerNonUserCode]
	public static MessageParser<FieldSerializationData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaskSerializationDataReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> TypeName => typeName_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FieldNameHash => fieldNameHash_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StartIndex => startIndex_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DataPosition => dataPosition_;

	[DebuggerNonUserCode]
	public ByteString ByteData
	{
		get
		{
			return byteData_;
		}
		set
		{
			byteData_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public FieldSerializationData()
	{
	}

	[DebuggerNonUserCode]
	public FieldSerializationData(FieldSerializationData other)
		: this()
	{
		typeName_ = other.typeName_.Clone();
		fieldNameHash_ = other.fieldNameHash_.Clone();
		startIndex_ = other.startIndex_.Clone();
		dataPosition_ = other.dataPosition_.Clone();
		byteData_ = other.byteData_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public FieldSerializationData Clone()
	{
		return new FieldSerializationData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as FieldSerializationData);
	}

	[DebuggerNonUserCode]
	public bool Equals(FieldSerializationData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!typeName_.Equals(other.typeName_))
		{
			return false;
		}
		if (!fieldNameHash_.Equals(other.fieldNameHash_))
		{
			return false;
		}
		if (!startIndex_.Equals(other.startIndex_))
		{
			return false;
		}
		if (!dataPosition_.Equals(other.dataPosition_))
		{
			return false;
		}
		if (ByteData != other.ByteData)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= typeName_.GetHashCode();
		num ^= fieldNameHash_.GetHashCode();
		num ^= startIndex_.GetHashCode();
		num ^= dataPosition_.GetHashCode();
		if (ByteData.Length != 0)
		{
			num ^= ByteData.GetHashCode();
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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		typeName_.WriteTo(output, _repeated_typeName_codec);
		fieldNameHash_.WriteTo(output, _repeated_fieldNameHash_codec);
		startIndex_.WriteTo(output, _repeated_startIndex_codec);
		dataPosition_.WriteTo(output, _repeated_dataPosition_codec);
		if (ByteData.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteBytes(ByteData);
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
		num += typeName_.CalculateSize(_repeated_typeName_codec);
		num += fieldNameHash_.CalculateSize(_repeated_fieldNameHash_codec);
		num += startIndex_.CalculateSize(_repeated_startIndex_codec);
		num += dataPosition_.CalculateSize(_repeated_dataPosition_codec);
		if (ByteData.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(ByteData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FieldSerializationData other)
	{
		if (other != null)
		{
			typeName_.Add(other.typeName_);
			fieldNameHash_.Add(other.fieldNameHash_);
			startIndex_.Add(other.startIndex_);
			dataPosition_.Add(other.dataPosition_);
			if (other.ByteData.Length != 0)
			{
				ByteData = other.ByteData;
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
			case 10u:
				typeName_.AddEntriesFrom(input, _repeated_typeName_codec);
				break;
			case 16u:
			case 18u:
				fieldNameHash_.AddEntriesFrom(input, _repeated_fieldNameHash_codec);
				break;
			case 24u:
			case 26u:
				startIndex_.AddEntriesFrom(input, _repeated_startIndex_codec);
				break;
			case 32u:
			case 34u:
				dataPosition_.AddEntriesFrom(input, _repeated_dataPosition_codec);
				break;
			case 42u:
				ByteData = input.ReadBytes();
				break;
			}
		}
	}
}
