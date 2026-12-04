using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserActivityBp : IMessage<UserActivityBp>, IMessage, IEquatable<UserActivityBp>, IDeepCloneable<UserActivityBp>
{
	private static readonly MessageParser<UserActivityBp> _parser = new MessageParser<UserActivityBp>(() => new UserActivityBp());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int level_;

	public const int ExpFieldNumber = 2;

	private int exp_;

	public const int AccumulateWeekExpFieldNumber = 3;

	private int accumulateWeekExp_;

	public const int GainRecodeFieldNumber = 4;

	private static readonly MapField<int, ActivityBp>.Codec _map_gainRecode_codec = new MapField<int, ActivityBp>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ActivityBp.Parser), 34u);

	private readonly MapField<int, ActivityBp> gainRecode_ = new MapField<int, ActivityBp>();

	public const int ActivityIdFieldNumber = 5;

	private int activityId_;

	public const int MailFlagMapFieldNumber = 6;

	private static readonly MapField<int, bool>.Codec _map_mailFlagMap_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 50u);

	private readonly MapField<int, bool> mailFlagMap_ = new MapField<int, bool>();

	[DebuggerNonUserCode]
	public static MessageParser<UserActivityBp> Parser => _parser;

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
	public MapField<int, ActivityBp> GainRecode => gainRecode_;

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
	public MapField<int, bool> MailFlagMap => mailFlagMap_;

	[DebuggerNonUserCode]
	public UserActivityBp()
	{
	}

	[DebuggerNonUserCode]
	public UserActivityBp(UserActivityBp other)
		: this()
	{
		level_ = other.level_;
		exp_ = other.exp_;
		accumulateWeekExp_ = other.accumulateWeekExp_;
		gainRecode_ = other.gainRecode_.Clone();
		activityId_ = other.activityId_;
		mailFlagMap_ = other.mailFlagMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserActivityBp Clone()
	{
		return new UserActivityBp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserActivityBp);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserActivityBp other)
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
		if (!GainRecode.Equals(other.GainRecode))
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!MailFlagMap.Equals(other.MailFlagMap))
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
		num ^= GainRecode.GetHashCode();
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= MailFlagMap.GetHashCode();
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
		gainRecode_.WriteTo(output, _map_gainRecode_codec);
		if (ActivityId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(ActivityId);
		}
		mailFlagMap_.WriteTo(output, _map_mailFlagMap_codec);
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
		num += gainRecode_.CalculateSize(_map_gainRecode_codec);
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += mailFlagMap_.CalculateSize(_map_mailFlagMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserActivityBp other)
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
			gainRecode_.Add(other.gainRecode_);
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			mailFlagMap_.Add(other.mailFlagMap_);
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
			case 34u:
				gainRecode_.AddEntriesFrom(input, _map_gainRecode_codec);
				break;
			case 40u:
				ActivityId = input.ReadInt32();
				break;
			case 50u:
				mailFlagMap_.AddEntriesFrom(input, _map_mailFlagMap_codec);
				break;
			}
		}
	}
}
