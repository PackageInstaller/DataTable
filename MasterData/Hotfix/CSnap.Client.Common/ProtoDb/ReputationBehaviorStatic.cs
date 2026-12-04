using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class ReputationBehaviorStatic : IMessage<ReputationBehaviorStatic>, IMessage, IEquatable<ReputationBehaviorStatic>, IDeepCloneable<ReputationBehaviorStatic>
{
	private static readonly MessageParser<ReputationBehaviorStatic> _parser = new MessageParser<ReputationBehaviorStatic>(() => new ReputationBehaviorStatic());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int LastResetTimeFieldNumber = 2;

	private long lastResetTime_;

	public const int ActiveCountFieldNumber = 3;

	private int activeCount_;

	public const int TriggerProgressFieldNumber = 4;

	private int triggerProgress_;

	[DebuggerNonUserCode]
	public static MessageParser<ReputationBehaviorStatic> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastResetTime
	{
		get
		{
			return lastResetTime_;
		}
		set
		{
			lastResetTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActiveCount
	{
		get
		{
			return activeCount_;
		}
		set
		{
			activeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TriggerProgress
	{
		get
		{
			return triggerProgress_;
		}
		set
		{
			triggerProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ReputationBehaviorStatic()
	{
	}

	[DebuggerNonUserCode]
	public ReputationBehaviorStatic(ReputationBehaviorStatic other)
		: this()
	{
		id_ = other.id_;
		lastResetTime_ = other.lastResetTime_;
		activeCount_ = other.activeCount_;
		triggerProgress_ = other.triggerProgress_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ReputationBehaviorStatic Clone()
	{
		return new ReputationBehaviorStatic(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ReputationBehaviorStatic);
	}

	[DebuggerNonUserCode]
	public bool Equals(ReputationBehaviorStatic other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (LastResetTime != other.LastResetTime)
		{
			return false;
		}
		if (ActiveCount != other.ActiveCount)
		{
			return false;
		}
		if (TriggerProgress != other.TriggerProgress)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (LastResetTime != 0L)
		{
			num ^= LastResetTime.GetHashCode();
		}
		if (ActiveCount != 0)
		{
			num ^= ActiveCount.GetHashCode();
		}
		if (TriggerProgress != 0)
		{
			num ^= TriggerProgress.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Id);
		}
		if (LastResetTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(LastResetTime);
		}
		if (ActiveCount != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ActiveCount);
		}
		if (TriggerProgress != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(TriggerProgress);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (LastResetTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastResetTime);
		}
		if (ActiveCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActiveCount);
		}
		if (TriggerProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerProgress);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ReputationBehaviorStatic other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.LastResetTime != 0L)
			{
				LastResetTime = other.LastResetTime;
			}
			if (other.ActiveCount != 0)
			{
				ActiveCount = other.ActiveCount;
			}
			if (other.TriggerProgress != 0)
			{
				TriggerProgress = other.TriggerProgress;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				LastResetTime = input.ReadInt64();
				break;
			case 24u:
				ActiveCount = input.ReadInt32();
				break;
			case 32u:
				TriggerProgress = input.ReadInt32();
				break;
			}
		}
	}
}
