using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class AccumulationData : IMessage<AccumulationData>, IMessage, IEquatable<AccumulationData>, IDeepCloneable<AccumulationData>
{
	private static readonly MessageParser<AccumulationData> _parser = new MessageParser<AccumulationData>(() => new AccumulationData());

	private UnknownFieldSet _unknownFields;

	public const int IntValFieldNumber = 1;

	private long intVal_;

	public const int IntListValFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_intListVal_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> intListVal_ = new RepeatedField<long>();

	public const int MapValFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_mapVal_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> mapVal_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<AccumulationData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AccumulationDataReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long IntVal
	{
		get
		{
			return intVal_;
		}
		set
		{
			intVal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> IntListVal => intListVal_;

	[DebuggerNonUserCode]
	public MapField<int, long> MapVal => mapVal_;

	[DebuggerNonUserCode]
	public AccumulationData()
	{
	}

	[DebuggerNonUserCode]
	public AccumulationData(AccumulationData other)
		: this()
	{
		intVal_ = other.intVal_;
		intListVal_ = other.intListVal_.Clone();
		mapVal_ = other.mapVal_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public AccumulationData Clone()
	{
		return new AccumulationData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as AccumulationData);
	}

	[DebuggerNonUserCode]
	public bool Equals(AccumulationData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IntVal != other.IntVal)
		{
			return false;
		}
		if (!intListVal_.Equals(other.intListVal_))
		{
			return false;
		}
		if (!MapVal.Equals(other.MapVal))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IntVal != 0L)
		{
			num ^= IntVal.GetHashCode();
		}
		num ^= intListVal_.GetHashCode();
		num ^= MapVal.GetHashCode();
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
		if (IntVal != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(IntVal);
		}
		intListVal_.WriteTo(output, _repeated_intListVal_codec);
		mapVal_.WriteTo(output, _map_mapVal_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IntVal != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IntVal);
		}
		num += intListVal_.CalculateSize(_repeated_intListVal_codec);
		num += mapVal_.CalculateSize(_map_mapVal_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AccumulationData other)
	{
		if (other != null)
		{
			if (other.IntVal != 0L)
			{
				IntVal = other.IntVal;
			}
			intListVal_.Add(other.intListVal_);
			mapVal_.Add(other.mapVal_);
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
				IntVal = input.ReadInt64();
				break;
			case 16u:
			case 18u:
				intListVal_.AddEntriesFrom(input, _repeated_intListVal_codec);
				break;
			case 26u:
				mapVal_.AddEntriesFrom(input, _map_mapVal_codec);
				break;
			}
		}
	}
}
