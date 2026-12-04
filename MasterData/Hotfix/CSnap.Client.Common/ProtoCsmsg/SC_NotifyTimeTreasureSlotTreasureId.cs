using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyTimeTreasureSlotTreasureId : IMessage<SC_NotifyTimeTreasureSlotTreasureId>, IMessage, IEquatable<SC_NotifyTimeTreasureSlotTreasureId>, IDeepCloneable<SC_NotifyTimeTreasureSlotTreasureId>
{
	private static readonly MessageParser<SC_NotifyTimeTreasureSlotTreasureId> _parser = new MessageParser<SC_NotifyTimeTreasureSlotTreasureId>(() => new SC_NotifyTimeTreasureSlotTreasureId());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int slotId_;

	public const int TreasureChestIdFieldNumber = 2;

	private int treasureChestId_;

	public const int SourceFieldNumber = 3;

	private int source_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyTimeTreasureSlotTreasureId> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TreasureChestReflection.Descriptor.MessageTypes.get_Item(4);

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
	public SC_NotifyTimeTreasureSlotTreasureId()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyTimeTreasureSlotTreasureId(SC_NotifyTimeTreasureSlotTreasureId other)
		: this()
	{
		slotId_ = other.slotId_;
		treasureChestId_ = other.treasureChestId_;
		source_ = other.source_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyTimeTreasureSlotTreasureId Clone()
	{
		return new SC_NotifyTimeTreasureSlotTreasureId(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyTimeTreasureSlotTreasureId);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyTimeTreasureSlotTreasureId other)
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
		if (TreasureChestId != other.TreasureChestId)
		{
			return false;
		}
		if (Source != other.Source)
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
		if (TreasureChestId != 0)
		{
			num ^= TreasureChestId.GetHashCode();
		}
		if (Source != 0)
		{
			num ^= Source.GetHashCode();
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
		if (TreasureChestId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(TreasureChestId);
		}
		if (Source != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Source);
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
		if (TreasureChestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureChestId);
		}
		if (Source != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Source);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyTimeTreasureSlotTreasureId other)
	{
		if (other != null)
		{
			if (other.SlotId != 0)
			{
				SlotId = other.SlotId;
			}
			if (other.TreasureChestId != 0)
			{
				TreasureChestId = other.TreasureChestId;
			}
			if (other.Source != 0)
			{
				Source = other.Source;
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
				TreasureChestId = input.ReadInt32();
				break;
			case 24u:
				Source = input.ReadInt32();
				break;
			}
		}
	}
}
