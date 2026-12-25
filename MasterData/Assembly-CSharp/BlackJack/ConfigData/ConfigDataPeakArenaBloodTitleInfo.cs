using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaBloodTitleInfo : IMessage<ConfigDataPeakArenaBloodTitleInfo>, IMessage, IEquatable<ConfigDataPeakArenaBloodTitleInfo>, IDeepCloneable<ConfigDataPeakArenaBloodTitleInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaBloodTitleInfo> _parser = new MessageParser<ConfigDataPeakArenaBloodTitleInfo>(() => new ConfigDataPeakArenaBloodTitleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIDFieldNumber = 3;

	private int GroupID_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int NeedElitePointsFieldNumber = 5;

	private int NeedElitePoints_;

	public const int IconFieldNumber = 6;

	private string Icon_ = "";

	public const int ItemIdFieldNumber = 7;

	private int ItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaBloodTitleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaBloodTitleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupID
	{
		get
		{
			return GroupID_;
		}
		set
		{
			GroupID_ = value;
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
	public int NeedElitePoints
	{
		get
		{
			return NeedElitePoints_;
		}
		set
		{
			NeedElitePoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBloodTitleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBloodTitleInfo(ConfigDataPeakArenaBloodTitleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupID_ = p1.GroupID_;
		Level_ = p1.Level_;
		NeedElitePoints_ = p1.NeedElitePoints_;
		Icon_ = p1.Icon_;
		ItemId_ = p1.ItemId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBloodTitleInfo Clone()
	{
		return new ConfigDataPeakArenaBloodTitleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaBloodTitleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaBloodTitleInfo p1)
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
		if (GroupID != p1.GroupID)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (NeedElitePoints != p1.NeedElitePoints)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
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
		if (GroupID != 0)
		{
			num ^= GroupID.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (NeedElitePoints != 0)
		{
			num ^= NeedElitePoints.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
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
		if (GroupID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupID);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		if (NeedElitePoints != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(NeedElitePoints);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Icon);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ItemId);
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
		if (GroupID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupID);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (NeedElitePoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedElitePoints);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaBloodTitleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.GroupID != 0)
			{
				GroupID = p1.GroupID;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.NeedElitePoints != 0)
			{
				NeedElitePoints = p1.NeedElitePoints;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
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
				GroupID = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
				NeedElitePoints = p1.ReadInt32();
				break;
			case 50u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 56u:
				ItemId = p1.ReadInt32();
				break;
			}
		}
	}
}
