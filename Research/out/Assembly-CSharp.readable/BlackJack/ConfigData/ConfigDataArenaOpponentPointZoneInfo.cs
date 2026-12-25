using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataArenaOpponentPointZoneInfo : IMessage<ConfigDataArenaOpponentPointZoneInfo>, IMessage, IEquatable<ConfigDataArenaOpponentPointZoneInfo>, IDeepCloneable<ConfigDataArenaOpponentPointZoneInfo>
{
	public static Dictionary<int, ConfigDataArenaOpponentPointZoneInfo> Index2ZoneInfos = new Dictionary<int, ConfigDataArenaOpponentPointZoneInfo>();

	private static readonly MessageParser<ConfigDataArenaOpponentPointZoneInfo> _parser = new MessageParser<ConfigDataArenaOpponentPointZoneInfo>(() => new ConfigDataArenaOpponentPointZoneInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int IndexFieldNumber = 4;

	private int Index_;

	public const int MinPercentFieldNumber = 5;

	private int MinPercent_;

	public const int MaxPercentFieldNumber = 6;

	private int MaxPercent_;

	public const int VictoryPointFieldNumber = 7;

	private int VictoryPoint_;

	public const int MinBattlePowerFieldNumber = 8;

	private int MinBattlePower_;

	public const int MaxBattlePowerFieldNumber = 9;

	private int MaxBattlePower_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataArenaOpponentPointZoneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataArenaOpponentPointZoneInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinPercent
	{
		get
		{
			return MinPercent_;
		}
		set
		{
			MinPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxPercent
	{
		get
		{
			return MaxPercent_;
		}
		set
		{
			MaxPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VictoryPoint
	{
		get
		{
			return VictoryPoint_;
		}
		set
		{
			VictoryPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinBattlePower
	{
		get
		{
			return MinBattlePower_;
		}
		set
		{
			MinBattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxBattlePower
	{
		get
		{
			return MaxBattlePower_;
		}
		set
		{
			MaxBattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaOpponentPointZoneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaOpponentPointZoneInfo(ConfigDataArenaOpponentPointZoneInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		Index_ = p1.Index_;
		MinPercent_ = p1.MinPercent_;
		MaxPercent_ = p1.MaxPercent_;
		VictoryPoint_ = p1.VictoryPoint_;
		MinBattlePower_ = p1.MinBattlePower_;
		MaxBattlePower_ = p1.MaxBattlePower_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaOpponentPointZoneInfo Clone()
	{
		return new ConfigDataArenaOpponentPointZoneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataArenaOpponentPointZoneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaOpponentPointZoneInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (MinPercent != p1.MinPercent)
		{
			return false;
		}
		if (MaxPercent != p1.MaxPercent)
		{
			return false;
		}
		if (VictoryPoint != p1.VictoryPoint)
		{
			return false;
		}
		if (MinBattlePower != p1.MinBattlePower)
		{
			return false;
		}
		if (MaxBattlePower != p1.MaxBattlePower)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (MinPercent != 0)
		{
			num ^= MinPercent.GetHashCode();
		}
		if (MaxPercent != 0)
		{
			num ^= MaxPercent.GetHashCode();
		}
		if (VictoryPoint != 0)
		{
			num ^= VictoryPoint.GetHashCode();
		}
		if (MinBattlePower != 0)
		{
			num ^= MinBattlePower.GetHashCode();
		}
		if (MaxBattlePower != 0)
		{
			num ^= MaxBattlePower.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Index);
		}
		if (MinPercent != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MinPercent);
		}
		if (MaxPercent != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MaxPercent);
		}
		if (VictoryPoint != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(VictoryPoint);
		}
		if (MinBattlePower != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(MinBattlePower);
		}
		if (MaxBattlePower != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(MaxBattlePower);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (MinPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinPercent);
		}
		if (MaxPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxPercent);
		}
		if (VictoryPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VictoryPoint);
		}
		if (MinBattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinBattlePower);
		}
		if (MaxBattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxBattlePower);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataArenaOpponentPointZoneInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.MinPercent != 0)
			{
				MinPercent = p1.MinPercent;
			}
			if (p1.MaxPercent != 0)
			{
				MaxPercent = p1.MaxPercent;
			}
			if (p1.VictoryPoint != 0)
			{
				VictoryPoint = p1.VictoryPoint;
			}
			if (p1.MinBattlePower != 0)
			{
				MinBattlePower = p1.MinBattlePower;
			}
			if (p1.MaxBattlePower != 0)
			{
				MaxBattlePower = p1.MaxBattlePower;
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
			case 26u:
				Name = string.Intern(p1.ReadString());
				break;
			case 32u:
				Index = p1.ReadInt32();
				break;
			case 40u:
				MinPercent = p1.ReadInt32();
				break;
			case 48u:
				MaxPercent = p1.ReadInt32();
				break;
			case 56u:
				VictoryPoint = p1.ReadInt32();
				break;
			case 64u:
				MinBattlePower = p1.ReadInt32();
				break;
			case 72u:
				MaxBattlePower = p1.ReadInt32();
				break;
			}
		}
	}
}
