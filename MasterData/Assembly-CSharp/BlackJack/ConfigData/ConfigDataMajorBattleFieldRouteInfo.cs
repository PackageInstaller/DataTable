using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldRouteInfo : IMessage<ConfigDataMajorBattleFieldRouteInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldRouteInfo>, IDeepCloneable<ConfigDataMajorBattleFieldRouteInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldRouteInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldRouteInfo>(() => new ConfigDataMajorBattleFieldRouteInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MapIdFieldNumber = 3;

	private int MapId_;

	public const int FromGridIdFieldNumber = 4;

	private int FromGridId_;

	public const int ToGridIdFieldNumber = 5;

	private int ToGridId_;

	public const int DirectionFieldNumber = 6;

	private MajorBattleFieldRouteConnectivityConfig Direction_;

	public const int InitialExistsFieldNumber = 7;

	private bool InitialExists_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldRouteInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldRouteInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FromGridId
	{
		get
		{
			return FromGridId_;
		}
		set
		{
			FromGridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ToGridId
	{
		get
		{
			return ToGridId_;
		}
		set
		{
			ToGridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldRouteConnectivityConfig Direction
	{
		get
		{
			return Direction_;
		}
		set
		{
			Direction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool InitialExists
	{
		get
		{
			return InitialExists_;
		}
		set
		{
			InitialExists_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldRouteInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldRouteInfo(ConfigDataMajorBattleFieldRouteInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MapId_ = p1.MapId_;
		FromGridId_ = p1.FromGridId_;
		ToGridId_ = p1.ToGridId_;
		Direction_ = p1.Direction_;
		InitialExists_ = p1.InitialExists_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldRouteInfo Clone()
	{
		return new ConfigDataMajorBattleFieldRouteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldRouteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldRouteInfo p1)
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
		if (MapId != p1.MapId)
		{
			return false;
		}
		if (FromGridId != p1.FromGridId)
		{
			return false;
		}
		if (ToGridId != p1.ToGridId)
		{
			return false;
		}
		if (Direction != p1.Direction)
		{
			return false;
		}
		if (InitialExists != p1.InitialExists)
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
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (FromGridId != 0)
		{
			num ^= FromGridId.GetHashCode();
		}
		if (ToGridId != 0)
		{
			num ^= ToGridId.GetHashCode();
		}
		if (Direction != MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Unknow)
		{
			num ^= Direction.GetHashCode();
		}
		if (InitialExists)
		{
			num ^= InitialExists.GetHashCode();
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
		if (MapId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MapId);
		}
		if (FromGridId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FromGridId);
		}
		if (ToGridId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ToGridId);
		}
		if (Direction != MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Unknow)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)Direction);
		}
		if (InitialExists)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(InitialExists);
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
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (FromGridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromGridId);
		}
		if (ToGridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToGridId);
		}
		if (Direction != MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Direction);
		}
		if (InitialExists)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldRouteInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.MapId != 0)
			{
				MapId = p1.MapId;
			}
			if (p1.FromGridId != 0)
			{
				FromGridId = p1.FromGridId;
			}
			if (p1.ToGridId != 0)
			{
				ToGridId = p1.ToGridId;
			}
			if (p1.Direction != MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Unknow)
			{
				Direction = p1.Direction;
			}
			if (p1.InitialExists)
			{
				InitialExists = p1.InitialExists;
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
				MapId = p1.ReadInt32();
				break;
			case 32u:
				FromGridId = p1.ReadInt32();
				break;
			case 40u:
				ToGridId = p1.ReadInt32();
				break;
			case 48u:
				Direction_ = (MajorBattleFieldRouteConnectivityConfig)p1.ReadEnum();
				break;
			case 56u:
				InitialExists = p1.ReadBool();
				break;
			}
		}
	}
}
