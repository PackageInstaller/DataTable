using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EquipSeparatorEquipSkillReq : IMessage<EquipSeparatorEquipSkillReq>, IMessage, IEquatable<EquipSeparatorEquipSkillReq>, IDeepCloneable<EquipSeparatorEquipSkillReq>
{
	private static readonly MessageParser<EquipSeparatorEquipSkillReq> _parser = new MessageParser<EquipSeparatorEquipSkillReq>(() => new EquipSeparatorEquipSkillReq());

	private UnknownFieldSet _unknownFields;

	public const int ESTypeFieldNumber = 2;

	private int ESType_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int SkillIdFieldNumber = 4;

	private int SkillId_;

	public const int ActiveFieldNumber = 5;

	private bool Active_;

	public const int EquipFieldNumber = 6;

	private bool Equip_;

	[DebuggerNonUserCode]
	public static MessageParser<EquipSeparatorEquipSkillReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EquipSeparatorReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int SkillId
	{
		get
		{
			return SkillId_;
		}
		set
		{
			SkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Active
	{
		get
		{
			return Active_;
		}
		set
		{
			Active_ = value;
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
	public EquipSeparatorEquipSkillReq()
	{
	}

	[DebuggerNonUserCode]
	public EquipSeparatorEquipSkillReq(EquipSeparatorEquipSkillReq p1)
		: this()
	{
		ESType_ = p1.ESType_;
		CharId_ = p1.CharId_;
		SkillId_ = p1.SkillId_;
		Active_ = p1.Active_;
		Equip_ = p1.Equip_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EquipSeparatorEquipSkillReq Clone()
	{
		return new EquipSeparatorEquipSkillReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EquipSeparatorEquipSkillReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(EquipSeparatorEquipSkillReq p1)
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
		if (SkillId != p1.SkillId)
		{
			return false;
		}
		if (Active != p1.Active)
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
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (Active)
		{
			num ^= Active.GetHashCode();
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
		if (SkillId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SkillId);
		}
		if (Active)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(Active);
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
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (Active)
		{
			num += 2;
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
	public void MergeFrom(EquipSeparatorEquipSkillReq p1)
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
			if (p1.SkillId != 0)
			{
				SkillId = p1.SkillId;
			}
			if (p1.Active)
			{
				Active = p1.Active;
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
				SkillId = p1.ReadInt32();
				break;
			case 40u:
				Active = p1.ReadBool();
				break;
			case 48u:
				Equip = p1.ReadBool();
				break;
			}
		}
	}
}
