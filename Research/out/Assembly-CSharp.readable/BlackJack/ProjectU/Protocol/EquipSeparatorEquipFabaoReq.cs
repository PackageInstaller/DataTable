using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EquipSeparatorEquipFabaoReq : IMessage<EquipSeparatorEquipFabaoReq>, IMessage, IEquatable<EquipSeparatorEquipFabaoReq>, IDeepCloneable<EquipSeparatorEquipFabaoReq>
{
	private static readonly MessageParser<EquipSeparatorEquipFabaoReq> _parser = new MessageParser<EquipSeparatorEquipFabaoReq>(() => new EquipSeparatorEquipFabaoReq());

	private UnknownFieldSet _unknownFields;

	public const int ESTypeFieldNumber = 2;

	private int ESType_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int FabaoIdFieldNumber = 4;

	private int FabaoId_;

	public const int EnhanceSlotFieldNumber = 5;

	private int EnhanceSlot_;

	public const int EquipFieldNumber = 6;

	private bool Equip_;

	[DebuggerNonUserCode]
	public static MessageParser<EquipSeparatorEquipFabaoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EquipSeparatorReflection.Descriptor.MessageTypes.get_Item(11);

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
	public int FabaoId
	{
		get
		{
			return FabaoId_;
		}
		set
		{
			FabaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnhanceSlot
	{
		get
		{
			return EnhanceSlot_;
		}
		set
		{
			EnhanceSlot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Equip
	{
		get
		{
			return Equip_;
		}
		set
		{
			Equip_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EquipSeparatorEquipFabaoReq()
	{
	}

	[DebuggerNonUserCode]
	public EquipSeparatorEquipFabaoReq(EquipSeparatorEquipFabaoReq p1)
		: this()
	{
		ESType_ = p1.ESType_;
		CharId_ = p1.CharId_;
		FabaoId_ = p1.FabaoId_;
		EnhanceSlot_ = p1.EnhanceSlot_;
		Equip_ = p1.Equip_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EquipSeparatorEquipFabaoReq Clone()
	{
		return new EquipSeparatorEquipFabaoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EquipSeparatorEquipFabaoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(EquipSeparatorEquipFabaoReq p1)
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
		if (FabaoId != p1.FabaoId)
		{
			return false;
		}
		if (EnhanceSlot != p1.EnhanceSlot)
		{
			return false;
		}
		if (Equip != p1.Equip)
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
		if (FabaoId != 0)
		{
			num ^= FabaoId.GetHashCode();
		}
		if (EnhanceSlot != 0)
		{
			num ^= EnhanceSlot.GetHashCode();
		}
		if (Equip)
		{
			num ^= Equip.GetHashCode();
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
		if (FabaoId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FabaoId);
		}
		if (EnhanceSlot != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EnhanceSlot);
		}
		if (Equip)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(Equip);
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
		if (FabaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FabaoId);
		}
		if (EnhanceSlot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnhanceSlot);
		}
		if (Equip)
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
	public void MergeFrom(EquipSeparatorEquipFabaoReq p1)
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
			if (p1.FabaoId != 0)
			{
				FabaoId = p1.FabaoId;
			}
			if (p1.EnhanceSlot != 0)
			{
				EnhanceSlot = p1.EnhanceSlot;
			}
			if (p1.Equip)
			{
				Equip = p1.Equip;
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
				FabaoId = p1.ReadInt32();
				break;
			case 40u:
				EnhanceSlot = p1.ReadInt32();
				break;
			case 48u:
				Equip = p1.ReadBool();
				break;
			}
		}
	}
}
