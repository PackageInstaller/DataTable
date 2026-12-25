using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerLimitatorInfo : IMessage<ConfigDataClimbTowerLimitatorInfo>, IMessage, IEquatable<ConfigDataClimbTowerLimitatorInfo>, IDeepCloneable<ConfigDataClimbTowerLimitatorInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerLimitatorInfo> _parser = new MessageParser<ConfigDataClimbTowerLimitatorInfo>(() => new ConfigDataClimbTowerLimitatorInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EffectTypeFieldNumber = 3;

	private ClimbTowerLimitatorEffectType EffectType_;

	public const int ParamFieldNumber = 4;

	private int Param_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerLimitatorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerLimitatorInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerLimitatorEffectType EffectType
	{
		get
		{
			return EffectType_;
		}
		set
		{
			EffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param
	{
		get
		{
			return Param_;
		}
		set
		{
			Param_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerLimitatorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerLimitatorInfo(ConfigDataClimbTowerLimitatorInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EffectType_ = p1.EffectType_;
		Param_ = p1.Param_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerLimitatorInfo Clone()
	{
		return new ConfigDataClimbTowerLimitatorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataClimbTowerLimitatorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerLimitatorInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (EffectType != p1.EffectType)
		{
			return false;
		}
		if (Param != p1.Param)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (EffectType != ClimbTowerLimitatorEffectType.ClimbTowerLimitatorEffectType_Unknow)
		{
			num ^= EffectType.GetHashCode();
		}
		if (Param != 0)
		{
			num ^= Param.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (EffectType != ClimbTowerLimitatorEffectType.ClimbTowerLimitatorEffectType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)EffectType);
		}
		if (Param != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Param);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (EffectType != ClimbTowerLimitatorEffectType.ClimbTowerLimitatorEffectType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectType);
		}
		if (Param != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerLimitatorInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.EffectType != ClimbTowerLimitatorEffectType.ClimbTowerLimitatorEffectType_Unknow)
			{
				EffectType = p1.EffectType;
			}
			if (p1.Param != 0)
			{
				Param = p1.Param;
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
				ID = p1.ReadInt32();
				break;
			case 24u:
				EffectType_ = (ClimbTowerLimitatorEffectType)p1.ReadEnum();
				break;
			case 32u:
				Param = p1.ReadInt32();
				break;
			}
		}
	}
}
