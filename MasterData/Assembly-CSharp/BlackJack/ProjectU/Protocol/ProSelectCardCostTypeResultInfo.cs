using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSelectCardCostTypeResultInfo : IMessage<ProSelectCardCostTypeResultInfo>, IMessage, IEquatable<ProSelectCardCostTypeResultInfo>, IDeepCloneable<ProSelectCardCostTypeResultInfo>
{
	private static readonly MessageParser<ProSelectCardCostTypeResultInfo> _parser = new MessageParser<ProSelectCardCostTypeResultInfo>(() => new ProSelectCardCostTypeResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int CanSelectFieldNumber = 1;

	private bool CanSelect_;

	public const int CostTypeFieldNumber = 2;

	private int CostType_;

	public const int GiftIdFieldNumber = 3;

	private int GiftId_;

	public const int SpecialTicketIdFieldNumber = 4;

	private int SpecialTicketId_;

	public const int LeftFreeTimesFieldNumber = 5;

	private int LeftFreeTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSelectCardCostTypeResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool CanSelect
	{
		get
		{
			return CanSelect_;
		}
		set
		{
			CanSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CostType
	{
		get
		{
			return CostType_;
		}
		set
		{
			CostType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiftId
	{
		get
		{
			return GiftId_;
		}
		set
		{
			GiftId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpecialTicketId
	{
		get
		{
			return SpecialTicketId_;
		}
		set
		{
			SpecialTicketId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LeftFreeTimes
	{
		get
		{
			return LeftFreeTimes_;
		}
		set
		{
			LeftFreeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSelectCardCostTypeResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSelectCardCostTypeResultInfo(ProSelectCardCostTypeResultInfo p1)
		: this()
	{
		CanSelect_ = p1.CanSelect_;
		CostType_ = p1.CostType_;
		GiftId_ = p1.GiftId_;
		SpecialTicketId_ = p1.SpecialTicketId_;
		LeftFreeTimes_ = p1.LeftFreeTimes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSelectCardCostTypeResultInfo Clone()
	{
		return new ProSelectCardCostTypeResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSelectCardCostTypeResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSelectCardCostTypeResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CanSelect != p1.CanSelect)
		{
			return false;
		}
		if (CostType != p1.CostType)
		{
			return false;
		}
		if (GiftId != p1.GiftId)
		{
			return false;
		}
		if (SpecialTicketId != p1.SpecialTicketId)
		{
			return false;
		}
		if (LeftFreeTimes != p1.LeftFreeTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CanSelect)
		{
			num ^= CanSelect.GetHashCode();
		}
		if (CostType != 0)
		{
			num ^= CostType.GetHashCode();
		}
		if (GiftId != 0)
		{
			num ^= GiftId.GetHashCode();
		}
		if (SpecialTicketId != 0)
		{
			num ^= SpecialTicketId.GetHashCode();
		}
		if (LeftFreeTimes != 0)
		{
			num ^= LeftFreeTimes.GetHashCode();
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
		if (CanSelect)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(CanSelect);
		}
		if (CostType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CostType);
		}
		if (GiftId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GiftId);
		}
		if (SpecialTicketId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SpecialTicketId);
		}
		if (LeftFreeTimes != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LeftFreeTimes);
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
		if (CanSelect)
		{
			num += 2;
		}
		if (CostType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostType);
		}
		if (GiftId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiftId);
		}
		if (SpecialTicketId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpecialTicketId);
		}
		if (LeftFreeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftFreeTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSelectCardCostTypeResultInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CanSelect)
			{
				CanSelect = p1.CanSelect;
			}
			if (p1.CostType != 0)
			{
				CostType = p1.CostType;
			}
			if (p1.GiftId != 0)
			{
				GiftId = p1.GiftId;
			}
			if (p1.SpecialTicketId != 0)
			{
				SpecialTicketId = p1.SpecialTicketId;
			}
			if (p1.LeftFreeTimes != 0)
			{
				LeftFreeTimes = p1.LeftFreeTimes;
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
				CanSelect = p1.ReadBool();
				break;
			case 16u:
				CostType = p1.ReadInt32();
				break;
			case 24u:
				GiftId = p1.ReadInt32();
				break;
			case 32u:
				SpecialTicketId = p1.ReadInt32();
				break;
			case 40u:
				LeftFreeTimes = p1.ReadInt32();
				break;
			}
		}
	}
}
