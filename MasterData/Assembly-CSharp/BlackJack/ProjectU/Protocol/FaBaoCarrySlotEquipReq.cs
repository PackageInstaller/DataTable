using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoCarrySlotEquipReq : IMessage<FaBaoCarrySlotEquipReq>, IMessage, IEquatable<FaBaoCarrySlotEquipReq>, IDeepCloneable<FaBaoCarrySlotEquipReq>
{
	private static readonly MessageParser<FaBaoCarrySlotEquipReq> _parser = new MessageParser<FaBaoCarrySlotEquipReq>(() => new FaBaoCarrySlotEquipReq());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int SlotId_;

	public const int FaBaoIdFieldNumber = 2;

	private int FaBaoId_;

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoCarrySlotEquipReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public FaBaoCarrySlotEquipReq()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoCarrySlotEquipReq(FaBaoCarrySlotEquipReq _1)
		: this()
	{
		SlotId_ = _1.SlotId_;
		FaBaoId_ = _1.FaBaoId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoCarrySlotEquipReq Clone()
	{
		return new FaBaoCarrySlotEquipReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FaBaoCarrySlotEquipReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoCarrySlotEquipReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SlotId != _1.SlotId)
		{
			return false;
		}
		if (FaBaoId != _1.FaBaoId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SlotId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SlotId);
		}
		if (FaBaoId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FaBaoId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(FaBaoCarrySlotEquipReq _1)
	{
		if (_1 != null)
		{
			if (_1.SlotId != 0)
			{
				SlotId = _1.SlotId;
			}
			if (_1.FaBaoId != 0)
			{
				FaBaoId = _1.FaBaoId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				SlotId = _1.ReadInt32();
				break;
			case 16u:
				FaBaoId = _1.ReadInt32();
				break;
			}
		}
	}
}
