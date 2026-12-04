using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserAccumulationData : IMessage<UserAccumulationData>, IMessage, IEquatable<UserAccumulationData>, IDeepCloneable<UserAccumulationData>
{
	private static readonly MessageParser<UserAccumulationData> _parser = new MessageParser<UserAccumulationData>(() => new UserAccumulationData());

	private UnknownFieldSet _unknownFields;

	public const int DataFieldNumber = 1;

	private static readonly MapField<int, AccumulationData>.Codec _map_data_codec = new MapField<int, AccumulationData>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, AccumulationData.Parser), 10u);

	private readonly MapField<int, AccumulationData> data_ = new MapField<int, AccumulationData>();

	[DebuggerNonUserCode]
	public static MessageParser<UserAccumulationData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AccumulationDataReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, AccumulationData> Data => data_;

	[DebuggerNonUserCode]
	public UserAccumulationData()
	{
	}

	[DebuggerNonUserCode]
	public UserAccumulationData(UserAccumulationData other)
		: this()
	{
		data_ = other.data_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserAccumulationData Clone()
	{
		return new UserAccumulationData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserAccumulationData);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserAccumulationData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Data.Equals(other.Data))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Data.GetHashCode();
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
		data_.WriteTo(output, _map_data_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += data_.CalculateSize(_map_data_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserAccumulationData other)
	{
		if (other != null)
		{
			data_.Add(other.data_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				data_.AddEntriesFrom(input, _map_data_codec);
			}
		}
	}
}
