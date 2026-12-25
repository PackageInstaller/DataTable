using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class CarrySlotPropInfo : IMessage<CarrySlotPropInfo>, IMessage, IEquatable<CarrySlotPropInfo>, IDeepCloneable<CarrySlotPropInfo>
{
	private static readonly MessageParser<CarrySlotPropInfo> _parser = new MessageParser<CarrySlotPropInfo>(() => new CarrySlotPropInfo());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int SlotId_;

	public const int RatioFieldNumber = 2;

	private int Ratio_;

	[DebuggerNonUserCode]
	public static MessageParser<CarrySlotPropInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(37);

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
	public int Ratio
	{
		get
		{
			return Ratio_;
		}
		set
		{
			Ratio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CarrySlotPropInfo()
	{
	}

	[DebuggerNonUserCode]
	public CarrySlotPropInfo(CarrySlotPropInfo p1)
		: this()
	{
		SlotId_ = p1.SlotId_;
		Ratio_ = p1.Ratio_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CarrySlotPropInfo Clone()
	{
		return new CarrySlotPropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CarrySlotPropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CarrySlotPropInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (Ratio != p1.Ratio)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (Ratio != 0)
		{
			num ^= Ratio.GetHashCode();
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
		if (SlotId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SlotId);
		}
		if (Ratio != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Ratio);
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (Ratio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ratio);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CarrySlotPropInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.Ratio != 0)
			{
				Ratio = p1.Ratio;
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
				SlotId = p1.ReadInt32();
				break;
			case 16u:
				Ratio = p1.ReadInt32();
				break;
			}
		}
	}
}
