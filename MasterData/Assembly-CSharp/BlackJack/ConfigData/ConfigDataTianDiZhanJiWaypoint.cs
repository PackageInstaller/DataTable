using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiZhanJiWaypoint : IMessage<ConfigDataTianDiZhanJiWaypoint>, IMessage, IEquatable<ConfigDataTianDiZhanJiWaypoint>, IDeepCloneable<ConfigDataTianDiZhanJiWaypoint>
{
	private static readonly MessageParser<ConfigDataTianDiZhanJiWaypoint> _parser = new MessageParser<ConfigDataTianDiZhanJiWaypoint>(() => new ConfigDataTianDiZhanJiWaypoint());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WaypointTypeFieldNumber = 3;

	private TianDiZhanJiWaypointTypeEnum WaypointType_;

	public const int NpcFieldNumber = 4;

	private string Npc_ = "";

	public const int SceneIDFieldNumber = 5;

	private int SceneID_;

	public const int TransferToIDFieldNumber = 6;

	private int TransferToID_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiZhanJiWaypoint> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiZhanJiWaypointReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TianDiZhanJiWaypointTypeEnum WaypointType
	{
		get
		{
			return WaypointType_;
		}
		set
		{
			WaypointType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Npc
	{
		get
		{
			return Npc_;
		}
		set
		{
			Npc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SceneID
	{
		get
		{
			return SceneID_;
		}
		set
		{
			SceneID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TransferToID
	{
		get
		{
			return TransferToID_;
		}
		set
		{
			TransferToID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiWaypoint()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiWaypoint(ConfigDataTianDiZhanJiWaypoint _1)
		: this()
	{
		ID_ = _1.ID_;
		WaypointType_ = _1.WaypointType_;
		Npc_ = _1.Npc_;
		SceneID_ = _1.SceneID_;
		TransferToID_ = _1.TransferToID_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiWaypoint Clone()
	{
		return new ConfigDataTianDiZhanJiWaypoint(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianDiZhanJiWaypoint);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiZhanJiWaypoint _1)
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
		if (WaypointType != _1.WaypointType)
		{
			return false;
		}
		if (Npc != _1.Npc)
		{
			return false;
		}
		if (SceneID != _1.SceneID)
		{
			return false;
		}
		if (TransferToID != _1.TransferToID)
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
		if (WaypointType != TianDiZhanJiWaypointTypeEnum.TianDiZhanJiWaypointTypeEnum_None)
		{
			num ^= WaypointType.GetHashCode();
		}
		if (Npc.Length != 0)
		{
			num ^= Npc.GetHashCode();
		}
		if (SceneID != 0)
		{
			num ^= SceneID.GetHashCode();
		}
		if (TransferToID != 0)
		{
			num ^= TransferToID.GetHashCode();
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
		if (WaypointType != TianDiZhanJiWaypointTypeEnum.TianDiZhanJiWaypointTypeEnum_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)WaypointType);
		}
		if (Npc.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Npc);
		}
		if (SceneID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SceneID);
		}
		if (TransferToID != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TransferToID);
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
		if (WaypointType != TianDiZhanJiWaypointTypeEnum.TianDiZhanJiWaypointTypeEnum_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)WaypointType);
		}
		if (Npc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Npc);
		}
		if (SceneID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SceneID);
		}
		if (TransferToID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TransferToID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianDiZhanJiWaypoint _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.WaypointType != TianDiZhanJiWaypointTypeEnum.TianDiZhanJiWaypointTypeEnum_None)
			{
				WaypointType = _1.WaypointType;
			}
			if (_1.Npc.Length != 0)
			{
				Npc = _1.Npc;
			}
			if (_1.SceneID != 0)
			{
				SceneID = _1.SceneID;
			}
			if (_1.TransferToID != 0)
			{
				TransferToID = _1.TransferToID;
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
				WaypointType_ = (TianDiZhanJiWaypointTypeEnum)_1.ReadEnum();
				break;
			case 34u:
				Npc = string.Intern(_1.ReadString());
				break;
			case 40u:
				SceneID = _1.ReadInt32();
				break;
			case 48u:
				TransferToID = _1.ReadInt32();
				break;
			}
		}
	}
}
