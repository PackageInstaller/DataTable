using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class ActivityBp : IMessage<ActivityBp>, IMessage, IEquatable<ActivityBp>, IDeepCloneable<ActivityBp>
{
	private static readonly MessageParser<ActivityBp> _parser = new MessageParser<ActivityBp>(() => new ActivityBp());

	private UnknownFieldSet _unknownFields;

	public const int HasGainLevelFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_hasGainLevel_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> hasGainLevel_ = new RepeatedField<int>();

	public const int OwnFieldNumber = 2;

	private bool own_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityBp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityBpReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> HasGainLevel => hasGainLevel_;

	[DebuggerNonUserCode]
	public bool Own
	{
		get
		{
			return own_;
		}
		set
		{
			own_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityBp()
	{
	}

	[DebuggerNonUserCode]
	public ActivityBp(ActivityBp other)
		: this()
	{
		hasGainLevel_ = other.hasGainLevel_.Clone();
		own_ = other.own_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityBp Clone()
	{
		return new ActivityBp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityBp);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityBp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!hasGainLevel_.Equals(other.hasGainLevel_))
		{
			return false;
		}
		if (Own != other.Own)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= hasGainLevel_.GetHashCode();
		if (Own)
		{
			num ^= Own.GetHashCode();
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
		hasGainLevel_.WriteTo(output, _repeated_hasGainLevel_codec);
		if (Own)
		{
			output.WriteRawTag(16);
			output.WriteBool(Own);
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
		num += hasGainLevel_.CalculateSize(_repeated_hasGainLevel_codec);
		if (Own)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityBp other)
	{
		if (other != null)
		{
			hasGainLevel_.Add(other.hasGainLevel_);
			if (other.Own)
			{
				Own = other.Own;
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
			case 10u:
				hasGainLevel_.AddEntriesFrom(input, _repeated_hasGainLevel_codec);
				break;
			case 16u:
				Own = input.ReadBool();
				break;
			}
		}
	}
}
