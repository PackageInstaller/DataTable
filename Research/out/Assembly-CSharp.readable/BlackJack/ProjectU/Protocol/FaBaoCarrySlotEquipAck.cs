using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoCarrySlotEquipAck : IMessage<FaBaoCarrySlotEquipAck>, IMessage, IEquatable<FaBaoCarrySlotEquipAck>, IDeepCloneable<FaBaoCarrySlotEquipAck>
{
	private static readonly MessageParser<FaBaoCarrySlotEquipAck> _parser = new MessageParser<FaBaoCarrySlotEquipAck>(() => new FaBaoCarrySlotEquipAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SlotIdFieldNumber = 2;

	private int SlotId_;

	public const int FaBaoIdFieldNumber = 3;

	private int FaBaoId_;

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoCarrySlotEquipAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoId
	{
		get
		{
			return FaBaoId_;
		}
		set
		{
			FaBaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FaBaoCarrySlotEquipAck()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoCarrySlotEquipAck(FaBaoCarrySlotEquipAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SlotId_ = p1.SlotId_;
		FaBaoId_ = p1.FaBaoId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoCarrySlotEquipAck Clone()
	{
		return new FaBaoCarrySlotEquipAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FaBaoCarrySlotEquipAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoCarrySlotEquipAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (FaBaoId != p1.FaBaoId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (SlotId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SlotId);
		}
		if (FaBaoId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FaBaoId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (FaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoCarrySlotEquipAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.FaBaoId != 0)
			{
				FaBaoId = p1.FaBaoId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				SlotId = p1.ReadInt32();
				break;
			case 24u:
				FaBaoId = p1.ReadInt32();
				break;
			}
		}
	}
}
