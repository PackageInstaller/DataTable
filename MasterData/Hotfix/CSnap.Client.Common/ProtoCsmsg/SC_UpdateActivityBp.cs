using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_UpdateActivityBp : IMessage<SC_UpdateActivityBp>, IMessage, IEquatable<SC_UpdateActivityBp>, IDeepCloneable<SC_UpdateActivityBp>
{
	private static readonly MessageParser<SC_UpdateActivityBp> _parser = new MessageParser<SC_UpdateActivityBp>(() => new SC_UpdateActivityBp());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int level_;

	public const int ExpFieldNumber = 2;

	private int exp_;

	public const int AccumulateWeekExpFieldNumber = 3;

	private int accumulateWeekExp_;

	public const int ActivityIdFieldNumber = 4;

	private int activityId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateActivityBp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityBpReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SC_UpdateActivityBp()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateActivityBp(SC_UpdateActivityBp other)
		: this()
	{
		level_ = other.level_;
		exp_ = other.exp_;
		accumulateWeekExp_ = other.accumulateWeekExp_;
		activityId_ = other.activityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateActivityBp Clone()
	{
		return new SC_UpdateActivityBp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateActivityBp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateActivityBp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (Level != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Exp);
		}
		if (AccumulateWeekExp != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(AccumulateWeekExp);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ActivityId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateActivityBp other)
	{
		if (other != null)
		{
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
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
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
				Level = input.ReadInt32();
				break;
			case 16u:
				Exp = input.ReadInt32();
				break;
			case 24u:
				AccumulateWeekExp = input.ReadInt32();
				break;
			case 32u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
