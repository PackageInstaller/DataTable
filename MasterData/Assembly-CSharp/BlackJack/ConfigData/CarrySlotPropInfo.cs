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
	public CarrySlotPropInfo(CarrySlotPropInfo _1)
		: this()
	{
		SlotId_ = _1.SlotId_;
		Ratio_ = _1.Ratio_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CarrySlotPropInfo Clone()
	{
		return new CarrySlotPropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CarrySlotPropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(CarrySlotPropInfo _1)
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
		if (Ratio != _1.Ratio)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SlotId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SlotId);
		}
		if (Ratio != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Ratio);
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
	public void MergeFrom(CarrySlotPropInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SlotId != 0)
			{
				SlotId = _1.SlotId;
			}
			if (_1.Ratio != 0)
			{
				Ratio = _1.Ratio;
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
				Ratio = _1.ReadInt32();
				break;
			}
		}
	}
}
