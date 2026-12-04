using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ActivityBpInfos : IMessage<ActivityBpInfos>, IMessage, IEquatable<ActivityBpInfos>, IDeepCloneable<ActivityBpInfos>
{
	private static readonly MessageParser<ActivityBpInfos> _parser = new MessageParser<ActivityBpInfos>(() => new ActivityBpInfos());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int ExpFieldNumber = 3;

	private int exp_;

	public const int AccumulateWeekExpFieldNumber = 4;

	private int accumulateWeekExp_;

	public const int BpInfosFieldNumber = 5;

	private static readonly FieldCodec<ActivityBpInfo> _repeated_bpInfos_codec = FieldCodec.ForMessage(42u, ActivityBpInfo.Parser);

	private readonly RepeatedField<ActivityBpInfo> bpInfos_ = new RepeatedField<ActivityBpInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ActivityBpInfos> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityBpReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return exp_;
		}
		set
		{
			exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AccumulateWeekExp
	{
		get
		{
			return accumulateWeekExp_;
		}
		set
		{
			accumulateWeekExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActivityBpInfo> BpInfos => bpInfos_;

	[DebuggerNonUserCode]
	public ActivityBpInfos()
	{
	}

	[DebuggerNonUserCode]
	public ActivityBpInfos(ActivityBpInfos other)
		: this()
	{
		activityId_ = other.activityId_;
		level_ = other.level_;
		exp_ = other.exp_;
		accumulateWeekExp_ = other.accumulateWeekExp_;
		bpInfos_ = other.bpInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityBpInfos Clone()
	{
		return new ActivityBpInfos(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityBpInfos);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityBpInfos other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (Exp != other.Exp)
		{
			return false;
		}
		if (AccumulateWeekExp != other.AccumulateWeekExp)
		{
			return false;
		}
		if (!bpInfos_.Equals(other.bpInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (AccumulateWeekExp != 0)
		{
			num ^= AccumulateWeekExp.GetHashCode();
		}
		num ^= bpInfos_.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ActivityId);
		}
		if (Level != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Exp);
		}
		if (AccumulateWeekExp != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(AccumulateWeekExp);
		}
		bpInfos_.WriteTo(output, _repeated_bpInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (AccumulateWeekExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccumulateWeekExp);
		}
		num += bpInfos_.CalculateSize(_repeated_bpInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityBpInfos other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.Exp != 0)
			{
				Exp = other.Exp;
			}
			if (other.AccumulateWeekExp != 0)
			{
				AccumulateWeekExp = other.AccumulateWeekExp;
			}
			bpInfos_.Add(other.bpInfos_);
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
				ActivityId = input.ReadInt32();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 24u:
				Exp = input.ReadInt32();
				break;
			case 32u:
				AccumulateWeekExp = input.ReadInt32();
				break;
			case 42u:
				bpInfos_.AddEntriesFrom(input, _repeated_bpInfos_codec);
				break;
			}
		}
	}
}
