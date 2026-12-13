using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiCricketPartInfo : IMessage<ConfigDataTaiWuXiShuaiCricketPartInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiCricketPartInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiCricketPartInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiCricketPartInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiCricketPartInfo>(() => new ConfigDataTaiWuXiShuaiCricketPartInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIDFieldNumber = 3;

	private int GroupID_;

	public const int PartPosFieldNumber = 4;

	private TaiWuXiShuaiCricketPartType PartPos_;

	public const int GradeFieldNumber = 5;

	private int Grade_;

	public const int SellPriceAddFieldNumber = 6;

	private int SellPriceAdd_;

	public const int CricketLuckDeltaFieldNumber = 7;

	private int CricketLuckDelta_;

	public const int BattlePropFieldNumber = 8;

	private int BattleProp_;

	public const int CricketIconFieldNumber = 9;

	private string CricketIcon_ = "";

	public const int NameOrderFieldNumber = 10;

	private int NameOrder_;

	public const int PartNameStrKeyFieldNumber = 11;

	private string PartNameStrKey_ = "";

	public const int PoemTextStrKeyFieldNumber = 12;

	private string PoemTextStrKey_ = "";

	public const int NameAtSecondStrKeyFieldNumber = 13;

	private string NameAtSecondStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiCricketPartInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiCricketPartInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TaiWuXiShuaiCricketPartType PartPos
	{
		get
		{
			return PartPos_;
		}
		set
		{
			PartPos_ = value;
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
	public int SellPriceAdd
	{
		get
		{
			return SellPriceAdd_;
		}
		set
		{
			SellPriceAdd_ = value;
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
	public string PartNameStrKey
	{
		get
		{
			return PartNameStrKey_;
		}
		set
		{
			PartNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PartName => ConfigDataUtils._0024kGb(PartNameStrKey);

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

	public string PoemText => ConfigDataUtils._0024kGb(PoemTextStrKey);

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
	public ConfigDataTaiWuXiShuaiCricketPartInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCricketPartInfo(ConfigDataTaiWuXiShuaiCricketPartInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GroupID_ = _1.GroupID_;
		PartPos_ = _1.PartPos_;
		Grade_ = _1.Grade_;
		SellPriceAdd_ = _1.SellPriceAdd_;
		CricketLuckDelta_ = _1.CricketLuckDelta_;
		BattleProp_ = _1.BattleProp_;
		CricketIcon_ = _1.CricketIcon_;
		NameOrder_ = _1.NameOrder_;
		PartNameStrKey_ = _1.PartNameStrKey_;
		PoemTextStrKey_ = _1.PoemTextStrKey_;
		NameAtSecondStrKey_ = _1.NameAtSecondStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCricketPartInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiCricketPartInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiCricketPartInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiCricketPartInfo _1)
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
		if (PartPos != _1.PartPos)
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (SellPriceAdd != _1.SellPriceAdd)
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
		if (CricketIcon != _1.CricketIcon)
		{
			return false;
		}
		if (NameOrder != _1.NameOrder)
		{
			return false;
		}
		if (PartNameStrKey != _1.PartNameStrKey)
		{
			return false;
		}
		if (PoemTextStrKey != _1.PoemTextStrKey)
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
		if (PartPos != TaiWuXiShuaiCricketPartType.TaiWuXiShuaiCricketPartType_Unknow)
		{
			num ^= PartPos.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (SellPriceAdd != 0)
		{
			num ^= SellPriceAdd.GetHashCode();
		}
		if (CricketLuckDelta != 0)
		{
			num ^= CricketLuckDelta.GetHashCode();
		}
		if (BattleProp != 0)
		{
			num ^= BattleProp.GetHashCode();
		}
		if (CricketIcon.Length != 0)
		{
			num ^= CricketIcon.GetHashCode();
		}
		if (NameOrder != 0)
		{
			num ^= NameOrder.GetHashCode();
		}
		if (PartNameStrKey.Length != 0)
		{
			num ^= PartNameStrKey.GetHashCode();
		}
		if (PoemTextStrKey.Length != 0)
		{
			num ^= PoemTextStrKey.GetHashCode();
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
		if (PartPos != TaiWuXiShuaiCricketPartType.TaiWuXiShuaiCricketPartType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)PartPos);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Grade);
		}
		if (SellPriceAdd != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SellPriceAdd);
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
		if (CricketIcon.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(CricketIcon);
		}
		if (NameOrder != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(NameOrder);
		}
		if (PartNameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(PartNameStrKey);
		}
		if (PoemTextStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(PoemTextStrKey);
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
		if (PartPos != TaiWuXiShuaiCricketPartType.TaiWuXiShuaiCricketPartType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PartPos);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (SellPriceAdd != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SellPriceAdd);
		}
		if (CricketLuckDelta != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CricketLuckDelta);
		}
		if (BattleProp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleProp);
		}
		if (CricketIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CricketIcon);
		}
		if (NameOrder != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NameOrder);
		}
		if (PartNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PartNameStrKey);
		}
		if (PoemTextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PoemTextStrKey);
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
	public void MergeFrom(ConfigDataTaiWuXiShuaiCricketPartInfo _1)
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
			if (_1.PartPos != TaiWuXiShuaiCricketPartType.TaiWuXiShuaiCricketPartType_Unknow)
			{
				PartPos = _1.PartPos;
			}
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
			}
			if (_1.SellPriceAdd != 0)
			{
				SellPriceAdd = _1.SellPriceAdd;
			}
			if (_1.CricketLuckDelta != 0)
			{
				CricketLuckDelta = _1.CricketLuckDelta;
			}
			if (_1.BattleProp != 0)
			{
				BattleProp = _1.BattleProp;
			}
			if (_1.CricketIcon.Length != 0)
			{
				CricketIcon = _1.CricketIcon;
			}
			if (_1.NameOrder != 0)
			{
				NameOrder = _1.NameOrder;
			}
			if (_1.PartNameStrKey.Length != 0)
			{
				PartNameStrKey = _1.PartNameStrKey;
			}
			if (_1.PoemTextStrKey.Length != 0)
			{
				PoemTextStrKey = _1.PoemTextStrKey;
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
				PartPos_ = (TaiWuXiShuaiCricketPartType)_1.ReadEnum();
				break;
			case 40u:
				Grade = _1.ReadInt32();
				break;
			case 48u:
				SellPriceAdd = _1.ReadInt32();
				break;
			case 56u:
				CricketLuckDelta = _1.ReadInt32();
				break;
			case 64u:
				BattleProp = _1.ReadInt32();
				break;
			case 74u:
				CricketIcon = string.Intern(_1.ReadString());
				break;
			case 80u:
				NameOrder = _1.ReadInt32();
				break;
			case 90u:
				PartNameStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				PoemTextStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				NameAtSecondStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
