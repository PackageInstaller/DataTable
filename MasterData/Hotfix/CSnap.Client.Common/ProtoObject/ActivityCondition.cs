using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ActivityCondition : IMessage<ActivityCondition>, IMessage, IEquatable<ActivityCondition>, IDeepCloneable<ActivityCondition>
{
	private static readonly MessageParser<ActivityCondition> _parser = new MessageParser<ActivityCondition>(() => new ActivityCondition());

	private UnknownFieldSet _unknownFields;

	public const int ConditionFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_condition_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> condition_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ActivityCondition> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> Condition => condition_;

	[DebuggerNonUserCode]
	public ActivityCondition()
	{
	}

	[DebuggerNonUserCode]
	public ActivityCondition(ActivityCondition other)
		: this()
	{
		condition_ = other.condition_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityCondition Clone()
	{
		return new ActivityCondition(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityCondition);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityCondition other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!condition_.Equals(other.condition_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= condition_.GetHashCode();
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
		condition_.WriteTo(output, _repeated_condition_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += condition_.CalculateSize(_repeated_condition_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityCondition other)
	{
		if (other != null)
		{
			condition_.Add(other.condition_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				condition_.AddEntriesFrom(input, _repeated_condition_codec);
			}
		}
	}
}
