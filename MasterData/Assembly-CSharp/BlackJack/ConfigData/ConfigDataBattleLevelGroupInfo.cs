using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleLevelGroupInfo : IMessage<ConfigDataBattleLevelGroupInfo>, IMessage, IEquatable<ConfigDataBattleLevelGroupInfo>, IDeepCloneable<ConfigDataBattleLevelGroupInfo>
{
	private static readonly MessageParser<ConfigDataBattleLevelGroupInfo> _parser = new MessageParser<ConfigDataBattleLevelGroupInfo>(() => new ConfigDataBattleLevelGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupTypeFieldNumber = 3;

	private GroupType GroupType_;

	public const int IconFieldNumber = 4;

	private string Icon_ = "";

	public const int UnlockFieldNumber = 5;

	private string Unlock_ = "";

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleLevelGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleLevelGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GroupType GroupType
	{
		get
		{
			return GroupType_;
		}
		set
		{
			GroupType_ = value;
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
	public string Unlock
	{
		get
		{
			return Unlock_;
		}
		set
		{
			Unlock_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataBattleLevelGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleLevelGroupInfo(ConfigDataBattleLevelGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupType_ = p1.GroupType_;
		Icon_ = p1.Icon_;
		Unlock_ = p1.Unlock_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleLevelGroupInfo Clone()
	{
		return new ConfigDataBattleLevelGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleLevelGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleLevelGroupInfo p1)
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
		if (GroupType != p1.GroupType)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (Unlock != p1.Unlock)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (GroupType != GroupType.GroupType_Unknow)
		{
			num ^= GroupType.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (Unlock.Length != 0)
		{
			num ^= Unlock.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (GroupType != GroupType.GroupType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)GroupType);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Icon);
		}
		if (Unlock.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Unlock);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameStrKey);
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
		if (GroupType != GroupType.GroupType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GroupType);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (Unlock.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Unlock);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleLevelGroupInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.GroupType != GroupType.GroupType_Unknow)
			{
				GroupType = p1.GroupType;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.Unlock.Length != 0)
			{
				Unlock = p1.Unlock;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				GroupType_ = (GroupType)p1.ReadEnum();
				break;
			case 34u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 42u:
				Unlock = string.Intern(p1.ReadString());
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
