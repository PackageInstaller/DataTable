using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EquipSeparatorJewelryPlanApplyReq : IMessage<EquipSeparatorJewelryPlanApplyReq>, IMessage, IEquatable<EquipSeparatorJewelryPlanApplyReq>, IDeepCloneable<EquipSeparatorJewelryPlanApplyReq>
{
	private static readonly MessageParser<EquipSeparatorJewelryPlanApplyReq> _parser = new MessageParser<EquipSeparatorJewelryPlanApplyReq>(() => new EquipSeparatorJewelryPlanApplyReq());

	private UnknownFieldSet _unknownFields;

	public const int ESTypeFieldNumber = 2;

	private int ESType_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int JewelryIndexFieldNumber = 4;

	private int JewelryIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<EquipSeparatorJewelryPlanApplyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EquipSeparatorReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ESType
	{
		get
		{
			return ESType_;
		}
		set
		{
			ESType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int JewelryIndex
	{
		get
		{
			return JewelryIndex_;
		}
		set
		{
			JewelryIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EquipSeparatorJewelryPlanApplyReq()
	{
	}

	[DebuggerNonUserCode]
	public EquipSeparatorJewelryPlanApplyReq(EquipSeparatorJewelryPlanApplyReq p1)
		: this()
	{
		ESType_ = p1.ESType_;
		CharId_ = p1.CharId_;
		JewelryIndex_ = p1.JewelryIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EquipSeparatorJewelryPlanApplyReq Clone()
	{
		return new EquipSeparatorJewelryPlanApplyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EquipSeparatorJewelryPlanApplyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(EquipSeparatorJewelryPlanApplyReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ESType != p1.ESType)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (JewelryIndex != p1.JewelryIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ESType != 0)
		{
			num ^= ESType.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (JewelryIndex != 0)
		{
			num ^= JewelryIndex.GetHashCode();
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
		if (ESType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ESType);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (JewelryIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(JewelryIndex);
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
		if (ESType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ESType);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (JewelryIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JewelryIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EquipSeparatorJewelryPlanApplyReq p1)
	{
		if (p1 != null)
		{
			if (p1.ESType != 0)
			{
				ESType = p1.ESType;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.JewelryIndex != 0)
			{
				JewelryIndex = p1.JewelryIndex;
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
			case 16u:
				ESType = p1.ReadInt32();
				break;
			case 24u:
				CharId = p1.ReadInt32();
				break;
			case 32u:
				JewelryIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
