using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiCricketNormalColorInfo : IMessage<ConfigDataTaiWuXiShuaiCricketNormalColorInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiCricketNormalColorInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiCricketNormalColorInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiCricketNormalColorInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiCricketNormalColorInfo>(() => new ConfigDataTaiWuXiShuaiCricketNormalColorInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIDFieldNumber = 3;

	private int GroupID_;

	public const int ColorTypeFieldNumber = 4;

	private TaiWuXiShuaiCricketColorType ColorType_;

	public const int GradeFieldNumber = 5;

	private int Grade_;

	public const int SellPriceFieldNumber = 6;

	private int SellPrice_;

	public const int CricketLuckDeltaFieldNumber = 7;

	private int CricketLuckDelta_;

	public const int BattlePropFieldNumber = 8;

	private int BattleProp_;

	public const int IsTrashFieldNumber = 9;

	private bool IsTrash_;

	public const int DisplayColorFieldNumber = 10;

	private string DisplayColor_ = "";

	public const int NameOrderFieldNumber = 11;

	private int NameOrder_;

	public const int ColorNameStrKeyFieldNumber = 12;

	private string ColorNameStrKey_ = "";

	public const int NameAtSecondStrKeyFieldNumber = 13;

	private string NameAtSecondStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiCricketNormalColorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiCricketNormalColorInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TaiWuXiShuaiCricketColorType ColorType
	{
		get
		{
			return ColorType_;
		}
		set
		{
			ColorType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SellPrice
	{
		get
		{
			return SellPrice_;
		}
		set
		{
			SellPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CricketLuckDelta
	{
		get
		{
			return CricketLuckDelta_;
		}
		set
		{
			CricketLuckDelta_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleProp
	{
		get
		{
			return BattleProp_;
		}
		set
		{
			BattleProp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsTrash
	{
		get
		{
			return IsTrash_;
		}
		set
		{
			IsTrash_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DisplayColor
	{
		get
		{
			return DisplayColor_;
		}
		set
		{
			DisplayColor_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int NameOrder
	{
		get
		{
			return NameOrder_;
		}
		set
		{
			NameOrder_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ColorNameStrKey
	{
		get
		{
			return ColorNameStrKey_;
		}
		set
		{
			ColorNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ColorName => ConfigDataUtils._0024kGb(ColorNameStrKey);

	[DebuggerNonUserCode]
	public string NameAtSecondStrKey
	{
		get
		{
			return NameAtSecondStrKey_;
		}
		set
		{
			NameAtSecondStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string NameAtSecond => ConfigDataUtils._0024kGb(NameAtSecondStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCricketNormalColorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCricketNormalColorInfo(ConfigDataTaiWuXiShuaiCricketNormalColorInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupID_ = _1.GroupID_;
		ColorType_ = _1.ColorType_;
		Grade_ = _1.Grade_;
		SellPrice_ = _1.SellPrice_;
		CricketLuckDelta_ = _1.CricketLuckDelta_;
		BattleProp_ = _1.BattleProp_;
		IsTrash_ = _1.IsTrash_;
		DisplayColor_ = _1.DisplayColor_;
		NameOrder_ = _1.NameOrder_;
		ColorNameStrKey_ = _1.ColorNameStrKey_;
		NameAtSecondStrKey_ = _1.NameAtSecondStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCricketNormalColorInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiCricketNormalColorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiCricketNormalColorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiCricketNormalColorInfo _1)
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
		if (ColorType != _1.ColorType)
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (SellPrice != _1.SellPrice)
		{
			return false;
		}
		if (CricketLuckDelta != _1.CricketLuckDelta)
		{
			return false;
		}
		if (BattleProp != _1.BattleProp)
		{
			return false;
		}
		if (IsTrash != _1.IsTrash)
		{
			return false;
		}
		if (DisplayColor != _1.DisplayColor)
		{
			return false;
		}
		if (NameOrder != _1.NameOrder)
		{
			return false;
		}
		if (ColorNameStrKey != _1.ColorNameStrKey)
		{
			return false;
		}
		if (NameAtSecondStrKey != _1.NameAtSecondStrKey)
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
		if (ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
		{
			num ^= ColorType.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (SellPrice != 0)
		{
			num ^= SellPrice.GetHashCode();
		}
		if (CricketLuckDelta != 0)
		{
			num ^= CricketLuckDelta.GetHashCode();
		}
		if (BattleProp != 0)
		{
			num ^= BattleProp.GetHashCode();
		}
		if (IsTrash)
		{
			num ^= IsTrash.GetHashCode();
		}
		if (DisplayColor.Length != 0)
		{
			num ^= DisplayColor.GetHashCode();
		}
		if (NameOrder != 0)
		{
			num ^= NameOrder.GetHashCode();
		}
		if (ColorNameStrKey.Length != 0)
		{
			num ^= ColorNameStrKey.GetHashCode();
		}
		if (NameAtSecondStrKey.Length != 0)
		{
			num ^= NameAtSecondStrKey.GetHashCode();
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
		if (ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)ColorType);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Grade);
		}
		if (SellPrice != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SellPrice);
		}
		if (CricketLuckDelta != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CricketLuckDelta);
		}
		if (BattleProp != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BattleProp);
		}
		if (IsTrash)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(IsTrash);
		}
		if (DisplayColor.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(DisplayColor);
		}
		if (NameOrder != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(NameOrder);
		}
		if (ColorNameStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(ColorNameStrKey);
		}
		if (NameAtSecondStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameAtSecondStrKey);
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
		if (ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ColorType);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (SellPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SellPrice);
		}
		if (CricketLuckDelta != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CricketLuckDelta);
		}
		if (BattleProp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleProp);
		}
		if (IsTrash)
		{
			num += 2;
		}
		if (DisplayColor.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DisplayColor);
		}
		if (NameOrder != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NameOrder);
		}
		if (ColorNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ColorNameStrKey);
		}
		if (NameAtSecondStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameAtSecondStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiCricketNormalColorInfo _1)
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
			if (_1.ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
			{
				ColorType = _1.ColorType;
			}
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
			}
			if (_1.SellPrice != 0)
			{
				SellPrice = _1.SellPrice;
			}
			if (_1.CricketLuckDelta != 0)
			{
				CricketLuckDelta = _1.CricketLuckDelta;
			}
			if (_1.BattleProp != 0)
			{
				BattleProp = _1.BattleProp;
			}
			if (_1.IsTrash)
			{
				IsTrash = _1.IsTrash;
			}
			if (_1.DisplayColor.Length != 0)
			{
				DisplayColor = _1.DisplayColor;
			}
			if (_1.NameOrder != 0)
			{
				NameOrder = _1.NameOrder;
			}
			if (_1.ColorNameStrKey.Length != 0)
			{
				ColorNameStrKey = _1.ColorNameStrKey;
			}
			if (_1.NameAtSecondStrKey.Length != 0)
			{
				NameAtSecondStrKey = _1.NameAtSecondStrKey;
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
				ColorType_ = (TaiWuXiShuaiCricketColorType)_1.ReadEnum();
				break;
			case 40u:
				Grade = _1.ReadInt32();
				break;
			case 48u:
				SellPrice = _1.ReadInt32();
				break;
			case 56u:
				CricketLuckDelta = _1.ReadInt32();
				break;
			case 64u:
				BattleProp = _1.ReadInt32();
				break;
			case 72u:
				IsTrash = _1.ReadBool();
				break;
			case 82u:
				DisplayColor = string.Intern(_1.ReadString());
				break;
			case 88u:
				NameOrder = _1.ReadInt32();
				break;
			case 98u:
				ColorNameStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				NameAtSecondStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
