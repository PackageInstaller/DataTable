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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string UnlockMessage => ConfigDataUtils._0024MGb(UnlockMessageStrKey);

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

	public string SkillTipsInfo => ConfigDataUtils._0024MGb(SkillTipsInfoStrKey);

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

	public string SkillItemTipsInfo => ConfigDataUtils._0024MGb(SkillItemTipsInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMoziSkillUnit()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziSkillUnit(ConfigDataMoziSkillUnit _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		SkillID_ = _1.SkillID_;
		SkillID2_ = _1.SkillID2_;
		Icon_ = _1.Icon_;
		NameStrKey_ = _1.NameStrKey_;
		UnlockMessageStrKey_ = _1.UnlockMessageStrKey_;
		SkillTipsInfoStrKey_ = _1.SkillTipsInfoStrKey_;
		SkillItemTipsInfoStrKey_ = _1.SkillItemTipsInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziSkillUnit Clone()
	{
		return new ConfigDataMoziSkillUnit(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMoziSkillUnit);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziSkillUnit _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (SkillID != _1.SkillID)
		{
			return false;
		}
		if (SkillID2 != _1.SkillID2)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (UnlockMessageStrKey != _1.UnlockMessageStrKey)
		{
			return false;
		}
		if (SkillTipsInfoStrKey != _1.SkillTipsInfoStrKey)
		{
			return false;
		}
		if (SkillItemTipsInfoStrKey != _1.SkillItemTipsInfoStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Type != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Type);
		}
		if (SkillID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SkillID);
		}
		if (SkillID2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SkillID2);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (UnlockMessageStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(UnlockMessageStrKey);
		}
		if (SkillTipsInfoStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(SkillTipsInfoStrKey);
		}
		if (SkillItemTipsInfoStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(SkillItemTipsInfoStrKey);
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
	public void MergeFrom(ConfigDataMoziSkillUnit _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Type != 0)
			{
				Type = _1.Type;
			}
			if (_1.SkillID != 0)
			{
				SkillID = _1.SkillID;
			}
			if (_1.SkillID2 != 0)
			{
				SkillID2 = _1.SkillID2;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.UnlockMessageStrKey.Length != 0)
			{
				UnlockMessageStrKey = _1.UnlockMessageStrKey;
			}
			if (_1.SkillTipsInfoStrKey.Length != 0)
			{
				SkillTipsInfoStrKey = _1.SkillTipsInfoStrKey;
			}
			if (_1.SkillItemTipsInfoStrKey.Length != 0)
			{
				SkillItemTipsInfoStrKey = _1.SkillItemTipsInfoStrKey;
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
				Type = _1.ReadInt32();
				break;
			case 32u:
				SkillID = _1.ReadInt32();
				break;
			case 40u:
				SkillID2 = _1.ReadInt32();
				break;
			case 50u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				UnlockMessageStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				SkillTipsInfoStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				SkillItemTipsInfoStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
