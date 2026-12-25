using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EquipSeparatorEquipSoulReq : IMessage<EquipSeparatorEquipSoulReq>, IMessage, IEquatable<EquipSeparatorEquipSoulReq>, IDeepCloneable<EquipSeparatorEquipSoulReq>
{
	private static readonly MessageParser<EquipSeparatorEquipSoulReq> _parser = new MessageParser<EquipSeparatorEquipSoulReq>(() => new EquipSeparatorEquipSoulReq());

	private UnknownFieldSet _unknownFields;

	public const int ESTypeFieldNumber = 2;

	private int ESType_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int SoulInstanceIdFieldNumber = 4;

	private long SoulInstanceId_;

	public const int SlotIndexFieldNumber = 5;

	private int SlotIndex_;

	public const int EquipFieldNumber = 6;

	private bool Equip_;

	[DebuggerNonUserCode]
	public static MessageParser<EquipSeparatorEquipSoulReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EquipSeparatorReflection.Descriptor.MessageTypes.get_Item(9);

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
	public long SoulInstanceId
	{
		get
		{
			return SoulInstanceId_;
		}
		set
		{
			SoulInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotIndex
	{
		get
		{
			return SlotIndex_;
		}
		set
		{
			SlotIndex_ = value;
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
	public EquipSeparatorEquipSoulReq()
	{
	}

	[DebuggerNonUserCode]
	public EquipSeparatorEquipSoulReq(EquipSeparatorEquipSoulReq p1)
		: this()
	{
		ESType_ = p1.ESType_;
		CharId_ = p1.CharId_;
		SoulInstanceId_ = p1.SoulInstanceId_;
		SlotIndex_ = p1.SlotIndex_;
		Equip_ = p1.Equip_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EquipSeparatorEquipSoulReq Clone()
	{
		return new EquipSeparatorEquipSoulReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EquipSeparatorEquipSoulReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(EquipSeparatorEquipSoulReq p1)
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
		if (SoulInstanceId != p1.SoulInstanceId)
		{
			return false;
		}
		if (SlotIndex != p1.SlotIndex)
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
		if (SoulInstanceId != 0L)
		{
			num ^= SoulInstanceId.GetHashCode();
		}
		if (SlotIndex != 0)
		{
			num ^= SlotIndex.GetHashCode();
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
		if (SoulInstanceId != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(SoulInstanceId);
		}
		if (SlotIndex != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SlotIndex);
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
		if (SoulInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SoulInstanceId);
		}
		if (SlotIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIndex);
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
	public void MergeFrom(EquipSeparatorEquipSoulReq p1)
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
			if (p1.SoulInstanceId != 0L)
			{
				SoulInstanceId = p1.SoulInstanceId;
			}
			if (p1.SlotIndex != 0)
			{
				SlotIndex = p1.SlotIndex;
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
				SoulInstanceId = p1.ReadInt64();
				break;
			case 40u:
				SlotIndex = p1.ReadInt32();
				break;
			case 48u:
				Equip = p1.ReadBool();
				break;
			}
		}
	}
}
