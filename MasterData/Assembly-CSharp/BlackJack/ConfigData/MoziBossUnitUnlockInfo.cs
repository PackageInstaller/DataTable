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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(156);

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

	public bool Equals(MoziBossUnitType _1, int _1)
	{
		if (UnitType != _1)
		{
			return false;
		}
		if (Param1 != _1)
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
	public MoziBossUnitUnlockInfo(MoziBossUnitUnlockInfo _1)
		: this()
	{
		UnitType_ = _1.UnitType_;
		Param1_ = _1.Param1_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MoziBossUnitUnlockInfo Clone()
	{
		return new MoziBossUnitUnlockInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MoziBossUnitUnlockInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MoziBossUnitUnlockInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UnitType != _1.UnitType)
		{
			return false;
		}
		if (Param1 != _1.Param1)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UnitType != MoziBossUnitType.MoziBossUnitType_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)UnitType);
		}
		if (Param1 != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Param1);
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
	public void MergeFrom(MoziBossUnitUnlockInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UnitType != MoziBossUnitType.MoziBossUnitType_None)
			{
				UnitType = _1.UnitType;
			}
			if (_1.Param1 != 0)
			{
				Param1 = _1.Param1;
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
				UnitType_ = (MoziBossUnitType)_1.ReadEnum();
				break;
			case 16u:
				Param1 = _1.ReadInt32();
				break;
			}
		}
	}
}
