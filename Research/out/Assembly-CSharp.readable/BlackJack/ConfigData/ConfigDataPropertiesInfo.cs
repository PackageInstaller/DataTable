using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPropertiesInfo : IMessage<ConfigDataPropertiesInfo>, IMessage, IEquatable<ConfigDataPropertiesInfo>, IDeepCloneable<ConfigDataPropertiesInfo>
{
	private static readonly MessageParser<ConfigDataPropertiesInfo> _parser = new MessageParser<ConfigDataPropertiesInfo>(() => new ConfigDataPropertiesInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupFieldNumber = 3;

	private int Group_;

	public const int AlgorithmFieldNumber = 4;

	private PropertiesALG Algorithm_;

	public const int VisiableFieldNumber = 5;

	private bool Visiable_;

	public const int SortPriorityFieldNumber = 6;

	private int SortPriority_;

	public const int SmallIconImageFieldNumber = 7;

	private string SmallIconImage_ = "";

	public const int PropertyActivateFieldNumber = 8;

	private bool PropertyActivate_;

	public const int ShowTypeFieldNumber = 9;

	private PropertyShowType ShowType_;

	public const int NameStrKeyFieldNumber = 10;

	private string NameStrKey_ = "";

	public PropertiesId PropertiesId { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPropertiesInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPropertiesInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Group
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
	public PropertiesALG Algorithm
	{
		get
		{
			return Algorithm_;
		}
		set
		{
			Algorithm_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Visiable
	{
		get
		{
			return Visiable_;
		}
		set
		{
			Visiable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SortPriority
	{
		get
		{
			return SortPriority_;
		}
		set
		{
			SortPriority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SmallIconImage
	{
		get
		{
			return SmallIconImage_;
		}
		set
		{
			SmallIconImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool PropertyActivate
	{
		get
		{
			return PropertyActivate_;
		}
		set
		{
			PropertyActivate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PropertyShowType ShowType
	{
		get
		{
			return ShowType_;
		}
		set
		{
			ShowType_ = value;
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
	public ConfigDataPropertiesInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPropertiesInfo(ConfigDataPropertiesInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Group_ = p1.Group_;
		Algorithm_ = p1.Algorithm_;
		Visiable_ = p1.Visiable_;
		SortPriority_ = p1.SortPriority_;
		SmallIconImage_ = p1.SmallIconImage_;
		PropertyActivate_ = p1.PropertyActivate_;
		ShowType_ = p1.ShowType_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPropertiesInfo Clone()
	{
		return new ConfigDataPropertiesInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPropertiesInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPropertiesInfo p1)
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
		if (Group != p1.Group)
		{
			return false;
		}
		if (Algorithm != p1.Algorithm)
		{
			return false;
		}
		if (Visiable != p1.Visiable)
		{
			return false;
		}
		if (SortPriority != p1.SortPriority)
		{
			return false;
		}
		if (SmallIconImage != p1.SmallIconImage)
		{
			return false;
		}
		if (PropertyActivate != p1.PropertyActivate)
		{
			return false;
		}
		if (ShowType != p1.ShowType)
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
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (Algorithm != PropertiesALG.PropertiesALG_Unknow)
		{
			num ^= Algorithm.GetHashCode();
		}
		if (Visiable)
		{
			num ^= Visiable.GetHashCode();
		}
		if (SortPriority != 0)
		{
			num ^= SortPriority.GetHashCode();
		}
		if (SmallIconImage.Length != 0)
		{
			num ^= SmallIconImage.GetHashCode();
		}
		if (PropertyActivate)
		{
			num ^= PropertyActivate.GetHashCode();
		}
		if (ShowType != PropertyShowType.PropertyShowType_ShowNum)
		{
			num ^= ShowType.GetHashCode();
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
		if (Group != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Group);
		}
		if (Algorithm != PropertiesALG.PropertiesALG_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Algorithm);
		}
		if (Visiable)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(Visiable);
		}
		if (SortPriority != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SortPriority);
		}
		if (SmallIconImage.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(SmallIconImage);
		}
		if (PropertyActivate)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(PropertyActivate);
		}
		if (ShowType != PropertyShowType.PropertyShowType_ShowNum)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)ShowType);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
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
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (Algorithm != PropertiesALG.PropertiesALG_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Algorithm);
		}
		if (Visiable)
		{
			num += 2;
		}
		if (SortPriority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortPriority);
		}
		if (SmallIconImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SmallIconImage);
		}
		if (PropertyActivate)
		{
			num += 2;
		}
		if (ShowType != PropertyShowType.PropertyShowType_ShowNum)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ShowType);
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
	public void MergeFrom(ConfigDataPropertiesInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Group != 0)
			{
				Group = p1.Group;
			}
			if (p1.Algorithm != PropertiesALG.PropertiesALG_Unknow)
			{
				Algorithm = p1.Algorithm;
			}
			if (p1.Visiable)
			{
				Visiable = p1.Visiable;
			}
			if (p1.SortPriority != 0)
			{
				SortPriority = p1.SortPriority;
			}
			if (p1.SmallIconImage.Length != 0)
			{
				SmallIconImage = p1.SmallIconImage;
			}
			if (p1.PropertyActivate)
			{
				PropertyActivate = p1.PropertyActivate;
			}
			if (p1.ShowType != PropertyShowType.PropertyShowType_ShowNum)
			{
				ShowType = p1.ShowType;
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
				Group = p1.ReadInt32();
				break;
			case 32u:
				Algorithm_ = (PropertiesALG)p1.ReadEnum();
				break;
			case 40u:
				Visiable = p1.ReadBool();
				break;
			case 48u:
				SortPriority = p1.ReadInt32();
				break;
			case 58u:
				SmallIconImage = string.Intern(p1.ReadString());
				break;
			case 64u:
				PropertyActivate = p1.ReadBool();
				break;
			case 72u:
				ShowType_ = (PropertyShowType)p1.ReadEnum();
				break;
			case 82u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
