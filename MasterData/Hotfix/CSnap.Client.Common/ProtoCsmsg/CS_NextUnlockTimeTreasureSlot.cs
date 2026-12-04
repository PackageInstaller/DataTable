using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_NextUnlockTimeTreasureSlot : IMessage<CS_NextUnlockTimeTreasureSlot>, IMessage, IEquatable<CS_NextUnlockTimeTreasureSlot>, IDeepCloneable<CS_NextUnlockTimeTreasureSlot>
{
	private static readonly MessageParser<CS_NextUnlockTimeTreasureSlot> _parser = new MessageParser<CS_NextUnlockTimeTreasureSlot>(() => new CS_NextUnlockTimeTreasureSlot());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int slotId_;

	public const int QueueIndexFieldNumber = 2;

	private int queueIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_NextUnlockTimeTreasureSlot> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TreasureChestReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return slotId_;
		}
		set
		{
			slotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int QueueIndex
	{
		get
		{
			return queueIndex_;
		}
		set
		{
			queueIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_NextUnlockTimeTreasureSlot()
	{
	}

	[DebuggerNonUserCode]
	public CS_NextUnlockTimeTreasureSlot(CS_NextUnlockTimeTreasureSlot other)
		: this()
	{
		slotId_ = other.slotId_;
		queueIndex_ = other.queueIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_NextUnlockTimeTreasureSlot Clone()
	{
		return new CS_NextUnlockTimeTreasureSlot(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_NextUnlockTimeTreasureSlot);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_NextUnlockTimeTreasureSlot other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SlotId != other.SlotId)
		{
			return false;
		}
		if (QueueIndex != other.QueueIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (QueueIndex != 0)
		{
			num ^= QueueIndex.GetHashCode();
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
		if (SlotId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SlotId);
		}
		if (QueueIndex != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(QueueIndex);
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (QueueIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QueueIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_NextUnlockTimeTreasureSlot other)
	{
		if (other != null)
		{
			if (other.SlotId != 0)
			{
				SlotId = other.SlotId;
			}
			if (other.QueueIndex != 0)
			{
				QueueIndex = other.QueueIndex;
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
				SlotId = input.ReadInt32();
				break;
			case 16u:
				QueueIndex = input.ReadInt32();
				break;
			}
		}
	}
}
