using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectShiFuInfo : IMessage<ConfigDataSelfBuildSectShiFuInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectShiFuInfo>, IDeepCloneable<ConfigDataSelfBuildSectShiFuInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectShiFuInfo> _parser = new MessageParser<ConfigDataSelfBuildSectShiFuInfo>(() => new ConfigDataSelfBuildSectShiFuInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ShiFuTypeFieldNumber = 3;

	private SBSectShiTuType ShiFuType_;

	public const int DescStrKeyFieldNumber = 4;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectShiFuInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectShiFuInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SBSectShiTuType ShiFuType
	{
		get
		{
			return ShiFuType_;
		}
		set
		{
			ShiFuType_ = value;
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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectShiFuInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectShiFuInfo(ConfigDataSelfBuildSectShiFuInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ShiFuType_ = _1.ShiFuType_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectShiFuInfo Clone()
	{
		return new ConfigDataSelfBuildSectShiFuInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectShiFuInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectShiFuInfo _1)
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
		if (ShiFuType != _1.ShiFuType)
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
		if (ShiFuType != SBSectShiTuType.SBSectShiTuType_Unknow)
		{
			num ^= ShiFuType.GetHashCode();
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
		if (ShiFuType != SBSectShiTuType.SBSectShiTuType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ShiFuType);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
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
		if (ShiFuType != SBSectShiTuType.SBSectShiTuType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ShiFuType);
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
	public void MergeFrom(ConfigDataSelfBuildSectShiFuInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ShiFuType != SBSectShiTuType.SBSectShiTuType_Unknow)
			{
				ShiFuType = _1.ShiFuType;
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
				ShiFuType_ = (SBSectShiTuType)_1.ReadEnum();
				break;
			case 34u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
