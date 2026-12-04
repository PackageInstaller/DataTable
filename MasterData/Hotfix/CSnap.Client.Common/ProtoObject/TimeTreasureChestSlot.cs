using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class TimeTreasureChestSlot : IMessage<TimeTreasureChestSlot>, IMessage, IEquatable<TimeTreasureChestSlot>, IDeepCloneable<TimeTreasureChestSlot>
{
	private static readonly MessageParser<TimeTreasureChestSlot> _parser = new MessageParser<TimeTreasureChestSlot>(() => new TimeTreasureChestSlot());

	private UnknownFieldSet _unknownFields;

	public const int TreasureChestIdFieldNumber = 1;

	private int treasureChestId_;

	public const int StartTimeFieldNumber = 2;

	private long startTime_;

	public const int IdFieldNumber = 3;

	private int id_;

	public const int IsUnlockFieldNumber = 4;

	private bool isUnlock_;

	[DebuggerNonUserCode]
	public static MessageParser<TimeTreasureChestSlot> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TreasureChestReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TreasureChestId
	{
		get
		{
			return treasureChestId_;
		}
		set
		{
			treasureChestId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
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
	public bool IsUnlock
	{
		get
		{
			return isUnlock_;
		}
		set
		{
			isUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TimeTreasureChestSlot()
	{
	}

	[DebuggerNonUserCode]
	public TimeTreasureChestSlot(TimeTreasureChestSlot other)
		: this()
	{
		treasureChestId_ = other.treasureChestId_;
		startTime_ = other.startTime_;
		id_ = other.id_;
		isUnlock_ = other.isUnlock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public TimeTreasureChestSlot Clone()
	{
		return new TimeTreasureChestSlot(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as TimeTreasureChestSlot);
	}

	[DebuggerNonUserCode]
	public bool Equals(TimeTreasureChestSlot other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreasureChestId != other.TreasureChestId)
		{
			return false;
		}
		if (StartTime != other.StartTime)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TreasureChestId != 0)
		{
			num ^= TreasureChestId.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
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
		if (TreasureChestId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TreasureChestId);
		}
		if (StartTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(StartTime);
		}
		if (Id != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Id);
		}
		if (IsUnlock)
		{
			output.WriteRawTag(32);
			output.WriteBool(IsUnlock);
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
		if (TreasureChestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureChestId);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IsUnlock)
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
	public void MergeFrom(TimeTreasureChestSlot other)
	{
		if (other != null)
		{
			if (other.TreasureChestId != 0)
			{
				TreasureChestId = other.TreasureChestId;
			}
			if (other.StartTime != 0L)
			{
				StartTime = other.StartTime;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.IsUnlock)
			{
				IsUnlock = other.IsUnlock;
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
				TreasureChestId = input.ReadInt32();
				break;
			case 16u:
				StartTime = input.ReadInt64();
				break;
			case 24u:
				Id = input.ReadInt32();
				break;
			case 32u:
				IsUnlock = input.ReadBool();
				break;
			}
		}
	}
}
