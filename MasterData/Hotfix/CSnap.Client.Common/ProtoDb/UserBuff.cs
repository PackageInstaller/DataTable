using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserBuff : IMessage<UserBuff>, IMessage, IEquatable<UserBuff>, IDeepCloneable<UserBuff>
{
	private static readonly MessageParser<UserBuff> _parser = new MessageParser<UserBuff>(() => new UserBuff());

	private UnknownFieldSet _unknownFields;

	public const int BuffGuidFieldNumber = 1;

	private ulong buffGuid_;

	public const int IdFieldNumber = 2;

	private int id_;

	public const int EndTimeFieldNumber = 3;

	private long endTime_;

	public const int CountFieldNumber = 4;

	private int count_;

	public const int SourceFieldNumber = 5;

	private int source_;

	public const int SourceIdFieldNumber = 6;

	private ulong sourceId_;

	public const int SeasonIdFieldNumber = 10;

	private int seasonId_;

	[DebuggerNonUserCode]
	public static MessageParser<UserBuff> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong BuffGuid
	{
		get
		{
			return buffGuid_;
		}
		set
		{
			buffGuid_ = value;
		}
	}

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
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Source
	{
		get
		{
			return source_;
		}
		set
		{
			source_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong SourceId
	{
		get
		{
			return sourceId_;
		}
		set
		{
			sourceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return seasonId_;
		}
		set
		{
			seasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserBuff()
	{
	}

	[DebuggerNonUserCode]
	public UserBuff(UserBuff other)
		: this()
	{
		buffGuid_ = other.buffGuid_;
		id_ = other.id_;
		endTime_ = other.endTime_;
		count_ = other.count_;
		source_ = other.source_;
		sourceId_ = other.sourceId_;
		seasonId_ = other.seasonId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserBuff Clone()
	{
		return new UserBuff(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserBuff);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserBuff other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuffGuid != other.BuffGuid)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (Source != other.Source)
		{
			return false;
		}
		if (SourceId != other.SourceId)
		{
			return false;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BuffGuid != 0L)
		{
			num ^= BuffGuid.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (Source != 0)
		{
			num ^= Source.GetHashCode();
		}
		if (SourceId != 0L)
		{
			num ^= SourceId.GetHashCode();
		}
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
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
		if (BuffGuid != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(BuffGuid);
		}
		if (Id != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Id);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(EndTime);
		}
		if (Count != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Count);
		}
		if (Source != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(Source);
		}
		if (SourceId != 0L)
		{
			output.WriteRawTag(48);
			output.WriteUInt64(SourceId);
		}
		if (SeasonId != 0)
		{
			output.WriteRawTag(80);
			output.WriteInt32(SeasonId);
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
		if (BuffGuid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BuffGuid);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (Source != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Source);
		}
		if (SourceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(SourceId);
		}
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserBuff other)
	{
		if (other != null)
		{
			if (other.BuffGuid != 0L)
			{
				BuffGuid = other.BuffGuid;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.Source != 0)
			{
				Source = other.Source;
			}
			if (other.SourceId != 0L)
			{
				SourceId = other.SourceId;
			}
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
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
				BuffGuid = input.ReadUInt64();
				break;
			case 16u:
				Id = input.ReadInt32();
				break;
			case 24u:
				EndTime = input.ReadInt64();
				break;
			case 32u:
				Count = input.ReadInt32();
				break;
			case 40u:
				Source = input.ReadInt32();
				break;
			case 48u:
				SourceId = input.ReadUInt64();
				break;
			case 80u:
				SeasonId = input.ReadInt32();
				break;
			}
		}
	}
}
