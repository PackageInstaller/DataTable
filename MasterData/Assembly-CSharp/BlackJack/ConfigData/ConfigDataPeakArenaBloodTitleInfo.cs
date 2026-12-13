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
	public ConfigDataPeakArenaBloodTitleInfo(ConfigDataPeakArenaBloodTitleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupID_ = _1.GroupID_;
		Level_ = _1.Level_;
		NeedElitePoints_ = _1.NeedElitePoints_;
		Icon_ = _1.Icon_;
		ItemId_ = _1.ItemId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBloodTitleInfo Clone()
	{
		return new ConfigDataPeakArenaBloodTitleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaBloodTitleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaBloodTitleInfo _1)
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
		if (GroupID != _1.GroupID)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (NeedElitePoints != _1.NeedElitePoints)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (ItemId != _1.ItemId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (GroupID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GroupID);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (NeedElitePoints != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NeedElitePoints);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Icon);
		}
		if (ItemId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ItemId);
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
	public void MergeFrom(ConfigDataPeakArenaBloodTitleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.GroupID != 0)
			{
				GroupID = _1.GroupID;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.NeedElitePoints != 0)
			{
				NeedElitePoints = _1.NeedElitePoints;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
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
				GroupID = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				NeedElitePoints = _1.ReadInt32();
				break;
			case 50u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 56u:
				ItemId = _1.ReadInt32();
				break;
			}
		}
	}
}
