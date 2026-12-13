using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalTermTypeInfo : IMessage<ConfigDataSBSectHuanShouCrystalTermTypeInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalTermTypeInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalTermTypeInfo>
{
	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalTermTypeInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalTermTypeInfo>(() => new ConfigDataSBSectHuanShouCrystalTermTypeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TermGroupFieldNumber = 3;

	private SBSectHuanShouCrystalTermGroupType TermGroup_;

	public const int SpecificCrystalTypeFieldNumber = 4;

	private SBSectHuanShouCrystalType SpecificCrystalType_;

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalTermTypeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalTermTypeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SBSectHuanShouCrystalTermGroupType TermGroup
	{
		get
		{
			return TermGroup_;
		}
		set
		{
			TermGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalType SpecificCrystalType
	{
		get
		{
			return SpecificCrystalType_;
		}
		set
		{
			SpecificCrystalType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermTypeInfo(ConfigDataSBSectHuanShouCrystalTermTypeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TermGroup_ = _1.TermGroup_;
		SpecificCrystalType_ = _1.SpecificCrystalType_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalTermTypeInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalTermTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouCrystalTermTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalTermTypeInfo _1)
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
		if (TermGroup != _1.TermGroup)
		{
			return false;
		}
		if (SpecificCrystalType != _1.SpecificCrystalType)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			num ^= TermGroup.GetHashCode();
		}
		if (SpecificCrystalType != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			num ^= SpecificCrystalType.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)TermGroup);
		}
		if (SpecificCrystalType != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)SpecificCrystalType);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(DescStrKey);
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
		if (TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TermGroup);
		}
		if (SpecificCrystalType != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SpecificCrystalType);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalTermTypeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
			{
				TermGroup = _1.TermGroup;
			}
			if (_1.SpecificCrystalType != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
			{
				SpecificCrystalType = _1.SpecificCrystalType;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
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
				TermGroup_ = (SBSectHuanShouCrystalTermGroupType)_1.ReadEnum();
				break;
			case 32u:
				SpecificCrystalType_ = (SBSectHuanShouCrystalType)_1.ReadEnum();
				break;
			case 42u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
