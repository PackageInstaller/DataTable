using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ThinkingDataType : IMessage<ThinkingDataType>, IMessage, IEquatable<ThinkingDataType>, IDeepCloneable<ThinkingDataType>
{
	private static readonly MessageParser<ThinkingDataType> _parser = new MessageParser<ThinkingDataType>(() => new ThinkingDataType());

	private UnknownFieldSet _unknownFields;

	public const int Types_FieldNumber = 1;

	private int types_;

	public const int IsFlagFieldNumber = 2;

	private bool isFlag_;

	public const int StrFieldNumber = 3;

	private string str_ = "";

	public const int IntValFieldNumber = 4;

	private long intVal_;

	public const int FloatValFieldNumber = 5;

	private float floatVal_;

	public const int ListValFieldNumber = 6;

	private static readonly FieldCodec<ThinkingDataType> _repeated_listVal_codec = FieldCodec.ForMessage(50u, Parser);

	private readonly RepeatedField<ThinkingDataType> listVal_ = new RepeatedField<ThinkingDataType>();

	public const int MapValFieldNumber = 7;

	private static readonly MapField<string, ThinkingDataType>.Codec _map_mapVal_codec = new MapField<string, ThinkingDataType>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, Parser), 58u);

	private readonly MapField<string, ThinkingDataType> mapVal_ = new MapField<string, ThinkingDataType>();

	[DebuggerNonUserCode]
	public static MessageParser<ThinkingDataType> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Types_
	{
		get
		{
			return types_;
		}
		set
		{
			types_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFlag
	{
		get
		{
			return isFlag_;
		}
		set
		{
			isFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Str
	{
		get
		{
			return str_;
		}
		set
		{
			str_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public float FloatVal
	{
		get
		{
			return floatVal_;
		}
		set
		{
			floatVal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ThinkingDataType> ListVal => listVal_;

	[DebuggerNonUserCode]
	public MapField<string, ThinkingDataType> MapVal => mapVal_;

	[DebuggerNonUserCode]
	public ThinkingDataType()
	{
	}

	[DebuggerNonUserCode]
	public ThinkingDataType(ThinkingDataType other)
		: this()
	{
		types_ = other.types_;
		isFlag_ = other.isFlag_;
		str_ = other.str_;
		intVal_ = other.intVal_;
		floatVal_ = other.floatVal_;
		listVal_ = other.listVal_.Clone();
		mapVal_ = other.mapVal_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ThinkingDataType Clone()
	{
		return new ThinkingDataType(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ThinkingDataType);
	}

	[DebuggerNonUserCode]
	public bool Equals(ThinkingDataType other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Types_ != other.Types_)
		{
			return false;
		}
		if (IsFlag != other.IsFlag)
		{
			return false;
		}
		if (Str != other.Str)
		{
			return false;
		}
		if (IntVal != other.IntVal)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FloatVal, other.FloatVal))
		{
			return false;
		}
		if (!listVal_.Equals(other.listVal_))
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
		if (Types_ != 0)
		{
			num ^= Types_.GetHashCode();
		}
		if (IsFlag)
		{
			num ^= IsFlag.GetHashCode();
		}
		if (Str.Length != 0)
		{
			num ^= Str.GetHashCode();
		}
		if (IntVal != 0L)
		{
			num ^= IntVal.GetHashCode();
		}
		if (FloatVal != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FloatVal);
		}
		num ^= listVal_.GetHashCode();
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
		if (Types_ != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Types_);
		}
		if (IsFlag)
		{
			output.WriteRawTag(16);
			output.WriteBool(IsFlag);
		}
		if (Str.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(Str);
		}
		if (IntVal != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(IntVal);
		}
		if (FloatVal != 0f)
		{
			output.WriteRawTag(45);
			output.WriteFloat(FloatVal);
		}
		listVal_.WriteTo(output, _repeated_listVal_codec);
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
		if (Types_ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Types_);
		}
		if (IsFlag)
		{
			num += 2;
		}
		if (Str.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Str);
		}
		if (IntVal != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IntVal);
		}
		if (FloatVal != 0f)
		{
			num += 5;
		}
		num += listVal_.CalculateSize(_repeated_listVal_codec);
		num += mapVal_.CalculateSize(_map_mapVal_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ThinkingDataType other)
	{
		if (other != null)
		{
			if (other.Types_ != 0)
			{
				Types_ = other.Types_;
			}
			if (other.IsFlag)
			{
				IsFlag = other.IsFlag;
			}
			if (other.Str.Length != 0)
			{
				Str = other.Str;
			}
			if (other.IntVal != 0L)
			{
				IntVal = other.IntVal;
			}
			if (other.FloatVal != 0f)
			{
				FloatVal = other.FloatVal;
			}
			listVal_.Add(other.listVal_);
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
				Types_ = input.ReadInt32();
				break;
			case 16u:
				IsFlag = input.ReadBool();
				break;
			case 26u:
				Str = input.ReadString();
				break;
			case 32u:
				IntVal = input.ReadInt64();
				break;
			case 45u:
				FloatVal = input.ReadFloat();
				break;
			case 50u:
				listVal_.AddEntriesFrom(input, _repeated_listVal_codec);
				break;
			case 58u:
				mapVal_.AddEntriesFrom(input, _map_mapVal_codec);
				break;
			}
		}
	}
}
