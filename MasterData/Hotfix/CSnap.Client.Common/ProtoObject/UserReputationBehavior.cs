using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserReputationBehavior : IMessage<UserReputationBehavior>, IMessage, IEquatable<UserReputationBehavior>, IDeepCloneable<UserReputationBehavior>
{
	private static readonly MessageParser<UserReputationBehavior> _parser = new MessageParser<UserReputationBehavior>(() => new UserReputationBehavior());

	private UnknownFieldSet _unknownFields;

	public const int BaseFieldNumber = 1;

	private ReputationBase base_;

	public const int ScoreChangeFieldNumber = 2;

	private int scoreChange_;

	public const int AppealTimeFieldNumber = 3;

	private long appealTime_;

	public const int AppealResponseTimeFieldNumber = 4;

	private long appealResponseTime_;

	public const int ScoreAfterFieldNumber = 5;

	private int scoreAfter_;

	[DebuggerNonUserCode]
	public static MessageParser<UserReputationBehavior> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ReputationBase Base
	{
		get
		{
			return base_;
		}
		set
		{
			base_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScoreChange
	{
		get
		{
			return scoreChange_;
		}
		set
		{
			scoreChange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long AppealTime
	{
		get
		{
			return appealTime_;
		}
		set
		{
			appealTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long AppealResponseTime
	{
		get
		{
			return appealResponseTime_;
		}
		set
		{
			appealResponseTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScoreAfter
	{
		get
		{
			return scoreAfter_;
		}
		set
		{
			scoreAfter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserReputationBehavior()
	{
	}

	[DebuggerNonUserCode]
	public UserReputationBehavior(UserReputationBehavior other)
		: this()
	{
		base_ = ((other.base_ != null) ? other.base_.Clone() : null);
		scoreChange_ = other.scoreChange_;
		appealTime_ = other.appealTime_;
		appealResponseTime_ = other.appealResponseTime_;
		scoreAfter_ = other.scoreAfter_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserReputationBehavior Clone()
	{
		return new UserReputationBehavior(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserReputationBehavior);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserReputationBehavior other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Base, other.Base))
		{
			return false;
		}
		if (ScoreChange != other.ScoreChange)
		{
			return false;
		}
		if (AppealTime != other.AppealTime)
		{
			return false;
		}
		if (AppealResponseTime != other.AppealResponseTime)
		{
			return false;
		}
		if (ScoreAfter != other.ScoreAfter)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (base_ != null)
		{
			num ^= Base.GetHashCode();
		}
		if (ScoreChange != 0)
		{
			num ^= ScoreChange.GetHashCode();
		}
		if (AppealTime != 0L)
		{
			num ^= AppealTime.GetHashCode();
		}
		if (AppealResponseTime != 0L)
		{
			num ^= AppealResponseTime.GetHashCode();
		}
		if (ScoreAfter != 0)
		{
			num ^= ScoreAfter.GetHashCode();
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
		if (base_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Base);
		}
		if (ScoreChange != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ScoreChange);
		}
		if (AppealTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(AppealTime);
		}
		if (AppealResponseTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(AppealResponseTime);
		}
		if (ScoreAfter != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(ScoreAfter);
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
		if (base_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Base);
		}
		if (ScoreChange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreChange);
		}
		if (AppealTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AppealTime);
		}
		if (AppealResponseTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AppealResponseTime);
		}
		if (ScoreAfter != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreAfter);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserReputationBehavior other)
	{
		if (other == null)
		{
			return;
		}
		if (other.base_ != null)
		{
			if (base_ == null)
			{
				Base = new ReputationBase();
			}
			Base.MergeFrom(other.Base);
		}
		if (other.ScoreChange != 0)
		{
			ScoreChange = other.ScoreChange;
		}
		if (other.AppealTime != 0L)
		{
			AppealTime = other.AppealTime;
		}
		if (other.AppealResponseTime != 0L)
		{
			AppealResponseTime = other.AppealResponseTime;
		}
		if (other.ScoreAfter != 0)
		{
			ScoreAfter = other.ScoreAfter;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
				if (base_ == null)
				{
					Base = new ReputationBase();
				}
				input.ReadMessage(Base);
				break;
			case 16u:
				ScoreChange = input.ReadInt32();
				break;
			case 24u:
				AppealTime = input.ReadInt64();
				break;
			case 32u:
				AppealResponseTime = input.ReadInt64();
				break;
			case 40u:
				ScoreAfter = input.ReadInt32();
				break;
			}
		}
	}
}
