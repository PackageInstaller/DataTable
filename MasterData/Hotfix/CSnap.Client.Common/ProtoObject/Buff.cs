using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class Buff : IMessage<Buff>, IMessage, IEquatable<Buff>, IDeepCloneable<Buff>
{
	private static readonly MessageParser<Buff> _parser = new MessageParser<Buff>(() => new Buff());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int BuffTypeFieldNumber = 2;

	private int buffType_;

	public const int BuffGuidFieldNumber = 3;

	private ulong buffGuid_;

	public const int EndTimeFieldNumber = 4;

	private long endTime_;

	public const int CountFieldNumber = 5;

	private int count_;

	[DebuggerNonUserCode]
	public static MessageParser<Buff> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BuffType
	{
		get
		{
			return buffType_;
		}
		set
		{
			buffType_ = value;
		}
	}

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
	public Buff()
	{
	}

	[DebuggerNonUserCode]
	public Buff(Buff other)
		: this()
	{
		id_ = other.id_;
		buffType_ = other.buffType_;
		buffGuid_ = other.buffGuid_;
		endTime_ = other.endTime_;
		count_ = other.count_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public Buff Clone()
	{
		return new Buff(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as Buff);
	}

	[DebuggerNonUserCode]
	public bool Equals(Buff other)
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
		if (BuffType != other.BuffType)
		{
			return false;
		}
		if (BuffGuid != other.BuffGuid)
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
		if (BuffType != 0)
		{
			num ^= BuffType.GetHashCode();
		}
		if (BuffGuid != 0L)
		{
			num ^= BuffGuid.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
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
		if (BuffType != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(BuffType);
		}
		if (BuffGuid != 0L)
		{
			output.WriteRawTag(24);
			output.WriteUInt64(BuffGuid);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(EndTime);
		}
		if (Count != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(Count);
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
		if (BuffType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffType);
		}
		if (BuffGuid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BuffGuid);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Buff other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.BuffType != 0)
			{
				BuffType = other.BuffType;
			}
			if (other.BuffGuid != 0L)
			{
				BuffGuid = other.BuffGuid;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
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
				BuffType = input.ReadInt32();
				break;
			case 24u:
				BuffGuid = input.ReadUInt64();
				break;
			case 32u:
				EndTime = input.ReadInt64();
				break;
			case 40u:
				Count = input.ReadInt32();
				break;
			}
		}
	}
}
