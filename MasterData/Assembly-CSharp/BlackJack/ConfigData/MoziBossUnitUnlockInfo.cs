using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class MoziBossUnitUnlockInfo : IMessage<MoziBossUnitUnlockInfo>, IMessage, IEquatable<MoziBossUnitUnlockInfo>, IDeepCloneable<MoziBossUnitUnlockInfo>
{
	private static readonly MessageParser<MoziBossUnitUnlockInfo> _parser = new MessageParser<MoziBossUnitUnlockInfo>(() => new MoziBossUnitUnlockInfo());

	private UnknownFieldSet _unknownFields;

	public const int UnitTypeFieldNumber = 1;

	private MoziBossUnitType UnitType_;

	public const int Param1FieldNumber = 2;

	private int Param1_;

	[DebuggerNonUserCode]
	public static MessageParser<MoziBossUnitUnlockInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(159);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MoziBossUnitType UnitType
	{
		get
		{
			return UnitType_;
		}
		set
		{
			UnitType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	public bool Equals(MoziBossUnitType p1, int p2)
	{
		if (UnitType != p1)
		{
			return false;
		}
		if (Param1 != p2)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MoziBossUnitUnlockInfo()
	{
	}

	[DebuggerNonUserCode]
	public MoziBossUnitUnlockInfo(MoziBossUnitUnlockInfo p1)
		: this()
	{
		UnitType_ = p1.UnitType_;
		Param1_ = p1.Param1_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MoziBossUnitUnlockInfo Clone()
	{
		return new MoziBossUnitUnlockInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MoziBossUnitUnlockInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MoziBossUnitUnlockInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UnitType != p1.UnitType)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UnitType != MoziBossUnitType.MoziBossUnitType_None)
		{
			num ^= UnitType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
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
		if (UnitType != MoziBossUnitType.MoziBossUnitType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)UnitType);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Param1);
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
		if (UnitType != MoziBossUnitType.MoziBossUnitType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UnitType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MoziBossUnitUnlockInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UnitType != MoziBossUnitType.MoziBossUnitType_None)
			{
				UnitType = p1.UnitType;
			}
			if (p1.Param1 != 0)
			{
				Param1 = p1.Param1;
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
				UnitType_ = (MoziBossUnitType)p1.ReadEnum();
				break;
			case 16u:
				Param1 = p1.ReadInt32();
				break;
			}
		}
	}
}
