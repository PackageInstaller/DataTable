using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectTuDiInfo : IMessage<ConfigDataSelfBuildSectTuDiInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectTuDiInfo>, IDeepCloneable<ConfigDataSelfBuildSectTuDiInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectTuDiInfo> _parser = new MessageParser<ConfigDataSelfBuildSectTuDiInfo>(() => new ConfigDataSelfBuildSectTuDiInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ShiFuTypeFieldNumber = 3;

	private SBSectShiTuType ShiFuType_;

	public const int ReputationLevelFieldNumber = 4;

	private int ReputationLevel_;

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectTuDiInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectTuDiInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ReputationLevel
	{
		get
		{
			return ReputationLevel_;
		}
		set
		{
			ReputationLevel_ = value;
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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectTuDiInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectTuDiInfo(ConfigDataSelfBuildSectTuDiInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ShiFuType_ = p1.ShiFuType_;
		ReputationLevel_ = p1.ReputationLevel_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectTuDiInfo Clone()
	{
		return new ConfigDataSelfBuildSectTuDiInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectTuDiInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectTuDiInfo p1)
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
		if (ShiFuType != p1.ShiFuType)
		{
			return false;
		}
		if (ReputationLevel != p1.ReputationLevel)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (ShiFuType != SBSectShiTuType.SBSectShiTuType_Unknow)
		{
			num ^= ShiFuType.GetHashCode();
		}
		if (ReputationLevel != 0)
		{
			num ^= ReputationLevel.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ShiFuType != SBSectShiTuType.SBSectShiTuType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ShiFuType);
		}
		if (ReputationLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ReputationLevel);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(DescStrKey);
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
		if (ShiFuType != SBSectShiTuType.SBSectShiTuType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ShiFuType);
		}
		if (ReputationLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReputationLevel);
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
	public void MergeFrom(ConfigDataSelfBuildSectTuDiInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ShiFuType != SBSectShiTuType.SBSectShiTuType_Unknow)
			{
				ShiFuType = p1.ShiFuType;
			}
			if (p1.ReputationLevel != 0)
			{
				ReputationLevel = p1.ReputationLevel;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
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
				ShiFuType_ = (SBSectShiTuType)p1.ReadEnum();
				break;
			case 32u:
				ReputationLevel = p1.ReadInt32();
				break;
			case 42u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
