using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class DivineWeaponEnhanceUnitUnlockCond : IMessage<DivineWeaponEnhanceUnitUnlockCond>, IMessage, IEquatable<DivineWeaponEnhanceUnitUnlockCond>, IDeepCloneable<DivineWeaponEnhanceUnitUnlockCond>
{
	private static readonly MessageParser<DivineWeaponEnhanceUnitUnlockCond> _parser = new MessageParser<DivineWeaponEnhanceUnitUnlockCond>(() => new DivineWeaponEnhanceUnitUnlockCond());

	private UnknownFieldSet _unknownFields;

	public const int UnitIdFieldNumber = 1;

	private int UnitId_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	[DebuggerNonUserCode]
	public static MessageParser<DivineWeaponEnhanceUnitUnlockCond> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(79);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int UnitId
	{
		get
		{
			return UnitId_;
		}
		set
		{
			UnitId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DivineWeaponEnhanceUnitUnlockCond()
	{
	}

	[DebuggerNonUserCode]
	public DivineWeaponEnhanceUnitUnlockCond(DivineWeaponEnhanceUnitUnlockCond p1)
		: this()
	{
		UnitId_ = p1.UnitId_;
		Level_ = p1.Level_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DivineWeaponEnhanceUnitUnlockCond Clone()
	{
		return new DivineWeaponEnhanceUnitUnlockCond(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DivineWeaponEnhanceUnitUnlockCond);
	}

	[DebuggerNonUserCode]
	public bool Equals(DivineWeaponEnhanceUnitUnlockCond p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UnitId != p1.UnitId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UnitId != 0)
		{
			num ^= UnitId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
		if (UnitId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(UnitId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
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
		if (UnitId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnitId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DivineWeaponEnhanceUnitUnlockCond p1)
	{
		if (p1 != null)
		{
			if (p1.UnitId != 0)
			{
				UnitId = p1.UnitId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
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
				UnitId = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			}
		}
	}
}
