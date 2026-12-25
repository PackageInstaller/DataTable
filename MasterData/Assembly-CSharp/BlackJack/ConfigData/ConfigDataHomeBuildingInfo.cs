using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeBuildingInfo : IMessage<ConfigDataHomeBuildingInfo>, IMessage, IEquatable<ConfigDataHomeBuildingInfo>, IDeepCloneable<ConfigDataHomeBuildingInfo>
{
	public List<ConfigDataHomeBuildingLevelInfo> BuildingLevelInfos = new List<ConfigDataHomeBuildingLevelInfo>();

	private static readonly MessageParser<ConfigDataHomeBuildingInfo> _parser = new MessageParser<ConfigDataHomeBuildingInfo>(() => new ConfigDataHomeBuildingInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BuildingTypeFieldNumber = 3;

	private HomeBuildingType BuildingType_;

	public const int InitLevelFieldNumber = 4;

	private int InitLevel_;

	public const int BuildingDescStrKeyFieldNumber = 5;

	private string BuildingDescStrKey_ = "";

	public const int BuildingNameStrKeyFieldNumber = 6;

	private string BuildingNameStrKey_ = "";

	public const int FunctionNameStrKeyFieldNumber = 7;

	private string FunctionNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeBuildingInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeBuildingInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public HomeBuildingType BuildingType
	{
		get
		{
			return BuildingType_;
		}
		set
		{
			BuildingType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitLevel
	{
		get
		{
			return InitLevel_;
		}
		set
		{
			InitLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BuildingDescStrKey
	{
		get
		{
			return BuildingDescStrKey_;
		}
		set
		{
			BuildingDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuildingDesc => ConfigDataUtils._0024Shb(BuildingDescStrKey);

	[DebuggerNonUserCode]
	public string BuildingNameStrKey
	{
		get
		{
			return BuildingNameStrKey_;
		}
		set
		{
			BuildingNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuildingName => ConfigDataUtils._0024Shb(BuildingNameStrKey);

	[DebuggerNonUserCode]
	public string FunctionNameStrKey
	{
		get
		{
			return FunctionNameStrKey_;
		}
		set
		{
			FunctionNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FunctionName => ConfigDataUtils._0024Shb(FunctionNameStrKey);

	public ConfigDataHomeBuildingLevelInfo GetLevelConfInfo(int p1)
	{
		return BuildingLevelInfos.Find((ConfigDataHomeBuildingLevelInfo configDataHomeBuildingLevelInfo) => configDataHomeBuildingLevelInfo.Level == p1);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingInfo(ConfigDataHomeBuildingInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BuildingType_ = p1.BuildingType_;
		InitLevel_ = p1.InitLevel_;
		BuildingDescStrKey_ = p1.BuildingDescStrKey_;
		BuildingNameStrKey_ = p1.BuildingNameStrKey_;
		FunctionNameStrKey_ = p1.FunctionNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingInfo Clone()
	{
		return new ConfigDataHomeBuildingInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeBuildingInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeBuildingInfo p1)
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
		if (BuildingType != p1.BuildingType)
		{
			return false;
		}
		if (InitLevel != p1.InitLevel)
		{
			return false;
		}
		if (BuildingDescStrKey != p1.BuildingDescStrKey)
		{
			return false;
		}
		if (BuildingNameStrKey != p1.BuildingNameStrKey)
		{
			return false;
		}
		if (FunctionNameStrKey != p1.FunctionNameStrKey)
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
		if (BuildingType != HomeBuildingType.HomeBuildingType_None)
		{
			num ^= BuildingType.GetHashCode();
		}
		if (InitLevel != 0)
		{
			num ^= InitLevel.GetHashCode();
		}
		if (BuildingDescStrKey.Length != 0)
		{
			num ^= BuildingDescStrKey.GetHashCode();
		}
		if (BuildingNameStrKey.Length != 0)
		{
			num ^= BuildingNameStrKey.GetHashCode();
		}
		if (FunctionNameStrKey.Length != 0)
		{
			num ^= FunctionNameStrKey.GetHashCode();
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
		if (BuildingType != HomeBuildingType.HomeBuildingType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)BuildingType);
		}
		if (InitLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(InitLevel);
		}
		if (BuildingDescStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(BuildingDescStrKey);
		}
		if (BuildingNameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(BuildingNameStrKey);
		}
		if (FunctionNameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(FunctionNameStrKey);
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
		if (BuildingType != HomeBuildingType.HomeBuildingType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BuildingType);
		}
		if (InitLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitLevel);
		}
		if (BuildingDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BuildingDescStrKey);
		}
		if (BuildingNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BuildingNameStrKey);
		}
		if (FunctionNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FunctionNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeBuildingInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BuildingType != HomeBuildingType.HomeBuildingType_None)
			{
				BuildingType = p1.BuildingType;
			}
			if (p1.InitLevel != 0)
			{
				InitLevel = p1.InitLevel;
			}
			if (p1.BuildingDescStrKey.Length != 0)
			{
				BuildingDescStrKey = p1.BuildingDescStrKey;
			}
			if (p1.BuildingNameStrKey.Length != 0)
			{
				BuildingNameStrKey = p1.BuildingNameStrKey;
			}
			if (p1.FunctionNameStrKey.Length != 0)
			{
				FunctionNameStrKey = p1.FunctionNameStrKey;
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
				BuildingType_ = (HomeBuildingType)p1.ReadEnum();
				break;
			case 32u:
				InitLevel = p1.ReadInt32();
				break;
			case 42u:
				BuildingDescStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				BuildingNameStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				FunctionNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
