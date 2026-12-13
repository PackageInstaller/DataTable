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

	public string BuildingDesc => ConfigDataUtils._0024MGb(BuildingDescStrKey);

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

	public string BuildingName => ConfigDataUtils._0024MGb(BuildingNameStrKey);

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

	public string FunctionName => ConfigDataUtils._0024MGb(FunctionNameStrKey);

	public ConfigDataHomeBuildingLevelInfo GetLevelConfInfo(int _1)
	{
		return BuildingLevelInfos.Find((ConfigDataHomeBuildingLevelInfo configDataHomeBuildingLevelInfo) => configDataHomeBuildingLevelInfo.Level == _1);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingInfo(ConfigDataHomeBuildingInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BuildingType_ = _1.BuildingType_;
		InitLevel_ = _1.InitLevel_;
		BuildingDescStrKey_ = _1.BuildingDescStrKey_;
		BuildingNameStrKey_ = _1.BuildingNameStrKey_;
		FunctionNameStrKey_ = _1.FunctionNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeBuildingInfo Clone()
	{
		return new ConfigDataHomeBuildingInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeBuildingInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeBuildingInfo _1)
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
		if (BuildingType != _1.BuildingType)
		{
			return false;
		}
		if (InitLevel != _1.InitLevel)
		{
			return false;
		}
		if (BuildingDescStrKey != _1.BuildingDescStrKey)
		{
			return false;
		}
		if (BuildingNameStrKey != _1.BuildingNameStrKey)
		{
			return false;
		}
		if (FunctionNameStrKey != _1.FunctionNameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BuildingType != HomeBuildingType.HomeBuildingType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)BuildingType);
		}
		if (InitLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(InitLevel);
		}
		if (BuildingDescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(BuildingDescStrKey);
		}
		if (BuildingNameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(BuildingNameStrKey);
		}
		if (FunctionNameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(FunctionNameStrKey);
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
	public void MergeFrom(ConfigDataHomeBuildingInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BuildingType != HomeBuildingType.HomeBuildingType_None)
			{
				BuildingType = _1.BuildingType;
			}
			if (_1.InitLevel != 0)
			{
				InitLevel = _1.InitLevel;
			}
			if (_1.BuildingDescStrKey.Length != 0)
			{
				BuildingDescStrKey = _1.BuildingDescStrKey;
			}
			if (_1.BuildingNameStrKey.Length != 0)
			{
				BuildingNameStrKey = _1.BuildingNameStrKey;
			}
			if (_1.FunctionNameStrKey.Length != 0)
			{
				FunctionNameStrKey = _1.FunctionNameStrKey;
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
				BuildingType_ = (HomeBuildingType)_1.ReadEnum();
				break;
			case 32u:
				InitLevel = _1.ReadInt32();
				break;
			case 42u:
				BuildingDescStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				BuildingNameStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				FunctionNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
