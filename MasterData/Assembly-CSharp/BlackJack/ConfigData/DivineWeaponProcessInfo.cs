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
	public DivineWeaponProcessInfo(DivineWeaponProcessInfo p1)
		: this()
	{
		EnhanceType_ = p1.EnhanceType_;
		Process_ = p1.Process_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DivineWeaponProcessInfo Clone()
	{
		return new DivineWeaponProcessInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DivineWeaponProcessInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(DivineWeaponProcessInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EnhanceType != p1.EnhanceType)
		{
			return false;
		}
		if (Process != p1.Process)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (EnhanceType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)EnhanceType);
		}
		if (Process != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Process);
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
	public void MergeFrom(DivineWeaponProcessInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EnhanceType != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow)
			{
				EnhanceType = p1.EnhanceType;
			}
			if (p1.Process != 0)
			{
				Process = p1.Process;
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
				EnhanceType_ = (DivineWeaponEnhanceGroupType)p1.ReadEnum();
				break;
			case 16u:
				Process = p1.ReadInt32();
				break;
			}
		}
	}
}
