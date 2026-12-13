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
	public DivineWeaponEnhanceUnitUnlockCond(DivineWeaponEnhanceUnitUnlockCond _1)
		: this()
	{
		UnitId_ = _1.UnitId_;
		Level_ = _1.Level_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DivineWeaponEnhanceUnitUnlockCond Clone()
	{
		return new DivineWeaponEnhanceUnitUnlockCond(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DivineWeaponEnhanceUnitUnlockCond);
	}

	[DebuggerNonUserCode]
	public bool Equals(DivineWeaponEnhanceUnitUnlockCond _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UnitId != _1.UnitId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UnitId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(UnitId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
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
	public void MergeFrom(DivineWeaponEnhanceUnitUnlockCond _1)
	{
		if (_1 != null)
		{
			if (_1.UnitId != 0)
			{
				UnitId = _1.UnitId;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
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
				UnitId = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			}
		}
	}
}
