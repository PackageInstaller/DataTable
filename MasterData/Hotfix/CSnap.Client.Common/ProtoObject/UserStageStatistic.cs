using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserStageStatistic : IMessage<UserStageStatistic>, IMessage, IEquatable<UserStageStatistic>, IDeepCloneable<UserStageStatistic>
{
	private static readonly MessageParser<UserStageStatistic> _parser = new MessageParser<UserStageStatistic>(() => new UserStageStatistic());

	private UnknownFieldSet _unknownFields;

	public const int StageFieldNumber = 1;

	private int stage_;

	public const int GradeScoreFieldNumber = 2;

	private int gradeScore_;

	public const int TimeConsumeFieldNumber = 3;

	private int timeConsume_;

	public const int PassFieldNumber = 4;

	private bool pass_;

	[DebuggerNonUserCode]
	public static MessageParser<UserStageStatistic> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Stage
	{
		get
		{
			return stage_;
		}
		set
		{
			stage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GradeScore
	{
		get
		{
			return gradeScore_;
		}
		set
		{
			gradeScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TimeConsume
	{
		get
		{
			return timeConsume_;
		}
		set
		{
			timeConsume_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Pass
	{
		get
		{
			return pass_;
		}
		set
		{
			pass_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserStageStatistic()
	{
	}

	[DebuggerNonUserCode]
	public UserStageStatistic(UserStageStatistic other)
		: this()
	{
		stage_ = other.stage_;
		gradeScore_ = other.gradeScore_;
		timeConsume_ = other.timeConsume_;
		pass_ = other.pass_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserStageStatistic Clone()
	{
		return new UserStageStatistic(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserStageStatistic);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserStageStatistic other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Stage != other.Stage)
		{
			return false;
		}
		if (GradeScore != other.GradeScore)
		{
			return false;
		}
		if (TimeConsume != other.TimeConsume)
		{
			return false;
		}
		if (Pass != other.Pass)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Stage != 0)
		{
			num ^= Stage.GetHashCode();
		}
		if (GradeScore != 0)
		{
			num ^= GradeScore.GetHashCode();
		}
		if (TimeConsume != 0)
		{
			num ^= TimeConsume.GetHashCode();
		}
		if (Pass)
		{
			num ^= Pass.GetHashCode();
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
		if (Stage != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Stage);
		}
		if (GradeScore != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(GradeScore);
		}
		if (TimeConsume != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(TimeConsume);
		}
		if (Pass)
		{
			output.WriteRawTag(32);
			output.WriteBool(Pass);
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
		if (Stage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stage);
		}
		if (GradeScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GradeScore);
		}
		if (TimeConsume != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeConsume);
		}
		if (Pass)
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
	public void MergeFrom(UserStageStatistic other)
	{
		if (other != null)
		{
			if (other.Stage != 0)
			{
				Stage = other.Stage;
			}
			if (other.GradeScore != 0)
			{
				GradeScore = other.GradeScore;
			}
			if (other.TimeConsume != 0)
			{
				TimeConsume = other.TimeConsume;
			}
			if (other.Pass)
			{
				Pass = other.Pass;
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
				Stage = input.ReadInt32();
				break;
			case 16u:
				GradeScore = input.ReadInt32();
				break;
			case 24u:
				TimeConsume = input.ReadInt32();
				break;
			case 32u:
				Pass = input.ReadBool();
				break;
			}
		}
	}
}
