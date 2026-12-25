using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleLevelInfo : IMessage<ConfigDataBattleLevelInfo>, IMessage, IEquatable<ConfigDataBattleLevelInfo>, IDeepCloneable<ConfigDataBattleLevelInfo>
{
	private static readonly MessageParser<ConfigDataBattleLevelInfo> _parser = new MessageParser<ConfigDataBattleLevelInfo>(() => new ConfigDataBattleLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIDFieldNumber = 3;

	private int BattleSceneID_;

	public const int GroupFieldNumber = 4;

	private GroupType Group_;

	public const int DialogBeforeIdFieldNumber = 5;

	private int DialogBeforeId_;

	public const int DialogBeforeId2FieldNumber = 6;

	private int DialogBeforeId2_;

	public const int DialogAfterIdFieldNumber = 7;

	private int DialogAfterId_;

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 9;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleSceneID
	{
		get
		{
			return BattleSceneID_;
		}
		set
		{
			BattleSceneID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GroupType Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeId
	{
		get
		{
			return DialogBeforeId_;
		}
		set
		{
			DialogBeforeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeId2
	{
		get
		{
			return DialogBeforeId2_;
		}
		set
		{
			DialogBeforeId2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogAfterId
	{
		get
		{
			return DialogAfterId_;
		}
		set
		{
			DialogAfterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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
	public ConfigDataBattleLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleLevelInfo(ConfigDataBattleLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneID_ = p1.BattleSceneID_;
		Group_ = p1.Group_;
		DialogBeforeId_ = p1.DialogBeforeId_;
		DialogBeforeId2_ = p1.DialogBeforeId2_;
		DialogAfterId_ = p1.DialogAfterId_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleLevelInfo Clone()
	{
		return new ConfigDataBattleLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleLevelInfo p1)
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
		if (BattleSceneID != p1.BattleSceneID)
		{
			return false;
		}
		if (Group != p1.Group)
		{
			return false;
		}
		if (DialogBeforeId != p1.DialogBeforeId)
		{
			return false;
		}
		if (DialogBeforeId2 != p1.DialogBeforeId2)
		{
			return false;
		}
		if (DialogAfterId != p1.DialogAfterId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (BattleSceneID != 0)
		{
			num ^= BattleSceneID.GetHashCode();
		}
		if (Group != GroupType.GroupType_Unknow)
		{
			num ^= Group.GetHashCode();
		}
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		if (DialogBeforeId2 != 0)
		{
			num ^= DialogBeforeId2.GetHashCode();
		}
		if (DialogAfterId != 0)
		{
			num ^= DialogAfterId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (BattleSceneID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneID);
		}
		if (Group != GroupType.GroupType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Group);
		}
		if (DialogBeforeId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DialogBeforeId);
		}
		if (DialogBeforeId2 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DialogBeforeId2);
		}
		if (DialogAfterId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DialogAfterId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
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
		if (BattleSceneID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneID);
		}
		if (Group != GroupType.GroupType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Group);
		}
		if (DialogBeforeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		if (DialogBeforeId2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeId2);
		}
		if (DialogAfterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogAfterId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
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
	public void MergeFrom(ConfigDataBattleLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BattleSceneID != 0)
			{
				BattleSceneID = p1.BattleSceneID;
			}
			if (p1.Group != GroupType.GroupType_Unknow)
			{
				Group = p1.Group;
			}
			if (p1.DialogBeforeId != 0)
			{
				DialogBeforeId = p1.DialogBeforeId;
			}
			if (p1.DialogBeforeId2 != 0)
			{
				DialogBeforeId2 = p1.DialogBeforeId2;
			}
			if (p1.DialogAfterId != 0)
			{
				DialogAfterId = p1.DialogAfterId;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				BattleSceneID = p1.ReadInt32();
				break;
			case 32u:
				Group_ = (GroupType)p1.ReadEnum();
				break;
			case 40u:
				DialogBeforeId = p1.ReadInt32();
				break;
			case 48u:
				DialogBeforeId2 = p1.ReadInt32();
				break;
			case 56u:
				DialogAfterId = p1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
