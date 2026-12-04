using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class ActivityRankBase : IMessage<ActivityRankBase>, IMessage, IEquatable<ActivityRankBase>, IDeepCloneable<ActivityRankBase>
{
	private static readonly MessageParser<ActivityRankBase> _parser = new MessageParser<ActivityRankBase>(() => new ActivityRankBase());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int RankTypeFieldNumber = 2;

	private int rankType_;

	public const int NextRefreshTimeFieldNumber = 3;

	private long nextRefreshTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityRankBase> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityRankReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RankType
	{
		get
		{
			return rankType_;
		}
		set
		{
			rankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long NextRefreshTime
	{
		get
		{
			return nextRefreshTime_;
		}
		set
		{
			nextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityRankBase()
	{
	}

	[DebuggerNonUserCode]
	public ActivityRankBase(ActivityRankBase other)
		: this()
	{
		id_ = other.id_;
		rankType_ = other.rankType_;
		nextRefreshTime_ = other.nextRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityRankBase Clone()
	{
		return new ActivityRankBase(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityRankBase);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityRankBase other)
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
		if (RankType != other.RankType)
		{
			return false;
		}
		if (NextRefreshTime != other.NextRefreshTime)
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
		if (RankType != 0)
		{
			num ^= RankType.GetHashCode();
		}
		if (NextRefreshTime != 0L)
		{
			num ^= NextRefreshTime.GetHashCode();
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
		if (RankType != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RankType);
		}
		if (NextRefreshTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(NextRefreshTime);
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
		if (RankType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankType);
		}
		if (NextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityRankBase other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.RankType != 0)
			{
				RankType = other.RankType;
			}
			if (other.NextRefreshTime != 0L)
			{
				NextRefreshTime = other.NextRefreshTime;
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
				RankType = input.ReadInt32();
				break;
			case 24u:
				NextRefreshTime = input.ReadInt64();
				break;
			}
		}
	}
}
