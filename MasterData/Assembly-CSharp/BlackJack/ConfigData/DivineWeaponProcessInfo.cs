using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class DivineWeaponProcessInfo : IMessage<DivineWeaponProcessInfo>, IMessage, IEquatable<DivineWeaponProcessInfo>, IDeepCloneable<DivineWeaponProcessInfo>
{
	private static readonly MessageParser<DivineWeaponProcessInfo> _parser = new MessageParser<DivineWeaponProcessInfo>(() => new DivineWeaponProcessInfo());

	private UnknownFieldSet _unknownFields;

	public const int EnhanceTypeFieldNumber = 1;

	private DivineWeaponEnhanceGroupType EnhanceType_;

	public const int ProcessFieldNumber = 2;

	private int Process_;

	[DebuggerNonUserCode]
	public static MessageParser<DivineWeaponProcessInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(81);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public DivineWeaponEnhanceGroupType EnhanceType
	{
		get
		{
			return EnhanceType_;
		}
		set
		{
			EnhanceType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Process
	{
		get
		{
			return Process_;
		}
		set
		{
			Process_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DivineWeaponProcessInfo()
	{
	}

	[DebuggerNonUserCode]
	public DivineWeaponProcessInfo(DivineWeaponProcessInfo _1)
		: this()
	{
		EnhanceType_ = _1.EnhanceType_;
		Process_ = _1.Process_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DivineWeaponProcessInfo Clone()
	{
		return new DivineWeaponProcessInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DivineWeaponProcessInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(DivineWeaponProcessInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EnhanceType != _1.EnhanceType)
		{
			return false;
		}
		if (Process != _1.Process)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EnhanceType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
		{
			num ^= EnhanceType.GetHashCode();
		}
		if (Process != 0)
		{
			num ^= Process.GetHashCode();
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
		if (EnhanceType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)EnhanceType);
		}
		if (Process != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Process);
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
		if (EnhanceType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EnhanceType);
		}
		if (Process != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Process);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DivineWeaponProcessInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EnhanceType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
			{
				EnhanceType = _1.EnhanceType;
			}
			if (_1.Process != 0)
			{
				Process = _1.Process;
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
				EnhanceType_ = (DivineWeaponEnhanceGroupType)_1.ReadEnum();
				break;
			case 16u:
				Process = _1.ReadInt32();
				break;
			}
		}
	}
}
