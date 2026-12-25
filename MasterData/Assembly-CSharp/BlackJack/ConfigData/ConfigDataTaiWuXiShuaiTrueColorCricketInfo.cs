using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiTrueColorCricketInfo : IMessage<ConfigDataTaiWuXiShuaiTrueColorCricketInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiTrueColorCricketInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiTrueColorCricketInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiTrueColorCricketInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiTrueColorCricketInfo>(() => new ConfigDataTaiWuXiShuaiTrueColorCricketInfo());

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

	public const int CricketIconFieldNumber = 10;

	private string CricketIcon_ = "";

	public const int TrueColorNameStrKeyFieldNumber = 11;

	private string TrueColorNameStrKey_ = "";

	public const int PoemTextStrKeyFieldNumber = 12;

	private string PoemTextStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiTrueColorCricketInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiTrueColorCricketInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string CricketIcon
	{
		get
		{
			return CricketIcon_;
		}
		set
		{
			CricketIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string TrueColorNameStrKey
	{
		get
		{
			return TrueColorNameStrKey_;
		}
		set
		{
			TrueColorNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TrueColorName => ConfigDataUtils._0024Shb(TrueColorNameStrKey);

	[DebuggerNonUserCode]
	public string PoemTextStrKey
	{
		get
		{
			return PoemTextStrKey_;
		}
		set
		{
			PoemTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PoemText => ConfigDataUtils._0024Shb(PoemTextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiTrueColorCricketInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiTrueColorCricketInfo(ConfigDataTaiWuXiShuaiTrueColorCricketInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupID_ = p1.GroupID_;
		ColorType_ = p1.ColorType_;
		Grade_ = p1.Grade_;
		SellPrice_ = p1.SellPrice_;
		CricketLuckDelta_ = p1.CricketLuckDelta_;
		BattleProp_ = p1.BattleProp_;
		IsTrash_ = p1.IsTrash_;
		CricketIcon_ = p1.CricketIcon_;
		TrueColorNameStrKey_ = p1.TrueColorNameStrKey_;
		PoemTextStrKey_ = p1.PoemTextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiTrueColorCricketInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiTrueColorCricketInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiTrueColorCricketInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiTrueColorCricketInfo p1)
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
		if (ColorType != p1.ColorType)
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (SellPrice != p1.SellPrice)
		{
			return false;
		}
		if (CricketLuckDelta != p1.CricketLuckDelta)
		{
			return false;
		}
		if (BattleProp != p1.BattleProp)
		{
			return false;
		}
		if (IsTrash != p1.IsTrash)
		{
			return false;
		}
		if (CricketIcon != p1.CricketIcon)
		{
			return false;
		}
		if (TrueColorNameStrKey != p1.TrueColorNameStrKey)
		{
			return false;
		}
		if (PoemTextStrKey != p1.PoemTextStrKey)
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
		if (CricketIcon.Length != 0)
		{
			num ^= CricketIcon.GetHashCode();
		}
		if (TrueColorNameStrKey.Length != 0)
		{
			num ^= TrueColorNameStrKey.GetHashCode();
		}
		if (PoemTextStrKey.Length != 0)
		{
			num ^= PoemTextStrKey.GetHashCode();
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
		if (ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)ColorType);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Grade);
		}
		if (SellPrice != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SellPrice);
		}
		if (CricketLuckDelta != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CricketLuckDelta);
		}
		if (BattleProp != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattleProp);
		}
		if (IsTrash)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(IsTrash);
		}
		if (CricketIcon.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(CricketIcon);
		}
		if (TrueColorNameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(TrueColorNameStrKey);
		}
		if (PoemTextStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(PoemTextStrKey);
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
		if (CricketIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CricketIcon);
		}
		if (TrueColorNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TrueColorNameStrKey);
		}
		if (PoemTextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PoemTextStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiTrueColorCricketInfo p1)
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
			if (p1.ColorType != TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
			{
				ColorType = p1.ColorType;
			}
			if (p1.Grade != 0)
			{
				Grade = p1.Grade;
			}
			if (p1.SellPrice != 0)
			{
				SellPrice = p1.SellPrice;
			}
			if (p1.CricketLuckDelta != 0)
			{
				CricketLuckDelta = p1.CricketLuckDelta;
			}
			if (p1.BattleProp != 0)
			{
				BattleProp = p1.BattleProp;
			}
			if (p1.IsTrash)
			{
				IsTrash = p1.IsTrash;
			}
			if (p1.CricketIcon.Length != 0)
			{
				CricketIcon = p1.CricketIcon;
			}
			if (p1.TrueColorNameStrKey.Length != 0)
			{
				TrueColorNameStrKey = p1.TrueColorNameStrKey;
			}
			if (p1.PoemTextStrKey.Length != 0)
			{
				PoemTextStrKey = p1.PoemTextStrKey;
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
				ColorType_ = (TaiWuXiShuaiCricketColorType)p1.ReadEnum();
				break;
			case 40u:
				Grade = p1.ReadInt32();
				break;
			case 48u:
				SellPrice = p1.ReadInt32();
				break;
			case 56u:
				CricketLuckDelta = p1.ReadInt32();
				break;
			case 64u:
				BattleProp = p1.ReadInt32();
				break;
			case 72u:
				IsTrash = p1.ReadBool();
				break;
			case 82u:
				CricketIcon = string.Intern(p1.ReadString());
				break;
			case 90u:
				TrueColorNameStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				PoemTextStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
