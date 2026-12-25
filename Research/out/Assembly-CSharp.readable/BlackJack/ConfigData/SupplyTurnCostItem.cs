using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SupplyTurnCostItem : IMessage<SupplyTurnCostItem>, IMessage, IEquatable<SupplyTurnCostItem>, IDeepCloneable<SupplyTurnCostItem>
{
	private static readonly MessageParser<SupplyTurnCostItem> _parser = new MessageParser<SupplyTurnCostItem>(() => new SupplyTurnCostItem());

	private UnknownFieldSet _unknownFields;

	public const int TurnFieldNumber = 1;

	private int Turn_;

	public const int CoefFieldNumber = 2;

	private int Coef_;

	[DebuggerNonUserCode]
	public static MessageParser<SupplyTurnCostItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(212);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Turn
	{
		get
		{
			return Turn_;
		}
		set
		{
			Turn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Coef
	{
		get
		{
			return Coef_;
		}
		set
		{
			Coef_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SupplyTurnCostItem()
	{
	}

	[DebuggerNonUserCode]
	public SupplyTurnCostItem(SupplyTurnCostItem p1)
		: this()
	{
		Turn_ = p1.Turn_;
		Coef_ = p1.Coef_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SupplyTurnCostItem Clone()
	{
		return new SupplyTurnCostItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SupplyTurnCostItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(SupplyTurnCostItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Turn != p1.Turn)
		{
			return false;
		}
		if (Coef != p1.Coef)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Turn != 0)
		{
			num ^= Turn.GetHashCode();
		}
		if (Coef != 0)
		{
			num ^= Coef.GetHashCode();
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
		if (Turn != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Turn);
		}
		if (Coef != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Coef);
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
		if (Turn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Turn);
		}
		if (Coef != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Coef);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SupplyTurnCostItem p1)
	{
		if (p1 != null)
		{
			if (p1.Turn != 0)
			{
				Turn = p1.Turn;
			}
			if (p1.Coef != 0)
			{
				Coef = p1.Coef;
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
				Turn = p1.ReadInt32();
				break;
			case 16u:
				Coef = p1.ReadInt32();
				break;
			}
		}
	}
}
