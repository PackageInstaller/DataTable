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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleLevelInfo(ConfigDataBattleLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneID_ = _1.BattleSceneID_;
		Group_ = _1.Group_;
		DialogBeforeId_ = _1.DialogBeforeId_;
		DialogBeforeId2_ = _1.DialogBeforeId2_;
		DialogAfterId_ = _1.DialogAfterId_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleLevelInfo Clone()
	{
		return new ConfigDataBattleLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleLevelInfo _1)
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
		if (BattleSceneID != _1.BattleSceneID)
		{
			return false;
		}
		if (Group != _1.Group)
		{
			return false;
		}
		if (DialogBeforeId != _1.DialogBeforeId)
		{
			return false;
		}
		if (DialogBeforeId2 != _1.DialogBeforeId2)
		{
			return false;
		}
		if (DialogAfterId != _1.DialogAfterId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BattleSceneID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSceneID);
		}
		if (Group != GroupType.GroupType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Group);
		}
		if (DialogBeforeId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DialogBeforeId);
		}
		if (DialogBeforeId2 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DialogBeforeId2);
		}
		if (DialogAfterId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DialogAfterId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataBattleLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BattleSceneID != 0)
			{
				BattleSceneID = _1.BattleSceneID;
			}
			if (_1.Group != GroupType.GroupType_Unknow)
			{
				Group = _1.Group;
			}
			if (_1.DialogBeforeId != 0)
			{
				DialogBeforeId = _1.DialogBeforeId;
			}
			if (_1.DialogBeforeId2 != 0)
			{
				DialogBeforeId2 = _1.DialogBeforeId2;
			}
			if (_1.DialogAfterId != 0)
			{
				DialogAfterId = _1.DialogAfterId;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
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
				BattleSceneID = _1.ReadInt32();
				break;
			case 32u:
				Group_ = (GroupType)_1.ReadEnum();
				break;
			case 40u:
				DialogBeforeId = _1.ReadInt32();
				break;
			case 48u:
				DialogBeforeId2 = _1.ReadInt32();
				break;
			case 56u:
				DialogAfterId = _1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
