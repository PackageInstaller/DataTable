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
	public ConfigDataTianDiZhanJiWaypoint(ConfigDataTianDiZhanJiWaypoint p1)
		: this()
	{
		ID_ = p1.ID_;
		WaypointType_ = p1.WaypointType_;
		Npc_ = p1.Npc_;
		SceneID_ = p1.SceneID_;
		TransferToID_ = p1.TransferToID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiWaypoint Clone()
	{
		return new ConfigDataTianDiZhanJiWaypoint(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianDiZhanJiWaypoint);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiZhanJiWaypoint p1)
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
		if (WaypointType != p1.WaypointType)
		{
			return false;
		}
		if (Npc != p1.Npc)
		{
			return false;
		}
		if (SceneID != p1.SceneID)
		{
			return false;
		}
		if (TransferToID != p1.TransferToID)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (WaypointType != TianDiZhanJiWaypointTypeEnum.TianDiZhanJiWaypointTypeEnum_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)WaypointType);
		}
		if (Npc.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Npc);
		}
		if (SceneID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SceneID);
		}
		if (TransferToID != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TransferToID);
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
	public void MergeFrom(ConfigDataTianDiZhanJiWaypoint p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.WaypointType != TianDiZhanJiWaypointTypeEnum.TianDiZhanJiWaypointTypeEnum_None)
			{
				WaypointType = p1.WaypointType;
			}
			if (p1.Npc.Length != 0)
			{
				Npc = p1.Npc;
			}
			if (p1.SceneID != 0)
			{
				SceneID = p1.SceneID;
			}
			if (p1.TransferToID != 0)
			{
				TransferToID = p1.TransferToID;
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
				WaypointType_ = (TianDiZhanJiWaypointTypeEnum)p1.ReadEnum();
				break;
			case 34u:
				Npc = string.Intern(p1.ReadString());
				break;
			case 40u:
				SceneID = p1.ReadInt32();
				break;
			case 48u:
				TransferToID = p1.ReadInt32();
				break;
			}
		}
	}
}
