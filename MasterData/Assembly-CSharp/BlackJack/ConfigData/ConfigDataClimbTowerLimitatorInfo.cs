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
	public ConfigDataClimbTowerLimitatorInfo(ConfigDataClimbTowerLimitatorInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EffectType_ = _1.EffectType_;
		Param_ = _1.Param_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerLimitatorInfo Clone()
	{
		return new ConfigDataClimbTowerLimitatorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerLimitatorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerLimitatorInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (EffectType != _1.EffectType)
		{
			return false;
		}
		if (Param != _1.Param)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (EffectType != ClimbTowerLimitatorEffectType.ClimbTowerLimitatorEffectType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EffectType);
		}
		if (Param != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Param);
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
	public void MergeFrom(ConfigDataClimbTowerLimitatorInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.EffectType != ClimbTowerLimitatorEffectType.ClimbTowerLimitatorEffectType_Unknow)
			{
				EffectType = _1.EffectType;
			}
			if (_1.Param != 0)
			{
				Param = _1.Param;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				EffectType_ = (ClimbTowerLimitatorEffectType)_1.ReadEnum();
				break;
			case 32u:
				Param = _1.ReadInt32();
				break;
			}
		}
	}
}
