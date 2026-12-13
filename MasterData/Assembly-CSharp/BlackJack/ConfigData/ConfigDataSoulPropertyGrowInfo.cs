using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulPropertyGrowInfo : IMessage<ConfigDataSoulPropertyGrowInfo>, IMessage, IEquatable<ConfigDataSoulPropertyGrowInfo>, IDeepCloneable<ConfigDataSoulPropertyGrowInfo>
{
	public static Dictionary<int, Dictionary<int, ConfigDataSoulPropertyGrowInfo>> GroupLevel2Infos = new Dictionary<int, Dictionary<int, ConfigDataSoulPropertyGrowInfo>>();

	private static readonly MessageParser<ConfigDataSoulPropertyGrowInfo> _parser = new MessageParser<ConfigDataSoulPropertyGrowInfo>(() => new ConfigDataSoulPropertyGrowInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int GrowCoefficientFieldNumber = 5;

	private int GrowCoefficient_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulPropertyGrowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulPropertyGrowInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GrowCoefficient
	{
		get
		{
			return GrowCoefficient_;
		}
		set
		{
			GrowCoefficient_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulPropertyGrowInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulPropertyGrowInfo(ConfigDataSoulPropertyGrowInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupId_ = _1.GroupId_;
		Level_ = _1.Level_;
		GrowCoefficient_ = _1.GrowCoefficient_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulPropertyGrowInfo Clone()
	{
		return new ConfigDataSoulPropertyGrowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulPropertyGrowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulPropertyGrowInfo _1)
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
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (GrowCoefficient != _1.GrowCoefficient)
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (GrowCoefficient != 0)
		{
			num ^= GrowCoefficient.GetHashCode();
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
		if (GroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GroupId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (GrowCoefficient != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GrowCoefficient);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (GrowCoefficient != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GrowCoefficient);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulPropertyGrowInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.GrowCoefficient != 0)
			{
				GrowCoefficient = _1.GrowCoefficient;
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
				GroupId = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				GrowCoefficient = _1.ReadInt32();
				break;
			}
		}
	}
}
