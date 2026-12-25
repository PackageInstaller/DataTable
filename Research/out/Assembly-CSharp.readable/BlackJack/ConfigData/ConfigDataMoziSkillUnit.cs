using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMoziSkillUnit : IMessage<ConfigDataMoziSkillUnit>, IMessage, IEquatable<ConfigDataMoziSkillUnit>, IDeepCloneable<ConfigDataMoziSkillUnit>
{
	private static readonly MessageParser<ConfigDataMoziSkillUnit> _parser = new MessageParser<ConfigDataMoziSkillUnit>(() => new ConfigDataMoziSkillUnit());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private int Type_;

	public const int SkillIDFieldNumber = 4;

	private int SkillID_;

	public const int SkillID2FieldNumber = 5;

	private int SkillID2_;

	public const int IconFieldNumber = 6;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int UnlockMessageStrKeyFieldNumber = 8;

	private string UnlockMessageStrKey_ = "";

	public const int SkillTipsInfoStrKeyFieldNumber = 9;

	private string SkillTipsInfoStrKey_ = "";

	public const int SkillItemTipsInfoStrKeyFieldNumber = 10;

	private string SkillItemTipsInfoStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMoziSkillUnit> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMoziSkillUnitReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillID
	{
		get
		{
			return SkillID_;
		}
		set
		{
			SkillID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillID2
	{
		get
		{
			return SkillID2_;
		}
		set
		{
			SkillID2_ = value;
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
	public string UnlockMessageStrKey
	{
		get
		{
			return UnlockMessageStrKey_;
		}
		set
		{
			UnlockMessageStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockMessage => ConfigDataUtils._0024Shb(UnlockMessageStrKey);

	[DebuggerNonUserCode]
	public string SkillTipsInfoStrKey
	{
		get
		{
			return SkillTipsInfoStrKey_;
		}
		set
		{
			SkillTipsInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SkillTipsInfo => ConfigDataUtils._0024Shb(SkillTipsInfoStrKey);

	[DebuggerNonUserCode]
	public string SkillItemTipsInfoStrKey
	{
		get
		{
			return SkillItemTipsInfoStrKey_;
		}
		set
		{
			SkillItemTipsInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SkillItemTipsInfo => ConfigDataUtils._0024Shb(SkillItemTipsInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMoziSkillUnit()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziSkillUnit(ConfigDataMoziSkillUnit p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		SkillID_ = p1.SkillID_;
		SkillID2_ = p1.SkillID2_;
		Icon_ = p1.Icon_;
		NameStrKey_ = p1.NameStrKey_;
		UnlockMessageStrKey_ = p1.UnlockMessageStrKey_;
		SkillTipsInfoStrKey_ = p1.SkillTipsInfoStrKey_;
		SkillItemTipsInfoStrKey_ = p1.SkillItemTipsInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziSkillUnit Clone()
	{
		return new ConfigDataMoziSkillUnit(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMoziSkillUnit);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziSkillUnit p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (SkillID != p1.SkillID)
		{
			return false;
		}
		if (SkillID2 != p1.SkillID2)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (UnlockMessageStrKey != p1.UnlockMessageStrKey)
		{
			return false;
		}
		if (SkillTipsInfoStrKey != p1.SkillTipsInfoStrKey)
		{
			return false;
		}
		if (SkillItemTipsInfoStrKey != p1.SkillItemTipsInfoStrKey)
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
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (SkillID != 0)
		{
			num ^= SkillID.GetHashCode();
		}
		if (SkillID2 != 0)
		{
			num ^= SkillID2.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (UnlockMessageStrKey.Length != 0)
		{
			num ^= UnlockMessageStrKey.GetHashCode();
		}
		if (SkillTipsInfoStrKey.Length != 0)
		{
			num ^= SkillTipsInfoStrKey.GetHashCode();
		}
		if (SkillItemTipsInfoStrKey.Length != 0)
		{
			num ^= SkillItemTipsInfoStrKey.GetHashCode();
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
		if (Type != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Type);
		}
		if (SkillID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SkillID);
		}
		if (SkillID2 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SkillID2);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
		}
		if (UnlockMessageStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(UnlockMessageStrKey);
		}
		if (SkillTipsInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(SkillTipsInfoStrKey);
		}
		if (SkillItemTipsInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(SkillItemTipsInfoStrKey);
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
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (SkillID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillID);
		}
		if (SkillID2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillID2);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (UnlockMessageStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockMessageStrKey);
		}
		if (SkillTipsInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SkillTipsInfoStrKey);
		}
		if (SkillItemTipsInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SkillItemTipsInfoStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoziSkillUnit p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Type != 0)
			{
				Type = p1.Type;
			}
			if (p1.SkillID != 0)
			{
				SkillID = p1.SkillID;
			}
			if (p1.SkillID2 != 0)
			{
				SkillID2 = p1.SkillID2;
			}
			if (p1.Icon.Length != 0)
			{
				Icon = p1.Icon;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.UnlockMessageStrKey.Length != 0)
			{
				UnlockMessageStrKey = p1.UnlockMessageStrKey;
			}
			if (p1.SkillTipsInfoStrKey.Length != 0)
			{
				SkillTipsInfoStrKey = p1.SkillTipsInfoStrKey;
			}
			if (p1.SkillItemTipsInfoStrKey.Length != 0)
			{
				SkillItemTipsInfoStrKey = p1.SkillItemTipsInfoStrKey;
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
				Type = p1.ReadInt32();
				break;
			case 32u:
				SkillID = p1.ReadInt32();
				break;
			case 40u:
				SkillID2 = p1.ReadInt32();
				break;
			case 50u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				UnlockMessageStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				SkillTipsInfoStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				SkillItemTipsInfoStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
