using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class Condition : IMessage<Condition>, IMessage, IEquatable<Condition>, IDeepCloneable<Condition>
{
	private static readonly MessageParser<Condition> _parser = new MessageParser<Condition>(() => new Condition());

	private UnknownFieldSet _unknownFields;

	public const int ConditionIdFieldNumber = 1;

	private int conditionId_;

	public const int ValueListFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_valueList_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> valueList_ = new RepeatedField<long>();

	public const int IsCompletedFieldNumber = 3;

	private bool isCompleted_;

	public const int ValueFieldNumber = 4;

	private long value_;

	[DebuggerNonUserCode]
	public static MessageParser<Condition> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ConditionId
	{
		get
		{
			return conditionId_;
		}
		set
		{
			conditionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> ValueList => valueList_;

	[DebuggerNonUserCode]
	public bool IsCompleted
	{
		get
		{
			return isCompleted_;
		}
		set
		{
			isCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Value
	{
		get
		{
			return value_;
		}
		set
		{
			value_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Condition()
	{
	}

	[DebuggerNonUserCode]
	public Condition(Condition other)
		: this()
	{
		conditionId_ = other.conditionId_;
		valueList_ = other.valueList_.Clone();
		isCompleted_ = other.isCompleted_;
		value_ = other.value_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public Condition Clone()
	{
		return new Condition(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as Condition);
	}

	[DebuggerNonUserCode]
	public bool Equals(Condition other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConditionId != other.ConditionId)
		{
			return false;
		}
		if (!valueList_.Equals(other.valueList_))
		{
			return false;
		}
		if (IsCompleted != other.IsCompleted)
		{
			return false;
		}
		if (Value != other.Value)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ConditionId != 0)
		{
			num ^= ConditionId.GetHashCode();
		}
		num ^= valueList_.GetHashCode();
		if (IsCompleted)
		{
			num ^= IsCompleted.GetHashCode();
		}
		if (Value != 0L)
		{
			num ^= Value.GetHashCode();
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
		if (ConditionId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ConditionId);
		}
		valueList_.WriteTo(output, _repeated_valueList_codec);
		if (IsCompleted)
		{
			output.WriteRawTag(24);
			output.WriteBool(IsCompleted);
		}
		if (Value != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(Value);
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
		if (ConditionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConditionId);
		}
		num += valueList_.CalculateSize(_repeated_valueList_codec);
		if (IsCompleted)
		{
			num += 2;
		}
		if (Value != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Value);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Condition other)
	{
		if (other != null)
		{
			if (other.ConditionId != 0)
			{
				ConditionId = other.ConditionId;
			}
			valueList_.Add(other.valueList_);
			if (other.IsCompleted)
			{
				IsCompleted = other.IsCompleted;
			}
			if (other.Value != 0L)
			{
				Value = other.Value;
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
				ConditionId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				valueList_.AddEntriesFrom(input, _repeated_valueList_codec);
				break;
			case 24u:
				IsCompleted = input.ReadBool();
				break;
			case 32u:
				Value = input.ReadInt64();
				break;
			}
		}
	}
}
