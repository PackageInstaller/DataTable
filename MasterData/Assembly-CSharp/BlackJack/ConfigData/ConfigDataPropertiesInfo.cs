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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPropertiesInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPropertiesInfo(ConfigDataPropertiesInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Group_ = _1.Group_;
		Algorithm_ = _1.Algorithm_;
		Visiable_ = _1.Visiable_;
		SortPriority_ = _1.SortPriority_;
		SmallIconImage_ = _1.SmallIconImage_;
		PropertyActivate_ = _1.PropertyActivate_;
		ShowType_ = _1.ShowType_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPropertiesInfo Clone()
	{
		return new ConfigDataPropertiesInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPropertiesInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPropertiesInfo _1)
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
		if (Group != _1.Group)
		{
			return false;
		}
		if (Algorithm != _1.Algorithm)
		{
			return false;
		}
		if (Visiable != _1.Visiable)
		{
			return false;
		}
		if (SortPriority != _1.SortPriority)
		{
			return false;
		}
		if (SmallIconImage != _1.SmallIconImage)
		{
			return false;
		}
		if (PropertyActivate != _1.PropertyActivate)
		{
			return false;
		}
		if (ShowType != _1.ShowType)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Group != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Group);
		}
		if (Algorithm != PropertiesALG.PropertiesALG_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Algorithm);
		}
		if (Visiable)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(Visiable);
		}
		if (SortPriority != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SortPriority);
		}
		if (SmallIconImage.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(SmallIconImage);
		}
		if (PropertyActivate)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(PropertyActivate);
		}
		if (ShowType != PropertyShowType.PropertyShowType_ShowNum)
		{
			_1.WriteRawTag(72);
			_1.WriteEnum((int)ShowType);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataPropertiesInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Group != 0)
			{
				Group = _1.Group;
			}
			if (_1.Algorithm != PropertiesALG.PropertiesALG_Unknow)
			{
				Algorithm = _1.Algorithm;
			}
			if (_1.Visiable)
			{
				Visiable = _1.Visiable;
			}
			if (_1.SortPriority != 0)
			{
				SortPriority = _1.SortPriority;
			}
			if (_1.SmallIconImage.Length != 0)
			{
				SmallIconImage = _1.SmallIconImage;
			}
			if (_1.PropertyActivate)
			{
				PropertyActivate = _1.PropertyActivate;
			}
			if (_1.ShowType != PropertyShowType.PropertyShowType_ShowNum)
			{
				ShowType = _1.ShowType;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
				Group = _1.ReadInt32();
				break;
			case 32u:
				Algorithm_ = (PropertiesALG)_1.ReadEnum();
				break;
			case 40u:
				Visiable = _1.ReadBool();
				break;
			case 48u:
				SortPriority = _1.ReadInt32();
				break;
			case 58u:
				SmallIconImage = string.Intern(_1.ReadString());
				break;
			case 64u:
				PropertyActivate = _1.ReadBool();
				break;
			case 72u:
				ShowType_ = (PropertyShowType)_1.ReadEnum();
				break;
			case 82u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
